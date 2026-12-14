[CmdletBinding()]
param(
    [Parameter(Position = 0)]
    [string] $CsvPath,

    [ValidateSet("Evaluate", "PassData")]
    [string] $Action,

    [string] $BaseUrl = "https://localhost:7151",

    [string] $OutputPath
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrWhiteSpace($Action)) {
    do {
        Write-Host ""
        Write-Host "Order triage"
        Write-Host "1. Evaluate labeled data"
        Write-Host "2. Perform triage on unlabeled data"
        $selection = (Read-Host "Choose 1 or 2").Trim()
        switch ($selection) {
            "1" { $Action = "Evaluate" }
            "2" { $Action = "PassData" }
            default { Write-Host "Enter 1 to evaluate or 2 to perform triage." }
        }
    } while ([string]::IsNullOrWhiteSpace($Action))
}

if ([string]::IsNullOrWhiteSpace($CsvPath)) {
    $CsvPath = Read-Host "Enter the CSV file path"
}

$CsvPath = $CsvPath.Trim()
if ([string]::IsNullOrWhiteSpace($CsvPath)) {
    throw "Enter a CSV file path."
}

if ($CsvPath.Length -ge 2) {
    $firstCharacter = $CsvPath.Substring(0, 1)
    $lastCharacter = $CsvPath.Substring($CsvPath.Length - 1, 1)
    if (($firstCharacter -eq '"' -and $lastCharacter -eq '"') -or
        ($firstCharacter -eq "'" -and $lastCharacter -eq "'")) {
        $CsvPath = $CsvPath.Substring(1, $CsvPath.Length - 2)
    }
}

$csvFile = (Resolve-Path -LiteralPath $CsvPath).Path
if ([System.IO.Path]::GetExtension($csvFile) -ne ".csv") {
    throw "The input file must be a CSV."
}

if ((Get-Item -LiteralPath $csvFile).Length -eq 0) {
    throw "The input CSV is empty."
}

$rows = @(Import-Csv -LiteralPath $csvFile)
if ($rows.Count -eq 0) {
    throw "The input CSV has a header but no order rows."
}

$headers = @($rows[0].PSObject.Properties.Name | ForEach-Object { $_.Trim().ToLowerInvariant() })
$requiredHeaders = @("order_id", "customer_tier", "text_note")
$missingHeaders = @($requiredHeaders | Where-Object { $headers -notcontains $_ })
if ($missingHeaders.Count -gt 0) {
    throw "The CSV is missing required columns: $($missingHeaders -join ', ')."
}

$labelHeaders = @("issue_type", "priority", "route")
$labelCount = @($labelHeaders | Where-Object { $headers -contains $_ }).Count
if ($labelCount -ne 0 -and $labelCount -ne $labelHeaders.Count) {
    throw "Provide all three label columns (issue_type, priority, route) or none."
}

if ($Action -eq "Evaluate") {
    if ($labelCount -ne $labelHeaders.Count) {
        throw "Action 'Evaluate' requires issue_type, priority, and route columns."
    }
    $mode = "evaluation"
}
else {
    if ($labelCount -ne 0) {
        throw "Action 'PassData' requires an unlabeled CSV with no issue_type, priority, or route columns."
    }
    $mode = "actual-data"
}

$endpoint = "$($BaseUrl.TrimEnd('/'))/api/order-triage/$mode"
$workspaceRoot = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot "..\..")).Path
if ([string]::IsNullOrWhiteSpace($OutputPath)) {
    $outputDirectory = Join-Path $workspaceRoot "artifacts\order-triage"
    $timestamp = [DateTimeOffset]::Now.ToString("yyyyMMdd-HHmmssfff")
    $inputName = [System.IO.Path]::GetFileNameWithoutExtension($csvFile)
    $outputFile = Join-Path $outputDirectory "$inputName-$mode-$timestamp.json"
}
else {
    $outputFile = [System.IO.Path]::GetFullPath($OutputPath)
    $outputDirectory = [System.IO.Path]::GetDirectoryName($outputFile)
}

if (-not [string]::IsNullOrWhiteSpace($outputDirectory)) {
    [System.IO.Directory]::CreateDirectory($outputDirectory) | Out-Null
}

Write-Host "Action: $Action"
Write-Host "Uploading '$csvFile' to $endpoint"
$requestStartedAt = [DateTimeOffset]::UtcNow
$httpStatus = & curl.exe `
    --silent `
    --show-error `
    --fail-with-body `
    --location `
    --connect-timeout 10 `
    --output $outputFile `
    --write-out "%{http_code}" `
    --form "file=@$csvFile;type=text/csv" `
    $endpoint

$curlExitCode = $LASTEXITCODE
$responseBody = if (Test-Path -LiteralPath $outputFile) {
    Get-Content -LiteralPath $outputFile -Raw
}
else {
    ""
}
$responseHash = if (Test-Path -LiteralPath $outputFile) {
    (Get-FileHash -LiteralPath $outputFile -Algorithm SHA256).Hash
}
else {
    $null
}
$metadataPath = "$outputFile.metadata.json"
$metadata = [ordered]@{
    StartedAtUtc = $requestStartedAt.ToString("o")
    CompletedAtUtc = [DateTimeOffset]::UtcNow.ToString("o")
    Action = $Action
    Endpoint = $endpoint
    InputFileName = [System.IO.Path]::GetFileName($csvFile)
    InputSha256 = (Get-FileHash -LiteralPath $csvFile -Algorithm SHA256).Hash
    ResponseFileName = [System.IO.Path]::GetFileName($outputFile)
    ResponseSha256 = $responseHash
    HttpStatus = $httpStatus
    CurlExitCode = $curlExitCode
}
$metadata | ConvertTo-Json | Set-Content -LiteralPath $metadataPath -Encoding UTF8

Write-Host "HTTP status: $httpStatus"
Write-Host "Saved response to '$outputFile'."
Write-Host "Saved run metadata to '$metadataPath'."
Write-Host "API response:"
if (-not [string]::IsNullOrWhiteSpace($responseBody)) {
    $responseObject = ConvertFrom-Json -InputObject $responseBody -ErrorAction Stop
    $formattedResponse = ConvertTo-Json -InputObject $responseObject -Depth 100
    Write-Output $formattedResponse
}

if ($curlExitCode -ne 0) {
    throw "The API request failed. curl.exe exited with code $curlExitCode."
}


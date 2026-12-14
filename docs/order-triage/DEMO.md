# Demo run

For the capstone run, use the supplied 12-row labeled development CSV or
54-row unlabeled queue CSV in `docs/`. The runner asks which action to run,
then asks for the CSV path.

## Upload endpoints

Both POST endpoints accept `multipart/form-data` with a file field named
`file`:

| Action | Endpoint | Swagger operation name | Dataset / result |
|---|---|---|---|
| Evaluate labeled examples | `POST /api/order-triage/evaluation` | `EvaluateOrderTriageLabeledCsv` | `docs/orders_dev_labeled.csv`; per-category accuracy and per-ticket expected/predicted values |
| Triage the queue | `POST /api/order-triage/actual-data` | `ProcessOrderTriageActualCsv` | `docs/orders_queue.csv`; persisted classify/route/draft-or-escalate audit for every ticket |
| Download a queue audit | `GET /api/OrderTriage/audit/{fileId}` | `DownloadOrderTriageAudit` | File ID returned by actual-data; JSON audit export |

Invalid uploads return `400` Problem Details. A classifier outage during
labeled evaluation returns `503`; a malformed model response returns `502`.
For actual-data uploads, an individual draft/escalation failure is recorded on
that ticket and does not stop the remaining rows from being processed.

Start the API with its configured Semantic Kernel provider and persistence
services. Run the script from the workspace root, choose the action, then enter
the CSV path when prompted:

```powershell
.\docs\order-triage\run-evaluation.ps1
```

By default, the script calls `https://localhost:7151` and prints the response
and HTTP status in the console. It also saves the response JSON in
`artifacts\order-triage`. The console displays the JSON with indentation for
easier reading. Use `-BaseUrl` for another API address or
`-OutputPath` for a different response file. `Evaluate` requires labels;
`PassData` requires an unlabeled file and runs the full triage flow. For
non-interactive use, provide `-Action Evaluate` or `-Action PassData` and
`-CsvPath "C:\path\to\file.csv"`.

The evaluation response contains per-category accuracy and per-row expected
and predicted results. The actual-data response processes all queue rows and
contains the draft or escalation output, audit rationale, injection and
model-call status, and a document ID. Fetch its persisted audit after processing:

```text
GET https://localhost:7151/api/OrderTriage/audit/{fileId}
```

The response printed by the script is the demo output. Do not claim the demo
has run until the API call completes successfully.

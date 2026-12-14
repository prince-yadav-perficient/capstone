using Microsoft.SemanticKernel;
using OpsMind.Ai.Domain.Contracts;
using System.ComponentModel;

namespace OpsMind.Ai.Domain.Tools
{
    public class FileSystemTool : IAgentTool
    {
        public string Name => "FileSystemTool";

        public string Description => "A tool for interacting with the file system.";
        public string Instruction => """
            Use category to add files if category is not there then create 
            folder for that category if it is there then add there.

            Rules
            1. If folder is presnt just confim with user regarding the folder to use existing folder or create new.
            2. Before creating always read all the exisiting files.
            3. When creating file for code no need to add other thing apart form code.
            4. Always read internal files if it is there then edit.

            """;

        public string Category => "Files";

        private readonly IFileSystemService _fileSystemService;

        public FileSystemTool(IFileSystemService fileSystemService)
        {
            _fileSystemService = fileSystemService;
        }


        [KernelFunction, Description("Create a new file with the specified content.")]
        public async Task<string> CreateFileAsync(
            [Description("The relative path of the file to create.")]
            string relativePath,
            [Description("The content to write to the file.")]
            string content)
        {
            return await _fileSystemService.createFileAsync(relativePath, content);

        }

        [KernelFunction, Description("Edit an existing file with the specified content.")]
        public async Task<string> EditFileAsync(
            [Description("The relative path of the file to edit.")]
            string relativePath,
            [Description("The new content for the file.")]
            string content)
        {
            return await _fileSystemService.EditFileAsync(relativePath, content);
        }

        [KernelFunction, Description("Read the content of a file.")]
        public async Task<string> ReadFileAsync(
            [Description("The relative path of the file to read.")]
            string relativePath)
        {
            return await _fileSystemService.ReadFileAsync(relativePath);
        }

        [KernelFunction, Description("Append content to an existing file.")]
        public async Task<string> AppendToFileAsync(
            [Description("The relative path of the file to append to.")]
            string relativePath,
            [Description("The content to append to the file.")]
            string content)
        {
            return await _fileSystemService.AppendToFileAsync(relativePath, content);
        }

        [KernelFunction, Description("Delete a file.")]
        public string DeleteFile(
            [Description("The relative path of the file to delete.")]
            string relativePath)
        {
            return _fileSystemService.DeleteFile(relativePath);
        }

        [KernelFunction, Description("List all files in a directory.")]
        public IReadOnlyList<string> ListFiles(
            [Description("The relative path of the directory to list.")]
            string relativePath)
        {
            return _fileSystemService.ListFiles(relativePath);
        }

        [KernelFunction, Description("Create a new directory.")]
        public string CreateDirectory(
            [Description("The relative path of the directory to create.")]
            string relativePath)
        {
            return _fileSystemService.CreateDirectory(relativePath);
        }
    }
}

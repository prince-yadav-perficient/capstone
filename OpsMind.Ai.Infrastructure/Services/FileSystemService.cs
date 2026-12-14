using Microsoft.Extensions.Options;
using OpsMind.Ai.Application.Contracts;
using OpsMind.Ai.Application.Models;
using OpsMind.Ai.Domain.Contracts;
using OpsMind.Ai.Infrastructure.Options;
using OpsMind.Ai.Models.DTO;
using OpsMind.Ai.Infrastructure.Services.Locks;
using System.Text;

namespace OpsMind.Ai.Infrastructure.Services
{
    public class FileSystemService : IFileSystemService
    {
        private readonly string _root;
        private static readonly Encoding Utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

        private readonly AppUserDetail userDetail;

        public FileSystemService(IOptions<FileSystemOptions> fs, IAppContext<AppUserDetail> appContext)
        {
            FileSystemOptions fileSystemOptions = fs.Value;
            _root = Path.GetFullPath(fileSystemOptions.RootPath);
            userDetail = appContext.Get();

            if (!Directory.Exists(_root))
            {
                Directory.CreateDirectory(_root);
            }
        }

        private static SemaphoreSlim GetFilegate(string fullpath)
        {
            var key = Path.GetFullPath(fullpath).ToLowerInvariant();
            var _locks = Applicaitonlocks.FileSystemLock;
            var lockedFile = _locks.GetOrAdd(key, _ => new SemaphoreSlim(1, 1));
            return lockedFile;
        }

        private string CheckDirectory()
        {
            string path = Path.GetFullPath(Path.Combine(_root, userDetail.sessionId.ToString()));
            var relativePath = Path.GetRelativePath(_root, path);
            if (Path.IsPathRooted(relativePath) ||
                relativePath.Equals("..", StringComparison.Ordinal) ||
                relativePath.StartsWith($"..{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            {
                throw new UnauthorizedAccessException("You are not allowed to use this path.");
            }

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            return path;
        }

        public async Task<string> createFileAsync(string relativePath, string content)
        {
            string fullPath = Path.Combine(CheckDirectory(), relativePath);
            var gate = GetFilegate(fullPath);
            await gate.WaitAsync();
            try
            {
                if (File.Exists(fullPath))
                {
                    return "unable to create file, as same file already exisit in the location. lease try creating new file";
                }
                await File.WriteAllTextAsync(fullPath, content, Utf8NoBom);
                return fullPath;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            finally
            {
                gate.Release();
            }
        }

        public async Task<string> EditFileAsync(string relativePath, string content)
        {
            string fullPath = Path.Combine(CheckDirectory(), relativePath);
            var gate = GetFilegate(fullPath);
            await gate.WaitAsync();
            try
            {
                await File.WriteAllTextAsync(fullPath, content, Utf8NoBom);
                return fullPath;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            finally
            {
                gate.Release();
            }
        }

        public async Task<string> ReadFileAsync(string relativePath)
        {
            string fullPath = Path.Combine(CheckDirectory(), relativePath);
            var gate = GetFilegate(fullPath);
            await gate.WaitAsync();
            try
            {
                if (!File.Exists(fullPath))
                {
                    return "unable to read file, as file does not exist in the location. Please check the file path";
                }
                return await File.ReadAllTextAsync(fullPath, Utf8NoBom);
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            finally
            {
                gate.Release();
            }
        }

        public async Task<string> AppendToFileAsync(string relativePath, string content)
        {
            string fullPath = Path.Combine(CheckDirectory(), relativePath);
            var gate = GetFilegate(fullPath);
            await gate.WaitAsync();
            try
            {
                if (!File.Exists(fullPath))
                {
                    return "unable to append to file, as file does not exist in the location. Please check the file path";
                }
                await File.AppendAllTextAsync(fullPath, content, Utf8NoBom);
                return fullPath;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            finally
            {
                gate.Release();
            }
        }

        public string DeleteFile(string relativePath)
        {
            string fullPath = Path.Combine(CheckDirectory(), relativePath);
            var gate = GetFilegate(fullPath);
            gate.Wait();
            try
            {
                if (!File.Exists(fullPath))
                {
                    return "unable to delete file, as file does not exist in the location. Please check the file path";
                }
                File.Delete(fullPath);
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            finally
            {
                gate.Release();
            }
            return fullPath;
        }

        public IReadOnlyList<string> ListFiles(string relativePath)
        {
            try
            {
                string fullPath = Path.Combine(CheckDirectory(), relativePath);
                if (!Directory.Exists(fullPath))
                {
                    return new List<string>();
                }
                var items = Directory.GetFiles(fullPath)
                                .Select(Path.GetFileName)
                                .Where(n => n != null)
                                .Cast<string>();
                return items.ToList();
            }
            catch (Exception ex)
            {
                return new List<string> { ex.Message };
            }
        }

        public string CreateDirectory(string relativePath)
        {
            try
            {
                string fullPath = Path.Combine(CheckDirectory(), relativePath);
                if (Directory.Exists(fullPath))
                {
                    return "unable to create directory, as same directory already exisit in the location. Please try creating new directory";
                }
                Directory.CreateDirectory(fullPath);
                return fullPath;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<string> SaveFileAsync(
            string relativePath,
            Stream content,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                throw new ArgumentException("A relative file path is required.", nameof(relativePath));
            }

            ArgumentNullException.ThrowIfNull(content);

            var directory = CheckDirectory();
            var fullPath = Path.GetFullPath(Path.Combine(directory, relativePath));
            var relativeToDirectory = Path.GetRelativePath(directory, fullPath);
            if (Path.IsPathRooted(relativeToDirectory) ||
                relativeToDirectory.Equals("..", StringComparison.Ordinal) ||
                relativeToDirectory.StartsWith($"..{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            {
                throw new UnauthorizedAccessException("The file path must stay inside the user's storage directory.");
            }

            var parentDirectory = Path.GetDirectoryName(fullPath)
                ?? throw new InvalidOperationException("The file path does not have a parent directory.");
            Directory.CreateDirectory(parentDirectory);

            var gate = GetFilegate(fullPath);
            await gate.WaitAsync(cancellationToken);
            try
            {
                var temporaryPath = $"{fullPath}.{Guid.NewGuid():N}.tmp";
                try
                {
                    await using (var fileStream = new FileStream(
                        temporaryPath,
                        FileMode.CreateNew,
                        FileAccess.Write,
                        FileShare.None,
                        81920,
                        useAsync: true))
                    {
                        await content.CopyToAsync(fileStream, cancellationToken);
                    }

                    File.Move(temporaryPath, fullPath, overwrite: true);
                }
                finally
                {
                    if (File.Exists(temporaryPath))
                    {
                        File.Delete(temporaryPath);
                    }
                }

                return fullPath;
            }
            finally
            {
                gate.Release();
            }
        }

    }
}
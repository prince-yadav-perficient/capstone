using OpsMind.Ai.Models.DTO;
using System.Collections.Concurrent;

namespace OpsMind.Ai.Infrastructure.Services.Locks
{
    public static class Applicaitonlocks
    {
        public static ConcurrentDictionary<string, SemaphoreSlim> FileSystemLock = new();
        public static ConcurrentDictionary<Guid, ChatSession> ChatSessionLock = new();
    }
}

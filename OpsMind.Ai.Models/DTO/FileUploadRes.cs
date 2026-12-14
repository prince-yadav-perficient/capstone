using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OpsMind.Ai.Models.DTO
{
    public class FileUploadRes
    {
        public Guid key { get; set; } = Guid.CreateVersion7();
        public string path { get; set; }
        public string type { get; set; }
        public string name { get; set; }
    }
}
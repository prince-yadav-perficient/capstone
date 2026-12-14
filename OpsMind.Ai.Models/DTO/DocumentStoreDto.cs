using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace OpsMind.Ai.Models.DTO
{
    public class DocumentStoreDto
    {
        public Guid id { get; set; } = Guid.CreateVersion7();
        public string path { get; set; }
        public string name { get; set; }
        public long size { get; set; }
        public virtual string category {get; set;}
        public virtual bool processed {get; set;}
    }
    
    public class OrderTrigateDocs:DocumentStoreDto
    {
        public override string category { get; set; } = "order_trigate";
        public override bool processed { get; set; } = false;

    }
}
using Pgvector;
using System.ComponentModel.DataAnnotations.Schema;

namespace OpsMind.Ai.Infrastructure.Persistence.Entities
{
    public class Rag
    {
        [Column("id")]
        public Guid Id { get; set; }
        [Column("content")]
        public string Content { get; set; }
        [Column("doc_name")]
        public string DocName { get; set; }
        [Column("embedding")]
        public Vector Embedding { get; set; }
    }
}

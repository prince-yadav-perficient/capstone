using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace OpsMind.Ai.Infrastructure.Persistence.Entities
{
    [Table("chats", Schema = "agent")] // Maps to the schema and table
    public class ChatTitleDbo
    {
        [Column("id")]
        public Guid Id { get; set; }
        [Column("title")]
        public string Title { get; set; }

        [Column("created_on")]
        public DateTimeOffset CreatedOn { get; set; } = DateTimeOffset.UtcNow;
    }
}
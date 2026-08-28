using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlowDesk.db
{
    internal class DataBase
    {
        [Table("Tickets")]
        public class Ticket
        {
            [PrimaryKey, AutoIncrement]
            public int Id { get; set; }

            [Unique, NotNull]
            public string? Number { get; set; }

            public string? Title { get; set; }
            public string? Description { get; set; }
            public string Priority { get; set; } // High/Medium/Low

            [NotNull]
            public int StatusId { get; set; }

            [NotNull]
            public int AuthorId { get; set; }

            public int? AssigneeId { get; set; } // Nullable int

            public DateTime? Deadline { get; set; }
            public DateTime CreatedAt { get; set; }
            public DateTime? UpdatedAt { get; set; }

            // Навигационные свойства (не сохраняются в БД, используются для удобства в UI)
            /*[Ignore]
            public Users Author { get; set; }
            [Ignore]
            public Users Assignee { get; set; }
            [Ignore]
            public TicketStatus Status { get; set; }*/
        }
    }
}

using System;
using System.Collections.Generic;

namespace LibraryServerSide.Models;

public partial class BorrowRecord
{
    public int BorrowId { get; set; }

    public int? UserId { get; set; }

    public int? BookId { get; set; }

    public DateTime? BorrowDate { get; set; }

    public DateTime DueDate { get; set; }

    public DateTime? ReturnDate { get; set; }

    public string? Status { get; set; }

    public int? ProcessedBy { get; set; }

    public virtual Book? Book { get; set; }

    public virtual ICollection<FineRecord> FineRecords { get; set; } = new List<FineRecord>();

    public virtual User? ProcessedByNavigation { get; set; }

    public virtual User? User { get; set; }
}

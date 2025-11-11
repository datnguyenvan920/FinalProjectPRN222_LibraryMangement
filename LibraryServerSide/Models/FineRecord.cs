using System;
using System.Collections.Generic;

namespace LibraryServerSide.Models;

public partial class FineRecord
{
    public int FineId { get; set; }

    public int? BorrowId { get; set; }

    public decimal Amount { get; set; }

    public bool? IsPaid { get; set; }

    public DateTime? IssuedDate { get; set; }

    public DateTime? PaidDate { get; set; }

    public virtual BorrowRecord? Borrow { get; set; }
}

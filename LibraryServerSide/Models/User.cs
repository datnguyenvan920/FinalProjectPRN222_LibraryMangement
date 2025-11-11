using System;
using System.Collections.Generic;

namespace LibraryServerSide.Models;

public partial class User
{
    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public string? Role { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public DateTime? CreatedDate { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<BorrowRecord> BorrowRecordProcessedByNavigations { get; set; } = new List<BorrowRecord>();

    public virtual ICollection<BorrowRecord> BorrowRecordUsers { get; set; } = new List<BorrowRecord>();
}

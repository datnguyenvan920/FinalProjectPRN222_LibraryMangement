using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedDTO.Server_ClientDTO
{
    public class FineRecordDTO
    {
        public int FineId { get; set; }

        public int? BorrowId { get; set; }

        public decimal Amount { get; set; }

        public bool? IsPaid { get; set; }

        public DateTime? IssuedDate { get; set; }

        public DateTime? PaidDate { get; set; }
    }
}

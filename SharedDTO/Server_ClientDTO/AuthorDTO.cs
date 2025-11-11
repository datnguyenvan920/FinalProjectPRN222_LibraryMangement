using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedDTO.Server_ClientDTO
{
    public class AuthorDTO
    {
        public int AuthorId { get; set; }

        public string FullName { get; set; } = null!;

        public string? Bio { get; set; }

        public DateOnly? BirthDate { get; set; }
    }
}

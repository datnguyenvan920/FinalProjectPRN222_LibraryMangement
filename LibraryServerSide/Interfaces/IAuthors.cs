using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedDTO.Server_ClientDTO;

namespace LibraryServerSide.Interfaces
{
    public interface IAuthors
    {
        Task<List<AuthorDTO>> GetAllAuthorsAsync(int pageNumber, int pageSize);
        Task<AuthorDTO> GetAuthorByIdAsync(int authorId);
        Task AddAuthorAsync(AuthorDTO newAuthor);
        Task UpdateAuthorAsync(AuthorDTO updatedAuthor);
        Task DeleteAuthorAsync(int authorId);
    }
}

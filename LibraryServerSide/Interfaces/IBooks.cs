using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedDTO.Server_ClientDTO;

namespace LibraryServerSide.Interfaces
{
    public interface IBooks
    {
        Task<List<BookDTO>> GetAllBooksAsync(int pageNumber, int pageSize);
        Task<BookDTO> GetBookByIdAsync(int bookId);
        Task AddBookAsync(BookDTO newBook);
        Task UpdateBookAsync(BookDTO updatedBook);
        Task DeleteBookAsync(int bookId);
    }
}

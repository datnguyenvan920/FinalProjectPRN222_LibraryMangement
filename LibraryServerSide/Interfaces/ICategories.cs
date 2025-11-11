using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedDTO.Server_ClientDTO;

namespace LibraryServerSide.Interfaces
{
    public interface ICategories
    {
        Task<List<CategoryDTO>> GetAllCategoriesAsync(int pageNumber, int pageSize);
        Task<CategoryDTO> GetCategoryByIdAsync(int categoryId);
        Task AddCategoryAsync(CategoryDTO newCat);
        Task UpdateCategoryAsync(CategoryDTO updatedCat);
        Task DeleteCategoryAsync(int catId);
    }
}

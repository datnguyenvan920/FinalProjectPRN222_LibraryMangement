using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedDTO.Server_ClientDTO;

namespace LibraryServerSide.Interfaces
{
    public interface IBorrowRecords
    {
        Task<List<BorrowRecordDTO>> GetAllBorrowRecordsAsync(int pageNumber, int pageSize);
        Task<BorrowRecordDTO> GetBorrowRecordByIdAsync(int borrowId);
        Task AddBorrowRecordAsync(BorrowRecordDTO newRecord);
        Task UpdateBorrowRecordAsync(BorrowRecordDTO updatedRecord);
        Task DeleteBorrowRecordAsync(int borrowId);
    }
}
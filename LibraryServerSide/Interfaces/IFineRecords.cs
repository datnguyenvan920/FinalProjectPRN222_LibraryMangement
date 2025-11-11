using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedDTO.Server_ClientDTO;

namespace LibraryServerSide.Interfaces
{
    public interface IFineRecords
    {
        Task<List<FineRecordDTO>> GetAllFineRecordsAsync(int pageNumber, int pageSize);
        Task<FineRecordDTO> GetFineRecordByIdAsync(int fineId);
        Task AddFineRecordAsync(FineRecordDTO newFine);
        Task UpdateFineRecordAsync(FineRecordDTO updatedFine);
        Task DeleteFineRecordAsync(int fineId);
    }
}
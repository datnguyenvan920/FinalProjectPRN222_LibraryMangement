using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedDTO.Server_ClientDTO;

namespace LibraryServerSide.Interfaces
{
    public interface IPublishers
    {
        Task<List<PublisherDTO>> GetAllPublishersAsync(int pageNumber, int pageSize);
        Task<PublisherDTO> GetPublisherByIdAsync(int publisherId);
        Task AddPublisherAsync(PublisherDTO newPublisher);
        Task UpdatePublisherAsync(PublisherDTO updatedPublisher);
        Task DeletePublisherAsync(int publisherId);
    }
}

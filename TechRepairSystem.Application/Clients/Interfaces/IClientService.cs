// TechRepairSystem.Application/Clients/Interfaces/IClientService.cs

using System.Collections.Generic;
using System.Threading.Tasks;
using TechRepairSystem.Application.Clients.Dtos;

namespace TechRepairSystem.Application.Clients.Interfaces
{
    public interface IClientService
    {
    
        Task<IEnumerable<ClientResponse>> GetAllAsync();
        
    
        Task<ClientResponse?> GetByIdAsync(int id);


        Task<ClientResponse> CreateAsync(ClientRequest request); 
        

        Task<ClientResponse?> UpdateAsync(int id, ClientUpdateRequest request); 
        

        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<ClientResponse>> SearchByNameAsync(string name);

    }
}
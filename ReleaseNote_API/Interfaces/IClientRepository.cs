using ReleaseNote_API.Models;

namespace ReleaseNote_API.Interfaces
{
    public interface IClientRepository
    {

        Task<IEnumerable<ClientDto>> GetClientView();

        Task<ClientDto?> GetById(int id);
    }
}

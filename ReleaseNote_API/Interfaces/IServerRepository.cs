using Microsoft.AspNetCore.Hosting.Server;
using ReleaseNote_API.Models;

namespace ReleaseNote_API.Interfaces
{
    public interface IServerRepository
    {
        IEnumerable<Server> GetAllServers();

        Server GetServerById(int id);

        void InsertServer(Server server);

        void UpdateServer(Server server);

        void DeleteServer(int id);

        IEnumerable<Server> GetServerByClientId(int clientId);
    }
}

using Dapper;
using ReleaseNote_API.Data;
using ReleaseNote_API.Interfaces;
using ReleaseNote_API.Models;
using System.Data;

namespace ReleaseNote_API.Repositories
{
    public class ServerRepository : IServerRepository
    {
        private readonly DapperContext _context;

        public ServerRepository(DapperContext context)
        {
            _context = context;
        }

        public IEnumerable<Server> GetAllServers()
        {
            using var connection = _context.CreateConnection();

            return connection.Query<Server>(
                "sp_GetAllServers",
                commandType: CommandType.StoredProcedure);
        }

        public Server GetServerById(int id)
        {
            using var connection = _context.CreateConnection();

            return connection.QueryFirstOrDefault<Server>(
                "sp_GetServerById",
                new { Id = id },
                commandType: CommandType.StoredProcedure);
        }

        public void InsertServer(Server server)
        {
            using var connection = _context.CreateConnection();

            connection.Execute(
                "sp_InsertServer",
                new
                {
                    server.ServerName,
                    server.ApplicationIP,
                    server.DatabaseIP,
                    server.DeploymentBasePath,
                    server.ClientID,
                    server.CreatedDate
                },
                commandType: CommandType.StoredProcedure);
        }

        public void UpdateServer(Server server)
        {
            using var connection = _context.CreateConnection();

            connection.Execute(
                "sp_UpdateServer",
                new
                {
                    server.Id,
                    server.ServerName,
                    server.ApplicationIP,
                    server.DatabaseIP,
                    server.DeploymentBasePath,
                    server.ClientID
                },
                commandType: CommandType.StoredProcedure);
        }

        public void DeleteServer(int id)
        {
            using var connection = _context.CreateConnection();

            connection.Execute(
                "sp_DeleteServer",
                new { Id = id },
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<Server> GetServerByClientId(int clientId)
        {
            using var connection = _context.CreateConnection();

            return connection.Query<Server>(
                "sp_GetServerByClientId",
                new { ClientID = clientId },
                commandType: CommandType.StoredProcedure);
        }
    }
}
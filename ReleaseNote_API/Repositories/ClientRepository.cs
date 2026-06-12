using Dapper;
using ReleaseNote_API.Data;
using ReleaseNote_API.Interfaces;
using ReleaseNote_API.Models;
using System.Data;

namespace ReleaseNote_API.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly IMSDapperContext _context;

        public ClientRepository(IMSDapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ClientDto>> GetClientView()
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryAsync<ClientDto>(
                "sp_GetClientView",
                commandType: CommandType.StoredProcedure);
        }

        public async Task<ClientDto?> GetById(int id)
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<ClientDto>(
                "sp_GetClientById",
                new { Id = id },
                commandType: CommandType.StoredProcedure);
        }
    }
}
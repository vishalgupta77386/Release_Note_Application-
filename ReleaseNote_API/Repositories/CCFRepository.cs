using Dapper;
using ReleaseNote_API.Data;
using ReleaseNote_API.Interfaces;
using ReleaseNote_API.Models;
using System.Data;

namespace ReleaseNote_API.Repositories
{
    public class CCFRepository : ICCFRepository
    {
        private readonly IMSDapperContext _context;

        public CCFRepository(IMSDapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CCFViewModel>> GetAll()
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryAsync<CCFViewModel>(
                "sp_GetAllCCF",
                commandType: CommandType.StoredProcedure);
        }

        public async Task<CCFViewModel?> GetById(int id)
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<CCFViewModel>(
                "sp_GetCCFById",
                new { Id = id },
                commandType: CommandType.StoredProcedure);
        }
    }
}

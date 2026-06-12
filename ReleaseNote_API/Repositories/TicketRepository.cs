using Dapper;
using ReleaseNote_API.Data;
using ReleaseNote_API.Interfaces;
using ReleaseNote_API.Models;
using System.Data;

namespace ReleaseNote_API.Repositories
{
    public class TicketRepository : ITicketRepository
    {
        private readonly IMSDapperContext _context;

        public TicketRepository(
            IMSDapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Ticket>>
            GetAll(int page, int pageSize)
        {
            using var connection =
                _context.CreateConnection();

            return await connection
                .QueryAsync<Ticket>(
                    "sp_GetAllTickets",
                    new
                    {
                        Page = page,
                        PageSize = pageSize
                    },
                    commandType:
                    CommandType.StoredProcedure);
        }

        public async Task<Ticket?>
            GetById(int id)
        {
            using var connection =
                _context.CreateConnection();

            return await connection
                .QueryFirstOrDefaultAsync<Ticket>(
                    "sp_GetTicketById",
                    new { Id = id },
                    commandType:
                    CommandType.StoredProcedure);
        }
    }
}
using ReleaseNote_API.Models;

namespace ReleaseNote_API.Interfaces
{
    public interface ITicketRepository
    {
        Task<IEnumerable<Ticket>>
            GetAll(int page, int pageSize);

        Task<Ticket?>
            GetById(int id);
    }
}

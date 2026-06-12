using ReleaseNote_API.Models;

namespace ReleaseNote_API.Interfaces
{
    public interface ICCFRepository
    {
        Task<IEnumerable<CCFViewModel>> GetAll();

        Task<CCFViewModel?> GetById(int id);
    }
}

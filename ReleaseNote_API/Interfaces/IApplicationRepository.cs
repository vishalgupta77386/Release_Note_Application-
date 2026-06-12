using ReleaseNote_API.Models;

namespace ReleaseNote_API.Interfaces
{
    public interface IApplicationRepository
    {
        IEnumerable<ApplicationDetails> GetAll();

        ApplicationDetails GetById(int id);

        void Create(ApplicationDetails app);

        void Update(ApplicationDetails app);

        void Delete(int id);

        IEnumerable<ApplicationDetails>
        GetApplicationsByCCF(int ccfId);
    }
}
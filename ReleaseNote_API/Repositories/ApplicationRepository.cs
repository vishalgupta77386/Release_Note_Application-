using Dapper;
using ReleaseNote_API.Data;
using ReleaseNote_API.Interfaces;
using ReleaseNote_API.Models;
using System.Data;

namespace ReleaseNote_API.Repositories
{
    public class ApplicationRepository : IApplicationRepository
    {
        private readonly DapperContext _context;

        public ApplicationRepository(DapperContext context)
        {
            _context = context;
        }

        public IEnumerable<ApplicationDetails> GetAll()
        {
            using var connection = _context.CreateConnection();

            return connection.Query<ApplicationDetails>(
                "sp_GetAllApplications",
                commandType: CommandType.StoredProcedure);
        }


        public ApplicationDetails GetById(int id)
        {
            using var connection = _context.CreateConnection();

            return connection.QueryFirstOrDefault<ApplicationDetails>(
                "sp_GetApplicationById",
                new { Id = id },
                commandType: CommandType.StoredProcedure);
        }



        public void Create(ApplicationDetails app)
        {
            using var connection = _context.CreateConnection();

            connection.Execute(
                "sp_InsertApplication",
                new
                {
                    app.ApplicationName,
                    app.ApplicationType,
                    app.Technology,
                    app.CurrentVersion,
                    app.Description,
                    app.CreatedDate
                },
                commandType: CommandType.StoredProcedure);
        }



        public void Update(ApplicationDetails app)
        {
            using var connection = _context.CreateConnection();

            connection.Execute(
                "sp_UpdateApplication",
                new
                {
                    app.Id,
                    app.ApplicationName,
                    app.ApplicationType,
                    app.Technology,
                    app.CurrentVersion,
                    app.Description
                },
                commandType: CommandType.StoredProcedure);
        }


        public void Delete(int id)
        {
            using var connection = _context.CreateConnection();

            connection.Execute(
                "sp_DeleteApplication",
                new { Id = id },
                commandType: CommandType.StoredProcedure);
        }


        public IEnumerable<ApplicationDetails> GetApplicationsByCCF(int ccfId)
        {
            using var connection = _context.CreateConnection();

            return connection.Query<ApplicationDetails>(
                "sp_GetApplicationsByCCF",
                new { CCFID = ccfId },
                commandType: CommandType.StoredProcedure);
        }
    }
}
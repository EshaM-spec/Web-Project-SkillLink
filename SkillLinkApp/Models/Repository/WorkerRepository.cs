using SkillLinkApp.Models;
using SkillLinkApp.Models.Interface;

namespace SkillLinkApp.Models.Repository
{
    public class WorkerRepository : GenericRepository<Worker>, IWorkerRepoInterface
    {
        public WorkerRepository(IConfiguration configuration)
            : base(configuration, "Workers", "UserId")
        {
        }
    }
}
//using Dapper;
//using Microsoft.Data.SqlClient;
//using SkillLinkApp.Models;
//using SkillLinkApp.Models.Interface;

//namespace SkillLinkApp.Models.Repository
//{
//    public class WorkerRepository : IWorkerRepoInterface
//    {
//        static string connectionString = "Server=.\\SQLEXPRESS;Database=SkillLinkDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true";
//        public void AddWorker(Worker worker)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = @"
//                INSERT INTO Workers
//                (UserId, FullName, PhoneNumber, Address, City, Country, ServiceCategory)
//                VALUES
//                (@UserId, @FullName, @PhoneNumber, @Address, @City, @Country, @ServiceCategory)";

//            con.Execute(query, worker);
//        }

//        public void DeleteWorker(string id)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = "DELETE FROM Workers WHERE UserId = @Id";

//            con.Execute(query, new { Id = id });
//        }

//        public List<Worker> GetAllWorkers()
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = "SELECT * FROM Workers";

//            return con.Query<Worker>(query).ToList();
//        }

//        public Worker GetWorkerById(string id)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = "SELECT * FROM Workers WHERE UserId = @Id";

//            return con.QueryFirstOrDefault<Worker>(query, new { Id = id });
//        }

//        public void UpdateWorker(Worker worker, string id)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = @"
//                UPDATE Workers
//                SET FullName = @FullName,
//                    PhoneNumber = @PhoneNumber,
//                    Address = @Address,
//                    City = @City,
//                    Country = @Country,
//                    ServiceCategory = @ServiceCategory
//                WHERE UserId = @Id";

//            con.Execute(query, new
//            {
//                worker.FullName,
//                worker.PhoneNumber,
//                worker.Address,
//                worker.City,
//                worker.Country,
//                worker.ServiceCategory,
//                Id = id
//            });
//        }
//    }
//}

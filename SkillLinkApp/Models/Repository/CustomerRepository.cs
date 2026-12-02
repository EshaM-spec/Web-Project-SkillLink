using SkillLinkApp.Models;
using SkillLinkApp.Models.Interface;

namespace SkillLinkApp.Models.Repository
{
    public class CustomerRepository : GenericRepository<Customer>, ICustomerRepoInterface
    {
        public CustomerRepository(IConfiguration configuration)
            : base(configuration, "Customers", "UserId")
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
//    public class CustomerRepository : ICustomerRepoInterface
//    {
//        static string connectionString = "Server=.\\SQLEXPRESS;Database=SkillLinkDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true";
//        public List<Customer> GetAllCustomers()
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = "SELECT * FROM Customers";

//            return con.Query<Customer>(query).ToList();
//        }

//        public Customer GetCustomerById(string id)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = "SELECT * FROM Customers WHERE UserId = @Id";

//            return con.QueryFirstOrDefault<Customer>(query, new { Id = id });
//        }

//        public void UpdateCustomer(Customer customer, string id)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = @"UPDATE Customers
//                             SET FullName = @FullName,
//                                 PhoneNumber = @PhoneNumber,
//                                 Address = @Address,
//                                 City = @City,
//                                 Country = @Country
//                             WHERE UserId = @Id";

//            con.Execute(query, new
//            {
//                customer.FullName,
//                customer.PhoneNumber,
//                customer.Address,
//                customer.City,
//                customer.Country,
//                Id = id
//            });
//        }

//        public void DeleteCustomer(string id)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = "DELETE FROM Customers WHERE UserId = @Id";

//            con.Execute(query, new { Id = id });
//        }

//        public void AddCustomer(Customer customer)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = @"INSERT INTO Customers
//                             (UserId, FullName, PhoneNumber, Address, City, Country)
//                             VALUES
//                             (@UserId, @FullName, @PhoneNumber, @Address, @City, @Country)";

//            con.Execute(query, customer);
//        }
//    }
//}

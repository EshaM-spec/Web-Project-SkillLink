using Dapper;
using Microsoft.Data.SqlClient;
using SkillLinkApp.Models;
using SkillLinkApp.Models.Interface;

namespace SkillLinkApp.Models.Repository
{
    public class RequestRepository : GenericRepository<ServiceRequest>, IRequestRepoInterface
    {
        private readonly string _connectionString;

        public RequestRepository(IConfiguration configuration)
            : base(configuration, "ServiceRequests", "Id")
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public ServiceRequest GetRequestById(string id)
        {
            using var con = new SqlConnection(_connectionString);

            string query = @"
                SELECT
                    sr.*,
                    s.ServiceName
                FROM ServiceRequests sr
                INNER JOIN Services s
                    ON sr.ServiceId = s.Id
                WHERE sr.Id = @Id";

            return con.QueryFirstOrDefault<ServiceRequest>(
                query, new { Id = id }
            );
        }

        public void UpdateRequest(ServiceRequest request, string id)
        {
            using var con = new SqlConnection(_connectionString);

            string query = @"
                UPDATE ServiceRequests
                SET ServiceId = @ServiceId,
                    Description = @Description,
                    ServiceAddress = @ServiceAddress,
                    UpdatedAt = GETDATE()
                WHERE Id = @Id";

            con.Execute(query, new
            {
                request.ServiceId,
                request.Description,
                request.ServiceAddress,
                Id = int.Parse(id)
            });
        }

        public void UpdateRequestStatus(string requestStatus, string id)
        {
            using var con = new SqlConnection(_connectionString);

            string query = @"
                UPDATE ServiceRequests
                SET Status = @Status,
                    UpdatedAt = GETDATE()
                WHERE Id = @Id";

            con.Execute(query, new
            {
                Status = requestStatus,
                Id = int.Parse(id)
            });
        }

        public void AddRequest(ServiceRequest request)
        {
            using var con = new SqlConnection(_connectionString);

            string query = @"
                INSERT INTO ServiceRequests
                (CustomerId, ServiceId, Description, ServiceAddress,
                 PreferredDate, PreferredTime, Status)
                VALUES
                (@CustomerId, @ServiceId, @Description, @ServiceAddress,
                 @PreferredDate, @PreferredTime, @Status)";

            con.Execute(query, request);
        }

        public List<BookingViewModel> GetBookingsByCustomerId(int customerId)
        {
            using var con = new SqlConnection(_connectionString);

            string query = @"
                SELECT
                    sr.Id AS RequestId,
                    s.ServiceName,
                    sr.Description,
                    sr.ServiceAddress,
                    sr.Status,
                    sr.CreatedAt,
                    sr.CompletedAt,
                    w.FullName AS WorkerName
                FROM ServiceRequests sr
                INNER JOIN Services s
                    ON sr.ServiceId = s.Id
                INNER JOIN RequestOffers ro
                    ON sr.Id = ro.RequestId
                    AND ro.Status = 'Accepted'
                INNER JOIN Workers w
                    ON ro.WorkerId = w.Id
                WHERE sr.CustomerId = @CustomerId
                ORDER BY sr.CreatedAt DESC";

            return con.Query<BookingViewModel>(
                query, new { CustomerId = customerId }
            ).ToList();
        }

        public List<ProviderRequestViewModel> GetPendingRequestsByService(
            string serviceCategory, int workerId)
        {
            using var con = new SqlConnection(_connectionString);

            string query = @"
                SELECT
                    sr.Id AS RequestId,
                    s.ServiceName,
                    sr.Description,
                    sr.ServiceAddress,
                    sr.PreferredDate,
                    sr.PreferredTime,
                    sr.CreatedAt,
                    c.City AS CustomerCity,
                    c.Country AS CustomerCountry,
                    ro.Status AS ProviderOfferStatus
                FROM ServiceRequests sr
                INNER JOIN Services s ON sr.ServiceId = s.Id
                INNER JOIN Customers c ON sr.CustomerId = c.Id
                OUTER APPLY
                (
                    SELECT TOP 1 Status
                    FROM RequestOffers
                    WHERE RequestId = sr.Id
                    AND WorkerId = @WorkerId
                    ORDER BY CreatedAt DESC
                ) ro
                WHERE sr.Status = 'Pending'
                AND s.ServiceName = @ServiceCategory
                ORDER BY sr.CreatedAt DESC";

            return con.Query<ProviderRequestViewModel>(
                query,
                new
                {
                    ServiceCategory = serviceCategory,
                    WorkerId = workerId
                }
            ).ToList();
        }

        public List<ServiceRequest> GetRequestsByCustomerId(int customerId)
        {
            using var con = new SqlConnection(_connectionString);

            string query = @"
                SELECT
                    sr.*,
                    s.ServiceName
                FROM ServiceRequests sr
                INNER JOIN Services s
                    ON sr.ServiceId = s.Id
                WHERE sr.CustomerId = @CustomerId
                ORDER BY sr.CreatedAt DESC";

            return con.Query<ServiceRequest>(
                query, new { CustomerId = customerId }
            ).ToList();
        }

        public List<ProviderBookingViewModel> GetBookingsByWorkerId(int workerId)
        {
            using var con = new SqlConnection(_connectionString);

            string query = @"
                SELECT
                    sr.Id AS RequestId,
                    s.ServiceName,
                    sr.Description,
                    sr.ServiceAddress,
                    sr.PreferredDate,
                    sr.PreferredTime,
                    sr.CreatedAt,
                    sr.Status AS BookingStatus,
                    c.FullName AS CustomerName,
                    c.PhoneNumber AS CustomerPhone,
                    c.City AS CustomerCity,
                    c.Country AS CustomerCountry,
                    ro.PriceOffer,
                    ro.Message
                FROM ServiceRequests sr
                INNER JOIN RequestOffers ro
                    ON sr.Id = ro.RequestId
                INNER JOIN Services s
                    ON sr.ServiceId = s.Id
                INNER JOIN Customers c
                    ON sr.CustomerId = c.Id
                WHERE ro.WorkerId = @WorkerId
                    AND ro.Status = 'Accepted'
                ORDER BY sr.CreatedAt DESC";

            return con.Query<ProviderBookingViewModel>(
                query,
                new { WorkerId = workerId }
            ).ToList();
        }

        public string? GetCustomerUserIdByRequestId(int requestId)
        {
            using var con = new SqlConnection(_connectionString);

            string query = @"
                SELECT c.UserId
                FROM ServiceRequests sr
                INNER JOIN Customers c ON sr.CustomerId = c.Id
                WHERE sr.Id = @RequestId";

            return con.QueryFirstOrDefault<string>(
                query,
                new { RequestId = requestId }
            );
        }
    }
}


//using Dapper;
//using Microsoft.Data.SqlClient;
//using SkillLinkApp.Models;
//using SkillLinkApp.Models.Interface;

//namespace SkillLinkApp.Models.Repository
//{
//    public class RequestRepository : IRequestRepoInterface
//    {
//        static string connectionString = "Server=.\\SQLEXPRESS;Database=SkillLinkDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true";
//        public List<ServiceRequest> GetAllRequests()
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = "SELECT * FROM ServiceRequests";

//            return con.Query<ServiceRequest>(query).ToList();
//        }


//        public ServiceRequest GetRequestById(string id)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = @"
//        SELECT
//            sr.*,
//            s.ServiceName
//        FROM ServiceRequests sr
//        INNER JOIN Services s
//            ON sr.ServiceId = s.Id
//        WHERE sr.Id = @Id";

//            return con.QueryFirstOrDefault<ServiceRequest>(
//                query, new { Id = id }
//            );
//        }
//        public void UpdateRequest(ServiceRequest request, string id)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = @"
//                UPDATE ServiceRequests
//                SET ServiceId = @ServiceId,
//                    Description = @Description,
//                    ServiceAddress = @ServiceAddress,
//                    UpdatedAt = GETDATE()
//                WHERE Id = @Id";

//            con.Execute(query, new
//            {
//                request.ServiceId,
//                request.Description,
//                request.ServiceAddress,
//                Id = int.Parse(id)
//            });
//        }

//        public void UpdateRequestStatus(string requestStatus, string id)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = @"
//                UPDATE ServiceRequests
//                SET Status = @Status,
//                    UpdatedAt = GETDATE()
//                WHERE Id = @Id";

//            con.Execute(query, new
//            {
//                Status = requestStatus,
//                Id = int.Parse(id)
//            });
//        }

//        public void DeleteRequest(string id)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = "DELETE FROM ServiceRequests WHERE Id = @Id";

//            con.Execute(query, new { Id = int.Parse(id) });
//        }

//        public void AddRequest(ServiceRequest request)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = @"
//                INSERT INTO ServiceRequests
//                (CustomerId, ServiceId, Description, ServiceAddress,
//                 PreferredDate, PreferredTime, Status)
//                VALUES
//                (@CustomerId, @ServiceId, @Description, @ServiceAddress,
//                 @PreferredDate, @PreferredTime, @Status)";

//            con.Execute(query, request);
//        }

//        public List<BookingViewModel> GetBookingsByCustomerId(int customerId)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = @"
//        SELECT
//            sr.Id AS RequestId,
//            s.ServiceName,
//            sr.Description,
//            sr.ServiceAddress,
//            sr.Status,
//            sr.CreatedAt,
//            sr.CompletedAt,
//            w.FullName AS WorkerName
//        FROM ServiceRequests sr
//        INNER JOIN Services s
//            ON sr.ServiceId = s.Id
//        INNER JOIN RequestOffers ro
//            ON sr.Id = ro.RequestId
//            AND ro.Status = 'Accepted'
//        INNER JOIN Workers w
//            ON ro.WorkerId = w.Id
//        WHERE sr.CustomerId = @CustomerId
//        ORDER BY sr.CreatedAt DESC";

//            return con.Query<BookingViewModel>(
//                query, new { CustomerId = customerId }
//            ).ToList();
//        }


//        public List<ProviderRequestViewModel> GetPendingRequestsByService(
//            string serviceCategory, int workerId)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = @"
//        SELECT
//            sr.Id AS RequestId,
//            s.ServiceName,
//            sr.Description,
//            sr.ServiceAddress,
//            sr.PreferredDate,
//            sr.PreferredTime,
//            sr.CreatedAt,
//            c.City AS CustomerCity,
//            c.Country AS CustomerCountry,
//            ro.Status AS ProviderOfferStatus
//        FROM ServiceRequests sr
//        INNER JOIN Services s ON sr.ServiceId = s.Id
//        INNER JOIN Customers c ON sr.CustomerId = c.Id
//        OUTER APPLY
//        (
//            SELECT TOP 1 Status
//            FROM RequestOffers
//            WHERE RequestId = sr.Id
//            AND WorkerId = @WorkerId
//            ORDER BY CreatedAt DESC
//        ) ro
//        WHERE sr.Status = 'Pending'
//        AND s.ServiceName = @ServiceCategory
//        ORDER BY sr.CreatedAt DESC";

//            return con.Query<ProviderRequestViewModel>(
//                query,
//                new
//                {
//                    ServiceCategory = serviceCategory,
//                    WorkerId = workerId
//                }
//            ).ToList();
//        }

//        public List<ServiceRequest> GetRequestsByCustomerId(int customerId)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = @"
//        SELECT
//            sr.*,
//            s.ServiceName
//        FROM ServiceRequests sr
//        INNER JOIN Services s
//            ON sr.ServiceId = s.Id
//        WHERE sr.CustomerId = @CustomerId
//        ORDER BY sr.CreatedAt DESC";

//            return con.Query<ServiceRequest>(
//                query, new { CustomerId = customerId }
//            ).ToList();
//        }

//        public List<ProviderBookingViewModel> GetBookingsByWorkerId(int workerId)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = @"
//        SELECT
//            sr.Id AS RequestId,
//            s.ServiceName,
//            sr.Description,
//            sr.ServiceAddress,
//            sr.PreferredDate,
//            sr.PreferredTime,
//            sr.CreatedAt,
//            sr.Status AS BookingStatus,
//            c.FullName AS CustomerName,
//            c.PhoneNumber AS CustomerPhone,
//            c.City AS CustomerCity,
//            c.Country AS CustomerCountry,
//            ro.PriceOffer,
//            ro.Message
//        FROM ServiceRequests sr
//        INNER JOIN RequestOffers ro
//            ON sr.Id = ro.RequestId
//        INNER JOIN Services s
//            ON sr.ServiceId = s.Id
//        INNER JOIN Customers c
//            ON sr.CustomerId = c.Id
//        WHERE ro.WorkerId = @WorkerId
//            AND ro.Status = 'Accepted'
//        ORDER BY sr.CreatedAt DESC";

//            return con.Query<ProviderBookingViewModel>(
//                query,
//                new { WorkerId = workerId }
//            ).ToList();
//        }
//        public string? GetCustomerUserIdByRequestId(int requestId)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = @"
//        SELECT c.UserId
//        FROM ServiceRequests sr
//        INNER JOIN Customers c ON sr.CustomerId = c.Id
//        WHERE sr.Id = @RequestId";

//            return con.QueryFirstOrDefault<string>(
//                query,
//                new { RequestId = requestId }
//            );
//        }

//    }
//}

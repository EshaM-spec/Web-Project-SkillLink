using Dapper;
using Microsoft.Data.SqlClient;
using SkillLinkApp.Models;
using SkillLinkApp.Models.Interface;
using SkillLinkApp.Models.Repository;

namespace SkillLinkApp.Repositories
{
    public class RequestOfferRepository : GenericRepository<RequestOffer>, IRequestOfferRepoInterface
    {
        private readonly string _connectionString;

        public RequestOfferRepository(IConfiguration configuration)
            : base(configuration, "RequestOffers", "Id")
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public void AddOffer(RequestOffer offer)
        {
            using var con = new SqlConnection(_connectionString);

            string query = @"
                INSERT INTO RequestOffers
                (RequestId, WorkerId, PriceOffer, ProposedTime,
                 EstimatedDuration, Message, Status)
                VALUES
                (@RequestId, @WorkerId, @PriceOffer, @ProposedTime,
                 @EstimatedDuration, @Message, @Status)";

            con.Execute(query, offer);
        }

        public List<CustomerOfferViewModel> GetOffersByRequestId(int requestId)
        {
            using var con = new SqlConnection(_connectionString);

            string query = @"
                SELECT
                    ro.Id AS OfferId,
                    ro.RequestId,
                    w.FullName AS WorkerName,
                    ro.PriceOffer,
                    ro.ProposedTime,
                    ro.EstimatedDuration,
                    ro.Message,
                    ro.Status
                FROM RequestOffers ro
                INNER JOIN Workers w ON ro.WorkerId = w.Id
                WHERE ro.RequestId = @RequestId
                AND ro.Status NOT IN ('Rejected', 'Withdrawn')
                ORDER BY ro.CreatedAt DESC";

            return con.Query<CustomerOfferViewModel>(
                query, new { RequestId = requestId }
            ).ToList();
        }

        public void UpdateOfferStatus(int offerId, string status)
        {
            using var con = new SqlConnection(_connectionString);

            string query = @"
                UPDATE RequestOffers
                SET Status = @Status
                WHERE Id = @OfferId";

            con.Execute(query, new { OfferId = offerId, Status = status });
        }

        public bool OfferBelongsToRequest(int offerId, int requestId)
        {
            using var con = new SqlConnection(_connectionString);

            string query = @"
                SELECT CASE WHEN EXISTS
                (
                    SELECT 1 FROM RequestOffers
                    WHERE Id = @OfferId AND RequestId = @RequestId
                )
                THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END";

            return con.QuerySingle<bool>(query, new
            {
                OfferId = offerId,
                RequestId = requestId
            });
        }

        public void AcceptOffer(int offerId, int requestId)
        {
            using var con = new SqlConnection(_connectionString);
            con.Open();

            using var transaction = con.BeginTransaction();

            try
            {
                string acceptQuery = @"
                    UPDATE RequestOffers
                    SET Status = 'Accepted'
                    WHERE Id = @OfferId
                    AND RequestId = @RequestId
                    AND Status IN ('Pending', 'Requested')";

                int rowsAffected = con.Execute(acceptQuery, new
                {
                    OfferId = offerId,
                    RequestId = requestId
                }, transaction);

                if (rowsAffected == 0)
                    throw new InvalidOperationException("Offer is no longer available.");

                string rejectQuery = @"
                    UPDATE RequestOffers
                    SET Status = 'Rejected'
                    WHERE RequestId = @RequestId
                    AND Id != @OfferId
                    AND Status IN ('Pending', 'Requested')";

                con.Execute(rejectQuery, new
                {
                    RequestId = requestId,
                    OfferId = offerId
                }, transaction);

                string requestQuery = @"
                    UPDATE ServiceRequests
                    SET Status = 'Confirmed',
                        ConfirmedAt = GETDATE(),
                        UpdatedAt = GETDATE()
                    WHERE Id = @RequestId
                    AND Status = 'Pending'";

                int requestRows = con.Execute(requestQuery, new
                {
                    RequestId = requestId
                }, transaction);

                if (requestRows == 0)
                    throw new InvalidOperationException("Request is no longer pending.");

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public string? GetWorkerUserIdByOfferId(int offerId, int requestId)
        {
            using var con = new SqlConnection(_connectionString);

            string query = @"
                SELECT w.UserId
                FROM RequestOffers ro
                INNER JOIN Workers w ON ro.WorkerId = w.Id
                WHERE ro.Id = @OfferId AND ro.RequestId = @RequestId";

            return con.QueryFirstOrDefault<string>(
                query,
                new { OfferId = offerId, RequestId = requestId }
            );
        }
    }
}
//using Dapper;
//using Microsoft.Data.SqlClient;
//using SkillLinkApp.Models;
//using SkillLinkApp.Models.Interface;

//namespace SkillLinkApp.Repositories
//{
//    public class RequestOfferRepository : IRequestOfferRepoInterface
//    {
//        static string connectionString = "Server=.\\SQLEXPRESS;Database=SkillLinkDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true";
//        public void AddOffer(RequestOffer offer)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = @"
//                INSERT INTO RequestOffers
//                (RequestId, WorkerId, PriceOffer, ProposedTime,
//                 EstimatedDuration, Message, Status)
//                VALUES
//                (@RequestId, @WorkerId, @PriceOffer, @ProposedTime,
//                 @EstimatedDuration, @Message, @Status)";

//            con.Execute(query, offer);
//        }

//        public List<CustomerOfferViewModel> GetOffersByRequestId(int requestId)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = @"
//        SELECT
//            ro.Id AS OfferId,
//            ro.RequestId,
//            w.FullName AS WorkerName,
//            ro.PriceOffer,
//            ro.ProposedTime,
//            ro.EstimatedDuration,
//            ro.Message,
//            ro.Status
//        FROM RequestOffers ro
//        INNER JOIN Workers w ON ro.WorkerId = w.Id
//        WHERE ro.RequestId = @RequestId
//        AND ro.Status NOT IN ('Rejected', 'Withdrawn')
//        ORDER BY ro.CreatedAt DESC";

//            return con.Query<CustomerOfferViewModel>(
//                query, new { RequestId = requestId }
//            ).ToList();
//        }


//        public void UpdateOfferStatus(int offerId, string status)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = @"
//                UPDATE RequestOffers
//                SET Status = @Status
//                WHERE Id = @OfferId";

//            con.Execute(query, new { OfferId = offerId, Status = status });
//        }

//        public bool OfferBelongsToRequest(int offerId, int requestId)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = @"
//                SELECT CASE WHEN EXISTS
//                (
//                    SELECT 1 FROM RequestOffers
//                    WHERE Id = @OfferId AND RequestId = @RequestId
//                )
//                THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END";

//            return con.QuerySingle<bool>(query, new
//            {
//                OfferId = offerId,
//                RequestId = requestId
//            });
//        }


//        public void AcceptOffer(int offerId, int requestId)
//        {
//            using var con = new SqlConnection(connectionString);
//            con.Open();

//            using var transaction = con.BeginTransaction();

//            try
//            {
//                string acceptQuery = @"
//            UPDATE RequestOffers
//            SET Status = 'Accepted'
//            WHERE Id = @OfferId
//            AND RequestId = @RequestId
//            AND Status IN ('Pending', 'Requested')";

//                int rowsAffected = con.Execute(acceptQuery, new
//                {
//                    OfferId = offerId,
//                    RequestId = requestId
//                }, transaction);

//                if (rowsAffected == 0)
//                    throw new InvalidOperationException("Offer is no longer available.");

//                string rejectQuery = @"
//            UPDATE RequestOffers
//            SET Status = 'Rejected'
//            WHERE RequestId = @RequestId
//            AND Id != @OfferId
//            AND Status IN ('Pending', 'Requested')";

//                con.Execute(rejectQuery, new
//                {
//                    RequestId = requestId,
//                    OfferId = offerId
//                }, transaction);

//                string requestQuery = @"
//            UPDATE ServiceRequests
//            SET Status = 'Confirmed',
//                ConfirmedAt = GETDATE(),
//                UpdatedAt = GETDATE()
//            WHERE Id = @RequestId
//            AND Status = 'Pending'";

//                int requestRows = con.Execute(requestQuery, new
//                {
//                    RequestId = requestId
//                }, transaction);

//                if (requestRows == 0)
//                    throw new InvalidOperationException("Request is no longer pending.");

//                transaction.Commit();
//            }
//            catch
//            {
//                transaction.Rollback();
//                throw;
//            }
//        }
//        public string? GetWorkerUserIdByOfferId(int offerId, int requestId)
//        {
//            using var con = new SqlConnection(connectionString);

//            string query = @"
//        SELECT w.UserId
//        FROM RequestOffers ro
//        INNER JOIN Workers w ON ro.WorkerId = w.Id
//        WHERE ro.Id = @OfferId AND ro.RequestId = @RequestId";

//            return con.QueryFirstOrDefault<string>(
//                query,
//                new { OfferId = offerId, RequestId = requestId }
//            );
//        }

//    }
//}

using SkillLinkApp.Models;

namespace SkillLinkApp.Models.Interface
{
    public interface IRequestOfferRepoInterface : IRepository<RequestOffer>
    {
        List<CustomerOfferViewModel> GetOffersByRequestId(int requestId);

        void UpdateOfferStatus(int offerId, string status);

        bool OfferBelongsToRequest(int offerId, int requestId);

        void AcceptOffer(int offerId, int requestId);

        string? GetWorkerUserIdByOfferId(int offerId, int requestId);
        public void AddOffer(RequestOffer offer);

    }
}
//using SkillLinkApp.Models;
//namespace SkillLinkApp.Models.Interface
//{
//    public interface IRequestOfferRepoInterface
//    {
//        void AddOffer(RequestOffer offer);
//        List<CustomerOfferViewModel> GetOffersByRequestId(int requestId);
//        void UpdateOfferStatus(int offerId, string status);
//        bool OfferBelongsToRequest(int offerId, int requestId);
//        void AcceptOffer(int offerId, int requestId);
//        string? GetWorkerUserIdByOfferId(int offerId, int requestId);
//    }
//}

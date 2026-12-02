
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;

namespace SkillLinkApp.Hubs
{
    [Authorize]
    public class OfferHub : Hub
    {
    }
}

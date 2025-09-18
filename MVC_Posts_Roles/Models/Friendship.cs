using Microsoft.AspNetCore.Identity;

namespace MVC_Posts_Roles.Models
{
    public class Friendship
    {
        public int Id { get; set; }

        public string RequesterId { get; set; }
        public IdentityUser Requester { get; set; }

        public string AddresseeId { get; set; }
        public IdentityUser Addressee { get; set; }

        public FriendshipStatus Status { get; set; } = FriendshipStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public enum FriendshipStatus
    {
        Pending,
        Accepted,
        Rejected
    }
}

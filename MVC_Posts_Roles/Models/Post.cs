using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MVC_Posts_Roles.Models
{
    public class Post
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public string UserId { get; set; }
        public IdentityUser User { get; set; }

        public PostVisibility Visibility { get; set; } = PostVisibility.Public;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public enum PostVisibility
    {
        Public,
        Private,
        FriendsOnly
    }
}

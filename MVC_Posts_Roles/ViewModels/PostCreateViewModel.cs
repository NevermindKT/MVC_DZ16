using MVC_Posts_Roles.Models;
using System.ComponentModel.DataAnnotations;

namespace MVC_Posts_Roles.ViewModels
{
    public class PostCreateViewModel
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        [Required]
        public PostVisibility Visibility { get; set; }
    }

}

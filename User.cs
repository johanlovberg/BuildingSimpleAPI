using System.ComponentModel.DataAnnotations;

namespace MyApi.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Range(1, 120)]
        public int Age { get; set; }
    }
}

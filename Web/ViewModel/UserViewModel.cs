using System.ComponentModel.DataAnnotations;

namespace WebPresentetion.ViewModel
{
    public class UserViewModel
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        [MinLength(8)]
        public string Password { get; set; }

        public byte[] Salt { get; set; }

        [Required]
        public DateTime Dt_Birth { get; set; }

        [Required]
        [MaxLength(20)]
        public string Phone { get; set; }
    }
}

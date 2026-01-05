using System.ComponentModel.DataAnnotations;

namespace user_manager_backend.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        [Range(1,120)]
        public int Age { get; set; }

        [Required]
       public Genders Gender { get; set; }
        

    }
}

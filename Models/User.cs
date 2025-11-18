using System.ComponentModel.DataAnnotations;

namespace PetCenter.Models
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public int Cpf { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public int Number { get; set; }

        public User(int cpf, string email, string password, int number)
        {
            Cpf = cpf;
            Email = email;
            Password = password;
            Number = number;
        }
    }
}

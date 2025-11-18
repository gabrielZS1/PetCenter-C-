using System.ComponentModel.DataAnnotations;

namespace PetCenter.Models
{
    public class Professional
    {
        [Key]
        public Guid ProfessionalId { get; set; }
        [Required]
        public int Cpf { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public int Number { get; set; }
        [Required]
        public string Document { get; set; }

        public Professional(int cpf, string email, string password, int number, string document)
        {
            Cpf = cpf;
            Email = email;
            Password = password;
            Number = number;
            Document = document;
        }
    }
}

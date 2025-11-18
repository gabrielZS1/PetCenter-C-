using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetCenter.Models
{
    public class Schedule
    {
        [Key]
        public Guid Id { get; set; }
        [ForeignKey("PetId")]
        public Guid PetId { get; set; }
        public Pet Pet { get; set; }
        [ForeignKey ("ProfessionalId")]
        public Guid ProfessionalId { get; set; }
        public Professional Professional { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace PetCenter.Models
{
    public class Pet
    {
        [Key]
        public Guid PetId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        public Guid OwnerId { get; set; }
        [Required]
        public User Owner { get; set; }

        public Pet() { }

        public Pet(Guid id, string name, string description, Guid ownerId)
        {
            PetId = id;
            Name = name;
            Description = description;
            OwnerId = ownerId;
        }
    }
}

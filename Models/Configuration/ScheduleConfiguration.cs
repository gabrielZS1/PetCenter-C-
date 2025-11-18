using Microsoft.EntityFrameworkCore;

namespace PetCenter.Models.Configuration
{
    public class ScheduleConfiguration : IEntityTypeConfiguration<Schedule>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Schedule> builder)
        {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.PetId).IsRequired();
            builder.HasOne(s => s.Pet)
                   .WithMany()
                   .HasForeignKey("PetId", "ProfessionalId")
                   .IsRequired();
        }
    }
}

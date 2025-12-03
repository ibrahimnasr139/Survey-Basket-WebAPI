namespace SurveyBasketApi.Data.EntitiesConfiguration
{
    public class PollConfiguration : IEntityTypeConfiguration<Poll>
    {
        public void Configure(EntityTypeBuilder<Poll> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Title)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.HasIndex(p => p.Title)
                   .IsUnique();

            builder.Property(p => p.Summary)
                   .HasMaxLength(1500)
                   .IsRequired();

            builder.Property(p => p.IsPublished)
                   .IsRequired();

            builder.Property(p => p.StartsAt)
                   .IsRequired();

            builder.Property(p => p.EndsAt)
                   .IsRequired();


            builder.HasOne(p => p.CreatedBy)
                   .WithMany(u => u.CreatedPolls)
                   .HasForeignKey(p => p.CreatedById)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.UpdatedBy)
                   .WithMany(u => u.UpdatedPolls)
                   .HasForeignKey(p => p.UpdatedById)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable("polls");
        }
    }
}

namespace SurveyBasketApi.Data.EntitiesConfiguration
{
    public class QuestionConfiguration : IEntityTypeConfiguration<Question>
    {
        public void Configure(EntityTypeBuilder<Question> builder)
        {
            builder.HasKey(q => q.Id);

            builder.Property(q => q.Content)
                   .HasMaxLength(500)
                   .IsRequired();

            builder.HasIndex(q => new { q.PollId , q.Content })
                   .IsUnique();

            builder.HasOne(q => q.Poll)
                   .WithMany(p => p.Questions)
                   .HasForeignKey(q => q.PollId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(q => q.CreatedBy)
                   .WithMany(u => u.CreatedQuestions)
                   .HasForeignKey(q => q.CreatedById)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(q => q.UpdatedBy)
                   .WithMany(u => u.UpdatedQuestions)
                   .HasForeignKey(q => q.UpdatedById)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable("Questions");
        }
    }
}

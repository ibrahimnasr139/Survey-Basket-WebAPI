namespace SurveyBasketApi.Data.EntitiesConfiguration
{
    public class AnswerConfiguration : IEntityTypeConfiguration<Answer>
    {
        public void Configure(EntityTypeBuilder<Answer> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(q => q.Content)
                   .HasMaxLength(1000)
                   .IsRequired();

            builder.HasIndex(a => new { a.QuestionId , a.Content })
                   .IsUnique();

            builder.HasOne(a => a.Question)
                   .WithMany(q => q.Answers)
                   .HasForeignKey(a => a.QuestionId)
                   .OnDelete(DeleteBehavior.Restrict);

           builder.HasOne(a => a.CreatedBy)
                   .WithMany(u => u.CreatedAnswers)
                   .HasForeignKey(a => a.CreatedById)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.UpdatedBy)
                   .WithMany(u => u.UpdatedAnswers)
                   .HasForeignKey(a => a.UpdatedById)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable("Answers");
        }
    }
}

namespace SurveyBasketApi.Data.EntitiesConfiguration
{
    public class VoteAnswerConfiguration : IEntityTypeConfiguration<VoteAnswer>
    {
        public void Configure(EntityTypeBuilder<VoteAnswer> builder)
        {
            builder.HasKey(va => va.Id);

            builder.HasIndex(va => new { va.VoteId, va.QuestionId })
                   .IsUnique();

            builder.HasOne(va => va.Question)
                   .WithMany(q => q.VoteAnswers)
                   .HasForeignKey(va => va.QuestionId);

            builder.HasOne(va => va.Answer)
                   .WithMany(a => a.VoteAnswers)
                   .HasForeignKey(va => va.AnswerId);

            builder.HasOne(va => va.Vote)
                   .WithMany(v => v.voteAnswers)
                   .HasForeignKey(va => va.VoteId);

            builder.ToTable("VoteAnswers");
        }
    }
}

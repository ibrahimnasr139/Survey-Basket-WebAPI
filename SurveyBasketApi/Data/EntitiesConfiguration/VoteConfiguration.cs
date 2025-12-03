namespace SurveyBasketApi.Data.EntitiesConfiguration
{
    public class VoteConfiguration : IEntityTypeConfiguration<Vote>
    {
        public void Configure(EntityTypeBuilder<Vote> builder)
        {
            builder.HasKey(v => v.Id);

            builder.HasIndex(v => new { v.PollId, v.UserId })
                   .IsUnique();

            builder.HasOne(v => v.User)
                   .WithMany(u => u.Votes)
                   .HasForeignKey(v => v.UserId);

            builder.HasOne(v => v.Poll)
                   .WithMany(p => p.votes)
                   .HasForeignKey(v => v.PollId);

            builder.ToTable("Votes");
        }
    }
}

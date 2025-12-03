
namespace SurveyBasketApi.Data.EntitiesConfiguration
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.HasKey(rt => rt.Id);

            builder.HasOne(rt => rt.User)
                   .WithMany(ap => ap.RefreshTokens)
                   .HasForeignKey(rt => rt.UserId);

            builder.ToTable("RefreshTokens");
        }
    }
}

using SurveyBasketApi.Abstractions.Consts;

namespace SurveyBasketApi.Data.EntitiesConfiguration
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.Property(app => app.FirstName)
                   .HasMaxLength(100);

            builder.Property(app => app.LastName)
                   .HasMaxLength(100);

            // Default Data
            builder.HasData(new ApplicationUser
            {
                Id = DefaultUsers.AdminId,
                FirstName = DefaultUsers.AdminFirstName,
                LastName = DefaultUsers.AdminLastName,
                UserName = DefaultUsers.AdminEamil,
                NormalizedUserName = DefaultUsers.AdminEamil.ToUpper(),
                Email = DefaultUsers.AdminEamil,
                NormalizedEmail = DefaultUsers.AdminEamil.ToUpper(),
                SecurityStamp = DefaultUsers.AdminSecurityStamp,
                ConcurrencyStamp = DefaultUsers.AdminConcurrencyStamp,
                EmailConfirmed = true,
                PasswordHash = DefaultUsers.AdminPassword
            });
        }
    }
}

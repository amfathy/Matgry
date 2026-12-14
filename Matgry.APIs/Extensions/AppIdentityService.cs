using Matgary.Core.Entities.Entity;
using Matgary.Repository.Identity;
using Microsoft.AspNetCore.Identity;

namespace Matgry.APIs.Extensions
{
    public static class AppIdentityService
    {
        public static IServiceCollection AddIdentityService(this IServiceCollection Services)
        {
            // AddEntity add interfaces of user and role 
            // addEntityFramework stores : to enject interfaces needed in ctor of the class UserManager  "IUserStore"
            // AddAuthentication : to allow DI but allowing DI need to add interfaces like prev 2 steps 

            Services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<AppIdentityDbContext>();

            Services.AddAuthentication();

            return Services;
        }
    }
}

using Ecommerce.Domain.Entity;
using Ecommerce.Domain.Enums;
using Ecommerce.Infrastructure.Context;
using Ecommerce.Infrastructure.Extensions;

namespace Ecommerce.Infrastructure.SeedData
{
    public class DefaultUsers
    {
        public static void SeedDefaultSuperAdminUser(EcommerceDbContext context)
        {
            var superAdmin = context.Users;

            if (!superAdmin.Any(x => x.UserType == UserTypeEnum.Admin && x.UserId == 1))
            {
                superAdmin.Add(new User
                {
                    UserId = 1,
                    PhoneNumber = "01612524261",
                    Name = "System Admin",
                    UserType = UserTypeEnum.Admin,
                    UserGuid = Guid.NewGuid(),
                    CreatedBy = null,
                    CreatedOn = DateTime.Now,
                    IsActive = true,
                    IsDeleted = false,
                    Credentials = new List<Credential>
                    {
                    new Credential
                    {
                        Password = InfrastructureHelper.EncryptPassword("123456"),
                        IsCurrentPassword = true,
                        CreatedBy = null,
                        CreatedOn = DateTime.Now,
                    }
                    },
                });
            }
            context.SaveChanges();
        }
    }
}

using recharges_api.Domain.Entities;
using recharges_api.Infrastructure.Context;

namespace recharges_api
{
    public static class SeedData
    {
        public static void Load(ApplicationContext context)
        {
            context.Operators.AddRange(
                new Operator { Name = "Tigo" },
                new Operator { Name = "Movistar" },
                new Operator { Name = "Claro" },
                new Operator { Name = "Uff" }
                );

            context.Recharges.AddRange(
                new Recharge { Amount = 5000, CreateAt = DateTime.Now, OperatorId = 1 }
                );
            context.SaveChanges();


        }
    }
}

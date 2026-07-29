using CustomerCRUDproject.Models;

namespace CustomerCRUDproject.SeedData
{
    public static class FakeServicePlanGenerator
    {
        private static readonly Random _random = new();

        private static readonly string[] Prefixes =
        {
            "Starter","Basic","Premium","Unlimited","Family",
            "Business","Student","Traveler","Gaming","Flex",
            "Ultra","Max","Pro","Elite","Essential"
        };

        private static readonly string[] Suffixes =
        {
            "Lite","Plus","Gold","Silver","5G",
            "Connect","Edge","Smart","One","Prime"
        };

        private static readonly string[] BillingTypes =
        {
            "Daily",
            "Weekly",
            "Monthly",
            "Yearly"
        };

        private static readonly int[] DataOptions =
        {
            1,2,5,10,15,20,30,40,50,
            75,100,150,200,300,500,1000
        };

        private static readonly int[] MinuteOptions =
        {
            50,100,250,500,1000,2000,5000,10000
        };

        private static readonly int[] SmsOptions =
        {
            50,100,250,500,1000,2000,5000,10000
        };




        public static List<ServicePlan> Generate(int count, int startingIndex = 0)
        {
            var plans = new List<ServicePlan>(count);

            for (int i = 0; i < count; i++)
            {
                int data = DataOptions[_random.Next(DataOptions.Length)];
                int minutes = MinuteOptions[_random.Next(MinuteOptions.Length)];
                int sms = SmsOptions[_random.Next(SmsOptions.Length)];

                plans.Add(new ServicePlan
                {
                    PlanName = $"{Prefixes[_random.Next(Prefixes.Length)]} " +
                               $"{Suffixes[_random.Next(Suffixes.Length)]} " +
                               $"{startingIndex + i}",

                    DataQuotaGB = data,

                    VoiceMinutes = minutes,

                    SMSQuota = sms,

                    Price = CalculatePrice(data, minutes),

                    BillingType = BillingTypes[_random.Next(BillingTypes.Length)],

                    CreatedAt = DateTime.UtcNow.AddDays(-_random.Next(0, 730)),

                    UpdatedAt = _random.NextDouble() < 0.35
                        ? DateTime.UtcNow.AddDays(-_random.Next(0, 365))
                        : null,

                    IsDeleted = _random.NextDouble() < 0.02
                });
            }

            return plans;
        }

        private static decimal CalculatePrice(int data, int minutes)
        {
            decimal price = 4.99m;

            price += data * 0.17m;
            price += minutes * 0.003m;

            price += (decimal)(_random.NextDouble() * 8);

            return Math.Round(price, 2);
        }
    }

}
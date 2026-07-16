namespace CustomerCRUDproject.DTOs
{
    public class ServicePlanDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int DataQuotaGB { get; set; }
        public int VoiceMinutes { get; set; }
        public int SMSQuota { get; set; }
        public string BillingType { get; set; } = "Postpaid";
    }
}
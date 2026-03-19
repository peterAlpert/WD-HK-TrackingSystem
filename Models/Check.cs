namespace WD_HK_TrackingSystem.Models
{
    public enum CheckStatus
    {
        Clean,
        Issue,
        Fixed
    }
    public class Check
    {
        public int Id { get; set; }
        public int SupervisorId { get; set; }
        public string QrCode { get; set; }
        public CheckStatus Status { get; set; }
        public string Note { get; set; }
        public DateTime Date { get; set; }
    }
}

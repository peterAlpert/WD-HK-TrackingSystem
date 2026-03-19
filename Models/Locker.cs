namespace WD_HK_TrackingSystem.Models
{
    public class Locker
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Floor { get; set; }

        public int BuildingId { get; set; }
        public Building? Building { get; set; }

        public string? QrCode { get; set; }

        public double Latitude { get; set; }   
        public double Longitude { get; set; }  
    }
}

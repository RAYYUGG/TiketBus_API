namespace SitiketAPI.Models
{
    public class Jadwal
    {
        public string id_jadwal { get; set; }
        public string kelas { get; set; }   
        public string kota_asal { get; set; }
        public string kota_tujuan { get; set; }
        public DateTime tgl_keberangkatan { get; set; } 
        public TimeSpan jam_keberangkatan { get; set; }
        public int total_kursi { get; set; }
        public int total_kursi_terjual { get; set; }
        public decimal tarif { get; set; }
        public string id_armada { get; set; }
        public string id_driver { get; set; }
        public string username { get; set; }
    }
}

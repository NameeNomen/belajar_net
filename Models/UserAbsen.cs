namespace shopOnlineApi.Models
{
    public class UserAbsen
    {
        public int Id{get;set;}
        public string Username{get;set;} = "";
        public string PasswordHash{get;set;}= "";
  public List<Absensi> RiwayatAbsensi { get; set; }
            = new List<Absensi>();
    }
}
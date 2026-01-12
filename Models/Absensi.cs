using System;
namespace shopOnlineApi.Models
{
  public class Absensi
  {
    public int Id{get;set;}
    public int UserAbsenId{get;set;}
    public UserAbsen UserAbsen { get; set; }    public DateTime Tanggal {get;set;}
    public DateTime? JamMasuk{get;set;}
    public DateTime? JamKeluar{get;set;}
    public String RiwayatAbsensi{get;set;}
    public string Status{get;set;}
  }
}
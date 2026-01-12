using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using shopOnlineApi.data;
using shopOnlineApi.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace shopOnlineApi.Controllers
{
    [ApiController]
    [Route("yunisafa")]
    public class AbsensiController : ControllerBase
    {
        private readonly AppDbContext _koneksi;
        private const string Rahasia = "YUHUUU_SECRET_BOS_NO_UMBAR_UMBAR";

        public AbsensiController(AppDbContext koneksi)
        {
            _koneksi = koneksi;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] MasukDto dto)
        {
            try{
            var pengguna = await _koneksi.UserAbsens
            .FirstOrDefaultAsync(u => u.Username == dto.Username && u.PasswordHash == dto.PasswordHash);

            if(pengguna == null )return Unauthorized("username atau passwordnya salah kocak");
            
             var claims = new[]
             {
             new Claim(ClaimTypes.NameIdentifier, pengguna.Id.ToString()),
             new Claim(ClaimTypes.Name, pengguna.Username)
        };
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(Rahasia)
        );

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims:claims,expires: DateTime.Now.AddDays(1),
            signingCredentials: creds
        );
        var jwt = new JwtSecurityTokenHandler().WriteToken(token);
            return Ok(new{token = jwt,
            user = new
                
                {pengguna.Id, pengguna.Username }});
            }
            catch(Exception ex)
            {
                return StatusCode(500, $"ERROR SERVER: {ex.Message}| Detail: {ex.InnerException?.Message}");}
            }
        
        [Authorize]

        [HttpGet("riwayat")]
        public async Task<IActionResult> Riwayat()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
          if (userIdStr == null) return Unauthorized();
            int userId = int.Parse(userIdStr);


            var list = await _koneksi.Absensis.Where(a => a.UserAbsenId == userId)
            .OrderByDescending(a => a.Tanggal)
            .ToListAsync();

            return Ok(list);

        }
        [Authorize]

        [HttpPost("Absenmasuk")]
        public async Task<IActionResult> AbsenMasuk([FromBody] AbsensiDto dto)
        {
var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
          if (userIdStr == null) return Unauthorized();
            int userId = int.Parse(userIdStr);

            var today = DateTime.Now.Date;

            var sudahMasuk = await _koneksi.Absensis.AnyAsync(a=>a.UserAbsenId == userId && a.Tanggal == today);
            if(sudahMasuk)return BadRequest("Syudah absen hari ini");

            var Absensi = new Absensi
            {
                UserAbsenId = userId,
                Tanggal=DateTime.Now.Date,
                JamMasuk = DateTime.Now,
                Status = "Hadir",
                RiwayatAbsensi = "Masuk"
            };
            _koneksi.Absensis.Add(Absensi);
            await _koneksi.SaveChangesAsync();
            return Ok(Absensi);
        }
        [Authorize]
        [HttpPost("Absenkeluar")]
        public async Task<IActionResult> AbsenKeluar([FromBody] AbsensiDto dto)
        {
var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
          if (userIdStr == null) return Unauthorized();
            int userId = int.Parse(userIdStr);            
            var today = DateTime.Now.Date;

            var absensi = await _koneksi.Absensis.
            FirstOrDefaultAsync(a=> a.UserAbsenId == userId && a.Tanggal == today);
            

            if(absensi == null) return BadRequest("Mana bisa gitu bro, masuk aja lu belum absen dah keluar aja");
            absensi.JamKeluar = DateTime.Now;
            absensi.RiwayatAbsensi += " | Keluar";

            await _koneksi.SaveChangesAsync();
            return Ok(absensi);
        }
        [Authorize]

        [HttpPost("status")]
        public async Task<IActionResult> Ubahstatus([FromBody] StatusDto dto)
        {
var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
          if (userIdStr == null) return Unauthorized();
            int userId = int.Parse(userIdStr);
            
            var today = DateTime.Now.Date;
            var absensi = await _koneksi.Absensis.
            FirstOrDefaultAsync(a =>a.UserAbsenId == userId && a.Tanggal == today);

            if(absensi == null)
            return BadRequest("Belum absen hari, absen duu yuk!!");

            absensi.Status = dto.Status;
            await _koneksi.SaveChangesAsync();
            return Ok(absensi);
        }
    }   

    public class MasukDto
    {
        public string Username{get;set;} ="";
        public string PasswordHash{get;set;}="";
    }
    public class AbsensiDto
    {
        public int UserAbsenId{get;set;}
    }
    public class StatusDto
    {
        public string Status {get;set;}="";
    }
    
}

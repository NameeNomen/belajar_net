using Microsoft.EntityFrameworkCore;
using shopOnlineApi.Models;

namespace shopOnlineApi.data
{
    public class AppDbContext : DbContext
    {
        // 1. konstruktor
        public AppDbContext(DbContextOptions<AppDbContext>options)
        : base(options)
        {
            
        }

        //2 set dbnya = tabel 

        // public DbSet<User> Users{get; set;}
        // public DbSet<Product> Products{get; set;}
        // public DbSet<Order> Orders{get; set;}
        // public DbSet<OrderDetail> OrderDetails{get; set;}
        public DbSet<UserAbsen> UserAbsens{get;set;}
        public DbSet<Absensi> Absensis{get;set;}


         protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // modelBuilder.Entity<OrderDetail>().ToTable("orderDetails");
            // modelBuilder.Entity<Order>().ToTable("orders");
            // modelBuilder.Entity<Product>().ToTable("products");
            // modelBuilder.Entity<User>().ToTable("users");
            modelBuilder.Entity<UserAbsen>().ToTable("userabsens");
            modelBuilder.Entity<Absensi>().ToTable("absensis");

            // modelBuilder.Entity<User>().HasData(
            //         new User {Id = 1, Nama="Yusrina", Email = "Yusrina@gmail.com", JenisKelamin= JK.Prempuan,PasswordHash =123456,Umur=19,Role = Role.Customer},
            //         new User {Id=2, PasswordHash=12345,Umur=19,Email = "Nina@gmail.com", JenisKelamin=JK.Prempuan, Role= Role.Customer, Nama="Nina"},
            //         new User {Id = 3, Nama = "Sartika", Email="Sartika@gmail.com", Umur=19, PasswordHash=12345,Role=Role.Customer, JenisKelamin=JK.Prempuan} ,
            //         new User {Id = 4, Nama = "Fatimah", Email="fat@gmail.com", Umur=19, PasswordHash=12345,Role=Role.Customer, JenisKelamin=JK.Prempuan} ,
            //         new User {Id = 5, Nama = "yunisafa", Email="yunisafa@gmail.com", Umur=19, PasswordHash=12345,Role=Role.Seller, JenisKelamin=JK.Prempuan} 


            // );
                //ToTable("Users");
            // modelBuilder.Entity<Product>().HasData(
            //         new Product {Id = 1, Nama="Good Day", Deskripsi= "Buat ngopi", SellerId=5,Harga=1000, Stok=200,Gambar="gambar/1.jpg"},
            //         new Product {Id = 2, Nama="Floridina", Deskripsi= "Buat minum", SellerId=5,Harga=5000, Stok=100,Gambar="gambar/2.jpg"},
            //         new Product {Id = 3, Nama="MILKME", Deskripsi= "Susus asli not just krimer", SellerId=5,Harga=5000, Stok=700,Gambar="gambar/3.jpg"},
            //         new Product {Id = 4, Nama="Mie Sarimi", Deskripsi= "Mantap Rasa ayam bawang", SellerId=6,Harga=3000, Stok=800,Gambar="gambar/4.jpg"},
            //         new Product {Id = 5, Nama="Mie Ayam Geprek", Deskripsi= "NotBad, tapi kalau suka pedesa jangan yah", SellerId=6,Harga=3500, Stok=200,Gambar="gambar/5.jpg"},
            //         new Product {Id = 6, Nama="SilverQueen", Deskripsi= "Ke mewah banget dulu beli coklat ini, enak lagi rasanya, ga kemanisan pas lah dijamin suka", SellerId=6,Harga=10000, Stok=200,Gambar="gambar/6.jpg"},
            //         new Product {Id = 7, Nama="Chitato", Deskripsi= "Kripik nomor satu banyak rasanya, isinya seiprit", SellerId=6,Harga=5000, Stok=200,Gambar="gambar/7.jpg"},
            //         new Product {Id = 8, Nama="Nutrisari", Deskripsi= "Nutrisari jangan guys, jasjus aja murahan", SellerId=5,Harga=1000, Stok=200,Gambar="gambar/8.jpg"},
            //         new Product {Id = 9, Nama="Sari roti", Deskripsi= "Ada banyak rasa yang mengguah selera, ada banyak rasa dari, beli ajah deh nanti tahu rasanya apa aja", SellerId=5,Harga=5000, Stok=200,Gambar="gambar/9.jpg"},
            //         new Product {Id = 10, Nama="Clevo", Deskripsi= "Semacam susu botolan, tapi ga tahu ada susunya apa nggak", SellerId=6,Harga=1000, Stok=200,Gambar="gambar/10.jpg"}


            // );
            //  modelBuilder.Entity<OrderDetail>().HasData(
            //     new OrderDetail {Id=1, OrderId=1, ProductId=2,Quantity=3*1000},
            //     new OrderDetail {Id=2, OrderId=2, ProductId=2,Quantity=3*5000},
            //     new OrderDetail {Id=3, OrderId=3, ProductId=2,Quantity=3*5000},
            //     new OrderDetail {Id=4, OrderId=4, ProductId=2,Quantity=3*3000},
            //     new OrderDetail {Id=5, OrderId=5, ProductId=2,Quantity=3*3500},
            //     new OrderDetail {Id=6, OrderId=6, ProductId=2,Quantity=3*10000},
            //     new OrderDetail {Id=7, OrderId=7, ProductId=2,Quantity=3*5000},
            //     new OrderDetail {Id=8, OrderId=8, ProductId=2,Quantity=3*1000},
            //     new OrderDetail {Id=9, OrderId=9, ProductId=2,Quantity=3*5000},
            //     new OrderDetail {Id=10, OrderId=10, ProductId=2,Quantity=3*1000}

            // );

            // modelBuilder.Entity<Order>().Property(o =>o.Tgl)
            // .HasDefaultValueSql("GETUTCDATE");

            // // modelBuilder.Entity<Order>().HasData(
            // //     new Order {Id =1,CustomerId=1,TotalPrice=3000,Status = Status.Pending, OrderDetailId=1},
            // //     new Order {Id =2,CustomerId=2,TotalPrice=15000,Status = Status.Pending, OrderDetailId=2},
            // //     new Order {Id =3,CustomerId=1,TotalPrice=15000,Status = Status.Pending, OrderDetailId=3},
            // //     new Order {Id =4,CustomerId=2,TotalPrice=9000,Status = Status.Pending, OrderDetailId=4},
            // //     new Order {Id =5,CustomerId=3,TotalPrice=10500,Status = Status.Pending, OrderDetailId=5},
            // //     new Order {Id =6,CustomerId=4,TotalPrice=30000,Status = Status.Pending, OrderDetailId=6},
            // //     new Order {Id =7,CustomerId=6,TotalPrice=15000,Status = Status.Pending, OrderDetailId=7},
            // //     new Order {Id =8,CustomerId=7,TotalPrice=3000,Status = Status.Pending, OrderDetailId=8},
            // //     new Order {Id =9,CustomerId=8,TotalPrice=15000,Status = Status.Pending, OrderDetailId=9},
            // //     new Order {Id =10,CustomerId=9,TotalPrice=3000,Status = Status.Pending, OrderDetailId=10}

            // // );
            modelBuilder.Entity<UserAbsen>().HasData(
                new UserAbsen {Id= 1, Username = "Yusrina", PasswordHash="Yusrina123"},
                new UserAbsen {Id= 2, Username = "Sartika", PasswordHash="Sartika123"},
                new UserAbsen {Id= 3, Username = "Nina", PasswordHash="Nina123"},
                new UserAbsen {Id= 4, Username = "Fatimah", PasswordHash="Fatimah123"}

            );
            modelBuilder.Entity<Absensi>().HasData(
                new Absensi
                {
                    Id=1,UserAbsenId =1, Tanggal = DateTime.Today.AddDays(-2),
                    JamMasuk = new DateTime(DateTime.Today.AddDays(-2).Year, DateTime.Today.AddDays(-2).Month, DateTime.Today.AddDays(-2).Day, 8,0,0),
                    JamKeluar = new DateTime(DateTime.Today.AddDays(-2).Year, DateTime.Today.AddDays(-2).Month, DateTime.Today.AddDays(-2).Day, 16,0,0),
                    Status = "Hadir",
                    RiwayatAbsensi= "Masuk | Keluar"
                },
                 new Absensi
                {
                    Id=2,UserAbsenId =3, Tanggal = DateTime.Today.AddDays(-2),
                    JamMasuk = new DateTime(DateTime.Today.AddDays(-2).Year, DateTime.Today.AddDays(-2).Month, DateTime.Today.AddDays(-2).Day, 8,0,0),
                    JamKeluar = new DateTime(DateTime.Today.AddDays(-2).Year, DateTime.Today.AddDays(-2).Month, DateTime.Today.AddDays(-2).Day, 16,0,0),
                    Status = "Hadir",
                    RiwayatAbsensi= "Masuk | Keluar"
                },
                 new Absensi
                {
                    Id=3,UserAbsenId =4, Tanggal = DateTime.Today.AddDays(-2),
                    JamMasuk = new DateTime(DateTime.Today.AddDays(-2).Year, DateTime.Today.AddDays(-2).Month, DateTime.Today.AddDays(-2).Day, 8,0,0),
                    JamKeluar = new DateTime(DateTime.Today.AddDays(-2).Year, DateTime.Today.AddDays(-2).Month, DateTime.Today.AddDays(-2).Day, 16,0,0),
                    Status = "Hadir",
                    RiwayatAbsensi= "Masuk | Keluar"
                },
                 new Absensi
                {
                    Id=4,UserAbsenId =2, Tanggal = DateTime.Today.AddDays(-2),
                    JamMasuk = new DateTime(DateTime.Today.AddDays(-2).Year, DateTime.Today.AddDays(-2).Month, DateTime.Today.AddDays(-2).Day, 8,0,0),
                    JamKeluar = new DateTime(DateTime.Today.AddDays(-2).Year, DateTime.Today.AddDays(-2).Month, DateTime.Today.AddDays(-2).Day, 16,0,0),
                    Status = "Hadir",
                    RiwayatAbsensi= "Masuk | Keluar"

                }

            );
           


    }
    }
}

using HotelesWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelesWebAPI.Models;

public partial class SistemaHotelesContext : DbContext
{
    public SistemaHotelesContext() { }

    public SistemaHotelesContext(DbContextOptions<SistemaHotelesContext> options)
        : base(options) { }

    public virtual DbSet<HotelCuenta> HotelCuentas { get; set; }
    public virtual DbSet<Admin> Admins { get; set; }
    public virtual DbSet<Habitacione> Habitaciones { get; set; }
    public virtual DbSet<Hotele> Hoteles { get; set; }
    public virtual DbSet<ImgHabitacione> ImgHabitaciones { get; set; }
    public virtual DbSet<ImgHotele> ImgHoteles { get; set; }
    public virtual DbSet<Pago> Pagos { get; set; }
    public virtual DbSet<Reserva> Reservas { get; set; }
    public virtual DbSet<Reseña> Reseñas { get; set; }
    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // --------------------- ADMIN ----------------------
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Correo).IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Usuario).HasMaxLength(50);
            entity.Property(e => e.Contraseña).HasMaxLength(100);
            entity.Property(e => e.Correo).HasMaxLength(100);
        });

        // --------------------- HOTEL ----------------------
        modelBuilder.Entity<Hotele>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Direccion).HasMaxLength(200);
            entity.Property(e => e.Pais).HasMaxLength(50);
            entity.Property(e => e.Ciudad).HasMaxLength(50);
            entity.Property(e => e.Telefono).HasMaxLength(20);
        });

        // --------------------- HABITACIÓN ----------------------
        modelBuilder.Entity<Habitacione>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdHotel).HasColumnName("ID_Hotel");
            entity.Property(e => e.Tipo).HasMaxLength(50);
            entity.Property(e => e.Precio).HasColumnType("decimal(10,2)");

            entity.HasOne(d => d.IdHotelNavigation)
                .WithMany(p => p.Habitaciones)
                .HasForeignKey(d => d.IdHotel)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // --------------------- IMG HOTEL ----------------------
        modelBuilder.Entity<ImgHotele>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdHotel).HasColumnName("ID_Hotel");
            entity.Property(e => e.Url).HasMaxLength(300).HasColumnName("URL");

            entity.HasOne(d => d.IdHotelNavigation)
                .WithMany(p => p.ImgHoteles)
                .HasForeignKey(d => d.IdHotel)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // --------------------- IMG HABITACIÓN ----------------------
        modelBuilder.Entity<ImgHabitacione>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdHabitacion).HasColumnName("ID_Habitacion");
            entity.Property(e => e.Url).HasMaxLength(300).HasColumnName("URL");

            entity.HasOne(d => d.IdHabitacionNavigation)
                .WithMany(p => p.ImgHabitaciones)
                .HasForeignKey(d => d.IdHabitacion)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // --------------------- USUARIO ----------------------
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.Correo).IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Nombre).HasMaxLength(50);
            entity.Property(e => e.Apellido).HasMaxLength(50);
            entity.Property(e => e.Correo).HasMaxLength(100);
            entity.Property(e => e.Contraseña).HasMaxLength(100);
            entity.Property(e => e.Telefono).HasMaxLength(20);
            entity.Property(e => e.Nacionalidad).HasMaxLength(50);
            entity.Property(e => e.Genero).HasMaxLength(20);
            entity.Property(e => e.DniPasaporte)
                .HasMaxLength(20)
                .HasColumnName("DNI_Pasaporte");

            entity.Property(e => e.Estado).HasDefaultValue(true);
        });

        // --------------------- RESERVA ----------------------
        modelBuilder.Entity<Reserva>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdCliente).HasColumnName("ID_Cliente");
            entity.Property(e => e.IdHotel).HasColumnName("ID_Hotel");
            entity.Property(e => e.IdHabitacion).HasColumnName("ID_Habitacion");
            entity.Property(e => e.Estado).HasDefaultValue("Pendiente");

            entity.HasOne(d => d.IdClienteNavigation)
                .WithMany(p => p.Reservas)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.IdHotelNavigation)
                .WithMany(p => p.Reservas)
                .HasForeignKey(d => d.IdHotel)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.IdHabitacionNavigation)
                .WithMany(p => p.Reservas)
                .HasForeignKey(d => d.IdHabitacion)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        // --------------------- RESEÑA ----------------------
        modelBuilder.Entity<Reseña>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdCliente).HasColumnName("ID_Cliente");
            entity.Property(e => e.IdHotel).HasColumnName("ID_Hotel");
            entity.Property(e => e.IdReserva).HasColumnName("ID_Reserva");
            entity.Property(e => e.Fecha).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.IdClienteNavigation)
                .WithMany(p => p.Reseñas)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.IdHotelNavigation)
                .WithMany(p => p.Reseñas)
                .HasForeignKey(d => d.IdHotel)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.IdReservaNavigation)
                .WithMany(p => p.Reseñas)
                .HasForeignKey(d => d.IdReserva)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // --------------------- PAGO ----------------------
        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("ID");

            entity.Property(e => e.IdReserva).HasColumnName("ID_Reserva");

            entity.Property(e => e.Metodo)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(e => e.Monto)
                .HasColumnType("decimal(10,2)")   // ← ✔ LO QUE FALTABA
                .IsRequired();

            entity.Property(e => e.Fecha)
                .IsRequired();

            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsRequired();

            entity.HasOne(d => d.IdReservaNavigation)
                .WithMany(p => p.Pagos)
                .HasForeignKey(d => d.IdReserva)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<HotelCuenta>(entity =>
        {
            entity.ToTable("HotelCuentas");

            entity.Property(e => e.NombreUsuario)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasOne(e => e.Hotel)
                .WithMany()
                .HasForeignKey(e => e.IdHotel)
                .OnDelete(DeleteBehavior.Cascade);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

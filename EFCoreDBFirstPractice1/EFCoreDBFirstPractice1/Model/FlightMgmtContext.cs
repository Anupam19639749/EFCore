using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDBFirstPractice1.Model;

public partial class FlightMgmtContext : DbContext
{
    public FlightMgmtContext()
    {
    }

    public FlightMgmtContext(DbContextOptions<FlightMgmtContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Booking> Bookings { get; set; }

    public virtual DbSet<FlightDetail> FlightDetails { get; set; }

    public virtual DbSet<Passenger> Passengers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("data source=MyAsus\\SQLEXPRESS; database=Flight_Mgmt; integrated security=true; trustservercertificate=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.BookingId).HasName("PK__Booking__35AAE1F8DAE52485");

            entity.ToTable("Booking");

            entity.Property(e => e.BookingId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Booking_id");
            entity.Property(e => e.BookingDate).HasColumnName("Booking_date");
            entity.Property(e => e.FlightId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Flight_id");

            entity.HasOne(d => d.Flight).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.FlightId)
                .HasConstraintName("FK__Booking__Flight___4D94879B");

            entity.HasMany(d => d.Passes).WithMany(p => p.Bookings)
                .UsingEntity<Dictionary<string, object>>(
                    "BookingDetail",
                    r => r.HasOne<Passenger>().WithMany()
                        .HasForeignKey("PassId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Booking_D__Pass___5165187F"),
                    l => l.HasOne<Booking>().WithMany()
                        .HasForeignKey("BookingId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Booking_D__Booki__5070F446"),
                    j =>
                    {
                        j.HasKey("BookingId", "PassId").HasName("PK__Booking___F3F34B6C6611A36E");
                        j.ToTable("Booking_Details");
                        j.IndexerProperty<string>("BookingId")
                            .HasMaxLength(20)
                            .IsUnicode(false)
                            .HasColumnName("Booking_id");
                        j.IndexerProperty<string>("PassId")
                            .HasMaxLength(20)
                            .IsUnicode(false)
                            .HasColumnName("Pass_id");
                    });
        });

        modelBuilder.Entity<FlightDetail>(entity =>
        {
            entity.HasKey(e => e.FlightId).HasName("PK__Flight_d__CAC0E8872730A95E");

            entity.ToTable("Flight_details");

            entity.Property(e => e.FlightId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Flight_id");
            entity.Property(e => e.FlightDate).HasColumnName("Flight_date");
            entity.Property(e => e.FlightDestination)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Flight_destination");
            entity.Property(e => e.FlightName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Flight_name");
            entity.Property(e => e.FlightSeat).HasColumnName("Flight_seat");
            entity.Property(e => e.FlightSource)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Flight_source");
        });

        modelBuilder.Entity<Passenger>(entity =>
        {
            entity.HasKey(e => e.PassId).HasName("PK__Passenge__659AA94D6EFF85DE");

            entity.Property(e => e.PassId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Pass_id");
            entity.Property(e => e.Address)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Dob).HasColumnName("DOB");
            entity.Property(e => e.Email)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PassName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Pass_Name");
            entity.Property(e => e.PhoneNo).HasColumnName("Phone_no");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

using G_NET_12_EF02.Configuration;
using G_NET_12_EF02.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_12_EF02
{
    internal class AppDbContext:DbContext

    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseSqlServer("Server=.;Database=EventHub;Trusted_Connection=True;TrustServerCertificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Organizer>(en => 
            {
                en.ToTable("Organizers").HasKey(e=>e.id); 
                en.Property(e=>e.id).ValueGeneratedOnAdd();
                en.Property(e=>e.Name).HasColumnType("nvarchar(50)").IsRequired();
                en.Property(e=>e.CompanyName).HasColumnType("nvarchar(50)").IsRequired();
                en.Property(e=>e.IsVerified).HasColumnType("bit").IsRequired();


            });
            modelBuilder.Entity<OrganizerProfile>(en => 
            {
                en.ToTable("OrganizerProfiles").HasKey(e=>e.id);
                en.Property(e => e.id).ValueGeneratedOnAdd();
                en.Property(e=>e.Bio).HasColumnType("nvarchar(250)").IsRequired(false);
                en.Property(e=>e.Website).HasColumnType("nvarchar(100)").IsRequired();
                en.Property(e=>e.LogoURL).HasColumnType("nvarchar(250)").IsRequired();


            });
            modelBuilder.Entity<Registration>(en => 
            {
                en.ToTable("Registrations").HasKey(e=>e.id);
                en.Property(e => e.id).ValueGeneratedOnAdd();
                en.Property(e=>e.Note).HasColumnType("nvarchar(250)").IsRequired(false);
                

            });
            modelBuilder.ApplyConfiguration<Event>(new EventConfig());
            modelBuilder.ApplyConfiguration<Badge>(new BadgeConfig());
            modelBuilder.ApplyConfiguration<Address>(new AddressConfig());

            modelBuilder.Entity<Organizer>()
                                        .HasOne(o => o.OrganizerProfile)
                                        .WithOne(p => p.Organizer)
                                        .HasForeignKey<OrganizerProfile>(p => p.OrganizerId);
            modelBuilder.Entity<Badge>().HasOne(A =>A.Attendee)
                                        .WithOne(B => B.Badge)
                                        .HasForeignKey<Badge>(b => b.AttendeeId);
            modelBuilder.Entity<Address>().HasOne(o => o.Att)
                                          .WithOne(p => p.Address)
                                          .HasForeignKey<Address>(c => c.AttendeeId);
            modelBuilder.Entity<Event>().HasOne(E => E.Organizer)
                                        .WithMany(O => O.Events)
                                        .HasForeignKey(E => E.OrganizerId);
            modelBuilder.Entity<Registration>().HasOne(R => R.AttendeeRegios)
                                               .WithMany(A => A.Regions)
                                               .HasForeignKey(a => a.AttendeeId);
            modelBuilder.Entity<Registration>().HasOne(r => r.Eventregios)
                                               .WithMany(e => e.RegiosEvent)
                                               .HasForeignKey(r => r.EventId);
        }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
        public DbSet<Registration> Registrations { get; set; }
    }
}

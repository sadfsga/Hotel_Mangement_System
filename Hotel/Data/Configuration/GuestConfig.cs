using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Hotel.Models;

namespace Hotel.Data.Configuration
{
    public class GuestConfg : IEntityTypeConfiguration<Guest>
    {
        public void Configure(EntityTypeBuilder<Guest> builder)
        {
            builder.ToTable("Guests");
            builder.HasKey(x => x.Id);

            builder.HasMany(x => x.Staffs).WithMany(x => x.Guests);
            builder.HasOne(x => x.Room).WithOne(x => x.Guest).HasForeignKey<Room>(x => x.GuestId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}

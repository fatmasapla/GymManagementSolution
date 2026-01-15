using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Data.Confiurations
{
    internal class GymUserConfigurations<TEntity>:IEntityTypeConfigurations<TEntity> where TEntity : GymUser
    {
        public void Configure(EntityTypeBuilder<TEntity> builder)
        {
            builder.Property(u => u.Name).HasColumnType("varchar").HasMaxLength(50);

            builder.Property(u => u.Email).HasColumnType("varchar").HasMaxLength(100);

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("GymUserValidEmailCheck", "Email Like'_%@_%._%'");
                tb.HasCheckConstraint("GymUserValidPhoneCheck", "Phone Like'01%'");
            });
            builder.HasIndex(u => u.Email).IsUnique();
            builder.HasIndex(u => u.Phone).IsUnique();

            builder.OwnsOne(u => u.Address, addressBuilder =>
            {
                addressBuilder.Property(a => a.Street).HasColumnName("Street") 
                                                      .HasColumnType("Varchar")
                                                      .HasMaxLength(30);


                addressBuilder.Property(a => a.City).HasColumnName("City")
                                                      .HasColumnType("Varchar")
                                                      .HasMaxLength(30);


                addressBuilder.Property(a => a.BuildingNumber).HasColumnName("BuildingNumber");
                                                      
                                                      


            });
        }
    }
}

using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Data.Confiurations
{
    internal class TrainerConfigurations:GymUserConfigurations<Trainer>,IEntityTypeConfigurations<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer>builder)
        {
            builder.Property(m => m.CreatedAt).HasColumnName("HireDate")
                                           .HasDefaultValueSql("GETDATE()");

            base.Configure(builder);


        }
    }
}

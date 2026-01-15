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
    internal class CategoryConfigurations:IEntityTypeConfigurations<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(m => m.CategoryName)
                   .HasColumnType("Varchar")
                   .HasMaxLength(20);
        }
    }
}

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
    internal class MembershipConfigurations:IEntityTypeConfigurations<Membership> 
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.Property(m => m.CreatedAt).HasColumnName("StartDate")
                                              .HasDefaultValueSql("GETDATE()");


            builder.HasKey(m => new { m.Member, m.PlanId });
            builder.Ignore(m => m.Id);
        }
    }
}

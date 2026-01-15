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
    internal class MemberSessionConfigurations:IEntityTypeConfigurations<MemberSession>
    {
        public void Configure(EntityTypeBuilder<MemberSession> builder)
        {
            builder.Ignore(m => m.Id);
            builder.HasKey(m => new { m.SessionId, m.MemberId });



            builder.Property(m => m.CreatedAt).HasColumnName("BookingDate")
                                              .HasDefaultValueSql("GETDATE()");
        }
    }
}

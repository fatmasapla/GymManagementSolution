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
    internal class MemberConfigurations:GymUserConfigurations<Member>,
                                        IEntityTypeConfigurations<Member>
    {
        public new void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(m => m.CreatedAt).HasColumnName("JoinDate")
                                              .HasDefaultValueSql("GETDATE()");

            base.Configure(builder);






        }
    }
}

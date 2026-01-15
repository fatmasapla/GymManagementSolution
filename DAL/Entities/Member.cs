using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    internal class Member:GymUser
    {
        public string? Photo { get; set; }

        public HealthRecord HealthRecord { get; set; } = null;

        public ICollection<Membership> Memberships { get; set; } = null!;

        public ICollection<MemberSession> MemberSessions { get; set; } = null;
    }
}

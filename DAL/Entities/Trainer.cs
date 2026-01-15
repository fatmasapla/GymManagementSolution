using DAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    internal class Trainer:GymUser
    {
        public Specialties Specialties { get; set; }
        public ICollection<Session> TrainerSession { get; set; } = null!;
    }
}

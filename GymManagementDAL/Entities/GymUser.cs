using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementDAL.Entities.Enum;

namespace GymManagementDAL.Entities
{

    public class Address
    {
        public string BulidingNumber { get; set; }
        public string City { get; set; } = null!;
        public string Street { get; set; } = null!;
    }

    public abstract class GymUser:BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public Address Address { get; set; } = null!;

    }
}

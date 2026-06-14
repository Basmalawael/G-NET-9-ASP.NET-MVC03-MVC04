using MVC1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Models
{
    public class Member :GymUser
    {
        public string? ProfilePhoto {  get; set; }

        //Join Date == CreatedAt 

        #region RelationShip:
        public HealthRecord HealthRecord { get; set; }  

        public ICollection<MemberShip> Plans { get; set; }    

        public ICollection<Booking> MemberSession { get; set; } 

        #endregion
    }
}

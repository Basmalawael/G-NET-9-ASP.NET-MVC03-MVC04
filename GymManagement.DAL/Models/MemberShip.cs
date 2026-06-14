using Microsoft.Identity.Client;
using MVC1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Models
{
    public class MemberShip :BaseEntity 
    {
       
        #region RelationShip:
     
        public Member Member { get; set; }
        public int MemberId { get; set; } //Fk


        public Plan Plan { get; set; }
        public int PlanId { get; set; } //Fk 

        #endregion

        //ID == BaseEntity 
        //Start Date == CreatedAt 

        public DateTime EndDate { get; set; }

        //Read Only Property  // Not Mapped No Database :

        public string Status => EndDate > DateTime.Now ? "Active" : "Expired";
        public bool IsActive => EndDate > DateTime.Now;

     

    }
}

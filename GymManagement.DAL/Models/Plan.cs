using GymManagement.DAL.Models;

namespace MVC1.Models
{
    public class Plan : BaseEntity
    { 
       
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public bool IsActive { get; set; }


        #region RelationShip:

        public ICollection<MemberShip> Members { get; set ;}    

        #endregion


    }
}

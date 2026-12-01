using GymManagement.DAL.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC1.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.ViewModel
{
    public class CreateMemberShipViewModel
    {
            

     [Required(ErrorMessage = "Member is required")]

     public int MemberId { get; set; }


     [Required(ErrorMessage = "Plan is required")] 

     public int PlanId { get; set; }

 

    }
}

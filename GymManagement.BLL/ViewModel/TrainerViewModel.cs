using GymManagement.DAL.Models.@enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.ViewModel
{
    public class TrainerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; } 
        public string Phone { get; set; } 
        public string Specialty { get; set; }

        // Trainer Details :

        public string? DateOfBirth { get; set; }
        public string? Address { get; set; }


    }
}

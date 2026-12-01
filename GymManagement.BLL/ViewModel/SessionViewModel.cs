using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.ViewModel
{
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = default!;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string TrainerName { get; set; } = default!;
        public string CategoryName { get; set; } = default!;
        public int AvailableSlots { get; set; }

        // Computed Property:
        public string DateDisplay => $"{StartDate: MM dd ,yyy}";
        public string TimeRangeDisplay => $"{StartDate: hh:mm tt} - {EndDate: hh:mm tt}";
        public TimeSpan Duration => EndDate - StartDate;

        public string Status
        {
            get
            {
                if (StartDate > DateTime.Now) return "UpComing"; //  قادم 
                //   البدايه اكبر من التاريخ بتاع دلوقتي  يبقا قادم 
                else if (StartDate <= DateTime.Now && EndDate >= DateTime.Now) return "Ongoing"; // مستمر
                // لو البدايه اصغر من الوقت الحالي يبقا بدء && النهايه اكبر من الوقت دلوقتي ييبقا لسه محلصش 
                else
                    return "Completed"; //  مكتمل 
            }
        }


    }
}

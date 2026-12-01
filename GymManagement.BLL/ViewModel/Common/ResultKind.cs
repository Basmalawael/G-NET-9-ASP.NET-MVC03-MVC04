using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.ViewModel.Common
{
    public enum ResultKind // انواع الايرور 
    {
        ok , //1
        NotFound , //2 
        Conflict,          //(تعارض / تضارب) 
        ValidationFailed,  //فشل في التحقق من البيانات)
        Forbidden         //(محظور / ليس لديك صلاحية)

    }
}

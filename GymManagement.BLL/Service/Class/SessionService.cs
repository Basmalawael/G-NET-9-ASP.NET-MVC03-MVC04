using AutoMapper;
using GymManagement.BLL.Service.Interface;
using GymManagement.BLL.ViewModel;
using GymManagement.BLL.ViewModel.Common;
using GymManagement.DAL.Models;
using GymManagement.DAL.Models.@enum;
using GymManagement.DAL.Repository.Classes;
using GymManagement.DAL.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Service.Class
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper; 
        public SessionService(UnitOfWork unitOfWork , IMapper mapper )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;   
        }

        public async Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            //Validation 

            if (model.EndDate <= model.StartDate) return Result.Validation("EndDate Must Be Greater Than StartDate ");
            if (model.StartDate <= DateTime.Now) return Result.Validation("StartDate Must Be In The Future");
            if (model.Capacity < 1 || model.Capacity > 25) return Result.Validation("Capacity Must Be Between 1 and 25");

            // Check Trainer :

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId);

            if (trainer is null) return Result.NotFound("Trainer Not Found");

            //Check Category:

            var category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(model.CategoryId);

            if (category is null) return Result.NotFound("Category Not Found");
                                                                   // Capital Or Small
            var isValid = Enum.TryParse<Specialty>(category.CategoryName, true, out var CategortySpecialty);

            if (!isValid || trainer.Specialty != CategortySpecialty) return Result.Validation(" Trainer and Category Must Be The Same!");

            // Create Session ViewModel --- Session 

            var session = _mapper.Map<CreateSessionViewModel , Session>(model);

            _unitOfWork.GetRepository<Session>().AddAsync(session);

            var result = await _unitOfWork.SaveChangesAsync();

            return result > 0 ?  Result.OK() : Result.Fail("Faild To Create Session");
        }

        public async Task<Result> DeleteSessionAsync(int sessionId)
        {
            var session = await _unitOfWork.SessionRepo.GetByIdAsync(sessionId);
            //1 Check
            if (session is null) return Result.NotFound("Session Is Not Found ");

            //2 Check 
            if (session.EndDate >= DateTime.Now)
                return Result.Fail("Can Not Delete Session That Has Not Ended Yet");

            // عليها اي حجز ؟؟
            var BookedCount = await _unitOfWork.SessionRepo.CountOfBookedSlotsAsync(sessionId);
            // 3 Check 
            if (BookedCount > 0) return Result.Fail("Can Not Delete Session That has Bookings ");

            _unitOfWork.SessionRepo.DeleteAsync(session);
            var result = await _unitOfWork.SaveChangesAsync();

            return result > 0 ? Result.OK() : Result.Fail("Failed To Delete Session ");


        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct = default)
        {
            //Session . Trainer . Category [Include]
            var sessions = await _unitOfWork.SessionRepo.GetSessionWithTrainerAndCategory(ct);

            if (sessions == null || !sessions.Any()) return (IEnumerable<SessionViewModel>)Result.NotFound("Session Not Found");

            var mappedSession = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);

            //الحجز المتاح Booking Slots 
            foreach (var session in mappedSession)
            {
                session.AvailableSlots = session.Capacity - await _unitOfWork.SessionRepo.CountOfBookedSlotsAsync(session.Id, ct);
            }
            return mappedSession;

        }

        public async Task<IEnumerable<CategorySelectViewModel>> GetCategoryDropDown(CancellationToken ct = default)
        {
            var result = await _unitOfWork.GetRepository<Category>().GetAllAsync(ct : ct);

            return _mapper.Map<IEnumerable<CategorySelectViewModel>>(result);
        }

        public async Task<Result <SessionViewModel>> GetSessionByIdAsync(int sessionId, CancellationToken ct = default)
        {
            //Repo 
            var session = await _unitOfWork.SessionRepo.GetSessionByIdwithTrainerandcategory(sessionId, ct);
            if (session is null) return Result<SessionViewModel>.Validation("Session Not Found");

            else
            {
                //Session => SessionViewModel
                var mappedSession = _mapper.Map<Session, SessionViewModel>(session);

                //Trainer Name // Category Name // Avaliable Slots :
                //                    25                              -                   20  =          5
                mappedSession.AvailableSlots = mappedSession.Capacity - await _unitOfWork.SessionRepo.CountOfBookedSlotsAsync(sessionId, ct);

                return Result<SessionViewModel>.OK(mappedSession);
            }
        }

        public async Task<Result<UpdateSessionViewModel>> GetSessionToUpdate(int sessionId, CancellationToken ct = default)
        {
            //Repo 
            var session = await _unitOfWork.SessionRepo.GetByIdAsync(sessionId, ct);

            if (session is null) 
                                return Result<UpdateSessionViewModel>.Validation("Session Not Found");

            //شغاله  
            if (session.StartDate <= DateTime.Now)
                               return Result<UpdateSessionViewModel>.Fail("Cannot Update Ongoing Sessions !");

            // حجز 
            var bookingCount = await _unitOfWork.SessionRepo.CountOfBookedSlotsAsync(sessionId, ct);
            
            if (bookingCount > 0)
                    return Result<UpdateSessionViewModel>.Fail("Cannot Update Session Booked");

            // Session .. UpdateSessionViewModel :

            var mappedSession = _mapper.Map<Session, UpdateSessionViewModel>(session);

            return Result<UpdateSessionViewModel>.OK(mappedSession);
           
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainerDropDown(CancellationToken ct = default)
        {
            var result = await _unitOfWork.GetRepository<Trainer>().GetAllAsync(ct : ct);

            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(result);
        }

        public async Task<Result> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            //1 Repo   // 2 Check   // 3 Mapper    4// Add ,Update , Delete ,Get   //5 Result Patern 

            var session = await _unitOfWork.SessionRepo.GetByIdAsync(id, ct);

            if (session is null) return Result.NotFound("Seeion Not Found ");

            if (session.StartDate <= DateTime.Now)
                return Result.Fail("Cannot Edit Session That Already Started ");

            if (model.EndDate <= model.StartDate)
                return Result.Validation("EndDate Must Be After Start Date");

            var BookedCount = await _unitOfWork.SessionRepo.CountOfBookedSlotsAsync(id , ct);
             
            if (BookedCount > 0)
                return Result.Fail("Cannot Update Session Booked With Members");

            if (model.StartDate <= DateTime.Now) return Result.Validation("StartDate Must Be In The Future");

            // model  هو الداتا اللي اليوزر بيحطها . 
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId);

            if (trainer is null) return Result.NotFound("Trainer Not Found ");
               
            // جايه من الداتا بيز 
            var category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(session.CategoryId);

            var IsVaild = Enum.TryParse<Specialty>(category?.CategoryName, true, out var CategorySpecialty);

            if (!IsVaild || trainer.Specialty != CategorySpecialty)
                return Result.Validation("Trainer and Category Not Matched ! ");

            //-----------------------------------
            _mapper.Map(model , session);
            session.UpdatedAt = DateTime.Now;

            _unitOfWork.SessionRepo.UpdateAsync(session);
            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0 ? Result.OK() : Result.Fail("Failed To Update Session ");



        }
    }
}

using AutoMapper;
using GymManagement.BLL.Service.Interface;
using GymManagement.BLL.ViewModel;
using GymManagement.BLL.ViewModel.Common;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repository.Classes;
using GymManagement.DAL.Repository.Interface;
using MVC1.Context;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Service.Class
{    //Call _ Generic 
    //3
    public class TrainerService : ITrainerService
    {
        // Connection DataBase :: IGeneric Repository :
        #region Connection DataBase :: 

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public TrainerService (UnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        #endregion




        #region  Create Trainer :
        public async Task<Result> CreateTrainerAysnc(CreateTrainerViewModel Createtrainer, CancellationToken ct = default)
        {
            // Check // Email && Phone Eixt OR Not ?
            // 
            var EmailExist = await _unitOfWork.GetRepository<Trainer>().AnyAysnc(X => X.Email == Createtrainer.Email);

            if (EmailExist)  return Result.Validation("This email address is already registered."); 

            var PhoneExist = await _unitOfWork.GetRepository<Trainer>().AnyAysnc(X => X.Phone == Createtrainer.Phone);

            if (PhoneExist) return Result.Validation("This phone number is already in use by another member.");

            //Add To Trainer :

            var trainer = _mapper.Map<CreateTrainerViewModel, Trainer>(Createtrainer);
            

            _unitOfWork.GetRepository<Trainer>().AddAsync(trainer);
            var result = await _unitOfWork.SaveChangesAsync(ct);  
            // Unit of Work .. Save 
            return result > 0 ? Result.OK() : Result.Fail("Failed To Create Trainer "); //True 
        }

 
        #endregion

        #region Get All Aysnc :
        public async Task<IEnumerable<TrainerViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            var trainers = await _unitOfWork.GetRepository<Trainer>().GetAllAsync(ct: ct);
            // فاضييي 

            if (!trainers.Any()) return [];

            // موجوديين ؟
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
           
        }

      
        #endregion

        #region Details :
        public async Task<TrainerViewModel>GetTrainerDetailsByIdAsync(int trainerId, CancellationToken ct = default)
        {
            //Get Trainer Id

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId ,ct);

            if (trainer == null) return null;

            //Table .. Trainer 
            //Return .. 
            //Address ,, Specialty 
            return _mapper.Map<Trainer, TrainerViewModel>(trainer);

        }
        #endregion

        #region Update :
        public async Task<TrainerToUpateViewModel> GetTrainerToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(memberId, ct);

            if (trainer == null) return null;

            else
                return _mapper.Map<Trainer, TrainerToUpateViewModel>(trainer);

        }

        public async Task<Result> UpdateTrainerAysnc(int id, TrainerToUpateViewModel model, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(id, ct);

            //Check Email And Phone :
            var EmailExist = await _unitOfWork.GetRepository<Trainer>().AnyAysnc(T => T.Email == model.Email && T.Id != id);

            if (EmailExist) return Result.Validation("This email address is already registered.");
            
            
            var PhoneExist = await _unitOfWork.GetRepository<Trainer>().AnyAysnc(T => T.Phone == model.Phone && T.Id != id);

            if (PhoneExist) return Result.Validation("This phone number is already in use by another member.");
         

            _mapper.Map(model , trainer); 

            trainer.UpdatedAt = DateTime.Now;

            var result = await _unitOfWork.SaveChangesAsync();

            return result > 0 ? Result.OK() : Result.Fail("Failed To Update Trainer");
        }

        #endregion

        #region Delete :
        public async Task<Result> DeleteTrainerAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId, ct);
            if (trainer is null) return Result.Validation("Trainer Not Found");

            // في السيرفيس (TrainerService.cs)
          _unitOfWork.GetRepository<Trainer>().DeleteAsync(trainer);

            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0 ? Result.OK() : Result.Fail("Failed To Deleted Trainer ");

        }

       

        #endregion













    }
}

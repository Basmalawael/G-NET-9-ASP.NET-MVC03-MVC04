using GymManagement.BLL.Service.Interface;
using GymManagement.BLL.ViewModel;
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

        //Conection DataBase 
        public TrainerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        #endregion




        #region  Create Trainer :
        public async Task<bool> CreateTrainerAysnc(CreateTrainerViewModel Createtrainer, CancellationToken ct = default)
        {
           // Check // Email && Phone Eixt OR Not ?
           // 
           var EmailExist = await _unitOfWork.GetRepository<Trainer>().AnyAysnc(X => X.Email == Createtrainer.Email);
           var PhoneExist = await _unitOfWork.GetRepository<Trainer>().AnyAysnc(X => X.Phone == Createtrainer.Phone);
            if (EmailExist || PhoneExist) return false;

            //Add To Trainer :

            var trainer = new Trainer()
            {
                Name = Createtrainer.Name,
                Email = Createtrainer.Email,
                Phone = Createtrainer.Phone,
                Specialty = Createtrainer.Specialty,

                Address = new Address()
                {
                      City = Createtrainer.City,
                    Street = Createtrainer.Street,
             BuldingNumber = Createtrainer.BuildingNumber
                },
            };

            _unitOfWork.GetRepository<Trainer>().AddAsync(trainer);
            var result = await _unitOfWork.SaveChangesAsync();   // Unit of Work .. Save 
            return result > 0; //True 
        }

 
        #endregion

        #region Get All Aysnc :
        public async Task<IEnumerable<TrainerViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            var trainers = await _unitOfWork.GetRepository<Trainer>().GetAllAsync(ct: ct);
            // فاضييي 

            if (!trainers.Any()) return [];

            // موجوديين ؟؟
            List<TrainerViewModel> trainerVM = new List<TrainerViewModel>();

            foreach (var trainer in trainers )
            {
                var trainerViewModel = new TrainerViewModel()
                {
                    Id    = trainer.Id,
                    Name  = trainer.Name,
                    Phone = trainer.Phone,
                    Email = trainer.Email,
                    Specialty = trainer.Specialty.ToString()
                };
                trainerVM.Add(trainerViewModel);

            }
            return trainerVM;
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
            var trainerVM = new TrainerViewModel()
            {
                Name = trainer.Name,
                Phone = trainer.Phone,
                Email = trainer.Email,
                DateOfBirth = trainer.DateOfBirth.ToShortDateString(),
                Specialty = trainer.Specialty.ToString(),
                Address = trainer.Address != null
                ? $"{trainer.Address.BuldingNumber} - {trainer.Address.Street} - {trainer.Address.City}" : "No Address Provided"

            };
            return trainerVM;

        }
        #endregion

        #region Update :
        public async Task<TrainerToUpateViewModel> GetTrainerToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(memberId, ct);

            if (trainer == null) return null;

            else
                return new TrainerToUpateViewModel()
                {
                    Name = trainer.Name,
                    Email = trainer.Email,
                    Phone = trainer.Phone,
                    Street = trainer.Address.Street,
                    City = trainer.Address.City,
                    BuildingNumber = trainer.Address.BuldingNumber,
                    Specialty = trainer.Specialty
                };

        }

        public async Task<bool> UpdateTrainerAysnc(int id, TrainerToUpateViewModel model, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(id, ct);

            //Check Email And Phone :
            var EmailExist = await _unitOfWork.GetRepository<Trainer>().AnyAysnc(T => T.Email == model.Email && T.Id != id);
            var PhoneExist = await _unitOfWork.GetRepository<Trainer>().AnyAysnc(T => T.Phone == model.Phone && T.Id != id);

            if (EmailExist || PhoneExist) return false;

            trainer.Name = model.Name;
            trainer.Email = model.Email;
            trainer.Phone = model.Phone;
            trainer.Specialty = model.Specialty;
            trainer.Address.City = model.City;
            trainer.Address.Street = model.Street;
            trainer.Address.BuldingNumber = model.BuildingNumber;
            trainer.UpdatedAt = DateTime.Now;

            var result = await _unitOfWork.SaveChangesAsync();

            return result > 0;
        }

        #endregion

        #region Delete :
        public async Task<bool> DeleteTrainerAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId, ct);
            if (trainer is null) return false;

            // في السيرفيس (TrainerService.cs)
          _unitOfWork.GetRepository<Trainer>().DeleteAsync(trainer);

            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0;

        }

        #endregion













    }
}

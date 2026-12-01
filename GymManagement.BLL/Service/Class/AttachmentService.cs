using GymManagement.BLL.Service.Interface;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Service.Class
{
    public class AttachmentService : IAttachmentService
    {
        private readonly ILogger<AttachmentService> _loger;
        private readonly long _MaxFileSize = 5 * 1024 * 1024;
        private readonly string[] _AllowedExtention ={ ".jpg",".png",".jpeg"};
        private readonly IWebHostEnvironment _env;

        public AttachmentService(ILogger<AttachmentService> loger , IWebHostEnvironment env)
        {
            _loger = loger;
            _env = env;
        }

        public bool Delete(string fileName, string folderName)
        {
            var fullPath = Path.Combine(_env.ContentRootPath, folderName, fileName);
            try
            {
                if (!File.Exists(fullPath)) return false;

                File.Delete(fullPath); return true;
            }
            catch (Exception ex)
            {
                _loger.LogError(ex, "Failed To Delete File From Path: {Path}", fullPath);
                return false;
            }
           
        }

        public (Stream stream, string contantType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName)) 

            return null;

            var fallPath = Path.Combine(_env.ContentRootPath, fileName, folderName);
            if (!File.Exists(fallPath)) return null;

            var stream = new FileStream(fallPath , FileMode.Open ,FileAccess.Read);
            var extantion = Path.GetExtension(fallPath).ToLower(); // ثابته 
            var contantType = extantion switch
            {
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg", 
                _ => "application/octet-stream" //Binary Data
            };
            return (stream, contantType);


        }

        public async Task<string?> UploadAysnc(Stream streamfile, string fileName, string folderName, CancellationToken ct = default)
        {
            if (streamfile is null || !streamfile.CanRead) return null;

            if (streamfile.Length == 0) return null;
            
          //1  //Check Streamfile Size :

          
            if(streamfile.Length > _MaxFileSize)  // 5*1024*1024
            {
                _loger.LogError($"File Rejected : To Large {streamfile.Length} Bytes");
                return null;
            }

            //2 //Check Extantions :
            var Extantion = Path.GetExtension(fileName);

            if (string.IsNullOrWhiteSpace(Extantion) || !_AllowedExtention.Contains(Extantion)) 
            {
                _loger.LogError($"File Rejected : This Extantion Not Allowed !");
                return null;
            }

            //Local Folder :
            // D:\ROUTE\MVC 4 && 5\MVC 4 && 5\MembersPhoto\
            //Contain RootPath => Pl, IWebHostEnvironment 
            //لو موجود 
            //3
            var uploadsFolder = Path.Combine(_env.ContentRootPath , folderName);
            // لو مش موجود 
            //4
            Directory.CreateDirectory(uploadsFolder);

            //5
            var storedFileName = $"{Guid.NewGuid()}{fileName}";
            //6

            var FilePath = Path.Combine(uploadsFolder, storedFileName);
            //D:\ROUTE\MVC 4 && 5\MVC 4 && 5\MembersPhoto\


            try
            {
                //7
                using var fs = new FileStream(FilePath, FileMode.Create, FileAccess.Write);

                await streamfile.CopyToAsync(fs, ct);
                //8 
                return storedFileName;
            }
            catch (Exception ex)
            {
                _loger.LogError(" ex, Failed To Upload Photo !");
                return null; 
            }

        }
    }
}

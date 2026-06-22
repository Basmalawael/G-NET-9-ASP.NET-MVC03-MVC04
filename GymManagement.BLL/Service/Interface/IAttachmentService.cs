using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Service.Interface
{
    public interface IAttachmentService
    {
        Task<string?> UploadAysnc(Stream streamfile , string fileName , string folderName, CancellationToken ct = default);
        bool Delete(string fileName , string folderName);
        (Stream stream, string contantType)? GetFile(string fileName , string folderName);
    }
}

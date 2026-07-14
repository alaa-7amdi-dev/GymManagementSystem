using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Attachment
{
    public interface IAttachment
    {

        Task<string?> UploadAsync(Stream filestream , string fileName , string folderName , CancellationToken cn= default );
        bool Delete(string fileName,string folderName);
        (Stream stream , string ContantType)? GetAttachment(string fileName , string FolderNAme);
    }
}

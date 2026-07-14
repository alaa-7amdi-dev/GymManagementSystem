using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Attachment
{
    public class AttachmentService : IAttachment
    {
        private readonly long _maxPhotolentgh = 5 * 1024 * 1024; // 5 MB
        private readonly ILogger<AttachmentService> logger;
        private readonly IWebHostEnvironment env;
        private readonly string[] AllowedExtentions = { ".png" , ".jpeg" , ".jpg"};

        public AttachmentService(ILogger<AttachmentService> logger , IWebHostEnvironment env)
        {
            this.logger = logger;
            this.env = env;
        }

        public bool Delete(string fileName, string folderName)
        {
            var file = Path.Combine(env.ContentRootPath, folderName, fileName);

            try
            {
                if (!File.Exists(file)) return false;
                File.Delete(file);
                return true;

            }
            catch (Exception)
            {
                logger.LogError($"Failde to delete this faile {fileName}");
                return false;
            }
        }

        public (Stream stream, string ContantType)? GetAttachment(string fileName, string FolderNAme)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(FolderNAme)) return null;
            var filePath = Path.Combine(env.ContentRootPath,FolderNAme , fileName);
            if (!File.Exists(filePath)) return null;

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            var extention = Path.GetExtension(fileName);
            string contantType = extention switch
            {
                ".png" => "image/png",
                ".jpeg" => "image/jpeg",
                ".jpg" => "image/jpg",
                _ => "application/octet-stream"
            };
            return (stream,contantType);
        }

        public async Task<string?> UploadAsync(Stream filestream, string fileName, string folderName, CancellationToken cn = default)
        {
            if (!filestream.CanRead || filestream.Length == 0 || filestream == null) return null;

            if (filestream.Length > _maxPhotolentgh) 
            { 
                logger.LogError($"File size exceeds the maximum limit of 5 MB and your photo size is {filestream.Length}.");
                return null;

            }

            var extention = Path.GetExtension(fileName);
            if (string.IsNullOrWhiteSpace(extention) || !AllowedExtentions.Contains(extention)) 
            {
                logger.LogError($"File Rejected : Extention Not Allowed.");
                return null;

            }
            var UploadFolderpath = Path.Combine(env.ContentRootPath , folderName);

            Directory.CreateDirectory(UploadFolderpath);
            var storedfileName = $"{Guid.NewGuid()}{fileName}";
            var filepath = Path.Combine(UploadFolderpath, storedfileName);

            try
            {
               using var fs = new FileStream(filepath, FileMode.Create, FileAccess.Write);
                await filestream.CopyToAsync(fs, cn);
                return storedfileName;
            }
            catch (Exception)
            {
                logger.LogError($"Faild to Upload this File{storedfileName}");

                return null;
            }



        }
    }
}

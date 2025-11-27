using NuGet.Protocol;
using Pronia.Models;

namespace Pronia.Utilites.Extantions
{
    public static class FileExtantions
    {
        public static bool CheckFileType(this IFormFile formFile,string type)
        {
            if (formFile.ContentType.Contains(type))
            {
                return true;
            }
            return false;
        }

        public static bool CheckFileSize(this IFormFile formFile,int kb)
        {
            if (formFile.Length<=kb*1024)
            { return true; }
            return false;
        }

        public static async Task<string> CreateFileAsync(this IFormFile slide,string root,string folder)
        {
            string filename = Guid.NewGuid().ToString() + slide.FileName;

            string path = Path.Combine(root,folder, filename);


            using (FileStream stream = new FileStream(path, FileMode.Create))
            {
                await slide.CopyToAsync(stream);
            } 

            
            return filename;
        }

        public static void DeleteFile(this string root, string filename,string folder)
        {
            string path = Path.Combine(root,folder,filename);
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineExamDAL.DAL;
using static OnlineExamDAL.BO.Modal;

namespace OnlineExamApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class fileUploadController : ControllerBase
    {
        private readonly string _uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
        private readonly IConfiguration _configuration;
        public String ConnStr = "";
        FileDAL obj = null;
        public fileUploadController(IConfiguration configuration)
        {
            if (!Directory.Exists(_uploadPath))
                Directory.CreateDirectory(_uploadPath);
            _configuration = configuration;
            ConnStr = _configuration.GetConnectionString("DefaultConnection");
            obj = new FileDAL(configuration);
        }

        [HttpPost]
        public async Task<fileResponseList> UploadFile([FromForm] postfile filepost)
        {
            fileResponseList objResponse = new fileResponseList();
            if (filepost.File == null || filepost.File.Length == 0)

                objResponse.Response = new ModelResponse("999", "Failed", "upload file", "No file uploaded", "");
            try
            {
                // Define the file path
                string uploadFolder = _uploadPath;
                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }

                string filePath = Path.Combine(uploadFolder, filepost.File.FileName);
                string fileUrl = $"/Uploads/{filepost.File.FileName}";

                // Save file to disk
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await filepost.File.CopyToAsync(fileStream);
                }

                //new { FileName = file.FileName, FilePath = filePath }
                objResponse = obj.fileUploadfn(filepost.File.FileName, fileUrl, filepost.PrimaryGUID,filepost.UpdatedBy);
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "upload file", "Exception Occured", e.Message);
            }


            return objResponse;
        }
    }
}

using Microsoft.Extensions.Configuration;
using OnlineExamDAL.BO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OnlineExamDAL.BO.Modal;

namespace OnlineExamDAL.DAL
{
    public class FileDAL : CommonDAL
    {
        string message = string.Empty;
        private readonly IConfiguration _configuration;
        public String ConnStr = "";
        public FileDAL(IConfiguration configuration)
        {
            _configuration = configuration;

            ConnStr = _configuration.GetConnectionString("DefaultConnection");

            ConnectionInit(ConnStr);

        }


        public fileResponseList fileUploadfn(string filePath, string pathName, string primaryGUID,string UpdatedBy)
        {
            fileResponseList objResult = new fileResponseList();
            DataSet Dsfile = new DataSet();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "sp_fileUpload";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@fileName", filePath);
            cmd.Parameters.AddWithValue("@PathUrl", pathName);
            cmd.Parameters.AddWithValue("@PrimaryGUID", primaryGUID);
            cmd.Parameters.AddWithValue("@UpdatedBy", UpdatedBy);
            cmd.Parameters.AddWithValue("@updatedAt", DateTime.Now);
            if (con.State == ConnectionState.Closed) con.Open();
            da.SelectCommand = cmd;
            da.Fill(Dsfile);

            if (Dsfile.Tables.Count > 0)
            {
                fileupload filedata = new fileupload();
                var element = Dsfile.Tables[0].Rows[0];
                filedata.fileGuid = element["FileGUID"].ToString();
                filedata.PrimaryGUID = element["PrimaryGUID"].ToString();
                filedata.UploadedAt = element["UploadedAt"].ToString();
                filedata.ImageName = element["ImageName"].ToString();
                filedata.PathUrl = element["ImagePathUrl"].ToString();

                objResult.FileDetail.Add(filedata);
                objResult.Response = new ModelResponse("111", "Success", "Uploaded Success", "file uploaded Success", "");
            }
            else
            {
                objResult.Response = new ModelResponse("333", "Failed", "something went wrong", "", "");
            }

            return objResult;
        }


    }
}

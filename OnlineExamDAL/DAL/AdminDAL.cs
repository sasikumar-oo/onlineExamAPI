using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OnlineExamDAL.BO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static OnlineExamDAL.BO.Modal;
using static System.Net.Mime.MediaTypeNames;

namespace OnlineExamDAL.DAL
{
    public class AdminDAL:CommonDAL
    {
        string message = string.Empty;
        private readonly IConfiguration _configuration;
        public String ConnStr = "";
        public AdminDAL(IConfiguration configuration) {

            _configuration = configuration;

            ConnStr = _configuration.GetConnectionString("DefaultConnection");

            ConnectionInit(ConnStr);

        }


        #region AnswerType

        public AnswerTypeResponse GetAnswerType(String? AnswerType)
        {

            AnswerTypeResponse objResult = new AnswerTypeResponse();
            DataSet DsAnswerType = new DataSet();

            try
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "sp_getAnswerType";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@AnswerTypeGUID", AnswerType);
                if (con.State == ConnectionState.Closed) con.Open();
                da.SelectCommand = cmd;
                da.Fill(DsAnswerType);

                if (DsAnswerType.Tables[0].Rows.Count > 0)
                {
                    for (var i = 0; i < DsAnswerType.Tables[0].Rows.Count; i++)
                    {
                        var element = DsAnswerType.Tables[0].Rows[i];
                        AnswerType Record = new AnswerType();
                        Record.AnswerTypeGUID = element["AnswerTypeGUID"].ToString();
                        Record.AnswerTypeName = element["AnswerTypeName"].ToString();
                        Record.AnswerTypeDescription = element["AnswerTypeRemarks"].ToString();
                        objResult.Detail.Add(Record);
                        objResult.Response = new ModelResponse("111", "Success", "Answer Type Success", "Data Fetched Successfully", "");
                    }

                }
                else
                {
                    objResult.Response = new ModelResponse("333", "Failed", "Data No Found", "", "");
                }


            }
            catch (Exception ex) {
                objResult.Response = new ModelResponse("999", "Error", "Something went wrong", ex.Message, "");
            }

            return objResult;
        }


        #endregion


        #region Department

        public DepartmentResponse getDepartmentList(Guid DepartmentGUID) {
            DepartmentResponse objResult = new DepartmentResponse();
            DataSet DsDepartment = new DataSet();

            try
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "Sp_getDepartment";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@DepartmentGUID", DepartmentGUID);
                if (con.State == ConnectionState.Closed) con.Open();
                da.SelectCommand = cmd;
                da.Fill(DsDepartment);

                if (DsDepartment.Tables[0].Rows.Count > 0)
                {
                    for (var i = 0; i < DsDepartment.Tables[0].Rows.Count; i++)
                    {
                        var element = DsDepartment.Tables[0].Rows[i];
                        Department Record = new Department();
                        Record.DepartmentGUID = element["DepartmentGUID"].ToString();
                        Record.DepartmentName = element["DepartmentName"].ToString();
                        Record.SemesterNumber = element["SemesterNumber"].ToString();
                        Record.DepartmentDescription = element["Remarks"].ToString();
                        for (var j = 0; j < DsDepartment.Tables[1].Rows.Count; j++)
                        {
                            var subjectElement = DsDepartment.Tables[1].Rows[j];
                            Subject SubjectRecord = new Subject();
                            SubjectRecord.DepartmentGUID = subjectElement["DepartmentGUID"].ToString();
                            SubjectRecord.SubjectName = subjectElement["SubjectName"].ToString();
                            SubjectRecord.SubjectGUID = subjectElement["SubjectGUID"].ToString();
                            SubjectRecord.SubjectDescription = subjectElement["Remarks"].ToString();
                            Record.SubjectList.Add(SubjectRecord);
                        }

                            //Record.SubjectList = JsonSerializer.Deserialize<List<Subject>>(element["SubjectList"].ToString()) ?? new List<Subject>();

                            objResult.DepartmentList.Add(Record);
                    }
                    objResult.Response = new ModelResponse("111", "Success", "Deparment Success", "Data Fetched Successfully", "");

                }
            }
            catch (Exception ex) {
                objResult.Response = new ModelResponse("999", "Error", "Something went wrong", ex.Message, "");
            }
            return objResult;
        }

        public DepartmentResponseSearch GetDepartmentSearch()
        {

            DepartmentResponseSearch objResult = new DepartmentResponseSearch();
            DataSet DsAnswerType = new DataSet();

            try
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "Sp_departmentSearch";
                cmd.Parameters.Clear();
                if (con.State == ConnectionState.Closed) con.Open();
                da.SelectCommand = cmd;
                da.Fill(DsAnswerType);

                if (DsAnswerType.Tables[0].Rows.Count > 0)
                {
                    for (var i = 0; i < DsAnswerType.Tables[0].Rows.Count; i++)
                    {
                        var element = DsAnswerType.Tables[0].Rows[i];
                        DepartmentSearchPage Record = new DepartmentSearchPage();
                        Record.DepartmentGUID = element["DepartmentGUID"].ToString();
                        Record.DepartmentName = element["DepartmentName"].ToString();
                        Record.SemesterNumber = element["SemesterNumber"].ToString();
                        Record.DepartmentDescription = element["Remarks"].ToString();
                        objResult.Detail.Add(Record);
                    }
                    objResult.Response = new ModelResponse("111", "Success", "Deparment Success", "Data Fetched Successfully", "");
                }
                else
                {
                    objResult.Response = new ModelResponse("333", "Failed", "Data No Found", "Data No Found", "");
                }


            }
            catch (Exception ex)
            {
                objResult.Response = new ModelResponse("999", "Error", "Something went wrong", ex.Message, "");
            }

            return objResult;
        }

        public DepartmentResponse PostDepartment(Department department)
        {
            DepartmentResponse objResult = new DepartmentResponse();
            DataSet DsDepartment = new DataSet();
            string jsonColumns = JsonConvert.SerializeObject(department.SubjectList);

            try
            {
                if (con.State == ConnectionState.Closed) con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sp_InsertUpdateDepartment";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@DepartmentGUID", department.DepartmentGUID);
                cmd.Parameters.AddWithValue("@DepartmentName", department.DepartmentName);
                cmd.Parameters.AddWithValue("@Remarks", department.DepartmentDescription);
                cmd.Parameters.AddWithValue("@SemesterNumber", department.SemesterNumber);
                cmd.Parameters.AddWithValue("@Columns", jsonColumns);
                cmd.Parameters.Add("@ResponseMessage", SqlDbType.Char, 50);
                cmd.Parameters["@ResponseMessage"].Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();
                message = (string)cmd.Parameters["@ResponseMessage"].Value;
                if (message.ToLower().Trim() == "success")
                {
                    objResult.Response = new ModelResponse("111", "Success", message.ToLower().Trim(), "Record Inserted Successfully", "");

                }
                else
                {
                    objResult.Response = new ModelResponse("333", "Failed", message.ToLower().Trim(), "something Went wrong", "");
                }
            }
            catch (Exception ex){
                objResult.Response = new ModelResponse("999", "Error", "Something went wrong", ex.Message, "");
            }

            return objResult;
        }

        #endregion

        #region UserDetail

        public UserDetailResponseSearch getUserSearch()
        {
            UserDetailResponseSearch objResult = new UserDetailResponseSearch();
            DataSet DsUserDetail = new DataSet();
            try {

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "Sp_UserDetailSearch";
                cmd.Parameters.Clear();
                if (con.State == ConnectionState.Closed) con.Open();
                da.SelectCommand = cmd;
                da.Fill(DsUserDetail);
                if (DsUserDetail.Tables[0].Rows.Count > 0)
                {
                    for (var i = 0; i < DsUserDetail.Tables[0].Rows.Count; i++)
                    {
                        var element = DsUserDetail.Tables[0].Rows[i];
                        UserDetail Record = new UserDetail();
                        Record.UserGUID = element["UserGUID"].ToString();
                        Record.UserName = element["UserName"].ToString();
                        Record.DOB = DateTime.Parse(element["DOB"].ToString()).ToString("dd-MM-yyyy");
   
                        Record.DepartmentGUID = element["DepartmentGUID"].ToString();
                        Record.DepartmentName = element["DepartmentName"].ToString();
                        Record.RoleName = element["RoleName"].ToString();
                        Record.RoleGUID = element["RoleGUID"].ToString();
                        Record.GenderName = element["GenderName"].ToString();
                        Record.GenderGUID = element["GenderGUID"].ToString();
                        Record.ProfileGUID = element["ProfileGUID"].ToString();
                        Record.ProfileURL = element["ProfileURL"].ToString();
                        Record.PhoneNo = element["PhoneNo"].ToString();
                        Record.EmailID = element["EmailID"].ToString();
                        Record.LoginID = element["LoginID"].ToString();
                        Record.PasswordHash = element["PasswordHash"].ToString();
                        objResult.Detail.Add(Record);
                    }
                    objResult.Response = new ModelResponse("111", "Success", "Deparment Success", "Data Fetched Successfully", "");
                }
                else
                {
                    objResult.Response = new ModelResponse("333", "Failed", "Data No Found", "Data No Found", "");
                }
            }
            catch (Exception ex) {
                objResult.Response = new ModelResponse("999", "Error", "Something went wrong", ex.Message, "");
            }

            return objResult;
        }

        public UserDetailResponse getUserDetail(String UserGUID)
        {
            UserDetailResponse objResult = new UserDetailResponse();
            DataSet DsUserDetail = new DataSet();
            try
            {

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "Sp_UserDetailSearch";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@UserGUID", UserGUID);
                if (con.State == ConnectionState.Closed) con.Open();
                da.SelectCommand = cmd;
                da.Fill(DsUserDetail);
                if (DsUserDetail.Tables[0].Rows.Count > 0)
                {
                    for (var i = 0; i < DsUserDetail.Tables[0].Rows.Count; i++)
                    {
                        var element = DsUserDetail.Tables[0].Rows[i];
                        UserDetail Record = new UserDetail();
                        Record.UserGUID = element["UserGUID"].ToString();
                        Record.UserName = element["UserName"].ToString();
                        Record.DOB = DateTime.Parse(element["DOB"].ToString()).ToString("yyyy-MM-dd");
                        Record.DepartmentGUID = element["DepartmentGUID"].ToString();
                        Record.DepartmentName = element["DepartmentName"].ToString();
                        Record.RoleName = element["RoleName"].ToString();
                        Record.RoleGUID = element["RoleGUID"].ToString();
                        Record.GenderName = element["GenderName"].ToString();
                        Record.GenderGUID = element["GenderGUID"].ToString();
                        Record.ProfileGUID = element["ProfileGUID"].ToString();
                        Record.ProfileURL = element["ProfileURL"].ToString();
                        Record.PhoneNo = element["PhoneNo"].ToString();
                        Record.EmailID = element["EmailID"].ToString();
                        Record.LoginID = element["LoginID"].ToString();
                        Record.PasswordHash = element["PasswordHash"].ToString();
                        objResult.UserDetail.Add(Record);
                    }
                    objResult.Response = new ModelResponse("111", "Success", "Deparment Success", "Data Fetched Successfully", "");
                }
                else
                {
                    objResult.Response = new ModelResponse("333", "Failed", "Data No Found", "Data No Found", "");
                }
            }
            catch (Exception ex)
            {
                objResult.Response = new ModelResponse("999", "Error", "Something went wrong", ex.Message, "");
            }

            return objResult;
        }


        public UserDetailResponse PostUserDetail(UserDetail UserDetail)
        {
            UserDetailResponse objResult = new UserDetailResponse();
            DataSet DsDepartment = new DataSet();

            try
            {
                if (con.State == ConnectionState.Closed) con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "InsertUpdateUserDetail";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@UserGUID", UserDetail.UserGUID);
                cmd.Parameters.AddWithValue("@UserName", UserDetail.UserName);
                cmd.Parameters.AddWithValue("@DOB", UserDetail.DOB);
                cmd.Parameters.AddWithValue("@DepartmentGUID", UserDetail.DepartmentGUID);
                cmd.Parameters.AddWithValue("@RoleGUID", UserDetail.RoleGUID);
                cmd.Parameters.AddWithValue("@GenderGUID", UserDetail.GenderGUID);
                cmd.Parameters.AddWithValue("@ProfileGUID", UserDetail.ProfileGUID);
                cmd.Parameters.AddWithValue("@ProfileURL", UserDetail.ProfileURL);
                cmd.Parameters.AddWithValue("@PhoneNo", UserDetail.PhoneNo);
                cmd.Parameters.AddWithValue("@EmailID", UserDetail.EmailID);
                cmd.Parameters.AddWithValue("@LoginID", UserDetail.LoginID);
                cmd.Parameters.AddWithValue("@PasswordHash", UserDetail.PasswordHash);
                cmd.Parameters.Add("@ResponseMessage", SqlDbType.Char, 50);
                cmd.Parameters["@ResponseMessage"].Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();
                message = (string)cmd.Parameters["@ResponseMessage"].Value;

                if (message.ToLower().Trim() == "success")
                {
                    objResult.Response = new ModelResponse("111", "Success", message.ToLower().Trim(), "User Created Successfully", "");

                }
                else if (message.ToLower().Trim() == "update")
                {
                    objResult.Response = new ModelResponse("111", "Success", message.ToLower().Trim(), "User Updated Successfully", "");

                }
                else
                {
                    objResult.Response = new ModelResponse("333", "Failed", message.ToLower().Trim(), "something Went wrong", "");
                }
            }
            catch (Exception ex)
            {
                objResult.Response = new ModelResponse("999", "Error", "Something went wrong", ex.Message, "");
            }

            return objResult;
        }

        #endregion

        #region Dropdown 
        public ReponseDropdown getDataDropdown(string FilterRef,string refValue=null)
        {
            ReponseDropdown objResult = new ReponseDropdown();
            DataSet DsDropDown = new DataSet();
            try
            {

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "sp_CommonDownDown";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@filterRef", FilterRef);
                cmd.Parameters.AddWithValue("@refValue", refValue);
                if (con.State == ConnectionState.Closed) con.Open();
                da.SelectCommand = cmd;
                da.Fill(DsDropDown);
                if (DsDropDown.Tables[0].Rows.Count > 0)
                {
                    for (var i = 0; i < DsDropDown.Tables[0].Rows.Count; i++)
                    {
                        var element = DsDropDown.Tables[0].Rows[i];
                        Dropdown Record = new Dropdown();
                        Record.ID = element["ID"].ToString();
                        Record.Value = element["Value"].ToString();

                        objResult.DropdownList.Add(Record);
                    }
                    Console.WriteLine("DsDropDown.Tables.Count", DsDropDown.Tables.Count);
                    if (DsDropDown.Tables.Count > 1)
                    {
                        if (DsDropDown.Tables[1].Rows.Count > 0)
                        {
                            objResult.DefaultValue = DsDropDown.Tables[1].Rows[0]["DefaultValue"].ToString();
                        }
                    }
                   
                    objResult.Response = new ModelResponse("111", "Success", "Dropdown Success", "Data Fetched Successfully", "");
                }
                else
                {
                    objResult.Response = new ModelResponse("333", "Failed", "Data No Found", "Data No Found", "");
                }
            }
            catch (Exception ex)
            {
                objResult.Response = new ModelResponse("999", "Error", "Something went wrong", ex.Message, "");
            }

            return objResult;
        }
        #endregion


        #region Login


        public LoginResponse Login(loginModel LoginDetail) {
            LoginResponse objResult = new LoginResponse();
            DataSet DsUserDetail = new DataSet();
            try {
                cmd.CommandType = CommandType.StoredProcedure;
                byte[] textBytes = Encoding.UTF8.GetBytes(LoginDetail.LoginPassword);
                string base64String = Convert.ToBase64String(textBytes);
                cmd.CommandText = "sp_Login";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@LoginId", LoginDetail.LoginID);
                cmd.Parameters.AddWithValue("@PasswordHash", base64String);
                cmd.Parameters.Add("@ResponseMessage", SqlDbType.Char, 50);
                cmd.Parameters["@ResponseMessage"].Direction = ParameterDirection.Output;
                if (con.State == ConnectionState.Closed) con.Open();
                cmd.ExecuteNonQuery();
                message = (string)cmd.Parameters["@ResponseMessage"].Value;
                da.SelectCommand = cmd;
                da.Fill(DsUserDetail);
                if (message.ToLower().Trim() == "firsttime")
                {
                    objResult.Response = new ModelResponse("222", "Success", "first Time user set New Password", "Set Password", "");
                }

                else if (message.ToLower().Trim() == "success")
                {
                    if (DsUserDetail.Tables[0].Rows.Count > 0)
                    {
                        for (var i = 0; i < DsUserDetail.Tables[0].Rows.Count; i++)
                        {
                            var element = DsUserDetail.Tables[0].Rows[i];
                            UserDetail Record = new UserDetail();
                            Record.UserGUID = element["UserGUID"].ToString();
                            Record.UserName = element["UserName"].ToString();
                            Record.DOB = DateTime.Parse(element["DOB"].ToString()).ToString("yyyy-MM-dd");
                            Record.DepartmentGUID = element["DepartmentGUID"].ToString();
                            Record.DepartmentName = element["DepartmentName"].ToString();
                            Record.RoleName = element["RoleName"].ToString();
                            Record.RoleGUID = element["RoleGUID"].ToString();
                            Record.GenderName = element["GenderName"].ToString();
                            Record.GenderGUID = element["GenderGUID"].ToString();
                            Record.ProfileGUID = element["ProfileGUID"].ToString();
                            Record.ProfileURL = element["ProfileURL"].ToString();
                            Record.PhoneNo = element["PhoneNo"].ToString();
                            Record.EmailID = element["EmailID"].ToString();
                            Record.LoginID = element["LoginID"].ToString();
                            Record.PasswordHash = element["PasswordHash"].ToString();
                            objResult.UserDetail.Add(Record);
                        }
                        objResult.Response = new ModelResponse("111", "Success", "Deparment Success", "Data Fetched Successfully", "");
                    }
                    else
                    {
                        objResult.Response = new ModelResponse("333", "Failed", "Data No Found", "Data No Found", "");
                    }
                }
                else
                {
                    objResult.Response = new ModelResponse("333", "Failed", message.ToString().Trim(), "Data No Found", "");
                }
            }
            catch (Exception ex) {
                objResult.Response = new ModelResponse("999", "Error", "Something went wrong", ex.Message, "");
            }
            return objResult;
        }
        public LoginResponse UpdatePassword(loginModel LoginDetail) {
            LoginResponse objResult = new LoginResponse();
            DataSet DsUserDetail = new DataSet();
            try {
                cmd.CommandType = CommandType.StoredProcedure;
                byte[] textBytes = Encoding.UTF8.GetBytes(LoginDetail.LoginPassword);
                string base64String = Convert.ToBase64String(textBytes);
                cmd.CommandText = "sp_UpdatePassword";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@LoginId", LoginDetail.LoginID);
                cmd.Parameters.AddWithValue("@PasswordHash", base64String);
                cmd.Parameters.Add("@ResponseMessage", SqlDbType.Char, 50);
                cmd.Parameters["@ResponseMessage"].Direction = ParameterDirection.Output;
                if (con.State == ConnectionState.Closed) con.Open();
                cmd.ExecuteNonQuery();
                message = (string)cmd.Parameters["@ResponseMessage"].Value;

                if (message.ToLower().Trim() == "success")
                {
                    objResult.Response = new ModelResponse("111", "Success", "Password Updated Successfully","Set Password", "");
                }

                else 
                {
                    objResult.Response = new ModelResponse("111", "Success",message.ToString(), "Set Password", "");
                }
            }
            catch (Exception ex) {
                objResult.Response = new ModelResponse("999", "Error", "Something went wrong", ex.Message, "");
            }
            return objResult;
        }

        public static implicit operator AdminDAL(ExamDAL v)
        {
            throw new NotImplementedException();
        }

        #endregion


        #region otherScreen SeacrhPage
        public ExamModelResponseSearch GetExamSearch()
        {
            ExamModelResponseSearch objResult = new ExamModelResponseSearch();
            DataSet DsExamDetail = new DataSet();
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sp_ExamSearchPage";
                cmd.Parameters.Clear();
                if (con.State == ConnectionState.Closed) con.Open();
                da.SelectCommand = cmd;
                da.Fill(DsExamDetail);
                if (DsExamDetail.Tables[0].Rows.Count > 0)
                {
                    for (var i = 0; i < DsExamDetail.Tables[0].Rows.Count; i++)
                    {
                        var ExamElement = DsExamDetail.Tables[0].Rows[i];
                        ExamModel ExamRecord = new ExamModel();
                        ExamRecord.ExamGUID = ExamElement["ExamGUID"].ToString();
                        ExamRecord.ExamName = ExamElement["ExamName"].ToString();
                        ExamRecord.ExamDuration = ExamElement["ExamDuration"].ToString();
                        ExamRecord.DepartmentGUID = ExamElement["DepartmentGUID"].ToString();
                        ExamRecord.DepartmentName = ExamElement["DepartmentName"].ToString();
                        ExamRecord.SubjectGUID = ExamElement["SubjectGUID"].ToString();
                        ExamRecord.SubjectName = ExamElement["SubjectName"].ToString();
                        ExamRecord.CreatedBy = ExamElement["createdBy"].ToString();
                        ExamRecord.CreatedByName = ExamElement["createdByName"].ToString();
                        ExamRecord.ExamDate = ExamElement["ExamDate"].ToString();
                        ExamRecord.ExamMark = ExamElement["ExamMark"].ToString();

                        objResult.Detail.Add(ExamRecord);
                    }
                    objResult.Response = new ModelResponse("111", "Success", "Exam data got Successfully", "", "");
                }
                else
                {
                    objResult.Response = new ModelResponse("333", "Failed", "Data No Found", "", "");
                }


            }
            catch (Exception ex)
            {
                objResult.Response = new ModelResponse("999", "Error", "Something went wrong", ex.Message, "");
            }

            return objResult;
        }

        #endregion

    }
}

using Azure;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using JsonRequiredAttribute = Newtonsoft.Json.JsonRequiredAttribute;

namespace OnlineExamDAL.BO
{
    public class Modal
    {
        #region ResponseModel
        public class ModelResponse
        {
            public string _status { get; set; }
            public string _code { get; set; }
            public string _Source { get; set; }
            public string _Description { get; set; }
            public string _Details { get; set; }
            public string _TransID { get; set; }
            public string _Timestamp { get; set; }
            public ModelResponse(string code, string status, string source, string Description, string Details)
            {
                _code = code;
                _status = status;
                _Source = source;
                _Description = Description;
                _Details = Details;
                _Timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            }

            public ModelResponse(string code, string status, string source, string Description, string Details, string TransID)
            {
                _code = code;
                _status = status;
                _Source = source;
                _Description = Description;
                _Details = Details;
                _TransID = TransID;
                _Timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            }

            public ModelResponse()
            {

            }

        }

        public class Columns
        {
            [JsonPropertyName("field")]
            public string field { get; set; }
            [JsonPropertyName("header")]
            public string Header { get; set; }
            [JsonPropertyName("Type")]
            public string Type { get; set; } = "Text";
        }

        public class Dropdown
        {
            [JsonPropertyName("ID")]
            public string ID { get; set; }
            [JsonPropertyName("Value")]
            public string Value { get; set; }
        }

        public class ReponseDropdown
        {
            [JsonPropertyName("DefaultValue")]
            public string DefaultValue { get; set; } = "";
            public ModelResponse Response { get; set; }
            [JsonPropertyName("DropdownList")]
            public List<Dropdown> DropdownList { get; set; } = new List<Dropdown>();
        }
        #endregion

        #region Answer Type
        public class AnswerType
        {
            [JsonPropertyName("AnswerTypeGUID")]
            public string AnswerTypeGUID { get; set; }
            [JsonPropertyName("AnswerTypeName")]
            public string AnswerTypeName { get; set; }

            [JsonPropertyName("AnswerTypeRemarks")]
            public string AnswerTypeDescription { get; set; }


        }


        public class AnswerTypeResponse
        {
            public ModelResponse Response { get; set; }
            public List<AnswerType> Detail { get; set; } = new List<AnswerType>();

            public List<Columns> columns { get; set; } = new List<Columns> {
            new Columns   { field= "AnswerTypeName", Header= "Answer Type Name" },
            new Columns   { field= "AnswerTypeRemarks", Header= "Answer Type Remarks" }
            };

        }
        #endregion


        #region Department

        public class Subject
        {
            [JsonRequired]
            [JsonPropertyName("DepartmentGUID")]
            public string DepartmentGUID { get; set; }
            [JsonRequired]
            [JsonPropertyName("SubjectGUID")]
            public string SubjectGUID { get; set; }
            [JsonRequired]
            [JsonPropertyName("SubjectName")]
            public string SubjectName { get; set; }
            [JsonPropertyName("SubjectDescription")]
            public string SubjectDescription { get; set; }
        }

        public class Department
        {
            [JsonRequired]
            [JsonPropertyName("DepartmentGUID")]
            public string DepartmentGUID { get; set; }
            [JsonRequired]
            [JsonPropertyName("DepartmentName")]
            public string DepartmentName { get; set; }
            [JsonPropertyName("SemesterNumber")]
            public string SemesterNumber { get; set; }
            [JsonPropertyName("DepartmentDescription")]
            public string DepartmentDescription { get; set; }
            [JsonPropertyName("SubjectList")]
            public List<Subject> SubjectList { get; set; } = new List<Subject>();
        }
        public class DepartmentSearchPage
        {
            [JsonRequired]
            [JsonPropertyName("DepartmentGUID")]
            public string DepartmentGUID { get; set; }
            [JsonRequired]
            [JsonPropertyName("DepartmentName")]
            public string DepartmentName { get; set; }
            [JsonPropertyName("SemesterNumber")]
            public string SemesterNumber { get; set; }
            [JsonPropertyName("DepartmentDescription")]
            public string DepartmentDescription { get; set; }

        }

        public class DepartmentResponse
        {
            public ModelResponse Response { get; set; }

            [JsonPropertyName("DepartmentList")]
            public List<Department> DepartmentList { get; set; } = new List<Department>();

        }
        public class DepartmentResponseSearch
        {
            public ModelResponse Response { get; set; }
            public List<DepartmentSearchPage> Detail { get; set; } = new List<DepartmentSearchPage>();


            public List<Columns> columns { get; set; } = new List<Columns> {
            new Columns   { field= "DepartmentName", Header= "Department Name" },
            new Columns   { field= "SemesterNumber", Header= "Semester" },
            new Columns   { field= "DepartmentDescription", Header= "Department Remarks" }
            };
        }

        #endregion

        #region fileUpload
        public class fileupload
        {
            [JsonPropertyName("ImageName")]
            public string ImageName { get; set; }
            [JsonPropertyName("FileGUID")]
            public string fileGuid { get; set; }
            [JsonPropertyName("PrimaryGUID")]
            public string PrimaryGUID { get; set; }

            [JsonPropertyName("PathUrl")]
            public string PathUrl { get; set; }

            [JsonPropertyName("UploadedAt")]
            public string UploadedAt { get; set; }

            [JsonPropertyName("UploadedBy")]
            public string UploadedBy { get; set; }
        }

        public class postfile
        {
            [JsonPropertyName("PrimaryGUID")]
            public string PrimaryGUID { get; set; } // User identifier
            [JsonPropertyName("File")]
            public IFormFile File { get; set; } // Uploaded file
            [JsonPropertyName("UpdatedBy")]
            public string UpdatedBy { get; set; }
        }

        public class fileResponseList
        {
            public ModelResponse Response { get; set; }
            public List<fileupload> FileDetail { get; set; } = new List<fileupload>();
        }


        #endregion


        #region UserDetail

        public class UserDetail
        {
            [JsonPropertyName("UserGUID")]
            public string UserGUID { get; set; }

            [JsonPropertyName("UserName")]
            public string UserName { get; set; }

            [JsonPropertyName("DOB")]
            public string DOB { get; set; }

            [JsonPropertyName("DepartmentGUID")]
            public string DepartmentGUID { get; set; }
            [JsonPropertyName("DepartmentName")]
            public string DepartmentName { get; set; } = "";

            [JsonPropertyName("RoleGUID")]
            public string RoleGUID { get; set; }

            [JsonPropertyName("RoleName")]
            public string RoleName { get; set; } = "";
            [JsonPropertyName("GenderName")]
            public string GenderName { get; set; } = "";
            [JsonPropertyName("GenderGUID")]
            public string GenderGUID { get; set; }

            [JsonPropertyName("ProfileGUID")]

            public string? ProfileGUID { get; set; }

            [JsonPropertyName("ProfileURL")]
            public string? ProfileURL { get; set; }
            [JsonPropertyName("PhoneNo")]
            public string PhoneNo { get; set; }

            [JsonPropertyName("EmailID")]
            public string EmailID { get; set; }
            [JsonPropertyName("LoginID")]
            public string LoginID { get; set; }

            [JsonPropertyName("PasswordHash")]
            public string PasswordHash { get; set; }
        }

        public class UserDetailResponseSearch
        {
            public ModelResponse Response { get; set; }
            public List<UserDetail> Detail { get; set; } = new List<UserDetail>();

            public List<Columns> columns { get; set; } = new List<Columns> {
            new Columns   { field= "ProfileURL", Header= "Profile", Type="IMAGE" },
            new Columns   { field= "UserName", Header= "User Name" },
            new Columns   { field= "DOB", Header= "DOB" },
            new Columns   { field= "DepartmentName", Header= "Department Name" },
            new Columns   { field= "RoleName", Header= "Role Name" },
            };
        }
        public class UserDetailResponse
        {
            public ModelResponse Response { get; set; }

            [JsonPropertyName("UserDetail")]
            public List<UserDetail> UserDetail { get; set; } = new List<UserDetail>();


        }

        #endregion


        #region LoginModel
        public class loginModel
        {
            [JsonPropertyName("LoginID")]
            [Required]
            public string LoginID { get; set; }

            [JsonPropertyName("LoginPassword")]
            [Required]
            public string LoginPassword { get; set; }
        }

        public class LoginResponse
        {
            public ModelResponse Response { get; set; }

            [JsonPropertyName("UserDetail")]
            public List<UserDetail> UserDetail { get; set; } = new List<UserDetail>();
        }

        #endregion


        #region ExamModel

        public class OptionsModel
        {
            [JsonPropertyName("QuestionGUID")]
            public string QuestionGUID { get; set; }
            [JsonPropertyName("OptionName")]
            public string OptionName { get; set; }

            [JsonPropertyName("OptionGUID")]
            public string OptionGUID { get; set; }
        }

        public class QuestionModel
        {
            [JsonPropertyName("QuestionGUID")]
            public string QuestionGUID { get; set; }
            [JsonPropertyName("ExamGUID")]
            public string ExamGUID { get; set; }

            [JsonPropertyName("QuestionName")]
            public string QuestionName { get; set; }
            [JsonPropertyName("QuestionMark")]
            public string QuestionMark { get; set; }

            [JsonPropertyName("AnswerTypeGUID")]
            public string AnswerTypeGUID { get; set; }
            [JsonPropertyName("AnswerTypeName")]
            public string? AnswerTypeName { get; set; }

            [JsonPropertyName("Options")]
            public List<OptionsModel> Options { get; set; } = new List<OptionsModel> { };

        }

        public class ExamModel
        {
            [JsonPropertyName("ExamGUID")]
            public string ExamGUID { get; set; }
            [JsonPropertyName("ExamName")]
            public string ExamName { get; set; }
            [JsonPropertyName("DepartmentGUID")]
            public string DepartmentGUID { get; set; } = "";
            [JsonPropertyName("DepartmentName")]
            public string? DepartmentName { get; set; }
            [JsonPropertyName("SubjectGUID")]
            public string SubjectGUID { get; set; } = "";
            [JsonPropertyName("SubjectName")]
            public string? SubjectName { get; set; }
            [JsonPropertyName("CreatedBy")]
            public string CreatedBy { get; set; } = "";
            [JsonPropertyName("CreatedByName")]
            public string? CreatedByName { get; set; }

            [JsonPropertyName("ExamDate")]
            public string ExamDate { get; set; }
            [JsonPropertyName("ExamDuration")]
            public string ExamDuration { get; set; }
            [JsonPropertyName("ExamMark")]
            public string ExamMark { get; set; }

            [JsonPropertyName("ExamStatus")]
            public string? ExamStatus { get; set; }

            [JsonPropertyName("QuestionCount")]
            public string? QuestIonCount { get; set; }

            [JsonPropertyName("ExamMessage")]
            public string? ExamMessage { get; set; }

            [JsonPropertyName("QuestionList")]
            public List<QuestionModel> QuestionList { get; set; } = new List<QuestionModel> { };

        }

        public class ExamModelResponse
        {
            public ModelResponse Response { get; set; }

            [JsonPropertyName("ExamList")]
            public List<ExamModel> ExamList { get; set; } = new List<ExamModel> { };
        }

        public class ExamModelResponseSearch
        {
            public ModelResponse Response { get; set; }

            public List<ExamModel> Detail { get; set; } = new List<ExamModel> { };

            public List<Columns> columns { get; set; } = new List<Columns> {
            new Columns   { field= "ExamName", Header= "Exam Name" },
            new Columns   { field= "ExamDate", Header= "Exam Date" },
            new Columns   { field= "ExamDuration", Header= "Exam Duration" },
            new Columns   { field= "ExamMark", Header= "Exam Mark" },
            new Columns   { field= "DepartmentName", Header= "Department Name" },
            new Columns   { field= "CreatedByName", Header= "Created By" },
            };
        }
        #endregion

        #region AnswerSheet
        public class AnswerList
        {
            [JsonPropertyName("QuestionGUID")]
            public string QuestionGUID { get; set; }
            [JsonPropertyName("AnswerTypeGUID")]
            public string AnswerTypeGUID { get; set; }

            [JsonPropertyName("AnswerText")]
            public string AnswerText { get; set; }
            [JsonPropertyName("SelectedAnswerGUID")]
            public string SelectedAnswerGUID { get; set; }

        }

        public class AnswerSheetPost
        {
            [JsonPropertyName("AnswerSheetGUID")]
            public string AnswerSheetGUID { get; set; }

            [JsonPropertyName("ExamGUID")]
            public string ExamGUID { get; set; }

            [JsonPropertyName("UserGUID")]
            public string UserGUID { get; set; }
            [JsonPropertyName("DepartmentGUID")]
            public string DepartmentGUID { get; set; }

            [JsonPropertyName("AnswersList")]
            public List<AnswerList> AnswerList { get; set; } = new List<AnswerList>();
        }


        public class AnswerSheetResponse
        {
            public ModelResponse Response { get; set; }

            public List<AnswerSheetPost> AnswerSheet { get; set; } = new List<AnswerSheetPost>();
        }

        #endregion

        #region StaffAnswerSheet

        public class StaffExamDetail
        {
            [JsonPropertyName("AnswerSheetGUID")]
            public string AnswerSheetGUID { get; set; }

            [JsonPropertyName("DepartmentGUID")]
            public string DepartmentGUID { get; set; }

            [JsonPropertyName("DepartmentName")]
            public string DepartmentName { get; set; }

            [JsonPropertyName("ExamGUID")]
            public string ExamGUID { get; set; }

            [JsonPropertyName("ExamName")]
            public string ExamName { get; set; }

            [JsonPropertyName("ExamMark")]
            public string ExamMark { get; set; }

            [JsonPropertyName("ExamDate")]
            public string ExamDate { get; set; }

            [JsonPropertyName("SubjectGUID")]
            public string SubjectGUID { get; set; }

            [JsonPropertyName("SubjectName")]
            public string SubjectName { get; set; }

            [JsonPropertyName("UserGUID")]
            public string UserGUID { get; set; }

            [JsonPropertyName("UserName")]
            public string UserName { get; set; }

            [JsonPropertyName("LoginID")]
            public string LoginID { get; set; }

            [JsonPropertyName("StudentPhoto")]
            public string StudentPhoto { get; set; }

            [JsonPropertyName("StatusGUID")]
            public string StatusGUID { get; set; }

            [JsonPropertyName("StatusName")]
            public string StatusName { get; set; }

        }

        public class StaffExamDetailReponse
        {
            public ModelResponse Response { get; set; }

            [JsonPropertyName("StaffExamDetail")]
            public List<StaffExamDetail> StaffExamDetail { get; set; } = new List<StaffExamDetail>();

        }

        public class StudentExamDetailReponse
        {
            public ModelResponse Response { get; set; }

            [JsonPropertyName("StudentExamDetail")]
            public List<StaffExamDetail> StudentExamDetail { get; set; } = new List<StaffExamDetail>();

        }

        public class AnswersheetDetail
        {
            [JsonPropertyName("AnswerSheetGUID")]
            public string AnswerSheetGUID { get; set; }

            [JsonPropertyName("DepartmentGUID")]
            public string DepartmentGUID { get; set; }

            [JsonPropertyName("DepartmentName")]
            public string DepartmentName { get; set; }

            [JsonPropertyName("ExamGUID")]
            public string ExamGUID { get; set; }

            [JsonPropertyName("ExamName")]
            public string ExamName { get; set; }

            [JsonPropertyName("ExamMark")]
            public string ExamMark { get; set; }

            [JsonPropertyName("ExamDate")]
            public string ExamDate { get; set; }

            [JsonPropertyName("SubjectGUID")]
            public string SubjectGUID { get; set; }

            [JsonPropertyName("SubjectName")]
            public string SubjectName { get; set; }

            [JsonPropertyName("UserGUID")]
            public string UserGUID { get; set; }

            [JsonPropertyName("UserName")]
            public string UserName { get; set; }

            [JsonPropertyName("LoginID")]
            public string LoginID { get; set; }

            [JsonPropertyName("StudentPhoto")]
            public string StudentPhoto { get; set; }

            [JsonPropertyName("ResultStatus")]
            public string ResultStatus { get; set; }

            [JsonPropertyName("ResultMark")]
            public string ResultMark { get; set; }

            [JsonPropertyName("StatusName")]
            public string StatusName { get; set; }

            [JsonPropertyName("StatusGUID")]
            public string StatusGUID { get; set; }

            [JsonPropertyName("Questions")]
            public List<AnswerSheetQuestion> Questions { get; set; } = new List<AnswerSheetQuestion>();

        }

        public class AnswerSheetQuestion
        {
            [JsonPropertyName("QuestionGUID")]
            public string QuestionGUID { get; set; }
            [JsonPropertyName("QuestionName")]
            public string QuestionName { get; set; }

            [JsonPropertyName("QuestionMark")]
            public string QuestionMark { get; set; }
            [JsonPropertyName("AnswerTypeGUID")]
            public string AnswerTypeGUID { get; set; }
            [JsonPropertyName("AnswerTypeName")]
            public string AnswerTypeName { get; set; }
            [JsonPropertyName("AnswerText")]
            public string AnswerText { get; set; }
            [JsonPropertyName("SelectAnswerGUID")]
            public string SelectAnswerGUID { get; set; }

            [JsonPropertyName("QuestionResultMark")]
            public string QuestionResultMark { get; set; } = "";

            [JsonPropertyName("Options")]
            public List<AnswerSheetOption> Options { get; set; } = new List<AnswerSheetOption>();
        }

        public class AnswerSheetOption
        {
            [JsonPropertyName("OptionGUID")]
            public string OptionGUID { get; set; }

            [JsonPropertyName("OptionName")]
            public string OptionName { get; set; }
        }

        public class AnswerSheetDetailResponse
        {
            public ModelResponse Response { get; set; }

            [JsonPropertyName("AnswerSheetDetails")]
            public List<AnswersheetDetail> AnswerSheetDetails { get; set; } = new List<AnswersheetDetail>();
        }


        #endregion

        #region ResultPost
        public class ResultPost
        {
            [JsonProperty("ResultGUID")]
            public string ResultGUID { get; set; }

            [JsonProperty("AnswerSheetGUID")]
            public string AnswerSheetGUID { get; set; }

            [JsonProperty("UserGUID")]
            public string UserGUID { get; set; }

            [JsonProperty("ResultMark")]
            public long ResultMark { get; set; }

            [JsonProperty("QuestionsList")]
            public QuestionsList[] QuestionsList { get; set; }
        }

        public class QuestionsList
        {
            [JsonProperty("QuestionGUID")]
            public string QuestionGUID { get; set; }

            [JsonProperty("QuestionResultMark")]
            public string QuestionResultMark { get; set; }
        }

        public class ResultPostResponse
        {
            public ModelResponse Response { get; set; }

            [JsonPropertyName("ResultList")]
            public ResultPost[] ResultList { get; set; }
        }
        #endregion


        #region DeleteCommon

        public  class CommonDelete
        {
            [JsonProperty("RefName")]
            public string RefName { get; set; }

            [JsonProperty("RefGUID")]
            public Guid RefGuid { get; set; }
        }

        public class onlyResponse
        {
            public ModelResponse Response { get; set; }
        }
        #endregion

        public  class BirthdayModel
        {
            [JsonPropertyName("userName")]
            public string UserName { get; set; }

            [JsonPropertyName("DOB")]
            public string Dob { get; set; }
        }
        public  class ExamCounterDown
        {
            [JsonPropertyName("ExamName")]
            public string ExamName { get; set; }

            [JsonPropertyName("ExamDate")]
            public string ExamDate { get; set; }

            [JsonPropertyName("ExamStatus")]
            public string ExamStatus { get; set; }
        }

        public  class StudentCountmodel
        {
            [JsonPropertyName("StudentCount")]
            public string StudentCount { get; set; }
        }

        public  class LatestResult
        {
            [JsonPropertyName("ExamName")]
            public string ExamName { get; set; }

            [JsonPropertyName("SubjectName")]
            public string SubjectName { get; set; }

            [JsonPropertyName("ResultMark")]
            public string ResultMark { get; set; }

            [JsonPropertyName("ExamMark")]
            public string ExamMark { get; set; }
        }

        public class LatestResult10
        {
            [JsonPropertyName("ExamName")]
            public string ExamName { get; set; }

            [JsonPropertyName("SubjectName")]
            public string SubjectName { get; set; }

            [JsonPropertyName("ResultMark")]
            public string ResultMark { get; set; }

            [JsonPropertyName("ExamMark")]
            public string ExamMark { get; set; }
        }

        public class dashboardStudent
        {
            public ModelResponse Response { get; set; }

            [JsonPropertyName("BirthdayList")]
            public List<BirthdayModel> birthdayList { get; set; } = new List<BirthdayModel>();

            [JsonPropertyName("ExamCounterDown")]
            public List<ExamCounterDown> ExamCounterDown { get; set; } = new List<ExamCounterDown>();

            [JsonPropertyName("StudentCount")]
            public List<StudentCountmodel> StudentCount { get; set; } = new List<StudentCountmodel>();

            [JsonPropertyName("LatestResult")]
            public List<LatestResult> LatestResult { get; set; } = new List<LatestResult>();

            [JsonPropertyName("LatestResult10")]
            public List<LatestResult> LatestResult10 { get; set; } = new List<LatestResult>();
        }
    }
}
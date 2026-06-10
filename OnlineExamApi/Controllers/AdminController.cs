using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineExamDAL.DAL;
using static OnlineExamDAL.BO.Modal;

namespace OnlineExamApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        public String ConnStr = "";
        AdminDAL obj = null;
        
        public AdminController(IConfiguration configuration)
        {
            this._configuration = configuration;
            ConnStr = _configuration.GetConnectionString("DefaultConnection");
            obj = new AdminDAL(configuration);
        }

        [HttpGet]
        public AnswerTypeResponse GetAnswerType(String? AnswerTypeGUID)
        {
            AnswerTypeResponse objResponse = new AnswerTypeResponse();
            try
            {
                objResponse = obj.GetAnswerType(AnswerTypeGUID);
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "checkUserName", "Exception Occured", e.Message);
            }
            return objResponse;
        }

        [HttpGet]
        public DepartmentResponseSearch GetDepartment()
        {
            DepartmentResponseSearch objResponse = new DepartmentResponseSearch();
            try
            {
                
                objResponse = obj.GetDepartmentSearch();
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "checkUserName", "Exception Occured", e.Message);
            }
            return objResponse;
        }

        [HttpGet]
        public DepartmentResponse GetDepartmentList(Guid DepartmentGuid)
        {
            DepartmentResponse objResponse = new DepartmentResponse();
            try
            {
                
                objResponse = obj.getDepartmentList(DepartmentGuid);
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "checkUserName", "Exception Occured", e.Message);
            }
            return objResponse;
        }
        [HttpGet]
        public UserDetailResponseSearch GetUserSearchPage()
        {
            UserDetailResponseSearch objResponse = new UserDetailResponseSearch();
            try
            {
                
                objResponse = obj.getUserSearch();
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "checkUserName", "Exception Occured", e.Message);
            }
            return objResponse;
        } 
        [HttpGet]
        public ReponseDropdown GetDropdown(string FilterRef,string? refValue = null)
        {
            ReponseDropdown objResponse = new ReponseDropdown();
            try
            {
                
                objResponse = obj.getDataDropdown(FilterRef, refValue);
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "checkUserName", "Exception Occured", e.Message);
            }
            return objResponse;
        }
        
        [HttpPost]
        public DepartmentResponse PostDepartmentList(Department Department)
        {
            DepartmentResponse objResponse = new DepartmentResponse();
            try
            {
                
                objResponse = obj.PostDepartment(Department);
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "checkUserName", "Exception Occured", e.Message);
            }
            return objResponse;
        }
        [HttpPost]
        public UserDetailResponse PostUserDetail(UserDetail userDetail)
        {
            UserDetailResponse objResponse = new UserDetailResponse();
            try
            {
                objResponse = obj.PostUserDetail(userDetail);
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "checkUserName", "Exception Occured", e.Message);
            }
            return objResponse;
        }
        [HttpGet]
        public UserDetailResponse GetUserDetail(string UserGUID)
        {
            UserDetailResponse objResponse = new UserDetailResponse();
            try
            {

                objResponse = obj.getUserDetail(UserGUID);
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "checkUserName", "Exception Occured", e.Message);
            }
            return objResponse;
        }

        [HttpPost]
        public LoginResponse GetSign(loginModel model)
        {
            LoginResponse objResponse = new LoginResponse();
            try {
                objResponse = obj.Login(model);
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "checkUserName", "Exception Occured", e.Message);
            }
            return objResponse;
        }

        [HttpPost]
        public LoginResponse UpdatePassword(loginModel model)
        {
            LoginResponse objResponse = new LoginResponse();
            try
            {
                objResponse = obj.UpdatePassword(model);
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "checkUserName", "Exception Occured", e.Message);
            }
            return objResponse;
        }
        [HttpGet]
        public ExamModelResponseSearch GetExamSearch()
        {
            ExamModelResponseSearch objResponse = new ExamModelResponseSearch();
            try
            {
                objResponse = obj.GetExamSearch();
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "checkUserName", "Exception Occured", e.Message);
            }
            return objResponse;
        }

    }
}

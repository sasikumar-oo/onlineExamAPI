using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using OnlineExamDAL.DAL;
using static OnlineExamDAL.BO.Modal;

namespace OnlineExamApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ExamController : ControllerBase
    {

        private readonly IConfiguration _configuration;
        public String ConnStr = "";
        ExamDAL obj = null;

        public ExamController(IConfiguration configuration)
        {
            this._configuration = configuration;
            ConnStr = _configuration.GetConnectionString("DefaultConnection");
            obj = new ExamDAL(configuration);
        }


        [HttpGet]
        public ExamModelResponse GetExamDetail(Guid? ExamGUID)
        {
            ExamModelResponse objResponse = new ExamModelResponse();
            try
            {
                objResponse = obj.GetExamDetail(ExamGUID);
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "checkUserName", "Exception Occured", e.Message);
            }
            return objResponse;
        }

        [HttpGet]
        public ExamModelResponseSearch GetExamByDepartement(Guid DepartementGUID, Guid UserGUID)
        {
            ExamModelResponseSearch objResponse = new ExamModelResponseSearch();
            try
            {
                objResponse = obj.GetExamByDepartment(DepartementGUID, UserGUID);
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "checkUserName", "Exception Occured", e.Message);
            }
            return objResponse;
        }

        [HttpPost]
        public ExamModelResponse PostExam(ExamModel exam)
        {
            ExamModelResponse objResponse = new ExamModelResponse();
            try
            {
                objResponse = obj.PostExamDetail(exam);
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "checkUserName", "Exception Occured", e.Message);
            }
            return objResponse;
        }

        [HttpPost]
        public AnswerSheetResponse PostAnswerSheet(AnswerSheetPost answerSheet)
        {
            AnswerSheetResponse objResponse = new AnswerSheetResponse();
            try
            {
                objResponse = obj.AnswerSheetPost(answerSheet);
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "Failed", "Exception Occured", e.Message);
            }
            return objResponse;
        }

        [HttpGet]
        public StaffExamDetailReponse getAnswerSheetList(Guid DepartmentGUID, Guid UserGUID)

        {
            StaffExamDetailReponse objResponse = new StaffExamDetailReponse();

            try
            {
                objResponse = obj.getAnswerSheet(DepartmentGUID, UserGUID);
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "Failed", "Exception Occured", e.Message);
            }
            return objResponse;
        }

        [HttpGet]
        public AnswerSheetDetailResponse getAnswerSheetDetail(Guid AnswerSheetGUID)

        {
            AnswerSheetDetailResponse objResponse = new AnswerSheetDetailResponse();
            try
            {
                objResponse = obj.GetAnswerSheetDetail(AnswerSheetGUID);
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "Failed", "Exception Occured", e.Message);
            }
            return objResponse;
        }

        [HttpPost]
        public ResultPostResponse PostResult(ResultPost result)
        {
            ResultPostResponse objResponse = new ResultPostResponse();
            try
            {
                objResponse = obj.PostResult(result);
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "Failed", "Exception Occured", e.Message);
            }
            return objResponse;
        }

        [HttpGet]
        public StudentExamDetailReponse getStudentResult(Guid StudentGUID)
        {
            StudentExamDetailReponse objResponse = new StudentExamDetailReponse();
            try
            {
                objResponse = obj.getAnswerSheetStudent(StudentGUID);
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "Failed", "Exception Occured", e.Message);
            }
            return objResponse;
        }

        [HttpPost]
        public onlyResponse PostCommonDelete(CommonDelete commonDelete)
        {
            onlyResponse objResponse = new onlyResponse();
            try
            {
                objResponse = obj.CommonDelete(commonDelete);
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "Failed", "Exception Occured", e.Message);
            }
            return objResponse;
        }

        [HttpGet]

        public dashboardStudent GetDashboardstudent(Guid userGuid)
        {
            dashboardStudent objResponse = new dashboardStudent();
            try
            {
                objResponse = obj.getStudentDasboard(userGuid);
            }
            catch (Exception e)
            {
                objResponse.Response = new ModelResponse("999", "Failed", "Failed", "Exception Occured", e.Message);
            }
            return objResponse;
        }
    }
}

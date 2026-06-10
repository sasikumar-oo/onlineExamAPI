using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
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
    public class ExamDAL : CommonDAL
    {
        string message = string.Empty;
        private readonly IConfiguration _configuration;
        public String ConnStr = "";
        public ExamDAL(IConfiguration configuration)
        {

            _configuration = configuration;

            ConnStr = _configuration.GetConnectionString("DefaultConnection");

            ConnectionInit(ConnStr);

        }



        #region Exam Create
        public ExamModelResponse GetExamDetail(Guid? ExamGUID)
        {
            ExamModelResponse objResult = new ExamModelResponse();
            DataSet DsExamDetail = new DataSet();
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sp_GetExamDetails";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ExamGUID", ExamGUID);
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
                        ExamRecord.SubjectGUID = ExamElement["SubjectGUID"].ToString();
                        ExamRecord.CreatedBy = ExamElement["createdBy"].ToString();
                        ExamRecord.ExamDate = ExamElement["ExamDate"].ToString();
                        ExamRecord.ExamMark = ExamElement["ExamMark"].ToString();
                        ExamRecord.ExamMessage = ExamElement["ExamMessage"].ToString();
                        for (var j = 0; j < DsExamDetail.Tables[1].Rows.Count; j++)
                        {
                            var QuestionElement = DsExamDetail.Tables[1].Rows[j];
                            QuestionModel QuestionRecord = new QuestionModel();
                            if (ExamRecord.ExamGUID == QuestionElement["ExamGUID"].ToString())
                            {
                                QuestionRecord.QuestionGUID = QuestionElement["QuestionGUID"].ToString();
                                QuestionRecord.ExamGUID = QuestionElement["ExamGUID"].ToString();
                                QuestionRecord.QuestionName = QuestionElement["QuestionName"].ToString();
                                QuestionRecord.QuestionMark = QuestionElement["QuestionMark"].ToString();
                                QuestionRecord.AnswerTypeGUID = QuestionElement["AnswerTypeGUID"].ToString();
                                QuestionRecord.AnswerTypeName = QuestionElement["AnswerTypeName"].ToString();

                                for (var k = 0; k < DsExamDetail.Tables[2].Rows.Count; k++)
                                {
                                    var OptionElement = DsExamDetail.Tables[2].Rows[k];
                                    OptionsModel OptionRecord = new OptionsModel();

                                    if (QuestionRecord.QuestionGUID == OptionElement["QuestionGUID"].ToString())
                                    {
                                        OptionRecord.QuestionGUID = OptionElement["QuestionGUID"].ToString();
                                        OptionRecord.OptionGUID = OptionElement["OptionGUID"].ToString();
                                        OptionRecord.OptionName = OptionElement["OptionName"].ToString();

                                        QuestionRecord.Options.Add(OptionRecord);
                                    }

                                }

                                ExamRecord.QuestionList.Add(QuestionRecord);
                            }

                        }
                        objResult.ExamList.Add(ExamRecord);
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

        public ExamModelResponse PostExamDetail(ExamModel ExamDetail)
        {
            ExamModelResponse objResult = new ExamModelResponse();
            DataSet DsDepartment = new DataSet();
            string jsonColumns = JsonConvert.SerializeObject(ExamDetail.QuestionList);

            try
            {
                if (con.State == ConnectionState.Closed) con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sp_InsertOrUpdateExam";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ExamGUID", ExamDetail.ExamGUID);
                cmd.Parameters.AddWithValue("@ExamName", ExamDetail.ExamName);
                cmd.Parameters.AddWithValue("@DepartmentGUID", ExamDetail.DepartmentGUID);
                cmd.Parameters.AddWithValue("@SubjectGUID", ExamDetail.SubjectGUID);
                cmd.Parameters.AddWithValue("@createdBy", ExamDetail.CreatedBy);
                cmd.Parameters.AddWithValue("@ExamDate", ExamDetail.ExamDate);
                cmd.Parameters.AddWithValue("@ExamMark", ExamDetail.ExamMark);
                cmd.Parameters.AddWithValue("@ExamDuration", ExamDetail.ExamDuration);
                cmd.Parameters.AddWithValue("@Questions", jsonColumns);
                cmd.Parameters.AddWithValue("@ExamMessage", ExamDetail.ExamMessage);
                cmd.Parameters.Add("@ResponseMessage", SqlDbType.Char, 50);
                cmd.Parameters["@ResponseMessage"].Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();
                message = (string)cmd.Parameters["@ResponseMessage"].Value;
                if (message.ToLower().Trim() == "success")
                {
                    objResult.Response = new ModelResponse("111", "Success", message.ToLower().Trim(), "Inserted/Updated Successfully", "");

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


        public ExamModelResponseSearch GetExamByDepartment(Guid DepartementGUID, Guid UserGUID)
        {
            ExamModelResponseSearch objResult = new ExamModelResponseSearch();
            DataSet DsExamDetail = new DataSet();
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sp_ExamStudent";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@DepartmentGUD", DepartementGUID);
                cmd.Parameters.AddWithValue("@UserGUID", UserGUID);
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
                        ExamRecord.QuestIonCount = ExamElement["QuestionCount"].ToString();
                        ExamRecord.ExamDate = ExamElement["ExamDate"].ToString();
                        ExamRecord.ExamMark = ExamElement["ExamMark"].ToString();
                        ExamRecord.ExamStatus = ExamElement["ExamStatus"].ToString();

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


        #region AnswerSheet

        public AnswerSheetResponse AnswerSheetPost(AnswerSheetPost answerSheet)
        {
            AnswerSheetResponse objResult = new AnswerSheetResponse();
            DataSet DsExamDetail = new DataSet();
            string jsonColumns = JsonConvert.SerializeObject(answerSheet.AnswerList);

            try
            {
                if (con.State == ConnectionState.Closed) con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sp_AnswerSheetPost";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@answerSheetGUID", answerSheet.AnswerSheetGUID);
                cmd.Parameters.AddWithValue("@ExamGUID", answerSheet.ExamGUID);
                cmd.Parameters.AddWithValue("@UserGUID", answerSheet.UserGUID);
                cmd.Parameters.AddWithValue("@DepartmentGUID", answerSheet.DepartmentGUID);
                cmd.Parameters.AddWithValue("@AnswerList", jsonColumns);
                cmd.Parameters.Add("@ResponseMessage", SqlDbType.Char, 50);
                cmd.Parameters["@ResponseMessage"].Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();
                message = (string)cmd.Parameters["@ResponseMessage"].Value;

                if (message.Trim().ToLower() == "success")
                {
                    objResult.Response = new ModelResponse("111", "Success", message.ToLower().Trim(), "Answer Sheet Submitted ", "");

                }
                else
                {
                    objResult.Response = new ModelResponse("333", "Failed", "Insertion Failed", message, "");
                }
            }
            catch (Exception ex)
            {
                objResult.Response = new ModelResponse("999", "Error", "Something went wrong", ex.Message, "");
            }

            return objResult;
        }
        #endregion

        #region StaffExamDetail

        public StaffExamDetailReponse getAnswerSheet(Guid DepartmentGUID, Guid UserGUID)
        {
            StaffExamDetailReponse objResult = new StaffExamDetailReponse();
            DataSet DsAnswerSheetDetail = new DataSet();
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sp_getAnswerSheetList";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@DepartmentGUID", DepartmentGUID);
                cmd.Parameters.AddWithValue("@userGUID", UserGUID);
                if (con.State == ConnectionState.Closed) con.Open();
                da.SelectCommand = cmd;
                da.Fill(DsAnswerSheetDetail);

                Console.WriteLine("Rows count: " + DsAnswerSheetDetail.Tables[0].Rows.Count);
                if (DsAnswerSheetDetail.Tables[0].Rows.Count > 0)
                {
                    for (var i = 0; i < DsAnswerSheetDetail.Tables[0].Rows.Count; i++)
                    {
                        var ExamElement = DsAnswerSheetDetail.Tables[0].Rows[i];
                        StaffExamDetail ExamRecord = new StaffExamDetail();
                        ExamRecord.AnswerSheetGUID = ExamElement["AnswerSheetGUID"].ToString() ?? "";
                        ExamRecord.DepartmentGUID = ExamElement["DepartmentGUID"].ToString() ?? "";
                        ExamRecord.DepartmentName = ExamElement["DepartmentName"].ToString() ?? "";
                        ExamRecord.ExamGUID = ExamElement["ExamGUID"].ToString() ?? "";
                        ExamRecord.ExamName = ExamElement["ExamName"].ToString() ?? "";
                        ExamRecord.ExamDate = ExamElement["ExamDate"].ToString() ?? "";
                        ExamRecord.ExamMark = ExamElement["ExamMark"].ToString() ?? "";
                        ExamRecord.SubjectGUID = ExamElement["SubjectGUID"].ToString() ?? "";
                        ExamRecord.SubjectName = ExamElement["SubjectName"].ToString() ?? "";
                        ExamRecord.UserGUID = ExamElement["UserGUID"].ToString() ?? "";
                        ExamRecord.UserName = ExamElement["UserName"].ToString() ?? "";
                        ExamRecord.LoginID = ExamElement["LoginID"].ToString() ?? "";
                        ExamRecord.StudentPhoto = ExamElement["StudentPhoto"].ToString() ?? "";
                        ExamRecord.StatusGUID = ExamElement["StatusGUID"].ToString() ?? "";
                        ExamRecord.StatusName = ExamElement["StatusName"].ToString() ?? "";


                        objResult.StaffExamDetail.Add(ExamRecord);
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

        public AnswerSheetDetailResponse GetAnswerSheetDetail(Guid AnswerGUIG)
        {
            AnswerSheetDetailResponse objResult = new AnswerSheetDetailResponse();
            DataSet DsAnswerSheetDetail = new DataSet();
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sp_AnswerSheetDetail";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@AnswerSheetGUID", AnswerGUIG);
                if (con.State == ConnectionState.Closed) con.Open();
                da.SelectCommand = cmd;
                da.Fill(DsAnswerSheetDetail);

                Console.WriteLine("Rows count: " + DsAnswerSheetDetail.Tables[0].Rows.Count);
                if (DsAnswerSheetDetail.Tables[0].Rows.Count > 0)
                {
                    for (var i = 0; i < DsAnswerSheetDetail.Tables[0].Rows.Count; i++)
                    {
                        var ExamElement = DsAnswerSheetDetail.Tables[0].Rows[i];
                        AnswersheetDetail ExamRecord = new AnswersheetDetail();
                        ExamRecord.AnswerSheetGUID = ExamElement["AnswerSheetGUID"].ToString() ?? "";
                        ExamRecord.DepartmentGUID = ExamElement["DepartmentGUID"].ToString() ?? "";
                        ExamRecord.DepartmentName = ExamElement["DepartmentName"].ToString() ?? "";
                        ExamRecord.ExamGUID = ExamElement["ExamGUID"].ToString() ?? "";
                        ExamRecord.ExamName = ExamElement["ExamName"].ToString() ?? "";
                        ExamRecord.ExamDate = ExamElement["ExamDate"].ToString() ?? "";
                        ExamRecord.ExamMark = ExamElement["ExamMark"].ToString() ?? "";
                        ExamRecord.SubjectGUID = ExamElement["SubjectGUID"].ToString() ?? "";
                        ExamRecord.SubjectName = ExamElement["SubjectName"].ToString() ?? "";
                        ExamRecord.SubjectName = ExamElement["SubjectName"].ToString() ?? "";
                        ExamRecord.UserGUID = ExamElement["UserGUID"].ToString() ?? "";
                        ExamRecord.UserName = ExamElement["UserName"].ToString() ?? "";
                        ExamRecord.ResultMark = ExamElement["ResultMark"].ToString() ?? "";
                        ExamRecord.LoginID = ExamElement["LoginID"].ToString() ?? "";
                        ExamRecord.StudentPhoto = ExamElement["StudentPhoto"].ToString() ?? "";
                        ExamRecord.StatusGUID = ExamElement["StatusGUID"].ToString() ?? "";
                        ExamRecord.StatusName = ExamElement["StatusName"].ToString() ?? "";

                        if (DsAnswerSheetDetail.Tables[1].Rows.Count > 0)
                        {
                            for (var j = 0; j < DsAnswerSheetDetail.Tables[1].Rows.Count; j++)
                            {
                                var QuestionElement = DsAnswerSheetDetail.Tables[1].Rows[j];
                                AnswerSheetQuestion QuestionRecord = new AnswerSheetQuestion();
                                QuestionRecord.QuestionGUID = QuestionElement["QuestionGUID"].ToString() ?? "";
                                QuestionRecord.QuestionName = QuestionElement["QuestionName"].ToString() ?? "";
                                QuestionRecord.QuestionMark = QuestionElement["QuestionMark"].ToString() ?? "";
                                QuestionRecord.AnswerTypeGUID = QuestionElement["AnswerTypeGUID"].ToString() ?? "";
                                QuestionRecord.AnswerTypeName = QuestionElement["AnswerTypeName"].ToString() ?? "";
                                QuestionRecord.AnswerText = QuestionElement["AnswerText"].ToString() ?? "";
                                QuestionRecord.SelectAnswerGUID = QuestionElement["SelectAnswerGUID"].ToString() ?? "";
                                QuestionRecord.QuestionResultMark = QuestionElement["QuestionResultMark"].ToString() ?? "";

                                if (DsAnswerSheetDetail.Tables[2].Rows.Count > 0)
                                {
                                    for (var k = 0; k < DsAnswerSheetDetail.Tables[2].Rows.Count; k++)
                                    {

                                        var OptionElement = DsAnswerSheetDetail.Tables[2].Rows[k];
                                        AnswerSheetOption OptionRecord = new AnswerSheetOption();

                                        if (QuestionRecord.QuestionGUID == OptionElement["QuestionGUID"].ToString())
                                        {
                                            OptionRecord.OptionGUID = OptionElement["OptionGUID"].ToString() ?? "";
                                            OptionRecord.OptionName = OptionElement["OptionName"].ToString() ?? "";

                                            QuestionRecord.Options.Add(OptionRecord);
                                        }
                                    }
                                }

                                ExamRecord.Questions.Add(QuestionRecord);

                            }
                        }
                        objResult.AnswerSheetDetails.Add(ExamRecord);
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


        #region ResultPost

        public ResultPostResponse PostResult(ResultPost result)
        {
            ResultPostResponse objResult = new ResultPostResponse();
            DataSet DsAnswerSheetDetail = new DataSet();
            string jsonColumns = JsonConvert.SerializeObject(result.QuestionsList);

            try
            {
                if (con.State == ConnectionState.Closed) con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "insertUpdate_Result";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ResultGUID", result.ResultGUID);
                cmd.Parameters.AddWithValue("@UserGUID", result.UserGUID);
                cmd.Parameters.AddWithValue("@AnswerSheetGUID", result.AnswerSheetGUID);
                cmd.Parameters.AddWithValue("@ResultMark", result.ResultMark);
                cmd.Parameters.AddWithValue("@Columns", jsonColumns);
                cmd.Parameters.Add("@ResponseMessage", SqlDbType.Char, 50);
                cmd.Parameters["@ResponseMessage"].Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();
                message = (string)cmd.Parameters["@ResponseMessage"].Value;
                if (message.ToLower().Trim() == "success")
                {
                    objResult.Response = new ModelResponse("111", "Success", message.ToLower().Trim(), "Result  Posted", "");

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


        public StudentExamDetailReponse getAnswerSheetStudent(Guid StudentGUID)
        {
            StudentExamDetailReponse objResult = new StudentExamDetailReponse();
            DataSet DsAnswerSheetDetail = new DataSet();
            try
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sp_getStudentResult";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@StudentGUID", StudentGUID);
                if (con.State == ConnectionState.Closed) con.Open();
                da.SelectCommand = cmd;
                da.Fill(DsAnswerSheetDetail);

                Console.WriteLine("Rows count: " + DsAnswerSheetDetail.Tables[0].Rows.Count);
                if (DsAnswerSheetDetail.Tables[0].Rows.Count > 0)
                {
                    for (var i = 0; i < DsAnswerSheetDetail.Tables[0].Rows.Count; i++)
                    {
                        var ExamElement = DsAnswerSheetDetail.Tables[0].Rows[i];
                        StaffExamDetail ExamRecord = new StaffExamDetail();
                        ExamRecord.AnswerSheetGUID = ExamElement["AnswerSheetGUID"].ToString() ?? "";
                        ExamRecord.DepartmentGUID = ExamElement["DepartmentGUID"].ToString() ?? "";
                        ExamRecord.DepartmentName = ExamElement["DepartmentName"].ToString() ?? "";
                        ExamRecord.ExamGUID = ExamElement["ExamGUID"].ToString() ?? "";
                        ExamRecord.ExamName = ExamElement["ExamName"].ToString() ?? "";
                        ExamRecord.ExamDate = ExamElement["ExamDate"].ToString() ?? "";
                        ExamRecord.ExamMark = ExamElement["ExamMark"].ToString() ?? "";
                        ExamRecord.SubjectGUID = ExamElement["SubjectGUID"].ToString() ?? "";
                        ExamRecord.SubjectName = ExamElement["SubjectName"].ToString() ?? "";
                        ExamRecord.UserGUID = ExamElement["UserGUID"].ToString() ?? "";
                        ExamRecord.UserName = ExamElement["UserName"].ToString() ?? "";
                        ExamRecord.LoginID = ExamElement["LoginID"].ToString() ?? "";
                        ExamRecord.StudentPhoto = ExamElement["StudentPhoto"].ToString() ?? "";
                        ExamRecord.StatusGUID = ExamElement["StatusGUID"].ToString() ?? "";
                        ExamRecord.StatusName = ExamElement["StatusName"].ToString() ?? "";


                        objResult.StudentExamDetail.Add(ExamRecord);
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


        public onlyResponse CommonDelete(CommonDelete commonDelete)
        {
            onlyResponse objResult = new onlyResponse();
            DataSet DsAnswerSheetDetail = new DataSet();

            try
            {
                if (con.State == ConnectionState.Closed) con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sp_commonDelete";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@refName", commonDelete.RefName);
                cmd.Parameters.AddWithValue("@refGUID", commonDelete.RefGuid);
                cmd.Parameters.Add("@ResponseMessage", SqlDbType.Char, 50);
                cmd.Parameters["@ResponseMessage"].Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();
                message = (string)cmd.Parameters["@ResponseMessage"].Value;
                if (message.ToLower().Trim() == "success")
                {
                    objResult.Response = new ModelResponse("111", "Success", message.ToLower().Trim(), "Result  Posted", "");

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

        public dashboardStudent getStudentDasboard(Guid UserGUID)
        {
            dashboardStudent objResult = new dashboardStudent();
            DataSet dsDashboard = new DataSet();
            try
            {
                if (con.State == ConnectionState.Closed) con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sp_dasboardStudentData";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@userGUID", UserGUID);
                if (con.State == ConnectionState.Closed) con.Open();
                da.SelectCommand = cmd;
                da.Fill(dsDashboard);
                if (dsDashboard.Tables[0].Rows.Count > 0)
                {
                    for (var i = 0; i < dsDashboard.Tables[0].Rows.Count; i++)
                    {
                        var element = dsDashboard.Tables[0].Rows[i];
                        BirthdayModel birthday = new BirthdayModel();
                        if (element["BirthdayCheck"].ToString().ToLower() == "birthday")
                        {
                            birthday.UserName = element["UserName"].ToString() ?? "";
                            birthday.Dob = element["DOB"].ToString() ?? "";

                            objResult.birthdayList.Add(birthday);
                        }
                    }
                }

                if (dsDashboard.Tables[1].Rows.Count > 0)
                {
                    for (var i = 0; i < dsDashboard.Tables[1].Rows.Count; i++)
                    {
                        var element = dsDashboard.Tables[1].Rows[i];
                        ExamCounterDown counterDown = new ExamCounterDown();
                        counterDown.ExamName = element["ExamName"].ToString() ?? "";
                        counterDown.ExamDate = element["ExamDate"].ToString() ?? "";
                        counterDown.ExamStatus = element["ExamStatus"].ToString() ?? "";

                        objResult.ExamCounterDown.Add(counterDown);
                    }
                }
                if (dsDashboard.Tables[2].Rows.Count > 0)
                {
                    for (var i = 0; i < dsDashboard.Tables[2].Rows.Count; i++)
                    {
                        var element = dsDashboard.Tables[2].Rows[i];
                        StudentCountmodel studentCount = new StudentCountmodel();
                        studentCount.StudentCount = element["StudentCount"].ToString() ?? "";

                        objResult.StudentCount.Add(studentCount);
                    }
                }
                if (dsDashboard.Tables[3].Rows.Count > 0)
                {
                    for (var i = 0; i < dsDashboard.Tables[3].Rows.Count; i++)
                    {
                        var element = dsDashboard.Tables[3].Rows[i];
                        LatestResult latestResult = new LatestResult();
                        latestResult.ExamName = element["ExamName"].ToString() ?? "";
                        latestResult.SubjectName = element["SubjectName"].ToString() ?? "";
                        latestResult.ResultMark = element["ResultMark"].ToString() ?? "";
                        latestResult.ExamMark = element["ExamMark"].ToString() ?? "";

                        objResult.LatestResult.Add(latestResult);
                    }
                }
                if (dsDashboard.Tables[4].Rows.Count > 0)
                {
                    for (var i = 0; i < dsDashboard.Tables[4].Rows.Count; i++)
                    {
                        var element = dsDashboard.Tables[4].Rows[i];
                        LatestResult latestResult10 = new LatestResult();
                        latestResult10.ExamName = element["ExamName"].ToString() ?? "";
                        latestResult10.SubjectName = element["SubjectName"].ToString() ?? "";
                        latestResult10.ResultMark = element["ResultMark"].ToString() ?? "";
                        latestResult10.ExamMark = element["ExamMark"].ToString() ?? "";

                        objResult.LatestResult10.Add(latestResult10);
                    }
                }
                objResult.Response = new ModelResponse("111", "Success","Dashboard Fetched Successfully", "Result  Posted", "");
            }
            catch (Exception ex)
            {
                objResult.Response = new ModelResponse("999", "Error", "Something went wrong", ex.Message, "");
            }



            return objResult;
        }

    }



}

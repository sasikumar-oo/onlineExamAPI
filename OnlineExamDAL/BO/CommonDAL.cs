using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineExamDAL.BO
{
    public class CommonDAL
    {
        protected string SQL = string.Empty;
        protected SqlConnection con;
        protected SqlCommand cmd;
        protected SqlDataAdapter da;
        DataSet dsResult;
        public int cmdTimeOutSec;
        public void ConnectionInit(string ConnStr)
        {
            con = new SqlConnection(ConnStr);
            cmd = new SqlCommand();
            da = new SqlDataAdapter();
            cmd.Connection = con;
            SQL = string.Empty;
            dsResult = new DataSet();
            cmdTimeOutSec = 300;
        }
    }
}

using CRudApplicationWithMysql.Command_Utility;
using CRudApplicationWithMysql.CommonLayer.Model;
using MySqlConnector;

namespace CRudApplicationWithMysql.RepositoryLayer
{
    public class CrudApplicationRL : ICrudApplicationRL
    {
        public readonly IConfiguration _configuration;
        public readonly MySqlConnection _mySqlConnection;
        public CrudApplicationRL(IConfiguration configuration) { 

            _configuration = configuration;
            _mySqlConnection = new MySqlConnection(_configuration["ConnectionStrings:MysqlDBString"]);
        
        }
        public async Task<AddinformationResponse> Addinformation(AddinformationRequest request)
        {
            AddinformationResponse response = new AddinformationResponse();

            response.IsSuccess = true;
            response.Message = "Sucess";
            try
            {
                if(_mySqlConnection.State != System.Data.ConnectionState.Open)
                {
                    await _mySqlConnection.OpenAsync();
                }

                using (MySqlCommand sqlCommand = new MySqlCommand(SqlQueries.Addinformation, _mySqlConnection))
                {
                    sqlCommand.CommandType = System.Data.CommandType.Text;
                    sqlCommand.CommandTimeout = 180;
                    sqlCommand.Parameters.AddWithValue(parameterName: "@UserName", request.UserName);
                    sqlCommand.Parameters.AddWithValue(parameterName: "@EmailID", request.EmailId);
                    sqlCommand.Parameters.AddWithValue(parameterName: "@MobileNumber", request.MobileNumber);
                    sqlCommand.Parameters.AddWithValue(parameterName: "@salary", request.salary);
                    sqlCommand.Parameters.AddWithValue(parameterName: "@Gender", request.Gender);
                    int Status = await sqlCommand.ExecuteNonQueryAsync();
                    if (Status <= 0)
                    {
                        response.IsSuccess = false;
                        response.Message = "Query Not Executed";
                        return response;
                    }


                }

            }catch (Exception ex) 
                {
                    response.IsSuccess=false;
                    response.Message = ex.Message;
                }
            finally
            {
                await _mySqlConnection.CloseAsync();
                await _mySqlConnection.DisposeAsync();
            }
            return response;
        }
    }
}

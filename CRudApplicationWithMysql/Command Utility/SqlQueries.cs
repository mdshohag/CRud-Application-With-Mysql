using Microsoft.Extensions.Configuration;
namespace CRudApplicationWithMysql.Command_Utility
{
    public class SqlQueries
    {
        public static IConfiguration _configuration = new ConfigurationBuilder().AddXmlFile(path: "SqlQueries.xml", optional:true, reloadOnChange:true).Build();

        public static string? Addinformation
        {
            get { return _configuration["Addinformation"]; }
        }

    }
}

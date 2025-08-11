using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CRudApplicationWithMysql.CommonLayer.Model
{
    public class AddinformationRequest
    {
        public required string UserName { get; set; }
        public required string EmailId { get; set; }
        public required string MobileNumber { get; set; }
        public int salary { get; set; }
        public required string Gender { get; set; }
    }

    public class AddinformationResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
    }

}

using CRudApplicationWithMysql.RepositoryLayer;

namespace CRudApplicationWithMysql.ServiceLayer;

using CRudApplicationWithMysql.CommonLayer.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

    public class CrudApplicationSL : ICRudApplicationSL
{
    public readonly ICrudApplicationRL _cRudApplicationRL;

    public readonly string EmailRegex = @"^[0-9a-zA-Z]+([._+-][0-9a-zA-Z]+)*@[0-9a-zA-Z]+.[a-zA-Z]{2,4}([.][a-zA-Z]{2,3})?$";
    public readonly string MobileRegex = @"([1-9]{1}[0-9]{9})$";
    public readonly string GenderRegex = @"^(?:m|male|f|female)$";

    public CrudApplicationSL(ICrudApplicationRL crudApplicationRL)
    {
        _cRudApplicationRL = crudApplicationRL;
    }

    public async Task<AddinformationResponse> Addinformation(AddinformationRequest request)
    {
        AddinformationResponse response = new AddinformationResponse();

        if (String.IsNullOrEmpty(request.UserName))
            {
            response.IsSuccess = false;
            response.Message = "UserName Can't Null Or Empty";
            return response;

        }

        if (String.IsNullOrEmpty(request.EmailId))
        {
            response.IsSuccess = false;
            response.Message = "Email ID Can't Null Or Empty";
            return response;

        }
        if (String.IsNullOrEmpty(request.MobileNumber))
        {
            response.IsSuccess = false;
            response.Message = "MobileNumber Can't Null Or Empty";
            return response;

        }

        if (request.salary<=0)
        {
            response.IsSuccess = false;
            response.Message = "Salary Can't Less Than 0";
            return response;

        }
        if (String.IsNullOrEmpty(request.Gender))
        {
            response.IsSuccess = false;
            response.Message = "Gender Can't Null Or Empty";
            return response;
        }


        return await _cRudApplicationRL.Addinformation(request);
    }
}


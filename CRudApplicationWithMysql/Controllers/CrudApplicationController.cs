using System;
using CRudApplicationWithMysql.ServiceLayer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CRudApplicationWithMysql.CommonLayer.Model;


namespace CRudApplicationWithMysql.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CrudApplicationController : ControllerBase
    {
        public readonly ICRudApplicationSL _cRudApplicationSL;

        public CrudApplicationController(ICRudApplicationSL cRudApplicationSL)
        {
            _cRudApplicationSL = cRudApplicationSL;
        }

        [HttpPost]

        public async Task<IActionResult> Addinformation(AddinformationRequest request)
        {

            AddinformationResponse response = new AddinformationResponse();


            try
            { 
                response = await _cRudApplicationSL.Addinformation(request);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message;
                Console.WriteLine(ex);
            }
            return Ok(response);
        }
    }
}

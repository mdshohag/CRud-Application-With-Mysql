using CRudApplicationWithMysql.CommonLayer.Model;

namespace CRudApplicationWithMysql.ServiceLayer
{
    public interface ICRudApplicationSL
    {
        public Task<AddinformationResponse> Addinformation(AddinformationRequest request);
    }
}
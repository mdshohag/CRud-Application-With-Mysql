using CRudApplicationWithMysql.CommonLayer.Model;

namespace CRudApplicationWithMysql.RepositoryLayer
{
    public interface ICrudApplicationRL
    {
        public Task<AddinformationResponse> Addinformation(AddinformationRequest request);
    }
}

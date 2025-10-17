using consumindo_api_cep.Models;

namespace consumindo_api_cep.Services.CepServices
{
    public interface ICepInterface
    {
        Task<CepModels> BuscarCep(string cep);
    }
}

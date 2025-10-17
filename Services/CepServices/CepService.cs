using consumindo_api_cep.Models;
using System.Threading.Tasks;

namespace consumindo_api_cep.Services.CepServices
{
    public class CepService : ICepInterface
    {
        public async Task<CepModels> BuscarCep(string cep)
        {
            var client = new HttpClient();

            var response = await client.GetAsync($"https://viacep.com.br/ws/{cep.Replace("-", "")}/json/");
            if (!response.IsSuccessStatusCode)
                return null!;

            var informacoesCep = await response.Content.ReadFromJsonAsync<CepModels>();
            if (informacoesCep == null)
                return null!;

            return informacoesCep;
        }
    }
}

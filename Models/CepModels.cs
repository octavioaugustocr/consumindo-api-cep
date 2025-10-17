namespace consumindo_api_cep.Models
{
    public class CepModels
    {
        public string? Cep {  get; set; }
        public string? Logradouro { get; set; }
        public string? Complemento { get; set; }
        public string? Unidade { get; set; }
        public string? Bairro { get; set; }
        public string? Localidade { get; set; }
        public string? Uf {  get; set; }
        public string? Estado { get; set; }
        public string? Regiao { get; set; }
        public int Ibge { get; set; }
        public string? Gia { get; set; }
        public int Ddd { get; set; }
        public int Siafi { get; set; }
    }
}

namespace Teste_Cadastro_Associados_MVC.Models
{
    public class Empresa
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Cnpj { get; set; }
        public List<Associado> Associados { get; set; }
    }
}

namespace GestãoWeb.Models
{
    public class Aluno : Base
    {
        public string? Nome { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public decimal Notas { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace CadastroLivrosAPI.Application.Requests
{
    public class LivroRequest
    {
        [Required(ErrorMessage = "O título é obrigatório.")]
        [StringLength(100, ErrorMessage = "O título não pode exceder 100 caracteres.")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "A data de publicação é obrigatória.")]
        public DateTime DataPublicacao { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "O valor deve ser positivo.")]
        public decimal Valor { get; set; }

        [Required(ErrorMessage = "A forma de compra é obrigatória.")]
        public string FormaCompra { get; set; }
    }
}

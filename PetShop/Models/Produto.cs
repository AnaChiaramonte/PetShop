using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetShop.Models
{
    public class Produto
    {
        public int ProdutoId { get; set; }

        [Required(ErrorMessage = "O nome do produto é obrigatório.")]
        [StringLength(100)]
        [Display(Name = "Nome do Produto")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "A marca do produto é obrigatório.")]
        [StringLength(100)]
        [Display(Name = "Marca")]
        public string Marca { get; set; }

        [Required(ErrorMessage = "A categoria do produto é obrigatório.")]
        [StringLength(100)]
        [Display(Name = "Categoria")]
        public string Categoria { get; set; }

        [StringLength(100)]
        [Display(Name = "Animal")]
        public string? Animal { get; set; }

        [StringLength(100)]
        public string? Porte { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "A idade não pode ser negativa")]//não deixa colocar numero negativo
        [Display(Name = "Idade(Meses)")]
        public int Idade { get; set; }

        [Display(Name = "Variações")]
        [DataType(DataType.MultilineText)]//aceita mais de uma linha
        public string? Variacao { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "O Estoque Mínimo não pode ser negativo")]
        [Display(Name = "estoque Atual")]
        public int EstoqueAtual { get; set; }
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "O Estoque Mínimo não pode ser negativo")]
        [Display(Name = "estoque Mínimo")]
        public int EstoqueMinimo { get; set; }
        [Required]
        [Display(Name = "Preço de custo")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecoCusto { get; set; }

        [Required]
        [Display(Name = "Preço de Venda")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecoVenda { get; set; }
    }
}

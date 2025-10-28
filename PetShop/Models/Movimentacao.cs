using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetShop.Models
{
    public class Movimentacao
    {
        public int MovimentacaoId { get; set; }

        //Relacionamento com o produto
        [Required(ErrorMessage = "O campo produto é obrigatório")]
        [Display(Name = "Produto")]
        public int ProdutoId { get; set; }
        public Produto? Produto { get; set; }

        //Relacionamento com a tabela de usuarios(Identity Framework)

        public string? UsuarioId { get; set; }
        public IdentityUser? Usuario { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Digite uma quantidade valida")]
        public int Quantidade { get; set; }
        [Required]
        [AllowedValues("E", "S", ErrorMessage = "Selecione o tipo de movimentação entre Entrada ou saída")]
        [Display(Name = "Tipo de Movimentação")]
        public string? Tipo { get; set; }//Tipo de movimentação(Entrada ou saída)

        [Display(Name = "Valor Total")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal ValorTotal { get; set; }
        //Saída => PrecoVenda * Quantidade
        //Entrada => PrecoCusto * Quantidade
    }
}

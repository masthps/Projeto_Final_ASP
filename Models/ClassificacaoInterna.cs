using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LocacaoMidias.Models;

public class ClassificacaoInterna
{
    public int Id { get; set; }

    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [StringLength(45, ErrorMessage = "A descrição deve ter no máximo 45 caracteres.")]
    [Display(Name = "Descrição")]
    public string Descricao { get; set; } = string.Empty;

    [Required(ErrorMessage = "O valor do aluguel é obrigatório.")]
    [Range(0.01, 9999999999999.99, ErrorMessage = "O valor do aluguel deve ser maior que zero.")]
    [Display(Name = "Valor do Aluguel")]
    public decimal ValorAluguel { get; set; }

    [ValidateNever]
    public ICollection<Midia> Midias { get; set; } = new List<Midia>();
}

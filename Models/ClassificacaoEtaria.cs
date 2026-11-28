using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LocacaoMidias.Models;

public class ClassificacaoEtaria : IDescricaoEntity
{
    public int Id { get; set; }

    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [StringLength(45, ErrorMessage = "A descrição deve ter no máximo 45 caracteres.")]
    [Display(Name = "Descrição")]
    public string Descricao { get; set; } = string.Empty;

    [ValidateNever]
    public ICollection<Midia> Midias { get; set; } = new List<Midia>();
}

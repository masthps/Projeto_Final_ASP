using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LocacaoMidias.Models;

public class Estado
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome do estado é obrigatório.")]
    [StringLength(30, ErrorMessage = "O nome do estado deve ter no máximo 30 caracteres.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "A sigla é obrigatória.")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "A sigla deve ter exatamente 2 caracteres.")]
    [Display(Name = "Sigla")]
    public string Sigla { get; set; } = string.Empty;

    [ValidateNever]
    public ICollection<Cidade> Cidades { get; set; } = new List<Cidade>();
}

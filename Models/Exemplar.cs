using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LocacaoMidias.Models;

public class Exemplar
{
    [Key]
    [Display(Name = "Código Interno")]
    public int CodigoInterno { get; set; }

    [Display(Name = "Disponível")]
    public bool Disponivel { get; set; } = true;

    [Range(1, int.MaxValue, ErrorMessage = "Selecione uma mídia.")]
    [Display(Name = "Mídia")]
    public int MidiaId { get; set; }

    [ValidateNever]
    public Midia? Midia { get; set; }

    [ValidateNever]
    public ICollection<ItemLocacao> ItensLocacao { get; set; } = new List<ItemLocacao>();
}

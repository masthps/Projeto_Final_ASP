using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LocacaoMidias.Models.ViewModels;

public class NovaLocacaoViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Selecione um cliente.")]
    [Display(Name = "Cliente")]
    public int ClienteId { get; set; }

    [Required(ErrorMessage = "A data de início é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de Início")]
    public DateTime DataInicio { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "A data de devolução é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de Devolução (Fim)")]
    public DateTime DataFim { get; set; } = DateTime.Today.AddDays(3);

    [Display(Name = "Exemplares")]
    public List<int> ExemplaresSelecionados { get; set; } = new();

    [ValidateNever]
    public List<Cliente> Clientes { get; set; } = new();

    [ValidateNever]
    public List<Exemplar> ExemplaresDisponiveis { get; set; } = new();
}

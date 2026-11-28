using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LocacaoMidias.Models;

public class Locacao
{
    public int Id { get; set; }

    [Required(ErrorMessage = "A data de início é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de Início")]
    public DateTime DataInicio { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "A data de fim é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de Fim")]
    public DateTime DataFim { get; set; } = DateTime.Today.AddDays(3);

    [Display(Name = "Cancelada")]
    public bool Cancelada { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione um cliente.")]
    [Display(Name = "Cliente")]
    public int ClienteId { get; set; }

    [ValidateNever]
    public Cliente? Cliente { get; set; }

    [ValidateNever]
    public ICollection<ItemLocacao> Itens { get; set; } = new List<ItemLocacao>();

    /// <summary>
    /// Não persistido: preenchido pelo <c>LocacaoService</c>. Indica que todos os exemplares
    /// desta locação já foram devolvidos (o banco só guarda "cancelada").
    /// </summary>
    [NotMapped]
    [ValidateNever]
    public bool Devolvida { get; set; }

    [NotMapped]
    [ValidateNever]
    public string Status => Cancelada ? "Cancelada" : Devolvida ? "Devolvida" : "Ativa";
}

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LocacaoMidias.Models;

public class Cidade
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome da cidade é obrigatório.")]
    [StringLength(30, ErrorMessage = "O nome da cidade deve ter no máximo 30 caracteres.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Selecione um estado.")]
    [Display(Name = "Estado")]
    public int EstadoId { get; set; }

    [ValidateNever]
    public Estado? Estado { get; set; }

    [ValidateNever]
    public ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();
}

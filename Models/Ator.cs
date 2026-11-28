using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LocacaoMidias.Models;

public class Ator
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome do ator é obrigatório.")]
    [StringLength(45, ErrorMessage = "O nome deve ter no máximo 45 caracteres.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O sobrenome do ator é obrigatório.")]
    [StringLength(45, ErrorMessage = "O sobrenome deve ter no máximo 45 caracteres.")]
    [Display(Name = "Sobrenome")]
    public string Sobrenome { get; set; } = string.Empty;

    [Required(ErrorMessage = "A data de estreia é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de Estreia")]
    public DateTime DataEstreia { get; set; } = DateTime.Today;

    [ValidateNever]
    public ICollection<Midia> MidiasComoPrincipal { get; set; } = new List<Midia>();

    [ValidateNever]
    public ICollection<Midia> MidiasComoCoadjuvante { get; set; } = new List<Midia>();
}

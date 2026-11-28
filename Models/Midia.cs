using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LocacaoMidias.Models;

public class Midia
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(100, ErrorMessage = "O título deve ter no máximo 100 caracteres.")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "O ano de lançamento é obrigatório.")]
    [Range(1888, 2100, ErrorMessage = "Informe um ano de lançamento válido (entre 1888 e 2100).")]
    [Display(Name = "Ano de Lançamento")]
    public int AnoLancamento { get; set; }

    [Required(ErrorMessage = "O código de barras é obrigatório.")]
    [StringLength(13, ErrorMessage = "O código de barras deve ter no máximo 13 caracteres.")]
    [Display(Name = "Código de Barras")]
    public string CodigoBarras { get; set; } = string.Empty;

    [Required(ErrorMessage = "A duração é obrigatória.")]
    [Range(1, int.MaxValue, ErrorMessage = "A duração deve ser de pelo menos 1 minuto.")]
    [Display(Name = "Duração (minutos)")]
    public int DuracaoEmMinutos { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione o ator principal.")]
    [Display(Name = "Ator Principal")]
    public int AtorPrincipalId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione o ator coadjuvante.")]
    [Display(Name = "Ator Coadjuvante")]
    public int AtorCoadjuvanteId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione o gênero.")]
    [Display(Name = "Gênero")]
    public int GeneroId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione a classificação etária.")]
    [Display(Name = "Classificação Etária")]
    public int ClassificacaoEtariaId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione o tipo.")]
    [Display(Name = "Tipo")]
    public int TipoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione a classificação interna.")]
    [Display(Name = "Classificação Interna")]
    public int ClassificacaoInternaId { get; set; }

    [ValidateNever]
    public Ator? AtorPrincipal { get; set; }

    [ValidateNever]
    public Ator? AtorCoadjuvante { get; set; }

    [ValidateNever]
    public Genero? Genero { get; set; }

    [ValidateNever]
    public ClassificacaoEtaria? ClassificacaoEtaria { get; set; }

    [ValidateNever]
    public Tipo? Tipo { get; set; }

    [ValidateNever]
    public ClassificacaoInterna? ClassificacaoInterna { get; set; }

    [ValidateNever]
    public ICollection<Exemplar> Exemplares { get; set; } = new List<Exemplar>();
}

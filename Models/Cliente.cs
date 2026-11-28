using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LocacaoMidias.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(45, ErrorMessage = "O nome deve ter no máximo 45 caracteres.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O sobrenome é obrigatório.")]
    [StringLength(45, ErrorMessage = "O sobrenome deve ter no máximo 45 caracteres.")]
    [Display(Name = "Sobrenome")]
    public string Sobrenome { get; set; } = string.Empty;

    [Required(ErrorMessage = "A data de nascimento é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de Nascimento")]
    public DateTime DataNascimento { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "O CPF é obrigatório.")]
    [StringLength(14, ErrorMessage = "O CPF deve ter no máximo 14 caracteres.")]
    [RegularExpression(@"^\d{3}\.\d{3}\.\d{3}-\d{2}$", ErrorMessage = "Informe o CPF no formato 999.999.999-99.")]
    [Display(Name = "CPF")]
    public string Cpf { get; set; } = string.Empty;

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [StringLength(60, ErrorMessage = "O e-mail deve ter no máximo 60 caracteres.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "O logradouro é obrigatório.")]
    [StringLength(50, ErrorMessage = "O logradouro deve ter no máximo 50 caracteres.")]
    [Display(Name = "Logradouro")]
    public string Logradouro { get; set; } = string.Empty;

    [Required(ErrorMessage = "O número é obrigatório.")]
    [StringLength(6, ErrorMessage = "O número deve ter no máximo 6 caracteres.")]
    [Display(Name = "Número")]
    public string Numero { get; set; } = string.Empty;

    [Required(ErrorMessage = "O bairro é obrigatório.")]
    [StringLength(30, ErrorMessage = "O bairro deve ter no máximo 30 caracteres.")]
    [Display(Name = "Bairro")]
    public string Bairro { get; set; } = string.Empty;

    [Required(ErrorMessage = "O CEP é obrigatório.")]
    [StringLength(9, ErrorMessage = "O CEP deve ter no máximo 9 caracteres.")]
    [RegularExpression(@"^\d{5}-\d{3}$", ErrorMessage = "Informe o CEP no formato 99999-999.")]
    [Display(Name = "CEP")]
    public string Cep { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Selecione uma cidade.")]
    [Display(Name = "Cidade")]
    public int CidadeId { get; set; }

    [ValidateNever]
    public Cidade? Cidade { get; set; }

    [ValidateNever]
    public ICollection<Locacao> Locacoes { get; set; } = new List<Locacao>();
}

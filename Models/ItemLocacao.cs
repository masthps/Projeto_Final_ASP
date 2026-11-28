using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LocacaoMidias.Models;

public class ItemLocacao
{
    public int LocacaoId { get; set; }

    public int ExemplarCodigoInterno { get; set; }

    public decimal Valor { get; set; }

    [ValidateNever]
    public Locacao? Locacao { get; set; }

    [ValidateNever]
    public Exemplar? Exemplar { get; set; }
}

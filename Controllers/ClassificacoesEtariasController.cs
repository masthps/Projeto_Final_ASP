using LocacaoMidias.Data;
using LocacaoMidias.Infrastructure;
using LocacaoMidias.Models;

namespace LocacaoMidias.Controllers;

public class ClassificacoesEtariasController : LookupControllerBase<ClassificacaoEtaria>
{
    public ClassificacoesEtariasController(LocacaoMidiasContext context) : base(context) { }

    protected override string NomeEntidadeSingular => "Classificação Etária";
}

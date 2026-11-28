using LocacaoMidias.Data;
using LocacaoMidias.Infrastructure;
using LocacaoMidias.Models;

namespace LocacaoMidias.Controllers;

public class TiposController : LookupControllerBase<Tipo>
{
    public TiposController(LocacaoMidiasContext context) : base(context) { }

    protected override string NomeEntidadeSingular => "Tipo";
}

using LocacaoMidias.Data;
using LocacaoMidias.Infrastructure;
using LocacaoMidias.Models;

namespace LocacaoMidias.Controllers;

public class GenerosController : LookupControllerBase<Genero>
{
    public GenerosController(LocacaoMidiasContext context) : base(context) { }

    protected override string NomeEntidadeSingular => "Gênero";
}

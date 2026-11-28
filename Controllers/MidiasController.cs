using LocacaoMidias.Data;
using LocacaoMidias.Infrastructure;
using LocacaoMidias.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LocacaoMidias.Controllers;

public class MidiasController : Controller
{
    private readonly LocacaoMidiasContext _context;

    public MidiasController(LocacaoMidiasContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var midias = await _context.Midias
            .AsNoTracking()
            .Include(m => m.AtorPrincipal)
            .Include(m => m.AtorCoadjuvante)
            .Include(m => m.Genero)
            .Include(m => m.ClassificacaoEtaria)
            .Include(m => m.Tipo)
            .Include(m => m.ClassificacaoInterna)
            .OrderBy(m => m.Titulo)
            .ToListAsync();

        return View(midias);
    }

    public async Task<IActionResult> Create()
    {
        await CarregarCombosAsync();
        return View(new Midia());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Midia midia)
    {
        NormalizarCampos(midia);
        await ValidarMidiaAsync(midia, ignoreId: null);

        if (!ModelState.IsValid)
        {
            await CarregarCombosAsync(midia);
            return View(midia);
        }

        try
        {
            _context.Midias.Add(midia);
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Mídia cadastrada com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex) when (DbExceptionHelper.IsUniqueViolation(ex))
        {
            ModelState.AddModelError(nameof(Midia.CodigoBarras), "Já existe uma mídia cadastrada com este código de barras.");
            await CarregarCombosAsync(midia);
            return View(midia);
        }
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var midia = await _context.Midias.FindAsync(id.Value);
        if (midia is null)
        {
            return NotFound();
        }

        await CarregarCombosAsync(midia);
        return View(midia);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Midia model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        NormalizarCampos(model);
        await ValidarMidiaAsync(model, ignoreId: id);

        if (!ModelState.IsValid)
        {
            await CarregarCombosAsync(model);
            return View(model);
        }

        var midia = await _context.Midias.FindAsync(id);
        if (midia is null)
        {
            return NotFound();
        }

        midia.Titulo = model.Titulo;
        midia.AnoLancamento = model.AnoLancamento;
        midia.CodigoBarras = model.CodigoBarras;
        midia.DuracaoEmMinutos = model.DuracaoEmMinutos;
        midia.AtorPrincipalId = model.AtorPrincipalId;
        midia.AtorCoadjuvanteId = model.AtorCoadjuvanteId;
        midia.GeneroId = model.GeneroId;
        midia.ClassificacaoEtariaId = model.ClassificacaoEtariaId;
        midia.TipoId = model.TipoId;
        midia.ClassificacaoInternaId = model.ClassificacaoInternaId;

        try
        {
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Mídia alterada com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex) when (DbExceptionHelper.IsUniqueViolation(ex))
        {
            ModelState.AddModelError(nameof(Midia.CodigoBarras), "Já existe uma mídia cadastrada com este código de barras.");
            await CarregarCombosAsync(model);
            return View(model);
        }
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var midia = await _context.Midias
            .AsNoTracking()
            .Include(m => m.AtorPrincipal)
            .Include(m => m.AtorCoadjuvante)
            .Include(m => m.Genero)
            .Include(m => m.ClassificacaoEtaria)
            .Include(m => m.Tipo)
            .Include(m => m.ClassificacaoInterna)
            .FirstOrDefaultAsync(m => m.Id == id.Value);

        if (midia is null)
        {
            return NotFound();
        }

        return View(midia);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var midia = await _context.Midias.FindAsync(id);
        if (midia is null)
        {
            return NotFound();
        }

        try
        {
            _context.Midias.Remove(midia);
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Mídia excluída com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex) when (DbExceptionHelper.IsForeignKeyViolation(ex))
        {
            TempData["Erro"] = DbExceptionHelper.MensagemReferenciaAoExcluir;
            return RedirectToAction(nameof(Delete), new { id });
        }
    }

    private static void NormalizarCampos(Midia midia)
    {
        midia.Titulo = midia.Titulo.Trim();
        midia.CodigoBarras = midia.CodigoBarras.Trim();
    }

    private async Task ValidarMidiaAsync(Midia midia, int? ignoreId)
    {
        var codigoDuplicado = await _context.Midias
            .AnyAsync(m => m.CodigoBarras == midia.CodigoBarras && (!ignoreId.HasValue || m.Id != ignoreId.Value));

        if (codigoDuplicado)
        {
            ModelState.AddModelError(nameof(Midia.CodigoBarras), "Já existe uma mídia cadastrada com este código de barras.");
        }

        if (!await _context.Atores.AnyAsync(a => a.Id == midia.AtorPrincipalId))
        {
            ModelState.AddModelError(nameof(Midia.AtorPrincipalId), "Ator principal não encontrado.");
        }

        if (!await _context.Atores.AnyAsync(a => a.Id == midia.AtorCoadjuvanteId))
        {
            ModelState.AddModelError(nameof(Midia.AtorCoadjuvanteId), "Ator coadjuvante não encontrado.");
        }

        if (!await _context.Generos.AnyAsync(g => g.Id == midia.GeneroId))
        {
            ModelState.AddModelError(nameof(Midia.GeneroId), "Gênero não encontrado.");
        }

        if (!await _context.ClassificacoesEtarias.AnyAsync(ce => ce.Id == midia.ClassificacaoEtariaId))
        {
            ModelState.AddModelError(nameof(Midia.ClassificacaoEtariaId), "Classificação etária não encontrada.");
        }

        if (!await _context.Tipos.AnyAsync(t => t.Id == midia.TipoId))
        {
            ModelState.AddModelError(nameof(Midia.TipoId), "Tipo não encontrado.");
        }

        if (!await _context.ClassificacoesInternas.AnyAsync(ci => ci.Id == midia.ClassificacaoInternaId))
        {
            ModelState.AddModelError(nameof(Midia.ClassificacaoInternaId), "Classificação interna não encontrada.");
        }
    }

    private async Task CarregarCombosAsync(Midia? midia = null)
    {
        var atores = await _context.Atores
            .AsNoTracking()
            .OrderBy(a => a.Nome)
            .ThenBy(a => a.Sobrenome)
            .Select(a => new { a.Id, NomeCompleto = $"{a.Nome} {a.Sobrenome}" })
            .ToListAsync();

        var generos = await _context.Generos
            .AsNoTracking()
            .OrderBy(g => g.Descricao)
            .ToListAsync();

        var classificacoesEtarias = await _context.ClassificacoesEtarias
            .AsNoTracking()
            .OrderBy(ce => ce.Descricao)
            .ToListAsync();

        var tipos = await _context.Tipos
            .AsNoTracking()
            .OrderBy(t => t.Descricao)
            .ToListAsync();

        var classificacoesInternas = await _context.ClassificacoesInternas
            .AsNoTracking()
            .OrderBy(ci => ci.Descricao)
            .Select(ci => new { ci.Id, Texto = $"{ci.Descricao} ({ci.ValorAluguel:C})" })
            .ToListAsync();

        ViewBag.AtoresPrincipais = new SelectList(atores, "Id", "NomeCompleto", midia?.AtorPrincipalId);
        ViewBag.AtoresCoadjuvantes = new SelectList(atores, "Id", "NomeCompleto", midia?.AtorCoadjuvanteId);
        ViewBag.Generos = new SelectList(generos, "Id", "Descricao", midia?.GeneroId);
        ViewBag.ClassificacoesEtarias = new SelectList(classificacoesEtarias, "Id", "Descricao", midia?.ClassificacaoEtariaId);
        ViewBag.Tipos = new SelectList(tipos, "Id", "Descricao", midia?.TipoId);
        ViewBag.ClassificacoesInternas = new SelectList(classificacoesInternas, "Id", "Texto", midia?.ClassificacaoInternaId);
    }
}

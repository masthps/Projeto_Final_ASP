using LocacaoMidias.Data;
using LocacaoMidias.Infrastructure;
using LocacaoMidias.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LocacaoMidias.Controllers;

public class ExemplaresController : Controller
{
    private readonly LocacaoMidiasContext _context;

    public ExemplaresController(LocacaoMidiasContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var exemplares = await _context.Exemplares
            .AsNoTracking()
            .Include(e => e.Midia)
                .ThenInclude(m => m!.Tipo)
            .OrderBy(e => e.CodigoInterno)
            .ToListAsync();

        return View(exemplares);
    }

    public async Task<IActionResult> Create()
    {
        await CarregarMidiasAsync();
        return View(new Exemplar { Disponivel = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Exemplar exemplar)
    {
        if (!await _context.Midias.AnyAsync(m => m.Id == exemplar.MidiaId))
        {
            ModelState.AddModelError(nameof(Exemplar.MidiaId), "Mídia selecionada não encontrada.");
        }

        if (!ModelState.IsValid)
        {
            await CarregarMidiasAsync(exemplar.MidiaId);
            return View(exemplar);
        }

        _context.Exemplares.Add(exemplar);
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Exemplar cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var exemplar = await _context.Exemplares.FindAsync(id.Value);
        if (exemplar is null)
        {
            return NotFound();
        }

        await CarregarMidiasAsync(exemplar.MidiaId);
        return View(exemplar);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Exemplar model)
    {
        if (id != model.CodigoInterno)
        {
            return NotFound();
        }

        if (!await _context.Midias.AnyAsync(m => m.Id == model.MidiaId))
        {
            ModelState.AddModelError(nameof(Exemplar.MidiaId), "Mídia selecionada não encontrada.");
        }

        if (!ModelState.IsValid)
        {
            await CarregarMidiasAsync(model.MidiaId);
            return View(model);
        }

        var exemplar = await _context.Exemplares.FindAsync(id);
        if (exemplar is null)
        {
            return NotFound();
        }

        exemplar.MidiaId = model.MidiaId;
        exemplar.Disponivel = model.Disponivel;

        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Exemplar alterado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var exemplar = await _context.Exemplares
            .AsNoTracking()
            .Include(e => e.Midia)
                .ThenInclude(m => m!.Tipo)
            .FirstOrDefaultAsync(e => e.CodigoInterno == id.Value);

        if (exemplar is null)
        {
            return NotFound();
        }

        return View(exemplar);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var exemplar = await _context.Exemplares.FindAsync(id);
        if (exemplar is null)
        {
            return NotFound();
        }

        try
        {
            _context.Exemplares.Remove(exemplar);
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Exemplar excluído com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex) when (DbExceptionHelper.IsForeignKeyViolation(ex))
        {
            TempData["Erro"] = DbExceptionHelper.MensagemReferenciaAoExcluir;
            return RedirectToAction(nameof(Delete), new { id });
        }
    }

    private async Task CarregarMidiasAsync(int? selecionada = null)
    {
        var midias = await _context.Midias
            .AsNoTracking()
            .Include(m => m.Tipo)
            .OrderBy(m => m.Titulo)
            .Select(m => new { m.Id, Descricao = $"{m.Titulo} ({m.Tipo!.Descricao})" })
            .ToListAsync();

        ViewBag.Midias = new SelectList(midias, "Id", "Descricao", selecionada);
    }
}

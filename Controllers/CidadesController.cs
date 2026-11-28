using LocacaoMidias.Data;
using LocacaoMidias.Infrastructure;
using LocacaoMidias.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LocacaoMidias.Controllers;

public class CidadesController : Controller
{
    private readonly LocacaoMidiasContext _context;

    public CidadesController(LocacaoMidiasContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var cidades = await _context.Cidades
            .AsNoTracking()
            .Include(c => c.Estado)
            .OrderBy(c => c.Nome)
            .ToListAsync();

        return View(cidades);
    }

    public async Task<IActionResult> Create()
    {
        await CarregarEstadosAsync();
        return View(new Cidade());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Cidade cidade)
    {
        cidade.Nome = cidade.Nome.Trim();

        if (!await _context.Estados.AnyAsync(e => e.Id == cidade.EstadoId))
        {
            ModelState.AddModelError(nameof(Cidade.EstadoId), "Estado selecionado não encontrado.");
        }

        if (!ModelState.IsValid)
        {
            await CarregarEstadosAsync(cidade.EstadoId);
            return View(cidade);
        }

        _context.Cidades.Add(cidade);
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Cidade cadastrada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var cidade = await _context.Cidades.FindAsync(id.Value);
        if (cidade is null)
        {
            return NotFound();
        }

        await CarregarEstadosAsync(cidade.EstadoId);
        return View(cidade);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Cidade model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        model.Nome = model.Nome.Trim();

        if (!await _context.Estados.AnyAsync(e => e.Id == model.EstadoId))
        {
            ModelState.AddModelError(nameof(Cidade.EstadoId), "Estado selecionado não encontrado.");
        }

        if (!ModelState.IsValid)
        {
            await CarregarEstadosAsync(model.EstadoId);
            return View(model);
        }

        var cidade = await _context.Cidades.FindAsync(id);
        if (cidade is null)
        {
            return NotFound();
        }

        cidade.Nome = model.Nome;
        cidade.EstadoId = model.EstadoId;

        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Cidade alterada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var cidade = await _context.Cidades
            .AsNoTracking()
            .Include(c => c.Estado)
            .FirstOrDefaultAsync(c => c.Id == id.Value);

        if (cidade is null)
        {
            return NotFound();
        }

        return View(cidade);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cidade = await _context.Cidades.FindAsync(id);
        if (cidade is null)
        {
            return NotFound();
        }

        try
        {
            _context.Cidades.Remove(cidade);
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Cidade excluída com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex) when (DbExceptionHelper.IsForeignKeyViolation(ex))
        {
            TempData["Erro"] = DbExceptionHelper.MensagemReferenciaAoExcluir;
            return RedirectToAction(nameof(Delete), new { id });
        }
    }

    private async Task CarregarEstadosAsync(int? selecionado = null)
    {
        var estados = await _context.Estados
            .AsNoTracking()
            .OrderBy(e => e.Nome)
            .Select(e => new { e.Id, Descricao = $"{e.Nome} ({e.Sigla})" })
            .ToListAsync();

        ViewBag.Estados = new SelectList(estados, "Id", "Descricao", selecionado);
    }
}

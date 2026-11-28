using LocacaoMidias.Data;
using LocacaoMidias.Infrastructure;
using LocacaoMidias.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LocacaoMidias.Controllers;

public class EstadosController : Controller
{
    private readonly LocacaoMidiasContext _context;

    public EstadosController(LocacaoMidiasContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var estados = await _context.Estados
            .AsNoTracking()
            .OrderBy(e => e.Nome)
            .ToListAsync();

        return View(estados);
    }

    public IActionResult Create()
    {
        return View(new Estado());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Estado estado)
    {
        estado.Nome = estado.Nome.Trim();
        estado.Sigla = estado.Sigla.Trim().ToUpperInvariant();

        if (await _context.Estados.AnyAsync(e => e.Sigla == estado.Sigla))
        {
            ModelState.AddModelError(nameof(Estado.Sigla), "Já existe um estado cadastrado com esta sigla.");
        }

        if (!ModelState.IsValid)
        {
            return View(estado);
        }

        try
        {
            _context.Estados.Add(estado);
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Estado cadastrado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex) when (DbExceptionHelper.IsUniqueViolation(ex))
        {
            ModelState.AddModelError(nameof(Estado.Sigla), "Já existe um estado cadastrado com esta sigla.");
            return View(estado);
        }
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var estado = await _context.Estados.FindAsync(id.Value);
        if (estado is null)
        {
            return NotFound();
        }

        return View(estado);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Estado model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        model.Nome = model.Nome.Trim();
        model.Sigla = model.Sigla.Trim().ToUpperInvariant();

        if (await _context.Estados.AnyAsync(e => e.Sigla == model.Sigla && e.Id != id))
        {
            ModelState.AddModelError(nameof(Estado.Sigla), "Já existe um estado cadastrado com esta sigla.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var estado = await _context.Estados.FindAsync(id);
        if (estado is null)
        {
            return NotFound();
        }

        estado.Nome = model.Nome;
        estado.Sigla = model.Sigla;

        try
        {
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Estado alterado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex) when (DbExceptionHelper.IsUniqueViolation(ex))
        {
            ModelState.AddModelError(nameof(Estado.Sigla), "Já existe um estado cadastrado com esta sigla.");
            return View(model);
        }
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var estado = await _context.Estados
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id.Value);

        if (estado is null)
        {
            return NotFound();
        }

        return View(estado);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var estado = await _context.Estados.FindAsync(id);
        if (estado is null)
        {
            return NotFound();
        }

        try
        {
            _context.Estados.Remove(estado);
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Estado excluído com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex) when (DbExceptionHelper.IsForeignKeyViolation(ex))
        {
            TempData["Erro"] = DbExceptionHelper.MensagemReferenciaAoExcluir;
            return RedirectToAction(nameof(Delete), new { id });
        }
    }
}

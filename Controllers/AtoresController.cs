using LocacaoMidias.Data;
using LocacaoMidias.Infrastructure;
using LocacaoMidias.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LocacaoMidias.Controllers;

public class AtoresController : Controller
{
    private readonly LocacaoMidiasContext _context;

    public AtoresController(LocacaoMidiasContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var atores = await _context.Atores
            .AsNoTracking()
            .OrderBy(a => a.Nome)
            .ThenBy(a => a.Sobrenome)
            .ToListAsync();

        return View(atores);
    }

    public IActionResult Create()
    {
        return View(new Ator());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Ator ator)
    {
        ator.Nome = ator.Nome.Trim();
        ator.Sobrenome = ator.Sobrenome.Trim();

        if (!ModelState.IsValid)
        {
            return View(ator);
        }

        _context.Atores.Add(ator);
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Ator cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var ator = await _context.Atores.FindAsync(id.Value);
        if (ator is null)
        {
            return NotFound();
        }

        return View(ator);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Ator model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        model.Nome = model.Nome.Trim();
        model.Sobrenome = model.Sobrenome.Trim();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var ator = await _context.Atores.FindAsync(id);
        if (ator is null)
        {
            return NotFound();
        }

        ator.Nome = model.Nome;
        ator.Sobrenome = model.Sobrenome;
        ator.DataEstreia = model.DataEstreia;

        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Ator alterado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var ator = await _context.Atores
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id.Value);

        if (ator is null)
        {
            return NotFound();
        }

        return View(ator);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var ator = await _context.Atores.FindAsync(id);
        if (ator is null)
        {
            return NotFound();
        }

        try
        {
            _context.Atores.Remove(ator);
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Ator excluído com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex) when (DbExceptionHelper.IsForeignKeyViolation(ex))
        {
            TempData["Erro"] = DbExceptionHelper.MensagemReferenciaAoExcluir;
            return RedirectToAction(nameof(Delete), new { id });
        }
    }
}

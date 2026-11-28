using LocacaoMidias.Data;
using LocacaoMidias.Infrastructure;
using LocacaoMidias.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LocacaoMidias.Controllers;

public class ClassificacoesInternasController : Controller
{
    private readonly LocacaoMidiasContext _context;

    public ClassificacoesInternasController(LocacaoMidiasContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var itens = await _context.ClassificacoesInternas
            .AsNoTracking()
            .OrderBy(c => c.Descricao)
            .ToListAsync();

        return View(itens);
    }

    public IActionResult Create()
    {
        return View(new ClassificacaoInterna());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClassificacaoInterna model)
    {
        model.Descricao = model.Descricao.Trim();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _context.ClassificacoesInternas.Add(model);
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Classificação interna cadastrada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var item = await _context.ClassificacoesInternas.FindAsync(id.Value);
        if (item is null)
        {
            return NotFound();
        }

        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ClassificacaoInterna model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        model.Descricao = model.Descricao.Trim();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var item = await _context.ClassificacoesInternas.FindAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        item.Descricao = model.Descricao;
        item.ValorAluguel = model.ValorAluguel;

        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Classificação interna alterada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var item = await _context.ClassificacoesInternas
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id.Value);

        if (item is null)
        {
            return NotFound();
        }

        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.ClassificacoesInternas.FindAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        try
        {
            _context.ClassificacoesInternas.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Classificação interna excluída com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex) when (DbExceptionHelper.IsForeignKeyViolation(ex))
        {
            TempData["Erro"] = DbExceptionHelper.MensagemReferenciaAoExcluir;
            return RedirectToAction(nameof(Delete), new { id });
        }
    }
}

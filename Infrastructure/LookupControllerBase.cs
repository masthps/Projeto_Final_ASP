using LocacaoMidias.Data;
using LocacaoMidias.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LocacaoMidias.Infrastructure;

/// <summary>
/// Controller base para cadastros simples com Id e Descricao.
/// </summary>
public abstract class LookupControllerBase<TEntity> : Controller
    where TEntity : class, IDescricaoEntity, new()
{
    protected readonly LocacaoMidiasContext Context;

    protected LookupControllerBase(LocacaoMidiasContext context)
    {
        Context = context;
    }

    protected abstract string NomeEntidadeSingular { get; }

    public async Task<IActionResult> Index()
    {
        var itens = await Context.Set<TEntity>()
            .AsNoTracking()
            .OrderBy(e => e.Descricao)
            .ToListAsync();

        return View(itens);
    }

    public IActionResult Create()
    {
        return View(new TEntity());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TEntity model)
    {
        model.Descricao = model.Descricao.Trim();
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        Context.Set<TEntity>().Add(model);
        await Context.SaveChangesAsync();
        TempData["Sucesso"] = $"{NomeEntidadeSingular} cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var item = await Context.Set<TEntity>().FindAsync(id.Value);
        if (item is null)
        {
            return NotFound();
        }

        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TEntity model)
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

        var item = await Context.Set<TEntity>().FindAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        item.Descricao = model.Descricao;
        await Context.SaveChangesAsync();
        TempData["Sucesso"] = $"{NomeEntidadeSingular} alterado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var item = await Context.Set<TEntity>()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id.Value);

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
        var item = await Context.Set<TEntity>().FindAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        try
        {
            Context.Set<TEntity>().Remove(item);
            await Context.SaveChangesAsync();
            TempData["Sucesso"] = $"{NomeEntidadeSingular} excluído com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex) when (DbExceptionHelper.IsForeignKeyViolation(ex))
        {
            TempData["Erro"] = DbExceptionHelper.MensagemReferenciaAoExcluir;
            return RedirectToAction(nameof(Delete), new { id });
        }
    }
}

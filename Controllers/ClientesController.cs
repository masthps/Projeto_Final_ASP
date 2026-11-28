using LocacaoMidias.Data;
using LocacaoMidias.Infrastructure;
using LocacaoMidias.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LocacaoMidias.Controllers;

public class ClientesController : Controller
{
    private readonly LocacaoMidiasContext _context;

    public ClientesController(LocacaoMidiasContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var clientes = await _context.Clientes
            .AsNoTracking()
            .Include(c => c.Cidade)
            .OrderBy(c => c.Nome)
            .ThenBy(c => c.Sobrenome)
            .ToListAsync();

        return View(clientes);
    }

    public async Task<IActionResult> Create()
    {
        await CarregarCidadesAsync();
        return View(new Cliente());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Cliente cliente)
    {
        NormalizarCampos(cliente);

        if (await _context.Clientes.AnyAsync(c => c.Cpf == cliente.Cpf))
        {
            ModelState.AddModelError(nameof(Cliente.Cpf), "Já existe um cliente cadastrado com este CPF.");
        }

        if (!await _context.Cidades.AnyAsync(ci => ci.Id == cliente.CidadeId))
        {
            ModelState.AddModelError(nameof(Cliente.CidadeId), "Cidade selecionada não encontrada.");
        }

        if (!ModelState.IsValid)
        {
            await CarregarCidadesAsync(cliente.CidadeId);
            return View(cliente);
        }

        try
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Cliente cadastrado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex) when (DbExceptionHelper.IsUniqueViolation(ex))
        {
            ModelState.AddModelError(nameof(Cliente.Cpf), "Já existe um cliente cadastrado com este CPF.");
            await CarregarCidadesAsync(cliente.CidadeId);
            return View(cliente);
        }
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var cliente = await _context.Clientes.FindAsync(id.Value);
        if (cliente is null)
        {
            return NotFound();
        }

        await CarregarCidadesAsync(cliente.CidadeId);
        return View(cliente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Cliente model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        NormalizarCampos(model);

        if (await _context.Clientes.AnyAsync(c => c.Cpf == model.Cpf && c.Id != id))
        {
            ModelState.AddModelError(nameof(Cliente.Cpf), "Já existe um cliente cadastrado com este CPF.");
        }

        if (!await _context.Cidades.AnyAsync(ci => ci.Id == model.CidadeId))
        {
            ModelState.AddModelError(nameof(Cliente.CidadeId), "Cidade selecionada não encontrada.");
        }

        if (!ModelState.IsValid)
        {
            await CarregarCidadesAsync(model.CidadeId);
            return View(model);
        }

        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente is null)
        {
            return NotFound();
        }

        cliente.Nome = model.Nome;
        cliente.Sobrenome = model.Sobrenome;
        cliente.DataNascimento = model.DataNascimento;
        cliente.Cpf = model.Cpf;
        cliente.Email = model.Email;
        cliente.Logradouro = model.Logradouro;
        cliente.Numero = model.Numero;
        cliente.Bairro = model.Bairro;
        cliente.Cep = model.Cep;
        cliente.CidadeId = model.CidadeId;

        try
        {
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Cliente alterado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex) when (DbExceptionHelper.IsUniqueViolation(ex))
        {
            ModelState.AddModelError(nameof(Cliente.Cpf), "Já existe um cliente cadastrado com este CPF.");
            await CarregarCidadesAsync(model.CidadeId);
            return View(model);
        }
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var cliente = await _context.Clientes
            .AsNoTracking()
            .Include(c => c.Cidade)
                .ThenInclude(ci => ci!.Estado)
            .FirstOrDefaultAsync(c => c.Id == id.Value);

        if (cliente is null)
        {
            return NotFound();
        }

        return View(cliente);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente is null)
        {
            return NotFound();
        }

        try
        {
            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Cliente excluído com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex) when (DbExceptionHelper.IsForeignKeyViolation(ex))
        {
            TempData["Erro"] = DbExceptionHelper.MensagemReferenciaAoExcluir;
            return RedirectToAction(nameof(Delete), new { id });
        }
    }

    private static void NormalizarCampos(Cliente cliente)
    {
        cliente.Nome = cliente.Nome.Trim();
        cliente.Sobrenome = cliente.Sobrenome.Trim();
        cliente.Cpf = cliente.Cpf.Trim();
        cliente.Email = cliente.Email.Trim();
        cliente.Logradouro = cliente.Logradouro.Trim();
        cliente.Numero = cliente.Numero.Trim();
        cliente.Bairro = cliente.Bairro.Trim();
        cliente.Cep = cliente.Cep.Trim();
    }

    private async Task CarregarCidadesAsync(int? selecionada = null)
    {
        var cidades = await _context.Cidades
            .AsNoTracking()
            .Include(c => c.Estado)
            .OrderBy(c => c.Nome)
            .Select(c => new { c.Id, Descricao = $"{c.Nome} - {c.Estado!.Sigla}" })
            .ToListAsync();

        ViewBag.Cidades = new SelectList(cidades, "Id", "Descricao", selecionada);
    }
}

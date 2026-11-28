using LocacaoMidias.Models.ViewModels;
using LocacaoMidias.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocacaoMidias.Controllers;

public class LocacoesController : Controller
{
    private readonly ILocacaoService _locacaoService;

    public LocacoesController(ILocacaoService locacaoService)
    {
        _locacaoService = locacaoService;
    }

    public async Task<IActionResult> Index()
    {
        var locacoes = await _locacaoService.ListarTodasAsync();
        return View(locacoes);
    }

    public async Task<IActionResult> Create()
    {
        var vm = new NovaLocacaoViewModel
        {
            Clientes = await _locacaoService.ListarClientesAsync(),
            ExemplaresDisponiveis = await _locacaoService.ListarExemplaresDisponiveisAsync()
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(NovaLocacaoViewModel vm)
    {
        if (vm.DataFim.Date < vm.DataInicio.Date)
        {
            ModelState.AddModelError(nameof(vm.DataFim), "A data de devolução deve ser igual ou posterior à data de início.");
        }

        if (vm.ExemplaresSelecionados is null || vm.ExemplaresSelecionados.Count == 0)
        {
            ModelState.AddModelError(nameof(vm.ExemplaresSelecionados), "Selecione ao menos um exemplar disponível.");
        }

        if (ModelState.IsValid)
        {
            var resultado = await _locacaoService.CriarLocacaoAsync(vm);
            if (resultado.Sucesso)
            {
                TempData["Sucesso"] = $"Locação #{resultado.LocacaoId} registrada com sucesso.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, resultado.Erro ?? "Erro ao registrar locação.");
        }

        vm.Clientes = await _locacaoService.ListarClientesAsync();
        vm.ExemplaresDisponiveis = await _locacaoService.ListarExemplaresDisponiveisAsync();
        return View(vm);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var locacao = await _locacaoService.ObterDetalhesAsync(id.Value);
        if (locacao is null)
        {
            return NotFound();
        }

        return View(locacao);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Devolver(int id)
    {
        var resultado = await _locacaoService.DevolverLocacaoAsync(id);
        if (resultado.Sucesso)
        {
            TempData["Sucesso"] = $"Exemplares da locação #{id} devolvidos com sucesso.";
        }
        else
        {
            TempData["Erro"] = resultado.Erro;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancelar(int id)
    {
        var resultado = await _locacaoService.CancelarLocacaoAsync(id);
        if (resultado.Sucesso)
        {
            TempData["Sucesso"] = $"Locação #{id} cancelada com sucesso.";
        }
        else
        {
            TempData["Erro"] = resultado.Erro;
        }

        return RedirectToAction(nameof(Index));
    }
}

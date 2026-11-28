using LocacaoMidias.Data;
using LocacaoMidias.Models;
using LocacaoMidias.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace LocacaoMidias.Services;

public interface ILocacaoService
{
    Task<List<Locacao>> ListarTodasAsync();
    Task<Locacao?> ObterDetalhesAsync(int id);
    Task<List<Cliente>> ListarClientesAsync();
    Task<List<Exemplar>> ListarExemplaresDisponiveisAsync();
    Task<(bool Sucesso, string? Erro, int? LocacaoId)> CriarLocacaoAsync(NovaLocacaoViewModel vm);
    Task<(bool Sucesso, string? Erro)> DevolverLocacaoAsync(int id);
    Task<(bool Sucesso, string? Erro)> CancelarLocacaoAsync(int id);
}

public class LocacaoService : ILocacaoService
{
    private readonly LocacaoMidiasContext _context;

    public LocacaoService(LocacaoMidiasContext context)
    {
        _context = context;
    }

    public async Task<List<Locacao>> ListarTodasAsync()
    {
        var locacoes = await _context.Locacoes
            .AsNoTracking()
            .Include(l => l.Cliente)
            .Include(l => l.Itens)
                .ThenInclude(i => i.Exemplar)
                    .ThenInclude(e => e!.Midia)
                        .ThenInclude(m => m!.Tipo)
            .OrderByDescending(l => l.Id)
            .ToListAsync();

        await PreencherStatusAsync(locacoes);
        return locacoes;
    }

    public async Task<Locacao?> ObterDetalhesAsync(int id)
    {
        var locacao = await _context.Locacoes
            .AsNoTracking()
            .Include(l => l.Cliente)
            .Include(l => l.Itens)
                .ThenInclude(i => i.Exemplar)
                    .ThenInclude(e => e!.Midia)
                        .ThenInclude(m => m!.Tipo)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (locacao is not null)
        {
            await PreencherStatusAsync(new[] { locacao });
        }

        return locacao;
    }

    public async Task<List<Cliente>> ListarClientesAsync()
    {
        return await _context.Clientes
            .AsNoTracking()
            .OrderBy(c => c.Nome)
            .ThenBy(c => c.Sobrenome)
            .ToListAsync();
    }

    public async Task<List<Exemplar>> ListarExemplaresDisponiveisAsync()
    {
        return await _context.Exemplares
            .AsNoTracking()
            .Where(e => e.Disponivel)
            .Include(e => e.Midia)
                .ThenInclude(m => m!.Tipo)
            .Include(e => e.Midia)
                .ThenInclude(m => m!.ClassificacaoInterna)
            .OrderBy(e => e.Midia!.Titulo)
            .ThenBy(e => e.CodigoInterno)
            .ToListAsync();
    }

    public async Task<(bool Sucesso, string? Erro, int? LocacaoId)> CriarLocacaoAsync(NovaLocacaoViewModel vm)
    {
        if (!await _context.Clientes.AnyAsync(c => c.Id == vm.ClienteId))
        {
            return (false, "Cliente selecionado não encontrado.", null);
        }

        if (vm.DataFim.Date < vm.DataInicio.Date)
        {
            return (false, "A data de devolução deve ser igual ou posterior à data de início.", null);
        }

        var codigos = vm.ExemplaresSelecionados
            .Distinct()
            .ToList();

        if (codigos.Count == 0)
        {
            return (false, "Selecione ao menos um exemplar disponível para realizar a locação.", null);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var exemplares = await _context.Exemplares
            .Include(e => e.Midia)
                .ThenInclude(m => m!.ClassificacaoInterna)
            .Where(e => codigos.Contains(e.CodigoInterno))
            .ToListAsync();

        if (exemplares.Count != codigos.Count)
        {
            return (false, "Um ou mais exemplares selecionados não foram encontrados.", null);
        }

        var indisponiveis = exemplares
            .Where(e => !e.Disponivel)
            .Select(e => e.CodigoInterno)
            .ToList();

        if (indisponiveis.Count > 0)
        {
            return (false, $"Os exemplares ({string.Join(", ", indisponiveis)}) não estão mais disponíveis.", null);
        }

        var locacao = new Locacao
        {
            ClienteId = vm.ClienteId,
            DataInicio = vm.DataInicio.Date,
            DataFim = vm.DataFim.Date,
            Cancelada = false
        };

        foreach (var exemplar in exemplares)
        {
            var valorAluguel = exemplar.Midia?.ClassificacaoInterna?.ValorAluguel
                ?? throw new InvalidOperationException($"Exemplar {exemplar.CodigoInterno} sem classificação interna configurada.");

            locacao.Itens.Add(new ItemLocacao
            {
                ExemplarCodigoInterno = exemplar.CodigoInterno,
                Valor = valorAluguel
            });

            exemplar.Disponivel = false;
        }

        _context.Locacoes.Add(locacao);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return (true, null, locacao.Id);
    }

    public async Task<(bool Sucesso, string? Erro)> DevolverLocacaoAsync(int id)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        var locacao = await CarregarLocacaoParaAlteracaoAsync(id);

        if (locacao is null)
        {
            return (false, "Locação não encontrada.");
        }

        if (locacao.Cancelada)
        {
            return (false, "Não é possível devolver uma locação cancelada.");
        }

        var exemplaresSobPosse = await ObterExemplaresSobPosseAsync(locacao);
        if (exemplaresSobPosse.Count == 0)
        {
            return (false, "Os exemplares desta locação já foram devolvidos.");
        }

        foreach (var exemplar in exemplaresSobPosse)
        {
            exemplar.Disponivel = true;
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return (true, null);
    }

    public async Task<(bool Sucesso, string? Erro)> CancelarLocacaoAsync(int id)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        var locacao = await CarregarLocacaoParaAlteracaoAsync(id);

        if (locacao is null)
        {
            return (false, "Locação não encontrada.");
        }

        if (locacao.Cancelada)
        {
            return (false, "Esta locação já está cancelada.");
        }

        // Calculado antes de marcar como cancelada, pois depende de a locação ainda estar ativa.
        var exemplaresSobPosse = await ObterExemplaresSobPosseAsync(locacao);

        locacao.Cancelada = true;
        foreach (var exemplar in exemplaresSobPosse)
        {
            exemplar.Disponivel = true;
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return (true, null);
    }

    private Task<Locacao?> CarregarLocacaoParaAlteracaoAsync(int id)
    {
        return _context.Locacoes
            .Include(l => l.Itens)
                .ThenInclude(i => i.Exemplar)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    /// <summary>
    /// Para cada exemplar, devolve o Id da última locação NÃO cancelada que o contém.
    /// Como um exemplar só pode ser alugado quando está disponível, essa é a locação
    /// que o mantém indisponível (quando ele estiver indisponível).
    /// </summary>
    private async Task<Dictionary<int, int>> ObterUltimaLocacaoAtivaPorExemplarAsync()
    {
        return await _context.ItensLocacao
            .AsNoTracking()
            .Where(i => !i.Locacao!.Cancelada)
            .GroupBy(i => i.ExemplarCodigoInterno)
            .Select(g => new { Codigo = g.Key, LocacaoId = g.Max(i => i.LocacaoId) })
            .ToDictionaryAsync(x => x.Codigo, x => x.LocacaoId);
    }

    private static bool MantemPosse(Locacao locacao, ItemLocacao item, Dictionary<int, int> ultimaLocacaoPorExemplar)
    {
        return item.Exemplar is { Disponivel: false }
            && ultimaLocacaoPorExemplar.TryGetValue(item.ExemplarCodigoInterno, out var ultimaId)
            && ultimaId == locacao.Id;
    }

    private async Task<List<Exemplar>> ObterExemplaresSobPosseAsync(Locacao locacao)
    {
        var ultimaPorExemplar = await ObterUltimaLocacaoAtivaPorExemplarAsync();

        return locacao.Itens
            .Where(i => MantemPosse(locacao, i, ultimaPorExemplar))
            .Select(i => i.Exemplar!)
            .ToList();
    }

    private async Task PreencherStatusAsync(IEnumerable<Locacao> locacoes)
    {
        var ultimaPorExemplar = await ObterUltimaLocacaoAtivaPorExemplarAsync();

        foreach (var locacao in locacoes)
        {
            locacao.Devolvida = !locacao.Cancelada
                && !locacao.Itens.Any(i => MantemPosse(locacao, i, ultimaPorExemplar));
        }
    }
}

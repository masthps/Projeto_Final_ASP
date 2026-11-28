using LocacaoMidias.Models;
using Microsoft.EntityFrameworkCore;

namespace LocacaoMidias.Data;

public class LocacaoMidiasContext : DbContext
{
    public LocacaoMidiasContext(DbContextOptions<LocacaoMidiasContext> options)
        : base(options)
    {
    }

    public DbSet<Estado> Estados => Set<Estado>();
    public DbSet<Cidade> Cidades => Set<Cidade>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Ator> Atores => Set<Ator>();
    public DbSet<Genero> Generos => Set<Genero>();
    public DbSet<ClassificacaoEtaria> ClassificacoesEtarias => Set<ClassificacaoEtaria>();
    public DbSet<Tipo> Tipos => Set<Tipo>();
    public DbSet<ClassificacaoInterna> ClassificacoesInternas => Set<ClassificacaoInterna>();
    public DbSet<Midia> Midias => Set<Midia>();
    public DbSet<Exemplar> Exemplares => Set<Exemplar>();
    public DbSet<Locacao> Locacoes => Set<Locacao>();
    public DbSet<ItemLocacao> ItensLocacao => Set<ItemLocacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Estado>(entity =>
        {
            entity.ToTable("estado");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nome).HasColumnName("nome").HasMaxLength(30).IsRequired();
            entity.Property(e => e.Sigla).HasColumnName("sigla").HasMaxLength(2).IsRequired();
            entity.HasIndex(e => e.Sigla).IsUnique().HasDatabaseName("sigla_UNIQUE");
        });

        modelBuilder.Entity<Cidade>(entity =>
        {
            entity.ToTable("cidade");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nome).HasColumnName("nome").HasMaxLength(30).IsRequired();
            entity.Property(e => e.EstadoId).HasColumnName("estado_id").IsRequired();

            entity.HasOne(c => c.Estado)
                .WithMany(e => e.Cidades)
                .HasForeignKey(c => c.EstadoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("cliente");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nome).HasColumnName("nome").HasMaxLength(45).IsRequired();
            entity.Property(e => e.Sobrenome).HasColumnName("sobrenome").HasMaxLength(45).IsRequired();
            entity.Property(e => e.DataNascimento).HasColumnName("data_nascimento").HasColumnType("date").IsRequired();
            entity.Property(e => e.Cpf).HasColumnName("cpf").HasMaxLength(14).IsRequired();
            entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(60).IsRequired();
            entity.Property(e => e.Logradouro).HasColumnName("logradouro").HasMaxLength(50).IsRequired();
            entity.Property(e => e.Numero).HasColumnName("numero").HasMaxLength(6).IsRequired();
            entity.Property(e => e.Bairro).HasColumnName("bairro").HasMaxLength(30).IsRequired();
            entity.Property(e => e.Cep).HasColumnName("cep").HasMaxLength(9).IsRequired();
            entity.Property(e => e.CidadeId).HasColumnName("cidade_id").IsRequired();
            entity.HasIndex(e => e.Cpf).IsUnique().HasDatabaseName("cpf_UNIQUE");

            entity.HasOne(c => c.Cidade)
                .WithMany(ci => ci.Clientes)
                .HasForeignKey(c => c.CidadeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Ator>(entity =>
        {
            entity.ToTable("ator");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nome).HasColumnName("nome").HasMaxLength(45).IsRequired();
            entity.Property(e => e.Sobrenome).HasColumnName("sobrenome").HasMaxLength(45).IsRequired();
            entity.Property(e => e.DataEstreia).HasColumnName("data_estreia").HasColumnType("date").IsRequired();
        });

        modelBuilder.Entity<Genero>(entity =>
        {
            entity.ToTable("genero");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Descricao).HasColumnName("descricao").HasMaxLength(45).IsRequired();
        });

        modelBuilder.Entity<ClassificacaoEtaria>(entity =>
        {
            entity.ToTable("classificacao_etaria");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Descricao).HasColumnName("descricao").HasMaxLength(45).IsRequired();
        });

        modelBuilder.Entity<Tipo>(entity =>
        {
            entity.ToTable("tipo");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Descricao).HasColumnName("descricao").HasMaxLength(45).IsRequired();
        });

        modelBuilder.Entity<ClassificacaoInterna>(entity =>
        {
            entity.ToTable("classificacao_interna");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Descricao).HasColumnName("descricao").HasMaxLength(45).IsRequired();
            entity.Property(e => e.ValorAluguel).HasColumnName("valor_aluguel").HasColumnType("decimal(15,2)").IsRequired();
        });

        modelBuilder.Entity<Midia>(entity =>
        {
            entity.ToTable("midia");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Titulo).HasColumnName("titulo").HasMaxLength(100).IsRequired();
            entity.Property(e => e.AnoLancamento).HasColumnName("ano_lancamento").IsRequired();
            entity.Property(e => e.CodigoBarras).HasColumnName("codigo_barras").HasMaxLength(13).IsRequired();
            entity.Property(e => e.DuracaoEmMinutos).HasColumnName("duracao_em_minutos").IsRequired();
            entity.Property(e => e.AtorPrincipalId).HasColumnName("ator_principal").IsRequired();
            entity.Property(e => e.AtorCoadjuvanteId).HasColumnName("ator_coadjuvante").IsRequired();
            entity.Property(e => e.GeneroId).HasColumnName("genero_id").IsRequired();
            entity.Property(e => e.ClassificacaoEtariaId).HasColumnName("classificacao_etaria_id").IsRequired();
            entity.Property(e => e.TipoId).HasColumnName("tipo_id").IsRequired();
            entity.Property(e => e.ClassificacaoInternaId).HasColumnName("classificacao_interna_id").IsRequired();
            entity.HasIndex(e => e.CodigoBarras).IsUnique().HasDatabaseName("codigoBarras_UNIQUE");

            entity.HasOne(m => m.AtorPrincipal)
                .WithMany(a => a.MidiasComoPrincipal)
                .HasForeignKey(m => m.AtorPrincipalId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.AtorCoadjuvante)
                .WithMany(a => a.MidiasComoCoadjuvante)
                .HasForeignKey(m => m.AtorCoadjuvanteId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.Genero)
                .WithMany(g => g.Midias)
                .HasForeignKey(m => m.GeneroId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.ClassificacaoEtaria)
                .WithMany(ce => ce.Midias)
                .HasForeignKey(m => m.ClassificacaoEtariaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.Tipo)
                .WithMany(t => t.Midias)
                .HasForeignKey(m => m.TipoId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.ClassificacaoInterna)
                .WithMany(ci => ci.Midias)
                .HasForeignKey(m => m.ClassificacaoInternaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Exemplar>(entity =>
        {
            entity.ToTable("exemplar");
            entity.HasKey(e => e.CodigoInterno);
            entity.Property(e => e.CodigoInterno).HasColumnName("codigo_interno");
            entity.Property(e => e.Disponivel).HasColumnName("disponivel").HasColumnType("tinyint(1)").IsRequired();
            entity.Property(e => e.MidiaId).HasColumnName("midia_id").IsRequired();

            entity.HasOne(e => e.Midia)
                .WithMany(m => m.Exemplares)
                .HasForeignKey(e => e.MidiaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Locacao>(entity =>
        {
            entity.ToTable("locacao");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DataInicio).HasColumnName("data_inicio").HasColumnType("date").IsRequired();
            entity.Property(e => e.DataFim).HasColumnName("data_fim").HasColumnType("date").IsRequired();
            entity.Property(e => e.Cancelada).HasColumnName("cancelada").HasColumnType("tinyint(1)").IsRequired();
            entity.Property(e => e.ClienteId).HasColumnName("cliente_id").IsRequired();

            entity.HasOne(l => l.Cliente)
                .WithMany(c => c.Locacoes)
                .HasForeignKey(l => l.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ItemLocacao>(entity =>
        {
            entity.ToTable("item_locacao");
            entity.HasKey(i => new { i.LocacaoId, i.ExemplarCodigoInterno });
            entity.Property(i => i.LocacaoId).HasColumnName("locacao_id");
            entity.Property(i => i.ExemplarCodigoInterno).HasColumnName("exemplar_codigo_interno");
            entity.Property(i => i.Valor).HasColumnName("valor").HasColumnType("decimal(15,2)").IsRequired();

            entity.HasOne(i => i.Locacao)
                .WithMany(l => l.Itens)
                .HasForeignKey(i => i.LocacaoId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(i => i.Exemplar)
                .WithMany(e => e.ItensLocacao)
                .HasForeignKey(i => i.ExemplarCodigoInterno)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}

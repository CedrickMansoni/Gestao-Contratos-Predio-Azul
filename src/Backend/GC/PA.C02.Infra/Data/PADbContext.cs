using System;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Data;

public class PADbContext(DbContextOptions<PADbContext> options) : DbContext(options)
{
    public DbSet<PerfilModel> TabelaPerfil { get; set; }
    public DbSet<FuncionarioModel> TabelaFuncionario { get; set; }
    public DbSet<TipoImovelModel> TabelaTipoImovel { get; set; }
    public DbSet<ImovelModel> TabelaImovel { get; set; }
    public DbSet<InquilinoModel> TabelaInquilino { get; set; }
    public DbSet<SolicitacaoModel> TabelaSolicitacao { get; set; }
    public DbSet<ContratoModel> TabelaContrato { get; set; }
    public DbSet<SmsModel> TabelaSms { get; set; }
    public DbSet<RespostaModel> TabelaResposta { get; set; }
    public DbSet<FotoModel> TabelaFoto { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FuncionarioModel>()
            .HasOne(f => f.Perfil)
            .WithMany(p => p.Funcionarios)
            .HasForeignKey(f => f.IdPerfil);

        modelBuilder.Entity<ImovelModel>()
            .HasOne(i => i.Funcionario)
            .WithMany(f => f.Imoveis)
            .HasForeignKey(i => i.IdFuncionario);

        modelBuilder.Entity<ImovelModel>()
            .HasOne(i => i.TipoImovel)
            .WithMany(t => t.Imoveis)
            .HasForeignKey(i => i.IdTipoImovel)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ContratoModel>()
            .HasOne(c => c.Funcionario)
            .WithMany(f => f.Contratos)
            .HasForeignKey(c => c.IdFuncionario);

        modelBuilder.Entity<ContratoModel>()
            .HasOne(c => c.Imovel)
            .WithMany(i => i.Contratos)
            .HasForeignKey(c => c.IdImovel);

        modelBuilder.Entity<ContratoModel>()
            .HasOne(c => c.Inquilino)
            .WithMany(i => i.Contratos)
            .HasForeignKey(c => c.IdInquilino);

        modelBuilder.Entity<SmsModel>()
            .HasOne(s => s.Funcionario)
            .WithMany(f => f.Sms)
            .HasForeignKey(s => s.IdFuncionario);

        modelBuilder.Entity<SmsModel>()
            .HasOne(s => s.Inquilino)
            .WithMany(i => i.Sms)
            .HasForeignKey(s => s.IdInquilino);

        modelBuilder.Entity<RespostaModel>()
            .HasOne(r => r.Solicitacao)
            .WithMany(s => s.Respostas)
            .HasForeignKey(r => r.IdSolicitacao);

        modelBuilder.Entity<RespostaModel>()
            .HasOne(r => r.Funcionario)
            .WithMany(f => f.Respostas)
            .HasForeignKey(r => r.IdFuncionario);

        modelBuilder.Entity<FotoModel>()
            .HasOne(f => f.Imovel)
            .WithMany(i => i.Fotos)
            .HasForeignKey(f => f.IdImovel);

        base.OnModelCreating(modelBuilder);
    }
}

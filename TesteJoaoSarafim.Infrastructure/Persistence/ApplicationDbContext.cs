using Microsoft.EntityFrameworkCore;
using TesteJoaoSarafim.Domain.Entities;

namespace TesteJoaoSarafim.Infrastructure.Persistence;

public sealed class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Currency> Currencies => Set<Currency>();

    public DbSet<ExchangeRate> ExchangeRates => Set<ExchangeRate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuração da tabela de moedas
        modelBuilder.Entity<Currency>(entity =>
        {
            entity.ToTable("Currencies");

            entity.HasKey(x => x.Id)
                .HasName("PK_Currencies");

            // Os códigos seguem o padrão de três letras como USD e BRL
            entity.Property(x => x.Code)
                .HasColumnType("varchar(3)")
                .HasMaxLength(3)
                .IsRequired();

            // Impede o cadastro repetido do mesmo código
            entity.HasIndex(x => x.Code)
                .IsUnique()
                .HasDatabaseName("UQ_Currencies_Code");
        });

        // Configuração da tabela que armazena as cotações
        modelBuilder.Entity<ExchangeRate>(entity =>
        {
            entity.ToTable("ExchangeRates");

            entity.HasKey(x => x.Id)
                .HasName("PK_ExchangeRates");

            // A cotação possui somente uma data de referência
            entity.Property(x => x.RateDate)
                .HasColumnType("date")
                .IsRequired();

            // Mantém precisão suficiente para diferentes pares de moedas
            entity.Property(x => x.Rate)
                .HasColumnType("decimal(19,8)")
                .IsRequired();

            // O horário de inclusão é gerado pelo SQL Server em UTC
            entity.Property(x => x.CreatedAt)
                .HasColumnType("datetime2(0)")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            // Relacionamento com a moeda de origem
            entity.HasOne(x => x.CurrencyFrom)
                .WithMany(x => x.RatesFrom)
                .HasForeignKey(x => x.CurrencyFromId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName(
                    "FK_ExchangeRates_CurrencyFrom");

            // Relacionamento com a moeda de destino
            entity.HasOne(x => x.CurrencyTo)
                .WithMany(x => x.RatesTo)
                .HasForeignKey(x => x.CurrencyToId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName(
                    "FK_ExchangeRates_CurrencyTo");

            // Garante uma única cotação por data e par de moedas
            entity.HasIndex(x => new
            {
                x.RateDate,
                x.CurrencyFromId,
                x.CurrencyToId
            })
                .IsUnique()
                .HasDatabaseName(
                    "UX_ExchangeRates_Date_From_To");
        });
    }
}
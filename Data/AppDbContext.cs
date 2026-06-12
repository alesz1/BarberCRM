using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BarberCRM.Models;
using BarberCRM.Services;
using System.Threading;
using System.Threading.Tasks;

namespace BarberCRM.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        private readonly ITenantProvider _tenantProvider;

        public AppDbContext(DbContextOptions<AppDbContext> options, ITenantProvider tenantProvider) : base(options) 
        {
            _tenantProvider = tenantProvider;
        }

        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Corte> Cortes { get; set; }
        public DbSet<Servico> Servicos { get; set; }
        public DbSet<Barbeiro> Barbeiros { get; set; }
        public DbSet<Configuracao> Configuracoes { get; set; }
        public DbSet<Campanha> Campanhas { get; set; }
        public DbSet<HistoricoMensagem> HistoricoMensagens { get; set; }
        public DbSet<Fidelidade> TransacoesFidelidade { get; set; }
        public DbSet<PushSubscription> PushSubscriptions { get; set; }

        public int TenantId => _tenantProvider.GetTenantId();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Corte>().HasOne(c => c.Cliente).WithMany(cl => cl.Cortes).HasForeignKey(c => c.ClienteId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Corte>().HasOne(c => c.Servico).WithMany(s => s.Cortes).HasForeignKey(c => c.ServicoId).OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<Corte>().HasOne(c => c.Barbeiro).WithMany(b => b.Cortes).HasForeignKey(c => c.BarbeiroId).OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<HistoricoMensagem>().HasOne(h => h.Cliente).WithMany(c => c.HistoricoMensagens).HasForeignKey(h => h.ClienteId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<HistoricoMensagem>().HasOne(h => h.Campanha).WithMany(c => c.HistoricoMensagens).HasForeignKey(h => h.CampanhaId).OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<Fidelidade>().HasOne(f => f.Cliente).WithMany(c => c.TransacoesFidelidade).HasForeignKey(f => f.ClienteId).OnDelete(DeleteBehavior.Cascade);
            
            // Decimal configurations
            modelBuilder.Entity<Empresa>().Property(e => e.MRR).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Corte>().Property(e => e.ValorPago).HasColumnType("decimal(18,2)");
            
            // Global Query Filters for ITenantedEntity
            // TenantId == -1 allows superadmin to see all
            modelBuilder.Entity<Cliente>().HasQueryFilter(e => TenantId == -1 || e.EmpresaId == TenantId);
            modelBuilder.Entity<Corte>().HasQueryFilter(e => TenantId == -1 || e.EmpresaId == TenantId);
            modelBuilder.Entity<Servico>().HasQueryFilter(e => TenantId == -1 || e.EmpresaId == TenantId);
            modelBuilder.Entity<Barbeiro>().HasQueryFilter(e => TenantId == -1 || e.EmpresaId == TenantId);
            modelBuilder.Entity<Configuracao>().HasQueryFilter(e => TenantId == -1 || e.EmpresaId == TenantId);
            modelBuilder.Entity<Campanha>().HasQueryFilter(e => TenantId == -1 || e.EmpresaId == TenantId);
            modelBuilder.Entity<HistoricoMensagem>().HasQueryFilter(e => TenantId == -1 || e.EmpresaId == TenantId);
            modelBuilder.Entity<Fidelidade>().HasQueryFilter(e => TenantId == -1 || e.EmpresaId == TenantId);
            modelBuilder.Entity<PushSubscription>().HasQueryFilter(e => TenantId == -1 || e.EmpresaId == TenantId);
        }

        public override int SaveChanges()
        {
            SetTenantId();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SetTenantId();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void SetTenantId()
        {
            int tenantId = _tenantProvider.GetTenantId();
            if (tenantId <= 0) return; // if tenantId is 0 (unauthenticated) or -1 (superadmin bypass), don't auto-set it this way unless we handle it differently.
            
            foreach (var entry in ChangeTracker.Entries<ITenantedEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.EmpresaId = tenantId;
                }
            }
        }
    }
}

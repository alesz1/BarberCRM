using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BarberCRM.Models;
using BarberCRM.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Claims;

namespace BarberCRM.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            InitializeAsync(serviceProvider).Wait();
        }

        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var context = new AppDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<AppDbContext>>(),
                serviceProvider.GetRequiredService<ITenantProvider>());

            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // context.Database.EnsureDeleted();
            // context.Database.EnsureCreated();

            if (await context.Empresas.AnyAsync())
            {
                return;   // DB has been seeded
            }

            // Create roles
            string[] roles = new[] { "SuperAdmin", "BarbeariaAdmin", "Barbeiro" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Create SuperAdmin User
            var superAdmin = new ApplicationUser
            {
                UserName = "admin@barbercrm.com",
                Email = "admin@barbercrm.com",
                EmpresaId = null // SuperAdmin doesn't belong to a specific tenant
            };
            var result = await userManager.CreateAsync(superAdmin, "Admin@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
            }

            // Create 2 Demo Empresas
            var e1 = new Empresa { Nome = "Barbearia Demo 1", CNPJ = "00.000.000/0001-00", WhatsApp = "11999999991", Email = "demo1@barbercrm.com", Plano = "Pro", DataCadastro = DateTime.Now.AddMonths(-6), Status = "Ativo", MRR = 99.90m };
            var e2 = new Empresa { Nome = "Barbearia Demo 2", CNPJ = "00.000.000/0002-00", WhatsApp = "11999999992", Email = "demo2@barbercrm.com", Plano = "Basic", DataCadastro = DateTime.Now.AddMonths(-3), Status = "Ativo", MRR = 49.90m };
            
            context.Empresas.Add(e1);
            context.Empresas.Add(e2);
            await context.SaveChangesAsync();

            var empresas = new[] { e1, e2 };

            foreach (var empresa in empresas)
            {
                // Create Admin for Empresa
                var admin = new ApplicationUser
                {
                    UserName = empresa.Email,
                    Email = empresa.Email,
                    EmpresaId = empresa.Id
                };
                var adminResult = await userManager.CreateAsync(admin, "Demo@123");
                if (adminResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "BarbeariaAdmin");
                    await userManager.AddClaimAsync(admin, new Claim("EmpresaId", empresa.Id.ToString()));
                }

                // Create Data for Empresa
                var servicos = new List<Servico>
                {
                    new Servico { Nome = "Corte Clássico", Preco = 40.00m, Ativo = true, EmpresaId = empresa.Id },
                    new Servico { Nome = "Barba", Preco = 30.00m, Ativo = true, EmpresaId = empresa.Id },
                    new Servico { Nome = "Corte + Barba", Preco = 60.00m, Ativo = true, EmpresaId = empresa.Id },
                    new Servico { Nome = "Sobrancelha", Preco = 15.00m, Ativo = true, EmpresaId = empresa.Id }
                };
                context.Servicos.AddRange(servicos);

                var barbeiros = new List<Barbeiro>
                {
                    new Barbeiro { Nome = "João", Telefone = "11999990001", Ativo = true, EmpresaId = empresa.Id },
                    new Barbeiro { Nome = "Pedro", Telefone = "11999990002", Ativo = true, EmpresaId = empresa.Id }
                };
                context.Barbeiros.AddRange(barbeiros);

                var campanhas = new List<Campanha>
                {
                    new Campanha { Nome = "15 Dias Sem Cortar", Tipo = "15d", TemplateMensagem = "Olá {0}, notamos que faz 15 dias desde o seu último corte! Que tal agendar um horário?", EmpresaId = empresa.Id },
                    new Campanha { Nome = "30 Dias Sem Cortar", Tipo = "30d", TemplateMensagem = "Olá {0}, sentimos sua falta! Já faz um mês, venha dar um trato no visual.", EmpresaId = empresa.Id }
                };
                context.Campanhas.AddRange(campanhas);

                var configuracao = new Configuracao
                {
                    NomeBarbearia = empresa.Nome,
                    WhatsApp = empresa.WhatsApp,
                    Endereco = "Rua das Flores, 123 - Centro",
                    HorarioFuncionamento = "Seg a Sáb: 09:00 as 20:00",
                    EmpresaId = empresa.Id
                };
                context.Configuracoes.Add(configuracao);
                
                await context.SaveChangesAsync();

                var clientes = new List<Cliente>();
                var rnd = new Random(42 + empresa.Id);
                var hoje = DateTime.Now;

                for (int i = 1; i <= 50; i++)
                {
                    var dataCadastro = hoje.AddDays(-rnd.Next(30, 365));
                    var cliente = new Cliente
                    {
                        Nome = $"Cliente {empresa.Nome} {i}",
                        Telefone = $"119{rnd.Next(10000000, 99999999)}",
                        DataCadastro = dataCadastro,
                        Ativo = true,
                        PontosFidelidade = 0,
                        DataNascimento = rnd.Next(100) < 30 ? hoje.AddYears(-rnd.Next(18, 50)).AddDays(rnd.Next(1, 365)) : null,
                        EmpresaId = empresa.Id
                    };
                    clientes.Add(cliente);
                }
                context.Clientes.AddRange(clientes);
                await context.SaveChangesAsync();

                var cortes = new List<Corte>();
                var fidelidades = new List<Fidelidade>();
                
                for (int i = 0; i < 250; i++)
                {
                    var cliente = clientes[rnd.Next(clientes.Count)];
                    var servico = servicos[rnd.Next(servicos.Count)];
                    var barbeiro = barbeiros[rnd.Next(barbeiros.Count)];
                    
                    var span = (hoje - cliente.DataCadastro).Days;
                    if (span <= 0) span = 1;
                    var dataCorte = cliente.DataCadastro.AddDays(rnd.Next(0, span));

                    var corte = new Corte
                    {
                        ClienteId = cliente.Id,
                        ServicoId = servico.Id,
                        BarbeiroId = barbeiro.Id,
                        DataCorte = dataCorte,
                        ValorPago = servico.Preco,
                        Observacoes = "Gerado via Seed",
                        EmpresaId = empresa.Id
                    };
                    cortes.Add(corte);

                    var fidelidade = new Fidelidade
                    {
                        ClienteId = cliente.Id,
                        PontosGanhos = 10,
                        PontosResgatados = 0,
                        DataTransacao = dataCorte,
                        Motivo = $"Corte {servico.Nome}",
                        EmpresaId = empresa.Id
                    };
                    fidelidades.Add(fidelidade);
                    cliente.PontosFidelidade += 10;
                }
                
                context.Cortes.AddRange(cortes);
                context.TransacoesFidelidade.AddRange(fidelidades);
                await context.SaveChangesAsync();
                
                context.Clientes.UpdateRange(clientes);
                await context.SaveChangesAsync();
            }
        }
    }
}

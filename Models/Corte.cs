using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BarberCRM.Models
{
    [Index(nameof(EmpresaId))]
    public class Corte : ITenantedEntity
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public Empresa Empresa { get; set; } = null!;

        [Required(ErrorMessage = "O cliente é obrigatório")]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "A data do corte é obrigatória")]
        [Display(Name = "Data do Corte")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime DataCorte { get; set; } = DateTime.Now;

        [Display(Name = "Serviço")]
        public int? ServicoId { get; set; }

        [Required(ErrorMessage = "O valor é obrigatório")]
        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Valor Pago")]
        [DisplayFormat(DataFormatString = "{0:C2}", ApplyFormatInEditMode = false)]
        public decimal ValorPago { get; set; }

        [Display(Name = "Barbeiro")]
        public int? BarbeiroId { get; set; }

        [StringLength(500)]
        [Display(Name = "Observações")]
        public string? Observacoes { get; set; }

        // Navigation properties
        public Cliente? Cliente { get; set; }
        public Servico? Servico { get; set; }
        public Barbeiro? Barbeiro { get; set; }
    }
}

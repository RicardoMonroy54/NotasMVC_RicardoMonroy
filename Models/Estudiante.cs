using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NotasMVC.Models
{
    public class Estudiante
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Range(0, 5)]
        [Column(TypeName = "decimal(3,1)")]
        public decimal Corte1 { get; set; }   // 15%

        [Range(0, 5)]
        [Column(TypeName = "decimal(3,1)")]
        public decimal Corte2 { get; set; }   // 35%

        [Range(0, 5)]
        [Column(TypeName = "decimal(3,1)")]
        public decimal Corte3 { get; set; }   // 50%

        [Column(TypeName = "decimal(3,2)")]
        public decimal? Definitiva { get; set; }

    }

    public static class CalculadoraNotas
    {
        // 15% C1 + 35% C2 + 50% C3
        public static decimal CalcularDefinitiva(decimal c1, decimal c2, decimal c3)
            => decimal.Round(c1 * 0.15m + c2 * 0.35m + c3 * 0.50m, 2);
    }
}


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JcmSoft.Domain.Entities
{
    public class Departamento
    {
        public int Id { get; set; }
        [Column("nome")]
        [MaxLength(100)]
        public string? Nome { get; set; }
        public string? Descricao { get; set; }
    }
}

using System.ComponentModel.DataAnnotations.Schema;

namespace Prototipo.Models
{
    [Table("usuario")]  // Aquí el nombre exacto en minúsculas
    public class UsuarioModel
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string Correo { get; set; }
        public required string Contra { get; set; }
    }
}

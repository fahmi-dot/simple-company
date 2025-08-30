using System.ComponentModel.DataAnnotations.Schema;

namespace BeSimpleCompany.Models
{
    [Table("jabatan")]
    public class Position
    {
        [Column("id_jabatan")]
        public int PositionId { get; set; }

        [Column("nama_jabatan")]
        public string PositionName { get; set; }

        public ICollection<Employee> Employees { get; set; }
    }
}

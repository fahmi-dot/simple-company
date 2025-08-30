using System.ComponentModel.DataAnnotations.Schema;

namespace BeSimpleCompany.Models
{
    [Table("cabang")]
    public class Branch
    {
        [Column("id_cabang")]
        public int BranchId { get; set; }

        [Column("nama_cabang")]
        public string BranchName { get; set; }

        [Column("alamat")]
        public string? Address { get; set; }

        public ICollection<Employee> Employees { get; set; }
    }
}

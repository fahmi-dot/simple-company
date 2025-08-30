using System.ComponentModel.DataAnnotations.Schema;

namespace BeSimpleCompany.Models
{
    [Table("pegawai")]
    public class Employee
    {
        [Column("id_pegawai")]
        public int EmployeeId { get; set; }

        [Column("nama_pegawai")]
        public string EmployeeName { get; set; }

        [Column("nik")]
        public string NIK { get; set; }

        [Column("id_cabang")]
        public int BranchId { get; set; }
        public Branch Branch { get; set; }

        [Column("id_jabatan")]
        public int PositionId { get; set; }
        public Position Position { get; set; }

        [Column("tgl_mulai_kontrak")]
        public DateTime ContractStartDate { get; set; }

        [Column("tgl_habis_kontrak")]
        public DateTime ContractEndDate { get; set; }
    }
}

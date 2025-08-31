using System.ComponentModel.DataAnnotations.Schema;

namespace BeSimpleCompany.Models
{
    [Table("berkas")]
    public class Doc
    {
        [Column("id_berkas")]
        public int DocId { get; set; }

        [Column("nama_berkas")]
        public string DocName { get; set; }

        [Column("tgl_unggah")]
        public DateTime UploadAt { get; set; }
    }
}

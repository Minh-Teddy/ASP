namespace KTHP_6.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("BoPhan")]
    public partial class BoPhan
    {
        [Key]
        public int MaBoPhan { get; set; }

        [StringLength(25)]
        public string TenBoPhan { get; set; }
    }
}

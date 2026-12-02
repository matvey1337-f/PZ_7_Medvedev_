using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _2_wpf_medvedev_.Models
{
    [Table("User")]
    public class User
    {
        [Key]
        [Column("ID_User")]
        public int ID_User { get; set; }

        [Column("Login")]
        public string UserLogin { get; set; }

        [Column("PasswordHash")]
        public string UserPassword { get; set; }

        [Column("Role")]
        public string RoleName { get; set; }
    }
}
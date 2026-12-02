using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _2_wpf_medvedev_.Models
{
    [Table("LoginHistory")]
    public class LoginHistory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ID_Login_History")]
        public int ID_Login_History { get; set; }

        [Column("UserLogin")]
        public string UserLogin { get; set; }

        [Column("AttemptTime")]
        public DateTime AttemptTime { get; set; }

        [Column("IsSucces")]
        public bool IsSuccess { get; set; }

        [Column("FailReason")]
        public string FailReason { get; set; }
    }
}
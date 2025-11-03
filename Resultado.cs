using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ABCD4976088
{
    [Table("resultado")]
    public class Resultado
    {
        [PrimaryKey]
        [AutoIncrement]
        [Column("id")]
        public int Id { get; set; }

        [Column("DatoA")]
        public int DatoA { get; set; }

        [Column("DatoB")]
        public int DatoB { get; set; }

        [Column("DatoC")]
        public int DatoC { get; set; }

        [Column("DatoD")]
        public int DatoD { get; set; }

        // Cambimoo de int a string para guardar el resultado inverso (D, C, B, A)
        [Column("Valores")]
        public string? Valores { get; set; }
    }
}

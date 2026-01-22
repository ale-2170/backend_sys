using System;
using System.Collections.Generic;

namespace backend_sys.Models;

public partial class Snapshot
{
    public int Id { get; set; }

    public DateTime FechaHora { get; set; }

    public decimal Temperatura { get; set; }

    public decimal HumedadPorcentaje { get; set; }
}

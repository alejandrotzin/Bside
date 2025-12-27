using System;
using System.Collections.Generic;

namespace PruebaTecnica.AJV.API.Domain.Entities;

public partial class Area
{
    public int Id { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();
}

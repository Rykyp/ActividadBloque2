using System;
using System.Collections.Generic;
using System.Text;

namespace Alquileres;

// T4, 3h
public class RecursoNoDisponibleException : Exception
{
    public string Codigo { get; }

    public RecursoNoDisponibleException(string codigo, string mensaje)
        : base(mensaje)
    {
        Codigo = codigo;
    }
}

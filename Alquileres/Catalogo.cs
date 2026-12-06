using System;
using System.Collections.Generic;
using System.Text;

namespace Alquileres;

// T5, T6, R1
public class Catalogo
{
    private readonly List<Recurso> _recursos = new();

    public decimal Recaudado { get; private set; }

    public void Añadir(Recurso recurso)
    {
        ArgumentNullException.ThrowIfNull(recurso);
        _recursos.Add(recurso);
    }

    public bool TryBuscar(string? codigo, out Recurso? recurso)
    {
        recurso = null;
        if (string.IsNullOrWhiteSpace(codigo))
        {
            return false;
        }

        string buscado = codigo.Trim();
        foreach (Recurso item in _recursos)
        {
            if (item.Codigo.Equals(buscado, StringComparison.OrdinalIgnoreCase))
            {
                recurso = item;
                return true;
            }
        }

        return false;
    }

    public decimal Alquilar(Recurso recurso, int dias)
    {
        ArgumentNullException.ThrowIfNull(recurso);
        decimal importe = recurso.Alquilar(dias);
        Recaudado += importe;
        return importe;
    }

    public (int disponibles, int alquilados) Estado()
    {
        int disponibles = 0;
        int alquilados = 0;

        foreach (Recurso item in _recursos)
        {
            if (item.Disponible)
            {
                disponibles++;
            }
            else
            {
                alquilados++;
            }
        }

        return (disponibles, alquilados);
    }

    public List<Recurso> Todos()
    {
        return new List<Recurso>(_recursos);
    }
}
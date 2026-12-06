using System;
using System.Collections.Generic;
using System.Text;

namespace Alquileres;

// T3, Variante D
public class Guitarra : Recurso
{
    private const string Prefijo = "GUI";
    private const decimal TarifaDia = 5m;

    public int Cuerdas { get; }

    public Guitarra(string nombre, int cuerdas)
        : base(Prefijo, nombre, TarifaDia)
    {
        if (cuerdas < 4 || cuerdas > 12)
        {
            throw new ArgumentOutOfRangeException(nameof(cuerdas), "Las cuerdas deben estar entre 4 y 12.");
        }

        Cuerdas = cuerdas;
    }

    public override string ToString()
    {
        return $"{base.ToString()}  {Cuerdas} cuerdas";
    }
}

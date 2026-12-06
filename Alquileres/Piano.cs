using System;
using System.Collections.Generic;
using System.Text;

namespace Alquileres;

// T3, Variante D
public class Piano : Recurso
{
    private const string Prefijo = "PIA";
    private const decimal TarifaDia = 20m;

    public int Teclas { get; }

    public Piano(string nombre, int teclas)
        : base(Prefijo, nombre, TarifaDia)
    {
        if (teclas < 61 || teclas > 88)
        {
            throw new ArgumentOutOfRangeException(nameof(teclas), "Las teclas deben estar entre 61 y 88.");
        }

        Teclas = teclas;
    }

    public override decimal Precio(int dias)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(dias, 1);
        int diasCobrados = dias < 3 ? 3 : dias;
        return PrecioDia * diasCobrados;
    }

    public override string ToString()
    {
        return $"{base.ToString()}  {Teclas} teclas";
    }
}
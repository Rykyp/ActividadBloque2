using System;
using System.Collections.Generic;
using System.Text;

namespace Alquileres;

// T2, T6, R3, R6
public abstract class Recurso
{
    private static int _contador = 0;

    public static int TotalCreados => _contador;
    public string Codigo { get; }
    public string Nombre { get; }
    public decimal PrecioDia { get; }
    public bool Disponible { get; private set; }
    public int VecesAlquilado { get; private set; }

    // T6
    internal string ResumenInterno => $"{Codigo} ({VecesAlquilado} alquileres)";

    protected Recurso(string prefijo, string nombre, decimal precioDia)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(prefijo);
        ArgumentException.ThrowIfNullOrWhiteSpace(nombre);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(precioDia);

        _contador++;
        Codigo = $"{prefijo}-{_contador:D3}";
        Nombre = nombre.Trim();
        PrecioDia = precioDia;
        Disponible = true;
        VecesAlquilado = 0;
    }

    public virtual decimal Precio(int dias)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(dias, 1);
        return PrecioDia * dias;
    }

    public decimal Alquilar(int dias)
    {
        if (!Disponible)
        {
            throw new RecursoNoDisponibleException(Codigo, $"El recurso {Codigo} ya está alquilado.");
        }

        decimal importe = Precio(dias);
        Disponible = false;
        VecesAlquilado++;
        return importe;
    }

    public void Devolver()
    {
        if (Disponible)
        {
            throw new InvalidOperationException($"El recurso {Codigo} no estaba alquilado.");
        }

        Disponible = true;
    }

    public override string ToString()
    {
        string estado = Disponible ? "disponible" : "alquilado";
        return $"{Codigo,-8} {Nombre,-22} {PrecioDia:C2}/día  {estado,-10}";
    }
}
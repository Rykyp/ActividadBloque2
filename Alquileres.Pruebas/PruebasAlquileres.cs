using Alquileres;

namespace Alquileres.Pruebas;

// T8
public class PruebasAlquileres
{
    [Theory]
    [InlineData(4)]
    [InlineData(12)]
    public void Guitarra_CuerdasEnLimites_CreaCorrectamente(int cuerdas)
    {
        var g = new Guitarra("Fender", cuerdas);
        Assert.Equal(cuerdas, g.Cuerdas);
        Assert.StartsWith("GUI-", g.Codigo);
        Assert.True(g.Disponible);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(13)]
    public void Guitarra_CuerdasFueraDeLimite_LanzaExcepcion(int cuerdas)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Guitarra("Fender", cuerdas));
    }

    [Theory]
    [InlineData(61)]
    [InlineData(88)]
    public void Piano_TeclasEnLimites_CreaCorrectamente(int teclas)
    {
        var p = new Piano("Yamaha", teclas);
        Assert.Equal(teclas, p.Teclas);
        Assert.StartsWith("PIA-", p.Codigo);
    }

    [Theory]
    [InlineData(60)]
    [InlineData(89)]
    public void Piano_TeclasFueraDeLimite_LanzaExcepcion(int teclas)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Piano("Yamaha", teclas));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Recurso_NombreVacio_LanzaExcepcion(string nombre)
    {
        Assert.Throws<ArgumentException>(() => new Guitarra(nombre, 6));
    }

    [Fact]
    public void Guitarra_Precio_CalculaDiasPorTarifa()
    {
        var g = new Guitarra("Gibson", 6);
        Assert.Equal(5m, g.Precio(1));
        Assert.Equal(20m, g.Precio(4));
    }

    [Theory]
    [InlineData(1, 60)]
    [InlineData(2, 60)]
    [InlineData(3, 60)]
    [InlineData(5, 100)]
    public void Piano_Precio_AplicaMinimoTresDias(int dias, decimal esperado)
    {
        var p = new Piano("Kawai", 88);
        Assert.Equal(esperado, p.Precio(dias));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void Precio_DiasInvalidos_LanzaExcepcion(int dias)
    {
        var g = new Guitarra("Fender", 6);
        var p = new Piano("Yamaha", 88);

        Assert.Throws<ArgumentOutOfRangeException>(() => g.Precio(dias));
        Assert.Throws<ArgumentOutOfRangeException>(() => p.Precio(dias));
    }

    [Fact]
    public void Alquilar_ConDiasInvalidos_NoCambiaEstado()
    {
        var p = new Piano("Roland", 88);

        Assert.Throws<ArgumentOutOfRangeException>(() => p.Alquilar(0));
        Assert.True(p.Disponible);
        Assert.Equal(0, p.VecesAlquilado);
    }

    [Fact]
    public void Alquilar_RecursoYaAlquilado_LanzaExcepcionPropia()
    {
        var g = new Guitarra("Ibanez", 6);
        g.Alquilar(2);

        var ex = Assert.Throws<RecursoNoDisponibleException>(() => g.Alquilar(1));
        Assert.Equal(g.Codigo, ex.Codigo);
    }

    [Fact]
    public void Devolver_RecursoAlquilado_VuelveADisponible()
    {
        var g = new Guitarra("ESP", 6);
        g.Alquilar(3);
        g.Devolver();

        Assert.True(g.Disponible);
        Assert.Equal(1, g.VecesAlquilado);
    }

    [Fact]
    public void Devolver_RecursoYaDisponible_LanzaExcepcion()
    {
        var p = new Piano("Casio", 76);
        Assert.Throws<InvalidOperationException>(() => p.Devolver());
    }

    [Fact]
    public void Catalogo_TryBuscar_IgnoraMayusculas()
    {
        var cat = new Catalogo();
        var g = new Guitarra("Fender", 6);
        cat.Añadir(g);

        bool encontrado = cat.TryBuscar(g.Codigo.ToLowerInvariant(), out Recurso? resultado);

        Assert.True(encontrado);
        Assert.Same(g, resultado);
    }

    [Fact]
    public void Catalogo_TryBuscar_Inexistente_DevuelveFalse()
    {
        var cat = new Catalogo();
        Assert.False(cat.TryBuscar("GUI-999", out Recurso? resultado));
        Assert.Null(resultado);
    }

    [Fact]
    public void Catalogo_Alquilar_SumaARecaudado()
    {
        var cat = new Catalogo();
        var g = new Guitarra("Fender", 6);
        var p = new Piano("Yamaha", 88);
        cat.Añadir(g);
        cat.Añadir(p);

        cat.Alquilar(g, 2);
        cat.Alquilar(p, 1);

        Assert.Equal(70m, cat.Recaudado);
    }

    [Fact]
    public void Catalogo_Estado_CuentaDisponiblesYAlquilados()
    {
        var cat = new Catalogo();
        var g1 = new Guitarra("G1", 6);
        var g2 = new Guitarra("G2", 6);
        var p1 = new Piano("P1", 88);
        cat.Añadir(g1);
        cat.Añadir(g2);
        cat.Añadir(p1);

        cat.Alquilar(g1, 1);

        var (disponibles, alquilados) = cat.Estado();
        Assert.Equal(2, disponibles);
        Assert.Equal(1, alquilados);
    }

    [Fact]
    public void Catalogo_Todos_DevuelveCopiaProtegida()
    {
        var cat = new Catalogo();
        cat.Añadir(new Guitarra("Fender", 6));

        var copia = cat.Todos();
        copia.Clear();

        Assert.Single(cat.Todos());
    }
}


using System.Globalization;
using System.Text;
using Alquileres;

namespace Mostrador;
// T1, T7, T10
class Program
{
    static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = new CultureInfo("es-ES");
        CultureInfo.CurrentUICulture = new CultureInfo("es-ES");
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Catalogo catalogo = new();
        CargarDatosIniciales(catalogo);

        // TODO: permitir filtrar el catálogo por tipo de instrumento
        bool salir = false;
        while (!salir)
        {
            Console.WriteLine("\n1. Catálogo  2. Alta  3. Alquilar  4. Devolver  5. Resumen  0. Salir");
            string? opcion = LeerTexto("Opción: ");
            if (opcion is null)
            {
                break; // R9
            }

            switch (opcion.Trim())
            {
                case "1":
                    MostrarCatalogo(catalogo);
                    break;
                case "2":
                    if (!DarDeAlta(catalogo)) salir = true;
                    break;
                case "3":
                    if (!AlquilarRecurso(catalogo)) salir = true;
                    break;
                case "4":
                    if (!DevolverRecurso(catalogo)) salir = true;
                    break;
                case "5":
                    MostrarResumen(catalogo);
                    break;
                case "0":
                    Console.WriteLine("Hasta pronto.");
                    salir = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }
    }

    // R1
    private static void CargarDatosIniciales(Catalogo catalogo)
    {
        catalogo.Añadir(new Guitarra("Fender Stratocaster", 6));
        catalogo.Añadir(new Guitarra("Ibanez SR300E", 4));
        catalogo.Añadir(new Piano("Yamaha P-125", 88));
    }

    private static string? LeerTexto(string mensaje)
    {
        Console.Write(mensaje);
        return Console.ReadLine();
    }

    // R4
    private static void MostrarCatalogo(Catalogo catalogo)
    {
        foreach (Recurso item in catalogo.Todos())
        {
            Console.WriteLine(item);
        }
    }

    // R5
    private static bool DarDeAlta(Catalogo catalogo)
    {
        string? tipo = LeerTexto("Tipo (G = guitarra, P = piano): ");
        if (tipo is null) return false;

        string tipoNormalizado = tipo.Trim().ToUpperInvariant();
        if (tipoNormalizado != "G" && tipoNormalizado != "P")
        {
            Console.WriteLine("Tipo no válido. Usa G o P.");
            return true;
        }

        string? nombre = LeerTexto("Nombre: ");
        if (nombre is null) return false;

        string etiquetaDato = tipoNormalizado == "G" ? "Cuerdas (4-12): " : "Teclas (61-88): ";
        string? datoTexto = LeerTexto(etiquetaDato);
        if (datoTexto is null) return false;

        if (!int.TryParse(datoTexto.Trim(), out int dato))
        {
            Console.WriteLine("Debes introducir un número entero válido.");
            return true;
        }

        try
        {
            Recurso nuevo = tipoNormalizado == "G"
                ? new Guitarra(nombre, dato)
                : new Piano(nombre, dato);

            catalogo.Añadir(nuevo);
            Console.WriteLine($"Dado de alta: {nuevo.Codigo}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"No se pudo dar de alta: {ex.Message}");
        }

        return true;
    }

    // R6, T7
    private static bool AlquilarRecurso(Catalogo catalogo)
    {
        string? codigo = LeerTexto("Código: ");
        if (codigo is null) return false;

        if (!catalogo.TryBuscar(codigo, out Recurso? recurso) || recurso is null)
        {
            Console.WriteLine("No existe ningún recurso con ese código.");
            return true;
        }

        string? diasTexto = LeerTexto("Días: ");
        if (diasTexto is null) return false;

        if (!int.TryParse(diasTexto.Trim(), out int dias))
        {
            Console.WriteLine("Los días deben ser un número entero.");
            return true;
        }

        try
        {
            decimal importe = catalogo.Alquilar(recurso, dias);
            Console.WriteLine($"Alquilado {recurso.Codigo}. Importe: {importe:C2}");
        }
        catch (RecursoNoDisponibleException ex)
        {
            Console.WriteLine($"No se puede alquilar: {ex.Message}");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Días no válidos: {ex.Message}");
        }

        return true;
    }

    // R7
    private static bool DevolverRecurso(Catalogo catalogo)
    {
        string? codigo = LeerTexto("Código: ");
        if (codigo is null) return false;

        if (!catalogo.TryBuscar(codigo, out Recurso? recurso) || recurso is null)
        {
            Console.WriteLine("No existe ningún recurso con ese código.");
            return true;
        }

        if (recurso.Disponible)
        {
            Console.WriteLine($"El recurso {recurso.Codigo} no estaba alquilado.");
            return true;
        }

        recurso.Devolver();
        Console.WriteLine($"Devuelto {recurso.Codigo}.");
        return true;
    }

    // R8, T7
    private static void MostrarResumen(Catalogo catalogo)
    {
        List<Recurso> lista = catalogo.Todos();
        var (disponibles, alquilados) = catalogo.Estado();

        int guitarras = 0;
        int pianos = 0;
        foreach (Recurso item in lista)
        {
            if (item is Guitarra) guitarras++;
            else if (item is Piano) pianos++;
        }

        Console.WriteLine($"Recursos: {lista.Count}   disponibles: {disponibles}   alquilados: {alquilados}");
        Console.WriteLine($"Recaudado: {catalogo.Recaudado:C2}");
        Console.WriteLine($"Guitarras: {guitarras}   Pianos: {pianos}");
    }
}
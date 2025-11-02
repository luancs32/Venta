using System;
using System.Linq;

public class Venta
{

    // 1. Punto de entrada de la aplicación.
    public static void Main(string[] args)
    {
        double[] productos = { 100.0, 50.5, 25.0 };
        ProcesarVenta(productos);
    }

    // 2. Orquesta el cálculo total de la venta.
    public static void ProcesarVenta(double[] precios)
    {
        Console.WriteLine("Iniciando el procesamiento de la venta...");
        double subtotal = CalcularSubtotal(precios);
        double impuesto = CalcularImpuesto(subtotal);
        double total = subtotal + impuesto;
        Console.WriteLine($"El total de la venta es: ${total}");
    }

    // 3. Suma los productos y llama a calcular el impuesto.
    public static double CalcularSubtotal(double[] precios)
    {
        Console.WriteLine("--- Sumando precios para obtener el subtotal...");
        double subtotal = precios.Sum();
        return subtotal;
    }


    // 4. Función más interna: Calcula el impuesto.
    public static double CalcularImpuesto(double subtotal)
    {
        Console.WriteLine("------ Calculando el IVA...");
        return subtotal * 0.16; // Retorna el 16% de IVA
    }
}

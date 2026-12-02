/*
Reto 1 - Algoritmos y Lógica de Control: El Motor de la Aplicación

Núcleo lógico de una aplicación financiera que:
- Valida al usuario con usuario y contraseña (máximo 3 intentos).
- Calcula el IVA de un producto según el tipo elegido.
- Genera la tabla de amortización de un préstamo con sus cuotas mensuales.

Si el usuario introduce un dato incorrecto, se le vuelve a pedir
sin que el programa termine.
*/
using System;
class Programacion
{
    static void Main(string[] args)
    {
        // Constantes: tipos de IVA y datos de acceso
        const double IVA_GENERAL = 0.21;
        const double IVA_REDUCIDO = 0.10;
        const double IVA_SUPERREDUCIDO = 0.04;

        const string USUARIO = "alumno";
        const string CONTRASEÑA = "dam2026";
        const int MAX_INTENTOS = 3;

        Console.WriteLine("================================");
        Console.WriteLine("     APLICACIÓN FINANCIERA");
        Console.WriteLine("================================");

        // ---------- 1. VALIDACIÓN DEL USUARIO ----------
        // Se repite mientras no acierte y le queden intentos.
        bool accesoPermitido = false;
        int intentos = 0;

        while (!accesoPermitido && intentos < MAX_INTENTOS)
        {
            Console.Write("Dime tu usuario: ");
            string usuario = (Console.ReadLine() ?? "").Trim().ToLower();
            Console.Write("Dime tu contraseña: ");
            string contraseña = Console.ReadLine() ?? "";

            if (usuario == USUARIO && contraseña == CONTRASEÑA)
            {
                accesoPermitido = true;
                Console.WriteLine("Acceso permitido");
            }
            else
            {
                intentos++;
                Console.WriteLine($"Acceso denegado. Te quedan {MAX_INTENTOS - intentos} intentos");
            }
        }

        // Si ha agotado los intentos, el programa termina aquí.
        if (!accesoPermitido)
        {
            Console.WriteLine("Has agotado los intentos. Programa bloqueado.");
            return;
        }

        // ---------- 2. MENÚ PRINCIPAL ----------
        int opcion = -1;

        while (opcion != 0)
        {
            Console.WriteLine();
            Console.WriteLine("________________________________");
            Console.WriteLine("1. Calcular IVA de un producto");
            Console.WriteLine("2. Tabla de amortización de un préstamo");
            Console.WriteLine("0. Salir");
            Console.Write("Elige una opción: ");

            // Si escribe algo que no es un número entero, int.Parse lanza
            // una excepción. La capturamos para que el programa no se cierre.
            try
            {
                opcion = int.Parse(Console.ReadLine() ?? "");
            }
            catch (Exception)
            {
                opcion = -1; // valor no válido, irá al default del switch
            }

            switch (opcion)
            {
                case 1:
                    // ---------- CÁLCULO DEL IVA ----------
                    double precioSinIVA;
                    Console.Write("Introduce el precio del producto sin IVA: ");
                    while (!double.TryParse(Console.ReadLine(), out precioSinIVA) || precioSinIVA <= 0)
                    {
                        Console.Write("Error. El precio debe ser un número mayor que cero: ");
                    }

                    Console.WriteLine("Selecciona el tipo de IVA:");
                    Console.WriteLine("1. IVA general (21%)");
                    Console.WriteLine("2. IVA reducido (10%)");
                    Console.WriteLine("3. IVA superreducido (4%)");

                    int opcionIVA;
                    while (!int.TryParse(Console.ReadLine(), out opcionIVA) || opcionIVA < 1 || opcionIVA > 3)
                    {
                        Console.Write("Opción de IVA no válida. Elige 1, 2 o 3: ");
                    }

                    double iva = 0;
                    if (opcionIVA == 1)
                    {
                        iva = precioSinIVA * IVA_GENERAL;
                    }
                    else if (opcionIVA == 2)
                    {
                        iva = precioSinIVA * IVA_REDUCIDO;
                    }
                    else
                    {
                        iva = precioSinIVA * IVA_SUPERREDUCIDO;
                    }

                    double precioFinal = precioSinIVA + iva;

                    // Casting de double a int: se queda solo con la parte entera
                    int eurosEnteros = (int)precioFinal;

                    Console.WriteLine($"IVA: {iva:F2} euros");
                    Console.WriteLine($"Precio final: {precioFinal:F2} euros");
                    Console.WriteLine($"Precio final sin céntimos: {eurosEnteros} euros");
                    break;

                case 2:
                    // ---------- TABLA DE AMORTIZACIÓN ----------
                    double capital;
                    Console.Write("¿Cuánto dinero pides prestado?: ");
                    while (!double.TryParse(Console.ReadLine(), out capital) || capital <= 0)
                    {
                        Console.Write("Error. Dame una cantidad mayor que cero: ");
                    }

                    double interesAnual;
                    Console.Write("¿Qué interés anual tiene (%)?: ");
                    while (!double.TryParse(Console.ReadLine(), out interesAnual) || interesAnual < 0 || interesAnual > 100)
                    {
                        Console.Write("Error. Dame un interés entre 0 y 100: ");
                    }

                    int meses;
                    Console.Write("¿En cuántos meses lo quieres devolver?: ");
                    while (!int.TryParse(Console.ReadLine(), out meses) || meses <= 0 || meses > 600)
                    {
                        Console.Write("Error. Dame un número de meses entre 1 y 600: ");
                    }

                    // El interés viene en % anual: se pasa a tanto por uno mensual.
                    double interesMensual = interesAnual / 100 / 12;

                    // Cuota fija mensual (sistema francés):
                    //
                    //   cuota = capital * i / (1 - (1 + i)^(-meses))
                    //
                    // donde i es el interés mensual. Con esta fórmula todas las
                    // cuotas son iguales: al principio se pagan más intereses y
                    // al final se devuelve más capital.
                    // Si el interés es 0 la fórmula dividiría entre cero, así
                    // que en ese caso solo se reparte el capital entre los meses.
                    double cuota;
                    if (interesMensual == 0)
                    {
                        cuota = capital / meses;
                    }
                    else
                    {
                        cuota = capital * interesMensual / (1 - Math.Pow(1 + interesMensual, -meses));
                    }
                    cuota = Math.Round(cuota, 2);

                    Console.WriteLine($"Tu cuota mensual será de {cuota:F2} euros");
                    Console.WriteLine("________________________________________________________");
                    Console.WriteLine("Mes\tCuota\t\tIntereses\tCapital\t\tPendiente");

                    double saldoPendiente = capital;
                    double totalIntereses = 0;

                    for (int mes = 1; mes <= meses; mes++)
                    {
                        // Intereses del mes: se calculan sobre lo que queda por pagar
                        double intereses = Math.Round(saldoPendiente * interesMensual, 2);
                        // El resto de la cuota es el capital que se devuelve
                        double capitalDevuelto = cuota - intereses;
                        double cuotaMes = cuota;

                        // En el último mes se paga justo lo que queda, para que
                        // el saldo termine en 0 a pesar de los redondeos.
                        if (mes == meses)
                        {
                            capitalDevuelto = saldoPendiente;
                            cuotaMes = capitalDevuelto + intereses;
                        }

                        saldoPendiente = Math.Round(saldoPendiente - capitalDevuelto, 2);
                        totalIntereses += intereses;

                        Console.WriteLine($"{mes}\t{cuotaMes:F2}\t\t{intereses:F2}\t\t{capitalDevuelto:F2}\t\t{saldoPendiente:F2}");
                    }

                    Console.WriteLine("________________________________________________________");
                    Console.WriteLine($"Total de intereses: {totalIntereses:F2} euros");
                    Console.WriteLine($"Total pagado: {capital + totalIntereses:F2} euros");
                    break;

                case 0:
                    Console.WriteLine("¡Hasta pronto!");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }
    }
}
using System;

class ProgramaAumentos
{
    static void Main()
    {
        int codigo;
        int operarios = 0, tecnicos = 0, profesionales = 0;
        float op_acum_net = 0, tec_acum_net = 0, pro_acum_net = 0;

        do
        {
            codigo = MenuPrincipal();

            if (codigo == 9)
            {
                Console.WriteLine("Registro Total");
                break;
            }

            if (codigo != 1 && codigo != 2 && codigo != 3)
            {
                Console.WriteLine("Código no válido, digitelo nuevamente");
                continue;
            }

            long cedula = LeerCedula();
            string nombre = LeerNombre();
            float salarioHora = LeerSalarioHora();
            int horas = LeerHoras();

            float neto = CalcularSalario(codigo, cedula, nombre, salarioHora, horas);

            switch (codigo)
            {
                case 1:
                    operarios++;
                    op_acum_net += neto;
                    break;
                case 2:
                    tecnicos++;
                    tec_acum_net += neto;
                    break;
                case 3:
                    profesionales++;
                    pro_acum_net += neto;
                    break;
            }

            Console.WriteLine("\nPresione ENTER para continuar...");
            Console.ReadLine();
            Console.Clear();

        } while (codigo != 9);

        MostrarTotales(operarios, op_acum_net, tecnicos, tec_acum_net, profesionales, pro_acum_net);
    }

    //  MÉTODOS 

    static int MenuPrincipal()
    {
        Console.WriteLine("Programa de Aumentos Salariales");
        Console.WriteLine(@"Ingrese el código de empleado:
    1. Operario
    2. Técnico
    3. Profesional
    9. Salir");
        return int.Parse(Console.ReadLine());
    }

    static long LeerCedula()
    {
        long cedula;
        do
        {
            Console.WriteLine("Ingrese el número de cédula:");
            cedula = long.Parse(Console.ReadLine());
            if (cedula >= 100000000 && cedula <= 999999999) break;
            Console.WriteLine("Cédula no válida, digitela nuevamente.");
        } while (true);

        return cedula;
    }

    static string LeerNombre()
    {
        Console.WriteLine("Ingrese el nombre del empleado:");
        return Console.ReadLine();
    }

    static float LeerSalarioHora()
    {
        Console.WriteLine("Ingrese el salario actual por hora:");
        return float.Parse(Console.ReadLine());
    }

    static int LeerHoras()
    {
        Console.WriteLine("Ingrese las horas trabajadas:");
        return int.Parse(Console.ReadLine());
    }

    static float CalcularSalario(int codigo, long cedula, string nombre, float salarioHora, int horas)
    {
        float aumento = 0;
        string tipo = "";
        switch (codigo)
        {
            case 1: aumento = 0.15f; tipo = "Operario"; break;
            case 2: aumento = 0.10f; tipo = "Técnico"; break;
            case 3: aumento = 0.05f; tipo = "Profesional"; break;
        }

        float ordinario = salarioHora * horas;
        float bruto = ordinario * (1 + aumento);
        float deduccion = bruto * 0.0917f;
        float neto = bruto - deduccion;

        Console.WriteLine(
            $"Empleado: {nombre}\n" +
            $"Cédula: {cedula}\n" +
            $"Tipo: {tipo}\n" +
            $"Salario por hora: {salarioHora}\n" +
            $"Cantidad de horas: {horas}\n" +
            $"Salario Ordinario: {ordinario}\n" +
            $"Aumento: {aumento * 100}%\n" +
            $"Salario Bruto: {bruto}\n" +
            $"Deducciones caja: {deduccion}\n" +
            $"Salario Neto: {neto}");

        return neto;
    }

    static void MostrarTotales(int operarios, float op_acum_net,
                               int tecnicos, float tec_acum_net,
                               int profesionales, float pro_acum_net)
    {
        Console.WriteLine("\n==== RESUMEN FINAL ====");
        if (operarios > 0)
            Console.WriteLine($"Operarios: {operarios}\nAcumulado Neto: {op_acum_net}\nPromedio Neto: {op_acum_net / operarios}\n");
        if (tecnicos > 0)
            Console.WriteLine($"Técnicos: {tecnicos}\nAcumulado Neto: {tec_acum_net}\nPromedio Neto: {tec_acum_net / tecnicos}\n");
        if (profesionales > 0)
            Console.WriteLine($"Profesionales: {profesionales}\nAcumulado Neto: {pro_acum_net}\nPromedio Neto: {pro_acum_net / profesionales}\n");

        Console.WriteLine("Saliendo del programa... ¡Muchas gracias!");
    }
}

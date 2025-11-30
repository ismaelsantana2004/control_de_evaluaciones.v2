using System;
using System.Collections.Generic;
using System.Linq;

namespace ControlEvaluaciones
{
    /// <summary>
    /// Clase principal que demuestra el uso del sistema de control de evaluaciones
    /// Implementa polimorfismo y herencia
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║   SISTEMA DE CONTROL DE EVALUACIONES - PROGRAMACIÓN I         ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");

            // Mostrar guía de uso
            MostrarGuiaDeUso();

            // Lista de alumnos usando polimorfismo
            List<Promedio> alumnos = new List<Promedio>();

            // Crear algunos alumnos de tipo PromedioProgramacion
            PromedioProgramacion alumno1 = new PromedioProgramacion(
                1, "2024-001", "Juan Carlos", "Pérez García", 
                "809-555-0101", "Calle Principal #123, Santo Domingo",
                16, 17, 18, 19, 18, 3, 0);
            alumno1.CalcularBonificacionPorProyectos();

            PromedioProgramacion alumno2 = new PromedioProgramacion(
                2, "2024-002", "María Fernanda", "López Martínez",
                "809-555-0102", "Av. Independencia #456, Santo Domingo",
                14, 15, 16, 17, 16, 2, 0);
            alumno2.CalcularBonificacionPorProyectos();

            PromedioProgramacion alumno3 = new PromedioProgramacion(
                3, "2024-003", "Carlos Eduardo", "Ramírez Santos",
                "809-555-0103", "Calle Duarte #789, Santo Domingo",
                12, 13, 14, 15, 14, 1, 0);
            alumno3.CalcularBonificacionPorProyectos();

            PromedioProgramacion alumno4 = new PromedioProgramacion(
                4, "2024-004", "Ana Gabriela", "Torres Díaz",
                "809-555-0104", "Av. Máximo Gómez #234, Santo Domingo",
                8, 9, 10, 11, 10, 0, 0);
            alumno4.CalcularBonificacionPorProyectos();

            PromedioProgramacion alumno5 = new PromedioProgramacion(
                5, "2024-005", "Luis Miguel", "Hernández Cruz",
                "809-555-0105", "Calle Mella #567, Santo Domingo",
                7, 8, 9, 10, 8, 0, 0);
            alumno5.CalcularBonificacionPorProyectos();

            // Agregar alumnos a la lista
            alumnos.Add(alumno1);
            alumnos.Add(alumno2);
            alumnos.Add(alumno3);
            alumnos.Add(alumno4);
            alumnos.Add(alumno5);

            // Ciclo para registrar múltiples alumnos
            bool continuar = true;
            while (continuar)
            {
                Console.WriteLine("\n¿Desea registrar un nuevo alumno? (s/n): ");
                string respuesta = Console.ReadLine();

                if (respuesta.ToLower() == "s")
                {
                    Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║             REGISTRAR NUEVO ALUMNO                             ║");
                    Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");
                    
                    PromedioProgramacion nuevoAlumno = RegistrarAlumno();
                    alumnos.Add(nuevoAlumno);
                    
                    Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║          ALUMNO REGISTRADO EXITOSAMENTE                        ║");
                    Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
                    
                    // Mostrar cuadro estadístico actualizado
                    MostrarCuadroEstadistico(alumnos);
                }
                else
                {
                    continuar = false;
                }
            }

            Console.WriteLine("\n\n╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║          ¡Gracias por usar el sistema!                         ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }

        /// <summary>
        /// Muestra la guía de uso del sistema
        /// </summary>
        static void MostrarGuiaDeUso()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    GUÍA DE USO RÁPIDA                          ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");
            
            Console.WriteLine("Al registrar un alumno, deberá ingresar los siguientes datos:\n");
            
            Console.WriteLine("┌────────────────────────────┬──────────────┬─────────────────────┐");
            Console.WriteLine("│ CAMPO                      │ TIPO         │ EJEMPLO             │");
            Console.WriteLine("├────────────────────────────┼──────────────┼─────────────────────┤");
            Console.WriteLine("│ ID del estudiante          │ NÚMERO       │ 6                   │");
            Console.WriteLine("│ Matrícula                  │ TEXTO        │ 2024-006            │");
            Console.WriteLine("│ Nombre                     │ TEXTO        │ Ismael              │");
            Console.WriteLine("│ Apellido                   │ TEXTO        │ García              │");
            Console.WriteLine("│ Teléfono                   │ TEXTO        │ 809-555-0106        │");
            Console.WriteLine("│ Dirección                  │ TEXTO        │ Calle Ejemplo #123  │");
            Console.WriteLine("│ Evaluación Práctica 1 (15%)│ NÚMERO       │ 15                  │");
            Console.WriteLine("│ Evaluación Práctica 2 (20%)│ NÚMERO       │ 16                  │");
            Console.WriteLine("│ Evaluación Práctica 3 (25%)│ NÚMERO       │ 17                  │");
            Console.WriteLine("│ Evaluación 4 (30%)         │ NÚMERO       │ 18                  │");
            Console.WriteLine("│ Nota Actitudinal (10%)     │ NÚMERO       │ 16                  │");
            Console.WriteLine("│ Proyectos realizados       │ NÚMERO       │ 2                   │");
            Console.WriteLine("└────────────────────────────┴──────────────┴─────────────────────┘\n");
            
            Console.WriteLine("NOTAS IMPORTANTES:");
            Console.WriteLine("  ✓ Las notas van de 0 a 20");
            Console.WriteLine("  ✓ Cada proyecto otorga 0.5 puntos extra (máximo 2 puntos)");
            Console.WriteLine("  ✓ La nota mínima para aprobar es 10.5");
            Console.WriteLine("  ✓ El promedio máximo permitido es 20 puntos\n");
            Console.WriteLine("══════════════════════════════════════════════════════════════════\n");
        }

        /// <summary>
        /// Muestra el cuadro estadístico con información de todos los alumnos
        /// </summary>
        static void MostrarCuadroEstadistico(List<Promedio> alumnos)
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                  CUADRO ESTADÍSTICO                            ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");

            // Calcular estadísticas
            var promedios = alumnos.Select(a => a.CalcularPromedio()).ToList();
            double sumaPromedios = promedios.Sum();
            double promedioMasAlto = promedios.Max();
            double promedioMasBajo = promedios.Min();
            int totalAprobados = alumnos.Count(a => a.EstaAprobado());
            int totalDesaprobados = alumnos.Count - totalAprobados;
            double promedioGeneral = sumaPromedios / alumnos.Count;

            // Mostrar estadísticas
            Console.WriteLine($"{"Total de Alumnos:",-30} {alumnos.Count}");
            Console.WriteLine($"{"Suma de Promedios:",-30} {sumaPromedios:F2}");
            Console.WriteLine($"{"Promedio Más Alto:",-30} {promedioMasAlto:F2}");
            Console.WriteLine($"{"Promedio Más Bajo:",-30} {promedioMasBajo:F2}");
            Console.WriteLine($"{"Promedio General:",-30} {promedioGeneral:F2}");
            Console.WriteLine($"{"Total de Aprobados:",-30} {totalAprobados}");
            Console.WriteLine($"{"Total de Desaprobados:",-30} {totalDesaprobados}");

            // Mostrar listado de alumnos con sus promedios
            Console.WriteLine("\n" + new string('─', 70));
            Console.WriteLine($"{"NOMBRE",-40} {"PROMEDIO",10} {"ESTADO",15}");
            Console.WriteLine(new string('─', 70));

            foreach (var alumno in alumnos.OrderByDescending(a => a.CalcularPromedio()))
            {
                string estado = alumno.EstaAprobado() ? "APROBADO" : "DESAPROBADO";
                Console.WriteLine($"{alumno.NombreCompleto,-40} {alumno.CalcularPromedio(),10:F2} {estado,15}");
            }
            Console.WriteLine(new string('─', 70));
        }

        /// <summary>
        /// Permite registrar un nuevo alumno ingresando datos por consola
        /// </summary>
        static PromedioProgramacion RegistrarAlumno()
        {
            Console.Write("Ingrese ID del estudiante: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ingrese matrícula: ");
            string matricula = Console.ReadLine();

            Console.Write("Ingrese nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Ingrese apellido: ");
            string apellido = Console.ReadLine();

            Console.Write("Ingrese teléfono: ");
            string telefono = Console.ReadLine();

            Console.Write("Ingrese dirección: ");
            string direccion = Console.ReadLine();

            Console.Write("Ingrese nota de Evaluación Práctica 1 (15%): ");
            double eval1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese nota de Evaluación Práctica 2 (20%): ");
            double eval2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese nota de Evaluación Práctica 3 (25%): ");
            double eval3 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese nota de Evaluación 4 (30%): ");
            double eval4 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese nota Actitudinal (10%): ");
            double notaAct = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese cantidad de proyectos realizados: ");
            int proyectos = Convert.ToInt32(Console.ReadLine());

            PromedioProgramacion alumno = new PromedioProgramacion(
                id, matricula, nombre, apellido, telefono, direccion,
                eval1, eval2, eval3, eval4, notaAct, proyectos, 0);
            
            alumno.CalcularBonificacionPorProyectos();

            Console.WriteLine("\n¡Alumno registrado exitosamente!");
            return alumno;
        }
    }
}
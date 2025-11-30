using System;

namespace ControlEvaluaciones
{
    /// <summary>
    /// Clase derivada que representa el promedio específico para el curso de Programación
    /// Hereda de la clase base Promedio
    /// </summary>
    public class PromedioProgramacion : Promedio
    {
        // Atributos adicionales específicos para Programación
        private int proyectosRealizados;
        private double bonificacionExtra;

        // Constructor por defecto
        public PromedioProgramacion() : base()
        {
            this.proyectosRealizados = 0;
            this.bonificacionExtra = 0.0;
        }

        // Constructor con parámetros
        public PromedioProgramacion(int id, string matricula, string nombre, string apellido,
                                   string telefono, string direccion, double eval1, double eval2, 
                                   double eval3, double eval4, double notaActitudinal,
                                   int proyectos, double bonificacion)
            : base(id, matricula, nombre, apellido, telefono, direccion, eval1, eval2, eval3, eval4, notaActitudinal)
        {
            this.proyectosRealizados = proyectos;
            this.bonificacionExtra = bonificacion;
        }

        // Propiedades adicionales
        public int ProyectosRealizados
        {
            get { return proyectosRealizados; }
            set { proyectosRealizados = value; }
        }

        public double BonificacionExtra
        {
            get { return bonificacionExtra; }
            set { bonificacionExtra = value; }
        }

        // Sobrescritura del método CalcularPromedio (Polimorfismo)
        // Incluye bonificación por proyectos realizados
        public override double CalcularPromedio()
        {
            double promedioBase = base.CalcularPromedio();
            double promedioConBonificacion = promedioBase + bonificacionExtra;
            
            // El promedio no puede exceder 20
            return Math.Min(promedioConBonificacion, 20.0);
        }

        // Sobrescritura del método MostrarInformacion (Polimorfismo)
        public override void MostrarInformacion()
        {
            Console.WriteLine("\n=== CURSO DE PROGRAMACIÓN ===");
            base.MostrarInformacion();
            Console.WriteLine($"Proyectos Realizados: {proyectosRealizados}");
            Console.WriteLine($"Bonificación Extra: {bonificacionExtra:F2}");
            Console.WriteLine($"Promedio Final con Bonificación: {CalcularPromedio():F2}");
        }

        // Método específico para calcular bonificación automática
        public void CalcularBonificacionPorProyectos()
        {
            // Por cada proyecto realizado, se otorga 0.5 puntos extra (máximo 2 puntos)
            bonificacionExtra = Math.Min(proyectosRealizados * 0.5, 2.0);
        }
    }
}

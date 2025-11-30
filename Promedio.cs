using System;

namespace ControlEvaluaciones
{
    /// <summary>
    /// Clase base que representa el promedio de un alumno con todos sus datos
    /// </summary>
    public class Promedio
    {
        // Atributos privados - Datos del Estudiante
        private int id;
        private string matricula;
        private string nombre;
        private string apellido;
        private string telefono;
        private string direccion;
        private DateTime fechaCreado;
        private DateTime fechaModificado;
        
        // Atributos privados - Evaluaciones
        private double evaluacion1;
        private double evaluacion2;
        private double evaluacion3;
        private double evaluacion4;
        private double notaActitudinal;

        // Constructor por defecto
        public Promedio()
        {
            this.id = 0;
            this.matricula = "";
            this.nombre = "";
            this.apellido = "";
            this.telefono = "";
            this.direccion = "";
            this.fechaCreado = DateTime.Now;
            this.fechaModificado = DateTime.Now;
            this.evaluacion1 = 0.0;
            this.evaluacion2 = 0.0;
            this.evaluacion3 = 0.0;
            this.evaluacion4 = 0.0;
            this.notaActitudinal = 0.0;
        }

        // Constructor con parámetros
        public Promedio(int id, string matricula, string nombre, string apellido, 
                       string telefono, string direccion, double eval1, double eval2, 
                       double eval3, double eval4, double notaActitudinal)
        {
            this.id = id;
            this.matricula = matricula;
            this.nombre = nombre;
            this.apellido = apellido;
            this.telefono = telefono;
            this.direccion = direccion;
            this.fechaCreado = DateTime.Now;
            this.fechaModificado = DateTime.Now;
            this.evaluacion1 = eval1;
            this.evaluacion2 = eval2;
            this.evaluacion3 = eval3;
            this.evaluacion4 = eval4;
            this.notaActitudinal = notaActitudinal;
        }

        // Propiedades (Getters y Setters) - Datos del Estudiante
        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Matricula
        {
            get { return matricula; }
            set { matricula = value; }
        }

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public string Apellido
        {
            get { return apellido; }
            set { apellido = value; }
        }

        public string Telefono
        {
            get { return telefono; }
            set { telefono = value; }
        }

        public string Direccion
        {
            get { return direccion; }
            set { direccion = value; }
        }

        public DateTime FechaCreado
        {
            get { return fechaCreado; }
            set { fechaCreado = value; }
        }

        public DateTime FechaModificado
        {
            get { return fechaModificado; }
            set { fechaModificado = value; }
        }

        // Propiedades (Getters y Setters) - Evaluaciones
        public string NombreCompleto
        {
            get { return nombre + " " + apellido; }
        }

        public double Evaluacion1
        {
            get { return evaluacion1; }
            set { evaluacion1 = value; }
        }

        public double Evaluacion2
        {
            get { return evaluacion2; }
            set { evaluacion2 = value; }
        }

        public double Evaluacion3
        {
            get { return evaluacion3; }
            set { evaluacion3 = value; }
        }

        public double Evaluacion4
        {
            get { return evaluacion4; }
            set { evaluacion4 = value; }
        }

        public double NotaActitudinal
        {
            get { return notaActitudinal; }
            set { notaActitudinal = value; }
        }

        // Método virtual para calcular el promedio
        // Fórmula: 15% eval1 + 20% eval2 + 25% eval3 + 30% eval4 + 10% actitudinal
        public virtual double CalcularPromedio()
        {
            return (evaluacion1 * 0.15) + (evaluacion2 * 0.20) + (evaluacion3 * 0.25) + 
                   (evaluacion4 * 0.30) + (notaActitudinal * 0.10);
        }

        // Método para determinar si el alumno está aprobado
        public virtual bool EstaAprobado()
        {
            return CalcularPromedio() >= 10.5;
        }

        // Método para mostrar información del alumno
        public virtual void MostrarInformacion()
        {
            Console.WriteLine($"ID: {id}");
            Console.WriteLine($"Matrícula: {matricula}");
            Console.WriteLine($"Nombre Completo: {nombre} {apellido}");
            Console.WriteLine($"Teléfono: {telefono}");
            Console.WriteLine($"Dirección: {direccion}");
            Console.WriteLine($"Fecha Creado: {fechaCreado:dd/MM/yyyy HH:mm}");
            Console.WriteLine($"Fecha Modificado: {fechaModificado:dd/MM/yyyy HH:mm}");
            Console.WriteLine($"Evaluación Práctica 1 (15%): {evaluacion1:F2}");
            Console.WriteLine($"Evaluación Práctica 2 (20%): {evaluacion2:F2}");
            Console.WriteLine($"Evaluación Práctica 3 (25%): {evaluacion3:F2}");
            Console.WriteLine($"Evaluación 4 (30%): {evaluacion4:F2}");
            Console.WriteLine($"Nota Actitudinal (10%): {notaActitudinal:F2}");
            Console.WriteLine($"Promedio Final: {CalcularPromedio():F2}");
            Console.WriteLine($"Estado: {(EstaAprobado() ? "APROBADO" : "DESAPROBADO")}");
        }
    }
}

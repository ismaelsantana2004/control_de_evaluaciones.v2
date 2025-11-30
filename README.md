# SISTEMA DE CONTROL DE EVALUACIONES - PROGRAMACIÓN I

## 🎯 Descripción del Proyecto

Este proyecto implementa un sistema completo de control de evaluaciones para un curso de Programación I, combinando **información completa del estudiante** con **gestión de evaluaciones**, utilizando los principios fundamentales de Programación Orientada a Objetos (POO):

- **✅ Encapsulación**: Atributos privados con propiedades públicas (getters/setters)
- **✅ Herencia**: La clase `PromedioProgramacion` hereda de la clase base `Promedio`
- **✅ Polimorfismo**: Métodos virtuales sobrescritos para comportamiento específico
- **✅ Abstracción**: Separación de interfaz e implementación

## 📁 Estructura del Proyecto

```
ControlEvaluaciones/
│
├── Promedio.cs                 # Clase base (13 atributos)
├── PromedioProgramacion.cs     # Clase derivada (herencia)
├── Program.cs                  # Programa principal
└── README.md                   # Este archivo
```

## ⭐ Características Principales

### Clase Base: Promedio

**Atributos de Estudiante (8):**
- `id` (int): Identificador único del estudiante
- `matricula` (string): Matrícula del estudiante
- `nombre` (string): Nombre del estudiante
- `apellido` (string): Apellido del estudiante
- `telefono` (string): Número de teléfono
- `direccion` (string): Dirección completa
- `fechaCreado` (DateTime): Fecha de creación del registro
- `fechaModificado` (DateTime): Fecha de última modificación

**Atributos de Evaluación (5):**
- `evaluacion1` (double): Evaluación Práctica 1
- `evaluacion2` (double): Evaluación Práctica 2
- `evaluacion3` (double): Evaluación Práctica 3
- `evaluacion4` (double): Evaluación 4
- `notaActitudinal` (double): Nota Actitudinal

**Total: 13 atributos privados**

**Funcionalidades:**
- Calcula promedio con ponderaciones:
  - Evaluación Práctica 1: **15%**
  - Evaluación Práctica 2: **20%**
  - Evaluación Práctica 3: **25%**
  - Evaluación 4: **30%**
  - Nota Actitudinal: **10%**
- Determina si el alumno está aprobado (promedio >= 10.5)
- Muestra información completa del estudiante y evaluaciones

### Clase Derivada: PromedioProgramacion

**Hereda todos los atributos de `Promedio` y agrega:**
- `proyectosRealizados` (int): Cantidad de proyectos completados
- `bonificacionExtra` (double): Puntos extras ganados

**Funcionalidades adicionales:**
- Sobrescribe `CalcularPromedio()` para incluir bonificación
- Sobrescribe `MostrarInformacion()` para mostrar datos extra
- Bonificación automática: **0.5 puntos por proyecto** (máximo 2 puntos)

### Cuadro Estadístico

El sistema genera automáticamente estadísticas completas:
- **Suma de promedios**: Total acumulado de todos los alumnos
- **Promedio más alto**: Mejor calificación del curso
- **Promedio más bajo**: Calificación más baja del curso
- **Promedio general**: Media aritmética del curso
- **Total de aprobados**: Alumnos con promedio >= 10.5
- **Total de desaprobados**: Alumnos con promedio < 10.5
- **Listado ordenado**: Alumnos ordenados por promedio (descendente)

## 📋 Ejemplo de Uso

### Crear un nuevo alumno

```csharp
PromedioProgramacion alumno = new PromedioProgramacion(
    1,                          // ID
    "2024-001",                // Matrícula
    "Juan Carlos",             // Nombre
    "Pérez García",            // Apellido
    "809-555-0101",            // Teléfono
    "Calle Principal #123",    // Dirección
    16, 17, 18, 19,            // Evaluaciones 1-4
    18,                        // Nota Actitudinal
    3,                         // Proyectos Realizados
    0                          // Bonificación (se calcula auto)
);

// Calcular bonificación automáticamente
alumno.CalcularBonificacionPorProyectos();

// Mostrar información completa
alumno.MostrarInformacion();
```

### Salida Esperada

```
=== CURSO DE PROGRAMACIÓN ===
ID: 1
Matrícula: 2024-001
Nombre Completo: Juan Carlos Pérez García
Teléfono: 809-555-0101
Dirección: Calle Principal #123
Fecha Creado: 29/11/2024 03:32
Fecha Modificado: 29/11/2024 03:32
Evaluación Práctica 1 (15%): 16.00
Evaluación Práctica 2 (20%): 17.00
Evaluación Práctica 3 (25%): 18.00
Evaluación 4 (30%): 19.00
Nota Actitudinal (10%): 18.00
Promedio Final: 17.95
Proyectos Realizados: 3
Bonificación Extra: 1.50
Promedio Final con Bonificación: 19.45
Estado: APROBADO
```

## 🚀 Cómo Compilar y Ejecutar

### Opción 1: Usando .NET CLI (Recomendado)

```bash
# Crear proyecto nuevo
dotnet new console -n ControlEvaluaciones

# Entrar al directorio
cd ControlEvaluaciones

# Copiar los 3 archivos .cs a esta carpeta

# Compilar
dotnet build

# Ejecutar
dotnet run
```

### Opción 2: Usando Visual Studio

1. Crear un nuevo proyecto de Consola en C#
2. Agregar los tres archivos .cs al proyecto
3. Compilar y ejecutar (F5)

### Opción 3: Usando Visual Studio Code

```bash
# Opción A: Crear proyecto
dotnet new console -n ControlEvaluaciones
cd ControlEvaluaciones
code .
# Copiar archivos .cs
dotnet run

# Opción B: Desde archivos existentes
# Copiar los 3 archivos .cs a una carpeta
# Abrir la carpeta en VS Code
# Terminal → dotnet run
```

### Opción 4: Compilador CSC (Windows)

```bash
csc /out:ControlEvaluaciones.exe Promedio.cs PromedioProgramacion.cs Program.cs
./ControlEvaluaciones.exe
```

## 🎓 Conceptos de POO Implementados

### 1. **Encapsulación** 
- **13 atributos privados** en la clase `Promedio`
- Acceso controlado mediante **propiedades públicas** (get/set)
- Protección de la integridad de los datos
- Ejemplo:
  ```csharp
  private int id;
  public int Id
  {
      get { return id; }
      set { id = value; }
  }
  ```

### 2. **Herencia**
- `PromedioProgramacion` **extiende** `Promedio`
- Reutiliza los 13 atributos y métodos de la clase base
- Agrega funcionalidad específica (proyectos y bonificación)
- Uso de `base()` para llamar al constructor padre
- Ejemplo:
  ```csharp
  public class PromedioProgramacion : Promedio
  {
      // Hereda: id, matricula, nombre, apellido, telefono,
      //         direccion, fechas, evaluaciones, etc.
      
      // Agrega nuevos atributos
      private int proyectosRealizados;
      private double bonificacionExtra;
  }
  ```

### 3. **Polimorfismo**
- Métodos **virtuales** en la clase base (`virtual`)
- Métodos **sobrescritos** en la clase derivada (`override`)
- Mismo método, comportamiento diferente según la clase
- Ejemplo:
  ```csharp
  // En Promedio (clase base)
  public virtual double CalcularPromedio()
  {
      return (evaluacion1 * 0.15) + (evaluacion2 * 0.20) + ...;
  }
  
  // En PromedioProgramacion (clase derivada)
  public override double CalcularPromedio()
  {
      double promedioBase = base.CalcularPromedio();
      return Math.Min(promedioBase + bonificacionExtra, 20.0);
  }
  ```

### 4. **Abstracción**
- Interfaz pública simple y clara
- Detalles de implementación ocultos
- Separación entre **qué hace** y **cómo lo hace**

## 📊 Información del Proyecto

### Estadísticas

- **Total de Archivos**: 3 archivos .cs
- **Líneas de Código**: ~500+ líneas
- **Clases**: 2 (Promedio + PromedioProgramacion)
- **Atributos Totales**: 15 (13 en base + 2 en derivada)
- **Métodos Públicos**: 10+
- **Constructores**: 4 (2 por clase)

### Datos Incluidos por Alumno

**Información Personal (8 campos):**
- ID, Matrícula, Nombre, Apellido
- Teléfono, Dirección
- Fecha de Creación, Fecha de Modificación

**Información Académica (7 campos):**
- 4 Evaluaciones con ponderaciones
- Nota Actitudinal
- Proyectos Realizados
- Bonificación Extra

## 🔄 Actualizaciones Recientes

### Versión 2.0 - Integración Completa de Estudiante

**✅ Cambios Principales:**
- Integrados todos los atributos de la clase `Estudiante` en `Promedio`
- Total de atributos aumentó de 6 a **13**
- Agregados: ID, Matrícula, Nombre/Apellido separados, Teléfono, Dirección, Fechas
- Eliminado: atributo `nombreCompleto` (ahora es propiedad calculada)
- Actualizados todos los constructores y métodos
- Sistema ahora maneja información completa del estudiante

**🎯 Beneficios:**
- Mayor trazabilidad con ID y matrícula únicos
- Información de contacto completa
- Registro de auditoría con fechas
- Datos más profesionales y realistas
- Mayor práctica con POO avanzado

## 📝 Notas Adicionales

- El promedio final está limitado a un máximo de **20 puntos**
- La nota mínima para aprobar es **10.5**
- Los proyectos otorgan bonificación automática (**0.5 puntos cada uno**)
- El sistema incluye **5 alumnos pre-cargados** para demostración
- Todas las fechas se registran automáticamente al crear/modificar
- El sistema permite extensión fácil para otros tipos de cursos

## 🎯 Funcionalidades del Sistema

### Para el Profesor:
- ✅ Registro completo de estudiantes (13 campos)
- ✅ Seguimiento de 4 evaluaciones + nota actitudinal
- ✅ Cálculo automático de promedios ponderados
- ✅ Bonificación por proyectos realizados
- ✅ Estadísticas del curso en tiempo real
- ✅ Identificación rápida de aprobados/desaprobados
- ✅ Ordenamiento automático por rendimiento

### Validaciones Incluidas:
- ✅ Promedio máximo limitado a 20 puntos
- ✅ Bonificación máxima de 2 puntos (4 proyectos)
- ✅ Aprobación automática >= 10.5
- ✅ Registro de fechas automático
- ✅ Cálculo preciso con decimales

## 🛠️ Requisitos del Sistema

- **.NET SDK 6.0 o superior** (recomendado)
- **Visual Studio 2019+**, **VS Code**, o **Compilador CSC**
- **Windows, macOS o Linux**

## 📚 Recursos de Aprendizaje

Este proyecto es ideal para aprender:
- ✅ Herencia y jerarquía de clases
- ✅ Polimorfismo con métodos virtuales
- ✅ Encapsulación y propiedades
- ✅ Constructores y sobrecarga
- ✅ Colecciones y LINQ
- ✅ Formateo de salida en consola
- ✅ Manipulación de fechas (DateTime)

## 🤝 Contribuciones

Este es un proyecto educativo. Siéntete libre de:
- Agregar nuevas funcionalidades
- Mejorar la interfaz de usuario
- Implementar persistencia de datos
- Crear versión con base de datos
- Agregar más validaciones

## 📄 Licencia

Proyecto educativo - Libre uso para aprendizaje

## ✍️ Autor

**Tarea de Programación Orientada a Objetos**  
Caso Desarrollado 6: Sistema de Control de Evaluaciones  
Implementación con Polimorfismo y Herencia

---

## 📞 Soporte

Si encuentras problemas al compilar:
1. Verifica que tengas **.NET SDK** instalado: `dotnet --version`
2. Asegúrate de que los 3 archivos .cs estén en la misma carpeta
3. Revisa que el namespace sea `ControlEvaluaciones` en todos los archivos
4. Consulta la documentación en los archivos .docx incluidos

---

**✨ Sistema completo y funcional - Listo para usar ✨**

**Última actualización**: Noviembre 2024  
**Versión**: 2.0 (Integración completa Estudiante + Evaluaciones)
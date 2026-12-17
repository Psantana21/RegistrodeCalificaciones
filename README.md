
# Registro de Calificaciones

## Datos del estudiante

- **Nombre:** Paul Francisco Santana Alemam
- **Matrícula:** 2026-1834
- **Universidad:** Universidad Central del Este (UCE)
- **Maestro:** Gamalier Reyes del Carmen

## Descripción

Aplicación desarrollada en C# utilizando Windows Forms para registrar las calificaciones de los estudiantes, calcular sus promedios y determinar su estado académico.

El programa utiliza contadores, acumuladores, ErrorProvider y MessageBox para validar los datos y mostrar los resultados.

## Datos de entrada

- Matrícula.
- Nombre del estudiante.
- Nota 1.
- Nota 2.
- Nota 3.

## Proceso

- Validar los campos ingresados.
- Verificar que las notas estén entre 0 y 100.
- Calcular el promedio individual.
- Determinar si el estudiante está aprobado o reprobado.
- Actualizar los contadores y acumuladores.
- Calcular el promedio general y el promedio mayor.

**Fórmula:** Promedio = (Nota 1 + Nota 2 + Nota 3) / 3

El estudiante aprueba con un promedio de 70 o más.

## Datos de salida

- Promedio individual.
- Estado académico.
- Cantidad de aprobados.
- Cantidad de reprobados.
- Promedio general del curso.
- Promedio mayor.

## Funcionalidades

| Botón | Función |
|---|---|
| Registrar | Valida y registra las calificaciones. |
| Nuevo | Limpia los campos sin reiniciar los contadores. |
| Resumen | Presenta los resultados generales del curso. |
| Salir | Solicita confirmación para cerrar la aplicación. |

## Tecnologías utilizadas

- C#
- Windows Forms
- Visual Studio
- .NET
- ErrorProvider
- MessageBox
- GitHub

## Caso de prueba

| Estudiante | Nota 1 | Nota 2 | Nota 3 | Promedio |
|---|---:|---:|---:|---:|
| Ana Gómez | 90 | 85 | 95 | 90.00 |
| Luis Peña | 60 | 70 | 65 | 65.00 |
| Carla Díaz | 75 | 80 | 70 | 75.00 |

### Resultados esperados

- Estudiantes registrados: 3
- Aprobados: 2
- Reprobados: 1
- Promedio del curso: 76.67
- Promedio mayor: 90.00

## Capturas de pantalla

### 1. Formulario principal

Interfaz principal del sistema de registro de calificaciones.

![Dashboard](capturas/Dashboard.PNG)

### 2. Resultados del curso

Presentación del resumen general de las calificaciones registradas.

![Resultados](capturas/Resultados.PNG)

### 3. Estudiante reprobado

Mensaje de advertencia cuando el promedio es inferior a 70.

![Reprobado](capturas/Reprobado.PNG)

### 4. Validación de errores

Mensaje de error cuando existen campos inválidos.

![Error](capturas/Error.PNG)

### 5. Confirmación de salida

Mensaje de confirmación antes de cerrar la aplicación.

![Salida](capturas/Salida.PNG)

## Conclusión

Mediante esta práctica pude aplicar los conocimientos adquiridos sobre programación orientada a eventos, validación de datos, estructuras condicionales, contadores y acumuladores en C#.

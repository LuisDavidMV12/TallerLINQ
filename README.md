# 📚 Taller Educativo sobre LINQ (Language Integrated Query)

## 🎯 Objetivo del Taller

Aprender y aplicar los **conceptos básicos de LINQ en C#**. El objetivo es desarrollar habilidades para realizar consultas y manipular datos de manera uniforme en diversas fuentes, incluyendo colecciones en memoria y bases de datos, utilizando **LINQ to SQL**.

---

## 💻 Parte 1: Introducción a LINQ

### ¿Qué es LINQ?

**LINQ (Language Integrated Query)** es una poderosa característica de C# que permite escribir consultas de manera integrada y nativa dentro del lenguaje de programación. Permite consultar y manipular datos de **diversas fuentes** de manera uniforme (colecciones en memoria, bases de datos, XML, etc.), utilizando una sintaxis similar a SQL.

### Beneficios Clave de LINQ

* **Legibilidad:** Las consultas son expresivas, declarativas y fáciles de entender, ya que se integran directamente con el código C#.
* **Reutilización de Código:** Permite reutilizar la lógica de consulta sin necesidad de escribir código SQL o código de iteración manual para cada fuente de datos.
* **Integración y Seguridad:** Las consultas están integradas en el código de C#, ofreciendo comprobación de tipos en tiempo de compilación y facilitando la **depuración** y el **mantenimiento**.

### 🛠️ Creación del Proyecto de Consola

1.  Abrir **Visual Studio**.
2.  Crear un **Nuevo Proyecto de Consola**:
    * `Archivo` -> `Nuevo` -> `Proyecto...`
    * Elegir **Aplicación de Consola** (`.NET Core` o `.NET Framework`).
    * Nombrar el proyecto, por ejemplo, `TallerLINQ`.
    * Click en `Crear`.

### Ejemplo Práctico de Sintaxis Básica de LINQ

Este ejemplo muestra cómo se utiliza LINQ para filtrar una lista de números en memoria.

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // 1. Definir una lista de números
        List<int> numeros = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        // 2. Consulta LINQ para obtener números pares
        var numerosPares = from numero in numeros
                           where numero % 2 == 0
                           select numero;

        // 3. Mostrar resultados
        Console.WriteLine("Números Pares:");
        foreach (var numero in numerosPares)
        {
            Console.WriteLine(numero);
        }
    }
}

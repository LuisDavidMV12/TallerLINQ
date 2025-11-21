# 📚 Taller Educativo sobre LINQ (Language Integrated Query)

Este repositorio contiene los materiales, ejemplos de código y estructura para un taller educativo enfocado en **LINQ (Language Integrated Query)** en C#.

## 🎯 Objetivo del Taller

Aprender y aplicar los conceptos fundamentales de LINQ en C#. Desarrollar habilidades prácticas para realizar consultas eficientes tanto en colecciones en memoria como en bases de datos utilizando la sintaxis de consulta integrada de LINQ, incluyendo una introducción a **LINQ to SQL**.

---

## 💻 Prerrequisitos

Para seguir las prácticas y ejecutar los ejemplos de código, necesitarás tener instalado lo siguiente:

* **Visual Studio** (Versión 2019 o superior) o **Visual Studio Code** con la extensión de C#.
* **.NET SDK** (.NET Core o .NET Framework).
* **SQL Server Management Studio (SSMS)** o una herramienta similar para la configuración de la base de datos (**Solo necesario para la Parte 3: LINQ to SQL**).

---

## 📖 Estructura del Contenido

El taller está dividido en tres partes principales, cada una con su explicación, ejemplos de código y ejercicios prácticos.

### Parte 1: Introducción a LINQ

Esta sección cubre los conceptos básicos y la sintaxis fundamental de LINQ.

#### ¿Qué es LINQ?

**LINQ** es una potente característica de C# que permite escribir consultas directamente en el código para consultar y manipular datos de diversas fuentes (colecciones, bases de datos, XML, etc.) de manera uniforme.

#### Beneficios Clave:

* **Legibilidad:** Consultas expresivas que se asemejan al SQL.
* **Reutilización de Código:** Permite reutilizar lógica de consulta.
* **Integración:** Integración directa en C#, facilitando la depuración y el mantenimiento.

#### 📝 Ejemplo de Sintaxis Básica (Consulta de Números Pares)

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<int> numeros = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        
        // Consulta LINQ para obtener números pares
        var numerosPares = from numero in numeros
                           where numero % 2 == 0
                           select numero;

        Console.WriteLine("Números Pares:");
        foreach (var numero in numerosPares)
        {
            Console.WriteLine(numero);
        }
    }
}

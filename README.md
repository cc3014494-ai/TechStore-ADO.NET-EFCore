# TECHSTORE - Sistema de Gestión de Inventario y Ventas

## Descripción del proyecto

TechStore es un sistema desarrollado en C# que permite trabajar con productos, categorías, clientes y ventas utilizando una base de datos SQL Server.

El objetivo principal de este proyecto es comparar dos formas de acceso a datos: ADO.NET y Entity Framework Core, utilizando la misma base de datos y operaciones similares.

## Objetivos

- Implementar operaciones de inventario y ventas.
- Utilizar ADO.NET para ejecutar consultas SQL.
- Implementar Entity Framework Core para gestionar los datos.
- Trabajar con el enfoque Database First.
- Realizar pruebas de rendimiento.
- Comparar los resultados obtenidos con ambas tecnologías.

## Tecnologías utilizadas

- C#
- .NET 8
- SQL Server
- ADO.NET
- Entity Framework Core
- Entity Framework Database First
- Visual Studio

## Estructura del proyecto

- **TechStore.ADO_NET:** operaciones de acceso a datos mediante ADO.NET.
- **TechStore.EntityFramework:** operaciones utilizando Entity Framework Core.
- **TechStore.Modelos:** clases y modelos del sistema.
- **TechStore.Pruebas:** pruebas de rendimiento.
- **TechStore.DatabaseFirst:** proyecto de consulta generado a partir de la base de datos existente.

## Base de datos

El proyecto utiliza SQL Server y una base de datos llamada `TechStoreDB`.

Contiene las siguientes tablas:

- Categoria
- Producto
- Cliente
- Venta
- DetalleVenta

La base de datos incluye registros de prueba para realizar las operaciones y comparar el rendimiento.

## Pruebas de rendimiento

Se realizaron pruebas para comparar ADO.NET y Entity Framework Core en operaciones como:

- Lectura de productos.
- Búsqueda de productos por ID.
- Búsqueda por texto y categoría.
- Inserción de productos.
- Ajuste de precios.
- Reportes de ventas por categoría.

Los resultados se documentan en el informe técnico del proyecto.

## Cómo ejecutar el proyecto

1. Descargar o clonar el repositorio.
2. Abrir la solución en Visual Studio.
3. Ejecutar el script `TechStoreDB.sql` en SQL Server.
4. Revisar la cadena de conexión y ajustarla según el servidor local.
5. Restaurar los paquetes NuGet.
6. Compilar la solución.
7. Ejecutar el proyecto principal `TechStore`.

## Autor

Cinthia de la Cruz

ITLA - Desarrollo de Software

## Conclusión

Este proyecto permitió practicar diferentes formas de trabajar con bases de datos desde C#, conocer las características de ADO.NET y Entity Framework Core y comparar su funcionamiento mediante pruebas.
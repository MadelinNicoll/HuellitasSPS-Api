# HuellitasSPS - API REST con Arquitectura Limpia

API base desarrollada en C# (.NET 8.0) con Entity Framework Core y SQL Server para el proyecto de adopción de mascotas **Huellitas SPS**.

## Estructura de la solución
* `HuellitasSPS.Domain`: Entidades `Mascota` y `Especie`.
* `HuellitasSPS.Application`: Interfaces de repositorio (`IEspecieRepository`).
* `HuellitasSPS.Infrastructure`: `HuellitasDbContext`, migraciones, datos semilla e implementación de repositorios.
* `HuellitasSPS.Api`: Controladores (`EspeciesController`), inyección de dependencias y configuración de endpoints.

## Evidencia de funcionamiento (`GET /api/especies`)
Respuesta `200 OK` con el catálogo de especies cargado desde SQL Server:

![Prueba GET /api/especies 200 OK](docs/prueba-get-especies-200.png)


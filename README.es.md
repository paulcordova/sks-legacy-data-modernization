# SKS Pilot — Modernización de datos legacy con EntitySpaces

**[English](README.md) · [Español](README.es.md)**

Demostración funcionando de cómo **sacar la lógica de negocio de una aplicación legacy WinForms en .NET
Framework y llevarla a .NET 10**, con pruebas que demuestran que el comportamiento se conserva — sin
reescribir la aplicación y sin tocar la base de datos.

La aplicación usada es un sample de punto de venta e inventario, traducido de VB6 a C#/.NET Framework con
una herramienta comercial. La traducción compila y ejecuta. La lógica de negocio, en cambio, quedó pegada al
acceso a datos — y una escritura dejó de funcionar en silencio. Este repositorio muestra el paso siguiente a
la traducción.

---

## Para qué existe este piloto

La mayoría de los proyectos de modernización empiezan decidiendo qué tecnología reemplazará la interfaz de
usuario, y terminan cuando el código compila en un framework más nuevo. Lo difícil empieza ahí:

- la regla que decide *cuánto cobrar* sigue dentro de un formulario, al lado de un `SqlCommand`;
- cambiarla obliga a tocar la interfaz, y nadie puede probarla;
- un defecto de traducción puede vivir años en producción porque nada compara comportamiento.

Este piloto responde una pregunta más acotada y verificable: **¿se puede mover la lógica de una regla legacy
a .NET 10, detrás de pruebas, manteniendo la base y el comportamiento legacy como referencia?**

Aquí la respuesta es sí, y la evidencia está en la suite de tests.

## Qué se hizo — y qué es repetible

1. **Generar la capa de datos desde el esquema legacy.** EntitySpaces Studio lee la base SQLite existente y
   genera entidades tipadas de forma determinista: sin migración de esquema, sin modelo code-first, sin
   mapeo escrito a mano.
2. **Mapear la lógica con un skill de agente IA.** El objetivo de los skills es **migrar reglas**, no
   reemplazar la capa de datos. El agente analiza la lógica legacy apoyándose en las clases que genera
   EntitySpaces, de modo que **no inventa un modelo**: el modelo de datos ya existe en la base y está
   expresado en código tipado. La salida es un contrato, escrito antes de tocar código.
3. **Extraer la regla a .NET 10.** El cálculo pasó a una clase parcial custom de la entidad generada; un
   caso de uso orquesta las escrituras; una frontera de datos esconde el ORM. Esto permite manejar de forma
   **controlada e incremental** las reglas que se van pasando del legacy al proyecto modernizado.
4. **Probar que quedó igual.** Tests chicos que usan un **almacén falso** —una implementación en memoria de
   la frontera de datos, sin base ni ORM— para verificar la regla en milisegundos; tests contra la base real
   que se revierten al terminar; y un chequeo de que la capa custom sobrevive a la regeneración.

Esa secuencia es el producto, no el código: generar, mapear, extraer, probar.

## Por qué EntitySpaces es la pieza clave

| Propiedad | Qué significa para un proyecto legacy |
|---|---|
| **Generación determinista desde la base** | El esquema legacy sigue siendo la fuente de verdad. No se renombra ni se migra nada |
| **Entidades tipadas en lugar de SQL suelto** | Las reglas pueden vivir junto a sus datos, en una clase parcial que no se sobrescribe |
| **Stored procedures y tipos legacy** | El provider trabaja contra el esquema tal como está, incluidas las partes incómodas: tablas sin clave primaria, claves compuestas, vistas, triggers y procedimientos que devuelven conjuntos ad hoc |
| **.NET 10** | La capa extraída corre en la plataforma actual mientras la app legacy sigue viva |
| **Licencia BSD** | Sin lock-in de runtime; el código generado es del proyecto |

![El modelo de datos legacy](images/07-database-model.jpg)

*El modelo de datos se lee tal como está: el generador lo interpreta, no lo rediseña.*

## Por qué un agente IA y un skill

Decidir *qué* líneas son una regla de negocio es criterio, y el criterio no se automatiza. Lo que aporta un
skill es **repetibilidad**: el mismo inventario, la misma clasificación y los mismos criterios de
aceptación. Y en cuatro puntos de control hay una persona que decide: **el mapa de reglas** (G1), **el
contrato de la capa** (G2), **la clase extraída** (G3) y **la prueba de paridad** (G4). El agente lee el
código legacy; el skill lo mantiene honesto; los tests deciden si está bien.

## Evidencia

### La capa de datos se genera, no se escribe

![EntitySpaces Studio generando la capa de datos](images/01-studio-generated-classes.jpg)

*Studio generó 18 entidades desde el esquema SQLite existente.*

![Tablas seleccionadas para generar](images/02-studio-tables.jpg)

*Las clases salen de las tablas de la base legacy; no hay modelo code-first ni `DbContext` que mantener:
todo es compilado y fuertemente tipado.*

### La regla vive en una clase custom

![La regla de stock extraída en Visual Studio](images/04-vs-stock-logic.jpg)

*El cálculo y sus invariantes viven en `Stocks.Adjustment.cs`; el stub generado nunca se edita.*

### Los tests lo demuestran

![Tests unitarios en Visual Studio](images/05-vs-unit-tests.jpg)

*18 tests: unitarios con almacén falso, integración contra la base real, rollback y chequeo de
regeneración.*

```text
Passed!  - Failed: 0, Passed: 18, Skipped: 0, Duration: 346 ms
```

### Prueba de regeneración

Regenerar reescribe las clases generadas; la capa custom no debe cambiar. Esta es una regeneración real,
con las comprobaciones que lo demuestran.

![Studio antes de regenerar](images/08-studio-before-regeneration.jpg)

*Antes: la capa de datos y la capa custom tal como están.*

![Capa custom sin modificar](images/09-studio-regeneration-custom-not-modified.jpg)

*Después de regenerar: el generador informa que las clases custom no se modificaron.*

![Clases generadas modificadas](images/10-studio-regeneration-generated-modified.jpg)

*Las clases generadas se reescribieron, como se esperaba.*

![Solo cambió la fecha de generación](images/11-studio-regeneration-date-only.jpg)

*Cuando el esquema no cambia, la única diferencia es la fecha de generación.*

```text
Baseline: 55 files in SKS.Data\Custom
Custom intact: 55 files
```

### El defecto que lo originó

Este defecto viene del **paso de VB6 a WinForms**, no de la lógica de negocio original. En el código
traducido (`Upgraded/frmAdjustStockManual.cs`, línea 125):

```csharp
modConnection.ExecuteSql($"Update Products Set UnitsInStock = UnitsInStock + {deltaStock.ToString()}" +
                         $" Where ProductId = '& currentIdProduct &'");
```

La segunda línea es una cadena interpolada **sin llaves**: el `WHERE` compara contra el literal
`& currentIdProduct &`. `Products.UnitsInStock` nunca se actualiza, mientras la interfaz dice
"Data modified successfully". El VB6 original concatenaba bien, así que es un **defecto de traducción**, no
de negocio — y es exactamente lo que nada detecta sin pruebas de paridad.

![La tabla de stock](images/06-stock-table.jpg)

*La tabla que la regla actualiza: los 18 tests corren contra ella y la dejan intacta.*

## Antes y después

| | Antes | Después |
|---|---|---|
| Dónde vive la regla | Dentro del formulario, junto al SQL | `Stocks.Adjustment.cs` (entidad) |
| Transacción | Ninguna: cuatro sentencias independientes | `esTransactionScope` alrededor del caso de uso |
| Testeabilidad | Requiere la app y una base | Unitarios en milisegundos; integración con rollback |
| Superficie de error | Escrituras parciales silenciosas | Todo o nada; el fallo se ve |
| Regeneración | Ediciones manuales dentro del código generado | Capa custom intacta |

## Arquitectura

```
        ApplyStockAdjustment            caso de uso: ordena, no calcula
                |
                | IStockStore           frontera: sabe cargar y guardar
                |
        EsStockStore (EntitySpaces)     adaptador: entidades generadas + esTransactionScope
                |
        Stocks / ManualStocks /         reglas de entidad en Custom\Stocks.Adjustment.cs
        StockLog / Products
```

Reglas aplicadas:

- **La entidad calcula y valida** (`IsValidAdjustment`, `DeltaPrice`, `ApplyAdjustment`).
- **El caso de uso solo ordena llamadas** y es dueño de la frontera transaccional.
- **El adaptador no tiene reglas de negocio.**
- **El stock se carga dentro de la transacción**, achicando la ventana de lectura-modificación-escritura. La
  protección real de concurrencia depende del motor destino (row locking o rowversion); SQLite serializa
  escritores pero no bloquea lectores.

## Estructura

```
SKS.Data/            capa de datos
  Generated/         entidades producidas por el generador (18 tablas)
  Custom/            clases parciales custom (la regla vive en Stocks.Adjustment.cs)
SKS.Logic/           caso de uso + frontera de datos + adaptador EntitySpaces
SKS.Logic.Tests/     tests unitarios y de integración
SKS.Regeneration/    verifica que Custom\ sobrevive a una regeneración
images/              capturas usadas en este documento
data/                donde va Orders.db (no se commitea: sample de terceros)
```

![La solución .NET 10](images/03-vs-solution.jpg)

*La solución: capa de datos, caso de uso, tests. La aplicación legacy no se modifica.*

## Cómo ejecutarlo

La ruta del primer comando es **donde hayas descargado la base del sample**; ajústala a tu máquina. Puedes
usar la línea de comandos o **Visual Studio 2026**: abre `SKS.slnx` y ejecuta los tests desde el Test
Explorer.

```powershell
# 1. obtener la base del sample (ver data/README.md)
pwsh data/prepare-data.ps1 -Source "C:\ruta\a\Orders.db"

# 2. restaurar y ejecutar tests
dotnet test SKS.Logic.Tests\SKS.Logic.Tests.csproj

# 3. chequeo de regeneración
pwsh SKS.Regeneration/check-regeneration.ps1 -Baseline   # foto de Custom\
#    ... regenerar con el generador ...
pwsh SKS.Regeneration/check-regeneration.ps1             # exit 0 = Custom\ intacto
```

La suite usa una base SQLite real. Las escrituras corren dentro de un scope ambiente y se revierten, así que
la base nunca se modifica. Si falta `Orders.db`, la suite se salta con un mensaje explícito.

## Nota sobre la base de datos

Esta prueba usa **SQLite** por portabilidad: un solo archivo, sin servidor, fácil de clonar y de revertir.
EntitySpaces soporta además **SQL Server, Oracle, PostgreSQL, MySQL y MariaDB** con el mismo modelo de
generación: cambiar de motor es cambiar el provider, no reescribir la capa.

## Qué no es esto

- **No es el método de migración.** Las reglas, plantillas y el paquete portable viven en otro lado; este
  repositorio muestra el resultado de aplicarlos.
- **No es la aplicación original.** No se incluye código de terceros; el sample se referencia por enlace y
  se obtiene aparte.
- **No es un producto.** Es una extracción, de punta a punta, con evidencia.

## Proyectos originales

La aplicación de muestra (fuente VB6 y una traducción a WinForms):
<https://github.com/GAPVelocityAI/SKSWinForms>

EntitySpaces, la capa de datos usada aquí (2026.11, BSD):
<https://github.com/paulcordova/EntitySpaces>

## Licencia

MIT. Ver [LICENSE](LICENSE).

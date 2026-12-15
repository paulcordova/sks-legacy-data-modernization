# SKS Pilot — Extraer lógica de negocio de una aplicación WinForms legacy hacia .NET 10, con evidencia

**[English](README.md) · [Español](README.es.md)**

> ▶ **Ver el recorrido de 5 minutos:** https://www.youtube.com/watch?v=ouu_MKoAbAk

Demostración práctica de cómo **sacar una regla de negocio de una aplicación WinForms legacy y llevarla a .NET 10**, con pruebas que verifican que el comportamiento se conserva. Sin reescribir la aplicación y sin modificar la base de datos.

La aplicación utilizada es un sistema de punto de venta e inventario, originalmente en VB6 y traducido a C#/.NET Framework con una herramienta comercial. La traducción compila y ejecuta, pero dejó dos problemas: la lógica de negocio quedó acoplada al acceso a datos, y un defecto silencioso, introducido por la propia traducción, impide que una regla funcione.

Este repositorio muestra el paso que sigue a la traducción: **aislar la regla, probarla y trasladarla a .NET 10, manteniendo la aplicación legacy como referencia.**

---

## Resumen para quien decide

| | |
|---|---|
| **Situación** | La aplicación legacy "funciona", pero sus reglas de negocio viven dentro de los formularios, mezcladas con SQL. Nadie puede probarlas ni cambiarlas sin tocar la interfaz. |
| **Qué se hizo** | Se extrajo una regla real (ajuste manual de stock) a .NET 10, detrás de pruebas automatizadas, sin cambiar el esquema de la base ni la aplicación original. |
| **Qué se encontró** | La traducción automática había introducido un defecto: la aplicación informaba "Data modified successfully" mientras el stock nunca se actualizaba. Ninguna prueba lo detectaba. |
| **Evidencia** | 21 tests aprobados; la capa de datos se regeneró desde el esquema y las 55 clases custom quedaron intactas. |
| **Qué habilita** | Modernizar por reglas, de forma incremental y verificable, en lugar de apostar a una reescritura completa. |
| **Qué no afirma** | Que el resultado sea extrapolable en tiempos o costos a otros proyectos. Es una prueba de viabilidad, no una garantía. |

## Resultados del piloto

| Resultado | Evidencia |
|---|---|
| Entidades generadas | 18, desde el esquema SQLite existente |
| Tests | 21 aprobados, 0 fallidos, 0 omitidos |
| Duración de la suite | 371 ms |
| Regeneración de la capa de datos | 55 de 55 archivos custom intactos |
| Prueba de punta a punta (caso de uso + adaptador) | 3 tests contra una copia temporal de la base; el archivo original no se modifica |
| Plataforma de la lógica extraída | .NET 10 |
| Aplicación legacy | Sin modificar |

Los resultados corresponden a este piloto. No constituyen una garantía de tiempos, productividad o reducción de riesgo para otros proyectos.

## El problema

En muchos proyectos de modernización, el primer hito es que el código compile en un framework más reciente o que la interfaz sea reemplazada. Lo más delicado queda pendiente: las reglas de negocio.

- La regla que decide cuánto cobrar o cómo ajustar el stock sigue dentro de un formulario, junto a un `SqlCommand`.
- Cambiarla obliga a tocar la interfaz, y no puede probarse de forma aislada.
- Un defecto introducido durante la traducción puede permanecer años en producción, porque no existe ninguna prueba que compare comportamientos.

La pregunta que responde este piloto es acotada y verificable:

> **¿Se puede trasladar una regla de negocio legacy a .NET 10, demostrar que conserva su comportamiento y mantener la base de datos y la aplicación original como referencia?**

Para este caso, la respuesta es sí. La evidencia está en la suite de tests y en la comprobación de regeneración.

## Enfoque: generar, mapear, extraer, probar

El proceso tiene cuatro pasos y es lo que puede repetirse en otros proyectos:

1. **Generar la capa de datos desde el esquema legacy.** EntitySpaces Studio lee la base SQLite existente y genera entidades tipadas de forma determinista. No hay migración de esquema, ni modelo code-first, ni mapeo escrito a mano.
2. **Identificar y mapear las reglas con un agente de IA.** El agente, guiado por un *skill* (instrucciones especializadas para esta tarea), analiza la lógica legacy y documenta las reglas. Se apoya en las entidades generadas desde la base real, por lo que no inventa un modelo de datos. El contrato de cada regla se escribe antes de tocar código.
3. **Extraer la regla a .NET 10.** El cálculo pasa a una clase parcial custom de la entidad. Un caso de uso coordina las escrituras y una frontera de datos aísla el ORM. Así las reglas se migran de forma controlada e incremental.
4. **Verificar el comportamiento.** Tests unitarios con un *almacén falso* (una implementación en memoria de la frontera de datos, sin base ni ORM) validan la regla en milisegundos. Tests de integración contra la base real se revierten al terminar. Una comprobación adicional verifica que la capa custom sobrevive a la regeneración.

## Por qué EntitySpaces

EntitySpaces cumple un rol arquitectónico concreto: generar una capa de datos tipada desde el esquema existente y mantener las reglas custom separadas del código generado.

| Propiedad | Implicancia para un proyecto legacy |
|---|---|
| **Generación determinista desde la base** | El esquema legacy sigue siendo la fuente de verdad. No se renombra ni se migra nada. |
| **Entidades tipadas en lugar de SQL suelto** | Las reglas viven junto a sus datos, en clases parciales que la regeneración no sobrescribe. |
| **Compatibilidad con estructuras legacy** | El provider trabaja con el esquema tal como está: tablas sin clave primaria, claves compuestas, vistas, triggers y procedimientos que devuelven conjuntos ad hoc. |
| **.NET 10** | La lógica extraída corre en una plataforma vigente mientras la aplicación legacy sigue operativa. |
| **Licencia BSD** | Sin dependencia de runtime de un proveedor; el código generado pertenece al proyecto. |

![El modelo de datos legacy](images/07-database-model.jpg)

*El modelo de datos se lee tal como existe: el generador lo interpreta, no lo rediseña.*

## Rol de la IA y control humano

Decidir qué líneas de código constituyen una regla de negocio requiere criterio técnico. La IA ayuda a sistematizar el análisis, la documentación y la extracción, pero la validación es siempre responsabilidad de una persona.

El *skill* aporta **repetibilidad**: el mismo inventario, la misma clasificación y los mismos criterios de aceptación en cada regla. El proceso incluye cuatro puntos de control donde una persona revisa y decide:

| Control | Qué se decide |
|---|---|
| **G1 — Mapa de reglas** | Qué reglas se extraen y en qué orden. |
| **G2 — Contrato de la capa** | Cómo se delimita la regla y cuáles son sus dependencias. |
| **G3 — Clase extraída** | Si la implementación es correcta y mantenible. |
| **G4 — Prueba de paridad** | Si el comportamiento coincide con el esperado. |

El agente analiza el código legacy; el skill estructura el proceso; los tests aportan evidencia; la revisión humana valida el resultado.

## Evidencia técnica

### La capa de datos se genera, no se escribe a mano

![EntitySpaces Studio generando la capa de datos](images/01-studio-generated-classes.jpg)

*Studio generó 18 entidades desde el esquema SQLite existente.*

![Tablas seleccionadas para generar](images/02-studio-tables.jpg)

*Las clases salen de las tablas de la base legacy. No hay un modelo code-first ni un `DbContext` que mantener: todo es compilado y fuertemente tipado.*

### La regla vive en una clase custom

![La regla de stock extraída en Visual Studio](images/04-vs-stock-logic.jpg)

*El cálculo y sus invariantes viven en `Stocks.Adjustment.cs`. El código generado no se edita.*

### Los tests lo demuestran

![Tests unitarios en Visual Studio](images/05-vs-unit-tests.jpg)

*21 tests: unitarios con almacén falso, integración contra la base real con rollback, y comprobación de regeneración.*

```text
Passed!  - Failed: 0, Passed: 21, Skipped: 0, Duration: 371 ms
```

### Prueba de regeneración

Regenerar reescribe las clases generadas, pero la capa custom no debe cambiar. Esta es una regeneración real, con las comprobaciones que lo verifican.

![Studio antes de regenerar](images/08-studio-before-regeneration.jpg)

*Antes: la capa de datos y la capa custom tal como están.*

![Capa custom sin modificar](images/09-studio-regeneration-custom-not-modified.jpg)

*Después de regenerar: el generador informa que las clases custom no se modificaron.*

![Clases generadas modificadas](images/10-studio-regeneration-generated-modified.jpg)

*Las clases generadas se reescribieron, como se esperaba.*

![Solo cambió la fecha de generación](images/11-studio-regeneration-date-only.jpg)

*Cuando el esquema no cambia, la única diferencia es la fecha de generación. Esto es lo que hace "determinista" a la generación.*

```text
Baseline: 55 files in SKS.Data\Custom
Custom intact: 55 files
```

### El defecto que originó el piloto

El defecto se introdujo en el paso de VB6 a WinForms; no pertenece a la lógica de negocio original. En el código traducido (`Upgraded/frmAdjustStockManual.cs`, línea 125):

```csharp
modConnection.ExecuteSql($"Update Products Set UnitsInStock = UnitsInStock + {deltaStock.ToString()}" +
                         $" Where ProductId = '& currentIdProduct &'");
```

La segunda línea es una cadena interpolada **sin llaves**, por lo que la variable nunca se evalúa: el `WHERE` compara `ProductId` con el texto literal `& currentIdProduct &`. Ninguna fila coincide, `Products.UnitsInStock` nunca se actualiza y, aun así, la interfaz muestra "Data modified successfully".

El VB6 original concatenaba correctamente el valor. Se trata de un **defecto de traducción**, no de una regla de negocio, y es exactamente el tipo de error que pasa inadvertido sin pruebas de comportamiento.

Dos observaciones útiles para cualquier proyecto similar:

- **Este patrón probablemente no es único.** Si una herramienta de traducción lo produjo una vez, conviene buscarlo en el resto del código base.
- **Construir SQL por concatenación es, además, una práctica de riesgo** (inyección SQL), independientemente de este defecto.

![La tabla de stock](images/06-stock-table.jpg)

*La tabla que la regla actualiza: los 21 tests se ejecutan contra ella y la dejan intacta.*

## Antes y después

| Aspecto | Antes | Después |
|---|---|---|
| Dónde vive la regla | Dentro del formulario, junto al SQL | `Stocks.Adjustment.cs` (entidad) |
| Construcción del SQL | Cadenas concatenadas a mano | Entidades tipadas generadas |
| Transacción | Cuatro sentencias independientes, sin transacción | `esTransactionScope` alrededor del caso de uso |
| Testabilidad | Requiere la aplicación y una base de datos | Unitarios en milisegundos; integración con rollback |
| Superficie de error | Escrituras parciales y fallos silenciosos | Operación atómica; el fallo se hace visible |
| Regeneración | Ediciones manuales dentro del código generado | Capa custom intacta |

## Arquitectura

```text
ApplyStockAdjustment             caso de uso: coordina, no calcula
        |
        | IStockStore            frontera: sabe cargar y guardar
        |
EsStockStore (EntitySpaces)      adaptador: entidades generadas + esTransactionScope
        |
Stocks / ManualStocks /          reglas de entidad en Custom\Stocks.Adjustment.cs
StockLog / Products
```

Reglas de diseño aplicadas:

- **La entidad calcula y valida** (`IsValidAdjustment`, `DeltaPrice`, `ApplyAdjustment`).
- **El caso de uso solo coordina llamadas** y es responsable de la frontera transaccional.
- **El adaptador no contiene reglas de negocio.** Cambiar el ORM o el motor no toca la regla.
- **El stock se carga dentro de la transacción**, reduciendo la ventana de lectura-modificación-escritura. La protección efectiva contra concurrencia depende del motor destino (row locking o rowversion). SQLite serializa escritores, pero no bloquea lectores.

## Cómo llevarlo a un proyecto real

Este piloto no es un plan de migración, pero sí sugiere cómo empezar con riesgo acotado:

- **Elegir una regla pequeña, con impacto de negocio y poca dependencia de la interfaz.** Cálculos de precios, stock, descuentos o impuestos suelen ser buenos candidatos.
- **Mantener la base de datos como está.** El esquema legacy es la referencia; no se renombra ni se migra durante la extracción.
- **Escribir primero el contrato y las pruebas de la regla,** y solo después trasladar el código.
- **Revisar por personas en cada punto de control (G1–G4).** La IA acelera el análisis; no reemplaza la decisión.
- **Repetir regla por regla.** Cada extracción es independiente y verificable, y la aplicación legacy sigue operativa mientras tanto.

## Preguntas frecuentes

**¿Hay que reescribir la aplicación?**
No. El enfoque extrae reglas una por una; la aplicación legacy no se modifica.

**¿Hay que migrar la base de datos?**
No. El esquema existente es la fuente de verdad y las entidades se generan a partir de él.

**¿Qué pasa si cambia el esquema?**
Se regenera la capa de datos. Las clases custom, donde viven las reglas, no se sobrescriben, y una comprobación automática lo verifica.

**¿Qué papel tiene la IA?**
Acelera el análisis y la documentación de reglas dentro de un proceso estructurado. Las decisiones las toman personas en cuatro puntos de control, y la evidencia final son los tests.

**¿Sirve para otros motores de base de datos?**
Sí. Ver la nota más abajo.

## Cómo ejecutar el piloto

La ruta del primer comando corresponde a donde hayas descargado la base del sample; ajústala a tu máquina. Puedes usar la línea de comandos o **Visual Studio 2026**: abre `SKS.slnx` y ejecuta los tests desde el Test Explorer.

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

La suite usa una base SQLite real. Las escrituras se ejecutan dentro de un scope ambiente y se revierten al terminar, por lo que la base no se modifica. Si falta `Orders.db`, la suite se omite con un mensaje explícito.

## Estructura del repositorio

```text
SKS.Data/            capa de datos
  Generated/         entidades producidas por el generador (18 tablas)
  Custom/            clases parciales custom (la regla vive en Stocks.Adjustment.cs)
SKS.Logic/           caso de uso + frontera de datos + adaptador EntitySpaces
SKS.Logic.Tests/     tests unitarios y de integración
SKS.Regeneration/    verifica que Custom\ sobrevive a una regeneración
images/              capturas usadas en este documento
data/                donde va Orders.db (no se incluye: es una muestra de terceros)
```

![La solución .NET 10](images/03-vs-solution.jpg)

*La solución contiene la capa de datos, la lógica y los tests. La aplicación legacy no se modifica.*

## Nota sobre la base de datos

SQLite se usa en este piloto por su portabilidad: un solo archivo, sin servidor, fácil de clonar y de revertir.

EntitySpaces también soporta **SQL Server, Oracle, PostgreSQL, MySQL y MariaDB** con el mismo modelo de generación. Cambiar de motor implica cambiar el provider, no reescribir la capa.

## Alcance y limitaciones

- **Es una prueba de viabilidad, no un método completo de migración.** Las reglas, plantillas y el paquete portable viven en otro lugar; este repositorio muestra el resultado de aplicarlos.
- **Extrae una regla.** El piloto demuestra la extracción de una regla de una aplicación WinForms. Puede servir como referencia para iniciativas más amplias, con foco en lógica de negocio y backend.
- **No migra la interfaz.** No cubre el reemplazo de WinForms por otra tecnología de UI (web, escritorio moderno u otra), ni la reconexión de la interfaz legacy con la lógica extraída.
- **No incluye la aplicación original.** El código de terceros se referencia por enlace y se obtiene por separado.
- **No es un producto.** Es una extracción de punta a punta, con evidencia.

## Proyectos originales

La aplicación de muestra (fuente VB6 y traducción a WinForms):

<https://github.com/GAPVelocityAI/SKSWinForms>

EntitySpaces, la capa de datos utilizada (2026.11, BSD):

<https://github.com/paulcordova/EntitySpaces>

## Licencia

MIT. Ver [LICENSE](LICENSE).

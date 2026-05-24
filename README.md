# Katas de C\#

Colección de katas de programación en C# para practicar técnicas de diseño, refactoring, testing y arquitectura de software. Cada kata incluye un proyecto de producción y un proyecto de tests listos para empezar.

Todos los proyectos usan **.NET 10**.

---

## Katas disponibles

### [Character Copier](./CharacterCopier)

Kata para practicar el uso de **dobles de prueba** (_test doubles_). El objetivo es implementar una clase que lee caracteres de una fuente y los copia a un destino, uno a uno.

- Primera vuelta: implementar los dobles manualmente.
- Segunda vuelta: usar un framework de mocking (NSubstitute).

---

### [Empty Starter](./EmptyStarter)

Plantilla vacía para comenzar cualquier kata desde cero. Incluye la estructura mínima de proyecto y test lista para usar.

---

### [Gilded Rose](./GildedRose)

Kata clásica de **refactoring de código legado**. El punto de partida es un sistema de gestión de inventario de una tienda con código difícil de entender y modificar.

El objetivo es añadir una nueva funcionalidad (artículos "Conjured") sin romper el comportamiento existente. Para ello hay que refactorizar el código primero, apoyándose en tests de caracterización con ApprovalTests.

---

### [HexaShort](./HexaShort)

Kata para aprender **arquitectura hexagonal** (puertos y adaptadores) construyendo un acortador de URLs paso a paso con TDD.

Cubre la separación entre lógica de dominio e infraestructura, definición de puertos de entrada y salida, y uso de adaptadores secundarios (repositorio, generador de IDs).

---

### [Legacy Code Koans](./LegacyCodeKoans)

Serie de ejercicios (_koans_) para practicar técnicas de trabajo con **código legado orientado a objetos**: romper dependencias cableadas, introducir interfaces, aplicar el patrón Seam, etc.

Los tests fallan intencionadamente hasta que se aplica la técnica correcta para poder testarlos.

---

### [Mars Rover — Small Commits](./MarsRoverSmallCommits)

Kata del rover marciano orientada a practicar **commits pequeños, atómicos y con Conventional Commits**. El rover recibe una secuencia de instrucciones de movimiento y orientación sobre una cuadrícula.

El foco no está en TDD sino en trabajar en pasos pequeños y bien definidos.

---

### [Online Theater](./OnlineTheater)

Kata de **refactoring hacia un modelo de dominio rico** aplicando patrones tácticos de Domain-Driven Design (DDD). El punto de partida es una implementación con modelo anémico para un sistema de venta de películas online con diferentes modelos de licencia.

El objetivo es eliminar la lógica dispersa en servicios y enriquecerla en las entidades y objetos de valor del dominio.

---

### [Refactoring Golf](./RefactoringGolf)

Juego de refactoring para practicar la **automatización del IDE** y los atajos de teclado. Cada "hoyo" (_hole_) es una transformación de código que hay que realizar de un estado a otro en el menor número de "golpes" posibles (cambios manuales).

---

### [SOLID Principles](./SolidPrinciples)

Ejemplos de código que **violan cada uno de los principios SOLID**, con tests que lo demuestran:

- **SRP** — Principio de Responsabilidad Única
- **OCP** — Principio Abierto/Cerrado
- **LSP** — Principio de Sustitución de Liskov
- **ISP** — Principio de Segregación de Interfaces
- **DIP** — Principio de Inversión de Dependencias

El ejercicio consiste en identificar la violación y aplicar el refactoring necesario para corregirla.

---

### [Tell Don't Ask](./TellDontAsk)

Kata para practicar el principio **Tell, Don't Ask**: en lugar de consultar el estado de un objeto para tomar decisiones fuera de él, se le indica al objeto qué debe hacer.

El código de partida contiene lógica de negocio dispersa en servicios que interrogan entidades anémicas.

---

### [Tennis Refactoring](./TennisRefactoring)

Kata de **refactoring** sobre un sistema de puntuación del tenis. Se proporcionan varias implementaciones alternativas del mismo problema. El objetivo es refactorizar cada una para mejorar su legibilidad y diseño manteniendo los tests en verde.

---

### [Trip Service](./TripService)

Kata de **testing de código legado** con dependencias cableadas (_hard-wired dependencies_). El objetivo es introducir tests unitarios en una clase que depende directamente de una sesión de usuario y de una capa de persistencia, sin modificar el comportamiento.

---

## Cómo empezar

Cada kata tiene su propia solución (`.sln`). Para ejecutar los tests de cualquiera de ellas:

```bash
dotnet test <NombreDeKata>/<NombreDeKata>.sln
```

Por ejemplo:

```bash
dotnet test TennisRefactoring/Tennis-Refactoring-Kata.sln
```

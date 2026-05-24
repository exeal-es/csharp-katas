# 🚀 Mars Rover Kata · Ejercicio de Commits Frecuentes

Bienvenido a esta kata donde practicarás a hacer **commits pequeños, atómicos y con Conventional Commits**, mientras construyes un rover que se mueve por Marte.

> ⚠️ Este ejercicio **no requiere TDD**, pero sí trabajar por pasos pequeños y bien definidos.

---

## 🌍 Descripción del problema

Un *rover* se mueve por una cuadrícula en Marte. Recibe una serie de comandos y actualiza su posición y orientación.

Por ejemplo, si empieza en `(0, 0)` mirando al Norte y recibe los comandos `FFRFF`, debería terminar en `(2, 2)` mirando al Este.

---

## ✅ Reglas del Rover

Tu objetivo es implementar paso a paso las siguientes funcionalidades (en orden). **Haz al menos un commit por cada una**.

1. [ ] El rover tiene una posición inicial `(x, y)` y una dirección (`N`, `E`, `S`, `W`).
2. [ ] El rover puede recibir un comando `F` para avanzar una casilla en la dirección actual.
3. [ ] El rover puede recibir un comando `B` para retroceder una casilla.
4. [ ] El rover puede recibir un comando `L` para girar a la izquierda.
5. [ ] El rover puede recibir un comando `R` para girar a la derecha.
6. [ ] El rover puede recibir una secuencia de comandos como string, p.ej. `"FFRFFLB"`.
7. [ ] La cuadrícula es **toroidal** (si se sale por la derecha, aparece por la izquierda).
8. [ ] La cuadrícula tiene obstáculos. El rover debe detenerse si encuentra uno, y reportarlo.

---

## 🧪 Tests

Si estás en un lenguaje con tests ya preparados, verás que hay varios desactivados o comentados. **Actívalos de uno en uno** conforme avances.

Si no, usa la lista de reglas como base y escríbelos o verifica el comportamiento manualmente.

---

## 💬 Cómo hacer los commits

Después de cada paso o mejora relevante:

- Haz commit.
- Usa el formato de [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/):

```bash
feat: add forward movement
feat: allow rover to rotate left and right
test: add test for backward movement
refactor: extract orientation logic to its own method
````

Evita commits vagos como `update`, `fix`, `working on it`, `wip`...

---

## 📜 Revisión final

Cuando termines, ejecuta este comando para revisar tu historia de commits:

```bash
git log --oneline --decorate --graph
```

Y reflexiona:

* ¿Son claros los pasos que diste?
* ¿Puedes volver atrás fácilmente?
* ¿Se entiende cómo evoluciona el código?

---

## 🧠 Objetivo de la práctica

No es solo resolver la kata, sino entrenar **cómo descomponer tu trabajo en pasos pequeños y comunicarlos bien**. Esa es la base de un desarrollo más fluido, colaborativo y mantenible.

---

¡A practicar!

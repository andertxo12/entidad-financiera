# Aplicación financiera · Reto 1 de Programación

Este es el núcleo lógico de una aplicación financiera de consola escrita en **C#**. Es el reto 1 del módulo de Programación del doble grado superior **DAM + DAW**, de 1.º curso.

![Ejemplo de ejecución: tabla de amortización de un préstamo](captura.png)

## Qué hace

- **Inicio de sesión:** pide usuario y contraseña y da un máximo de 3 intentos. Si fallas los tres, el programa se bloquea.
- **Cálculo del IVA:** pide el precio sin IVA y el tipo (general del 21 %, reducido del 10 % o superreducido del 4 %). Muestra el IVA, el precio final y el precio sin céntimos.
- **Tabla de amortización:** pide la cantidad prestada, el interés anual y el número de meses. Calcula la cuota fija mensual por el sistema francés y muestra, mes a mes, los intereses, el capital devuelto y lo que queda pendiente.

Si escribes un dato incorrecto, el programa te lo vuelve a pedir y no se cierra.

## Conceptos que trabaja

- Constantes y tipos de datos (`const`, `double`, `int`, `string`)
- Bucles `while` y `for`, y un menú con `switch`
- Validación de entradas con `TryParse`
- Captura de excepciones con `try / catch`
- Conversión de tipos (casting de `double` a `int`)
- Redondeo con `Math.Round` y potencias con `Math.Pow`

## Cómo ejecutarlo

Necesitas el [SDK de .NET 10](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/andertxo12/entidad-financiera.git
cd entidad-financiera
dotnet run
```

Datos de acceso de prueba: usuario `alumno`, contraseña `dam2026`.

## Fórmula de la cuota

```
cuota = capital · i / (1 − (1 + i)^(−meses))
```

En la fórmula, `i` es el interés mensual, que se calcula como interés anual / 100 / 12. Si el interés es 0, el capital se reparte a partes iguales entre los meses. En el último mes la cuota se ajusta para que el saldo pendiente quede exactamente en 0 a pesar de los redondeos.

---

Ander Eguiño · CFGS DAM + DAW · Curso 2026/2027

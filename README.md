Caso 4 – Control de Inventario

Nombre: Ruben Familia Febles
Matrícula:2026-1510

## Descripción
Aplicación en C# (WinForms) para el almacén "La Económica". Controla las entradas y salidas de un producto y avisa cuándo reponerlo. Valida con ErrorProvider y muestra mensajes con MessageBox.

## Datos de entrada
- Código (3 dígitos)
- Producto
- Costo (decimal mayor que 0)
- Existencia (entero desde 0)
- Mínimo (entero mayor que 0)
- Movimiento (entero mayor que 0) y tipo: Entrada o Salida

## Proceso
1. **Registrar:** valida los campos, guarda los datos, calcula el valor (existencia × costo) y bloquea los campos.
2. **Aplicar:** suma o resta el movimiento y actualiza existencia y valor. Una salida no puede superar la existencia. Si la existencia queda menor o igual al mínimo, muestra una alerta para reponer.
3. **Nuevo producto:** limpia y desbloquea los campos.
4. **Salir:** pide confirmación y cierra.

## Salida
Existencia actual y valor del inventario (RD$), más los mensajes de error, advertencia, pregunta e información.

Ejemplo: 102 Aceite (costo 600, existencia 10, mínimo 4). Salida de 7 → 3 unidades, valor 1,800.00 y alerta. Entrada de 5 → 8 unidades, valor RD$4,800.00. Salida de 25 → error.

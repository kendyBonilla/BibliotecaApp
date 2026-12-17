# Caso 3 — Préstamos de Biblioteca (`frmPrestamos`)

- Nombre: Kendy Manuel Bonilla Castillo
- Matrícula: 2026-0068

## Descripción
Aplicación de escritorio en Windows Forms (`frmPrestamos`) para registrar el préstamo de libros, validar datos mediante `ErrorProvider`, calcular la fecha límite y determinar la mora por entregas tardías (`RD$25.00` por día de retraso), acumulando el total cobrado.

## Datos de entrada
- **Estudiante (`txtEstudiante`):** Nombre sin números ni símbolos, no vacío.
- **Código (`txtCodigo`):** Código de 4 dígitos.
- **Título (`txtTitulo`):** Título del libro, no vacío.
- **Días (`txtDias`):** Entero entre 1 y 15.
- **Fecha de préstamo (`dtpPrestamo`):** Fecha en que se realiza el préstamo.
- **Fecha de devolución (`dtpDevolucion`):** Fecha en que se devuelve el libro (no anterior a la fecha del préstamo).

## Proceso
1. Al presionar **Prestar**, se validan los campos con `ErrorProvider`, se calcula `fecha límite = fecha préstamo + días` y se bloquean los datos del préstamo.
2. Al presionar **Devolver**, se verifica que exista un préstamo activo y que la fecha de devolución sea válida, se calculan los días de retraso y la mora (`RD$25` por día), se solicita confirmación, se acumula la mora cobrada y se desbloquean los campos.
3. Al presionar **Salir**, se pide confirmación antes de cerrar la aplicación.

## Salida
- Visualización de la fecha límite, días de retraso y mora a pagar (`RD$`).
- Mensajes de alerta (`Error`, `Warning`, `Question`, `Information`) y acumulación de la mora cobrada.

## Capturas

<img width="1920" height="1080" alt="Screenshot 2026-12-17 173502" src="https://github.com/user-attachments/assets/9c11f017-6a7e-4516-9faf-1822b7260ff8" />

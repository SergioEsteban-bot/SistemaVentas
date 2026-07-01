# Sistema de Ventas CAJAMARCALAC E.I.R.L.

## Descripción

Este proyecto consiste en el desarrollo de un sistema de automatización del proceso de ventas para la empresa CAJAMARCALAC E.I.R.L.

El sistema permite registrar pedidos de clientes, clasificar clientes, seleccionar productos, calcular montos automáticamente, registrar métodos de pago, gestionar envíos y generar comprobantes de venta.

El objetivo principal es reducir errores manuales y optimizar el proceso de atención al cliente.

---

## Tecnologías Utilizadas

* Lenguaje: C#
* Plataforma: Windows Forms
* IDE: Visual Studio 2022
* Almacenamiento: Archivo de texto (.txt)
* Metodología: Análisis IPO (Entradas, Procesos y Salidas)

---

## Funcionalidades

### RF-01 Registrar Pedido

Permite registrar los datos básicos del cliente.

### RF-02 Clasificar Cliente

Permite clasificar clientes como Grandes o Pequeños.

### RF-03 Seleccionar Producto

Permite seleccionar los productos disponibles:

* Mozarella Barra
* Mozarella Bola
* Mantequilla Sin Sal
* Mantequilla Con Sal
* Mantecoso

### RF-04 Calcular Pedido

Calcula automáticamente:

Subtotal = Cantidad × Precio

Total = Subtotal + Envío

### RF-05 Registrar Método de Pago

Permite registrar:

* Yape
* Transferencia

### RF-06 Registrar Agencia de Envío

Permite registrar la agencia encargada del envío.

### RF-07 Generar Comprobante

Muestra toda la información de la venta.

---

## Precios de Productos

| Producto            | Precio   |
| ------------------- | -------- |
| Mozarella Barra     | S/ 19.50 |
| Mozarella Bola      | S/ 21.00 |
| Mantequilla Sin Sal | S/ 22.50 |
| Mantequilla Con Sal | S/ 19.00 |
| Mantecoso           | S/ 19.00 |

Costo fijo de envío: S/ 50.00

---

## Validaciones Implementadas

* Campos obligatorios.
* Cantidades numéricas.
* Control de registros máximos.
* Prevención de campos vacíos.
* Validación de selección de productos.

---

## Estructura del Proyecto

SistemaVentasLactea

* Form1.cs
* Funciones.cs
* ventas.txt
* README.md

---

## Capacidad del Sistema

El sistema puede manejar hasta 50 registros de ventas sin pérdida de información.

---

## Integrantes

* Fernández Vigo, Sergio Esteban
* Pando Salazar, Yhomara Pamela

---

## Empresa Analizada

CAJAMARCALAC E.I.R.L.

---

## Curso

Fundamentos de Programación

---

## Versión

Versión 1.0

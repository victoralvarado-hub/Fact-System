# Fact System

Fact System is a Windows desktop app for retail invoicing and inventory management. Staff can record purchases, manage customer and supplier details, and create invoices. As items are added to a sale, the app checks stock availability and calculates the total.

## Code to explore

- [Invoicing](src/Facturacion.cs) checks requested quantities against stock and calculates invoice totals.
- [Purchases](src/frmCompra.cs) and [products](src/Productos.cs) cover the inventory workflow.
- [Customers](src/Clientes.cs) and [suppliers](src/Proveedor.cs) show the Windows Forms data entry patterns.
- [Journal entries](src/frmAsiento.cs) and [balances](src/frmBalance.cs) illustrate the accounting features.

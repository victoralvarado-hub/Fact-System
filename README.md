# Fact System

A Windows desktop application for retail invoicing and inventory management. I was the sole developer and handled installation, staff training and support. A retail store used the application for approximately five years.

## Code to explore

- [Invoicing](src/Facturacion.cs) checks requested quantities against stock and calculates invoice totals.
- [Purchases](src/frmCompra.cs) and [products](src/Productos.cs) cover the inventory workflow.
- [Customers](src/Clientes.cs) and [suppliers](src/Proveedor.cs) show the Windows Forms data entry patterns.
- [Journal entries](src/frmAsiento.cs) and [balances](src/frmBalance.cs) illustrate the accounting features.

## Archive scope

Selected C# and Windows Forms source files from a .NET Framework 2.0 project using SQL Server and Crystal Reports. The original Spanish identifiers are preserved. This is a code sample, not a buildable distribution. The customer database, account management, signing material, configuration, generated reports, third-party resources and binaries are excluded.

This historical code predates my current development practices. A modern implementation would use parameterized queries, separate database access from form events and test stock calculations independently.

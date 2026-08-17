# Sistema Bancario - Gestión de Clientes (C# / Windows Forms)

Proyecto de ejemplo para practicar Programación Orientada a Objetos (POO)
usando C# y Windows Forms.

## Requisitos
- Windows 10/11
- Visual Studio 2022 o 2026 con la carga de trabajo **".NET desktop development"**
- .NET 8 SDK (Visual Studio lo instala automáticamente con esa carga de trabajo)

## Cómo abrir el proyecto
1. Descomprime el archivo (o clona el repositorio).
2. Abre `BancoApp.sln` con Visual Studio.
3. Presiona **F5** (o el botón "Iniciar") para compilar y ejecutar.

## Estructura del proyecto
```
BancoApp/
├── BancoApp.sln              -> Solución de Visual Studio
└── BancoApp/
    ├── BancoApp.csproj       -> Proyecto (.NET 8, Windows Forms)
    ├── Program.cs             -> Punto de entrada de la aplicación
    ├── Cliente.cs              -> Clase que modela al cliente/cuenta (POO)
    ├── Form1.cs                -> Lógica del formulario principal
    └── Form1.Designer.cs       -> Diseño de los controles del formulario
```

## Funcionalidades
- **Pestaña "Clientes"**: muestra todos los clientes en una tabla y permite
  agregar nuevos clientes (Nombre, Dirección, Teléfono, Correo, N° de cuenta, Saldo inicial).
- **Pestaña "Depósitos"**: permite depositar dinero a una cuenta existente.
  Si el depósito es mayor a $500.00, se otorga automáticamente un bono de
  $0.10 por cada $10.00 depositados, el cual se suma al saldo.
- **Pestaña "Estado de Cuenta"**: muestra toda la información de un cliente
  en particular (nombre, dirección, teléfono, correo, número de cuenta y saldo).

## Clase principal: `Cliente`
Contiene los atributos solicitados como propiedades (`Nombre`, `Direccion`,
`Telefono`, `CorreoElectronico`, `Saldo`, `NumeroCuenta`) y los métodos:
- `Depositar(decimal monto)` → aplica el depósito y calcula el bono si corresponde.
- `MostrarEstadoCuenta()` → devuelve el texto con toda la información del cliente.

El programa ya carga 3 clientes de ejemplo al iniciar para poder probarlo
de inmediato.

# ControlVisitantes

Sistema de control de ingresos de visitantes desarrollado en C# Windows Forms y SQL Server.

## Descripción del proyecto

ControlVisitantes es una aplicación de escritorio desarrollada para facilitar el registro y control de los ingresos de visitantes al Centro Biológico Las Quebradas.

El sistema permite registrar visitantes nacionales y extranjeros, calcular las tarifas correspondientes, seleccionar el método de pago y almacenar la información en una base de datos. También permite consultar, buscar, modificar, anular y eliminar registros, así como visualizar resúmenes de ingresos por período.

Además, cuenta con inicio de sesión, administración de usuarios y registro de acciones del sistema.

## Autor

- Josué Caleb Monge Rojas

## Tecnologías utilizadas

- C#
- Windows Forms
- .NET 10
- Microsoft SQL Server Express
- SQL Server Management Studio (SSMS)
- Microsoft.Data.SqlClient
- Visual Studio
- Git y GitHub

## Requisitos del sistema

Para ejecutar el proyecto se necesita:

- Sistema operativo Windows.
- Visual Studio con soporte para desarrollo de aplicaciones de escritorio con .NET.
- .NET 10.
- Microsoft SQL Server Express.
- SQL Server Management Studio (SSMS), para ejecutar y administrar el script de la base de datos.

## Instalación y configuración de la base de datos

1. Abrir SQL Server Management Studio.
2. Conectarse a la instancia local de SQL Server.
3. Abrir el archivo `BaseDatos.sql`.
4. Ejecutar el script para crear la base de datos `ControlVisitantes`, sus tablas, relaciones y datos iniciales.
5. Verificar que la base de datos se haya creado correctamente.

**Importante:** El script está preparado para eliminar y volver a crear la base de datos `ControlVisitantes`. No debe ejecutarse sobre una base de datos que contenga información que se desee conservar.

## Configuración de la conexión

El archivo `Conexion.cs`, ubicado en la carpeta `Datos`, contiene la configuración de conexión entre la aplicación y SQL Server.

Se debe verificar que el nombre de la instancia configurada corresponda con la instancia local de SQL Server instalada en el equipo donde se ejecutará el sistema.

La conexión utiliza autenticación integrada de Windows.

## Ejecución del proyecto

1. Abrir la solución del proyecto en Visual Studio.
2. Verificar que la base de datos esté creada y que la conexión esté configurada correctamente.
3. Establecer el proyecto como proyecto de inicio, si fuera necesario.
4. Ejecutar la aplicación desde Visual Studio.

Al iniciar el sistema, se podrá realizar la configuración inicial del usuario y posteriormente ingresar mediante el formulario de inicio de sesión.

## Estructura general del proyecto

- **Datos:** contiene las clases encargadas de la conexión y las operaciones con la base de datos.
- **Formularios:** contiene los formularios principales de la aplicación.
- **Logica:** contiene las clases encargadas de las reglas y operaciones del sistema.
- **Modelos:** contiene las clases que representan las entidades y los datos utilizados por la aplicación.
- **Program.cs:** punto de entrada de la aplicación.
- **BaseDatos.sql:** script para crear y configurar la base de datos.

## Funcionalidades principales

- Registro de ingresos de visitantes.
- Clasificación de visitantes nacionales y extranjeros.
- Cálculo automático de tarifas y montos.
- Registro de métodos de pago: efectivo y SINPE Móvil.
- Consulta y búsqueda de ingresos.
- Modificación de registros.
- Anulación y eliminación de ingresos anulados.
- Resumen de ingresos por período y tipo de visitante.
- Administración de usuarios.
- Registro de acciones en la bitácora del sistema.

## Control de versiones

El proyecto utiliza Git para el control de versiones y GitHub como repositorio remoto. Se empleó GitHub Desktop para administrar los cambios y registrar los avances mediante commits.

## Declaración de uso de inteligencia artificial

Para el desarrollo del proyecto se utilizó ChatGPT como herramienta de apoyo para resolver dudas sobre programación en C#, comprender errores, recibir orientación sobre la organización del código y revisar algunos fragmentos de programación.

También se utilizó como apoyo para la elaboración y revisión de la documentación técnica y de usuario.

Las sugerencias recibidas fueron revisadas y adaptadas según las necesidades del proyecto. Asimismo, se realizaron pruebas de funcionamiento en la aplicación y en la base de datos para comprobar las operaciones implementadas.

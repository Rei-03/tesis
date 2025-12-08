# Información de Déficit

Aplicación de Windows Forms desarrollada en C# para gestionar información relacionada con déficit energético. Permite conectar a bases de datos SIGERE y PSFV para cargar y administrar datos de afectaciones, aseguramientos y aperturas programadas, incluyendo cálculos de megavatios (MW), exportación a Excel y gestión de horarios.

## Descripción

Esta aplicación facilita la gestión de información crítica para el monitoreo y control de déficit energético. Incluye funcionalidades para:

- Validación de conexiones a bases de datos.
- Carga automática de datos de afectaciones y aseguramientos.
- Cálculos de MW afectados, asegurados y déficit total.
- Gestión de aperturas programadas por bloques horarios.
- Exportación de datos a archivos Excel.
- Interfaces para insertar, modificar y eliminar aseguramientos.
- Visualización de totales por día y rangos horarios.

## Requisitos del Sistema

- **Framework**: .NET Framework 4.5.2 o superior.
- **Base de Datos**: SQL Server con acceso a las bases de datos SIGERE y PSFV.
- **Sistema Operativo**: Windows (compatible con Windows Forms).

## Instalación

1. Clona este repositorio en tu máquina local:
   ```
   git clone https://github.com/tu-usuario/informacion-deficit.git
   ```

2. Abre la solución `Informacion_Deficit.sln` en Visual Studio.

3. Restaura los paquetes NuGet ejecutando:
   ```
   nuget restore Informacion_Deficit.sln
   ```

4. Configura las cadenas de conexión a las bases de datos en el archivo `Properties/Settings.settings`:
   - `SIGEREConnectionString`: Cadena de conexión para la base de datos SIGERE.
   - `PSFVConnectionString`: Cadena de conexión para la base de datos PSFV.

5. Compila la solución y ejecuta la aplicación.

## Uso

1. Al iniciar, la aplicación valida las conexiones a las bases de datos. Si falla, muestra un mensaje de error y se cierra.

2. La interfaz principal muestra datos de afectaciones, aseguramientos y aperturas cargados automáticamente.

3. Utiliza los menús para:
   - **Insertar/Modificar/Eliminar Aseguramientos**: Gestiona los aseguramientos energéticos.
   - **Próximas Aperturas**: Agrega nuevas aperturas programadas.
   - **Aperturas en Rango de Horarios**: Visualiza aperturas por rangos horarios.
   - **Total Horas x Día**: Consulta totales diarios.
   - **Exportar**: Exporta órdenes a Excel.

4. Los botones permiten actualizar datos, eliminar aperturas por bloque y calcular totales.

## Dependencias

Las dependencias se gestionan mediante NuGet:

- **ADGV** (0.1.0.10): Para controles avanzados de DataGridView.
- **DevExpress.Data** (23.2.6): Librería de datos de DevExpress.
- **EPPlus** (4.5.3.3): Para manipulación de archivos Excel.
- **MSTest.TestFramework** (2.2.10): Framework de pruebas unitarias.
- **MSTest.TestAdapter** (2.2.10): Adaptador para ejecutar pruebas.

## Pruebas

El proyecto incluye pruebas unitarias en `SystemTests.cs` y `Form1Tests.cs`. Ejecuta las pruebas desde Visual Studio o mediante comandos de línea:

```
dotnet test
```

## Contribución

1. Haz un fork del repositorio.
2. Crea una rama para tu feature (`git checkout -b feature/nueva-funcionalidad`).
3. Realiza tus cambios y confirma (`git commit -am 'Agrega nueva funcionalidad'`).
4. Sube tus cambios (`git push origin feature/nueva-funcionalidad`).
5. Abre un Pull Request.

## Licencia

Este proyecto está bajo la Licencia MIT. Consulta el archivo `LICENSE` para más detalles.

## Contacto

Para preguntas o soporte, contacta al equipo de desarrollo.
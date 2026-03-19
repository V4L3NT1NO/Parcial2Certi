# Práctica segundo parcial de Certificación 1
## Fabio Bolívar Jiménez 
## 85316

# Resumen del proyecto

Este proyecto consiste en una API para la gestión de ciudadanos que maneja diversos atributos como nombre, tipo de sangre y activos personales. Aunque es una aplicación simplificada que utiliza almacenamiento local, su arquitectura sigue estrictamente la metodología de los **12 Factores**, lo que garantiza fundamentos sólidos y un enfoque profesional para el desarrollo de software escalable y portátil.

# 12 Factores aplicados

## 1. Codebase
Se utiliza un único repositorio principal alojado en GitHub, el cual contiene todo el historial de cambios y la base de código del proyecto:  

[https://github.com/V4L3NT1NO/Parcial2Certi]

## 2. Dependencies
Se declararon explícitamente todas las dependencias de NuGet utilizadas dentro del archivo de configuración del proyecto `FabioBolivarCiudadanos.csproj`, asegurando un aislamiento completo de las librerías necesarias para la ejecución.

## 3. Config
Se configuró la URL de la API externa como una variable de entorno, cumpliendo con la separación estricta entre la configuración del entorno y el código fuente de la aplicación.

## 4. Backing Services
Los recursos externos se tratan como servicios adjuntos o "enchufables". La API externa se gestiona mediante `IHttpClientFactory` y el archivo CSV se consume a través de un servicio dedicado, permitiendo que ambos recursos sean intercambiables sin afectar la lógica de negocio central.

## 5. Build, Release, Run
* **Build:** Se descargan las dependencias de NuGet, se valida el código y se compila el binario.
* **Release:** Se combina el código compilado con la configuración de `appsettings` y se cargan las variables de entorno.
* **Run:** La aplicación se ejecuta en el entorno de destino, vinculándose de forma autónoma al proceso del sistema.

## 6. Processes
La aplicación es "Stateless" (sin estado). Cada petición HTTP se procesa de forma independiente y la persistencia se maneja directamente en el archivo CSV; no se almacena información de la base de datos en variables de memoria persistentes en ningún momento.

## 7. Port Binding
La aplicación es totalmente autónoma y no depende de servidores externos como Apache o IIS. Se ha definido el puerto **9070** como el punto de entrada principal. Durante el desarrollo, se validaron los certificados locales para el uso de HTTPS mediante el comando `dotnet dev-certs https --trust`.

## 8. Concurrency
Dado que los procesos son independientes y sin estado, la aplicación permite el escalado horizontal. Ante una alta demanda, el sistema puede aumentar su capacidad iniciando múltiples instancias de la API en lugar de recurrir únicamente al escalado vertical de recursos.

## 9. Disposability
La API está diseñada para terminarse de forma segura sin corromper archivos. Al no mantener estados críticos en memoria, el proceso puede ser detenido o reiniciado en cualquier momento, garantizando la resiliencia y estabilidad del sistema.

## 10. Dev/Prod Parity
Mediante el uso de certificados HTTPS y la configuración del puerto 9070 en desarrollo, se logró emular el comportamiento real de un entorno de producción. Esto asegura que las condiciones de ejecución sean consistentes, facilitando un despliegue sin errores de infraestructura.

## 11. Logs
Se implementó **Serilog** para gestionar los eventos de la aplicación. La API emite flujos de datos que Serilog captura y almacena de forma ordenada en archivos de log. Se configuró tanto la captura automática del framework como logs personalizados para la información más relevante de las transacciones.

## 12. Admin Processes
* **csvCiudadanos:** Actúa como el proceso de gestión de datos, intermediando entre las peticiones HTTP y el archivo físico. Mantiene la integridad de las tareas administrativas de forma independiente a la ejecución principal.
* **AssetService:** Funciona como el intermediario con la API externa para obtener datos aleatorios para el atributo **PersonalAsset**. Al no guardar datos en memoria, refuerza la independencia y el cumplimiento de las tareas de apoyo del sistema.
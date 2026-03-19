# Práctica segundo parcial de Certificación 1
## Fabio Bolívar Jiménez 
## 85316



# Resumen del proyecto

Este proyecto es una pequeña api, la cual gestiona Ciudadanos que tienen distintos tipos de datos como ser el primer nombre, tipo de sangre,etc. Aunque sea una api simple, y no este conectada con una base de datos en la nube, sigue los 12 Factores App, lo que la convierte en una api con buenos fundamentos y se la trata como un trabajo serio para empezar con proyectos a nivel profesional.

# 12 Factores aplicados

## Codebase

Se usa un solo repositorio principal donde se guardó todo el proyecto desde el inicio, el cuál está alojado en GitHub
https://github.com/V4L3NT1NO/Parcial2Certi


## Dapendencies

Se declaró explicitamente las dependencias de NuGet utilizadas en el archivo FabioBolivarCiudadanos.csproj

## Config

Se configuró la url de la api externa como variable de entorno para cumplir con el factor 3

## Backing Services

Se trata a los recursos externos como recursos adjuntos, "enchufables" por asi decirlo. 
La api externa se maneja con un IHttpClientFactory, permitiendo que la api sea facil de cambiar.
El archivo csv de igualmanera se puede cambiar por otro, ya que su controlador solo consume el servicio.

## Build, Release, Run

En la fase del ** BUILD *: se descargan todas las dependencias de nuget que especificamos, el código se valida en busca de errores y compila.

En la etapa del ** RELEASE ** Se aplica la configuración del appsettings, entonces tambien se carga nuestra variable de entorno de la api externa. Y el código esta listo para ejecutarse por completo.

En ** RUN **:La app corre y se enlanza en el entorno de ejecución.

## Processes

Como se requiere la app no tiene memoria, cada consulta a la base de datos, en este caso el CSV, es totalmente independiende de la anterior. En cada GET, se ejecuta el controlador de la base de datos para hace una petición totalmente nueva, lo mismo para el resto de las acciones HTTP, no se guarda contenido de la base de datos en variables en ningun momento.


## Port Binding



## Concurrency
## Disposability
## Dev/Pord Parity
## Logs
## Admin Processes

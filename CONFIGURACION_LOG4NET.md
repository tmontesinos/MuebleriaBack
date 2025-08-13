# CONFIGURACIÓN COMPLETA DE LOG4NET - Sistema MuebleriaBack

## Resumen de la Situación Actual

El proyecto tiene log4net instalado como paquete NuGet en todas las capas (Business, Data, Entities, WebApi) pero **NO está configurado correctamente** para funcionar. Esto causa que todos los managers y controladores que intentan usar logging fallen.

## Problemas Detectados

1. **Falta inicialización de log4net** en Global.asax.cs
2. **Configuración incompleta** en Web.config
3. **Falta configuración de archivos de log** por capa
4. **TuFacturaAppManager** usa claves de configuración incorrectas (TF_* en lugar de las definidas)

## PASOS PARA CONFIGURAR LOG4NET

### 1. Configurar Web.config (WebApi)

```xml
<configuration>
  <configSections>
    <section name="log4net" type="log4net.Config.Log4NetConfigurationSectionHandler, log4net" />
  </configSections>
  
  <log4net>
    <!-- Appender para archivo de log principal -->
    <appender name="LogFileAppender" type="log4net.Appender.FileAppender">
      <param name="File" value="Logs/MuebleriaBack.log" />
      <param name="AppendToFile" value="true" />
      <param name="MaxSizeRollBackups" value="10" />
      <param name="MaximumFileSize" value="10MB" />
      <layout type="log4net.Layout.PatternLayout">
        <param name="ConversionPattern" value="%d{yyyy-MM-dd HH:mm:ss} [%t] %-5p %c{1} - %m%n" />
      </layout>
    </appender>
    
    <!-- Appender para consola -->
    <appender name="ConsoleAppender" type="log4net.Appender.ConsoleAppender">
      <layout type="log4net.Layout.PatternLayout">
        <param name="ConversionPattern" value="%d{yyyy-MM-dd HH:mm:ss} [%t] %-5p %c{1} - %m%n" />
      </layout>
    </appender>
    
    <!-- Appender para errores -->
    <appender name="ErrorFileAppender" type="log4net.Appender.FileAppender">
      <param name="File" value="Logs/Errors.log" />
      <param name="AppendToFile" value="true" />
      <filter type="log4net.Filter.LevelRangeFilter">
        <param name="LevelMin" value="ERROR" />
        <param name="LevelMax" value="FATAL" />
      </filter>
      <layout type="log4net.Layout.PatternLayout">
        <param name="ConversionPattern" value="%d{yyyy-MM-dd HH:mm:ss} [%t] %-5p %c{1} - %m%n" />
      </layout>
    </appender>
    
    <!-- Configuración raíz -->
    <root>
      <level value="INFO" />
      <appender-ref ref="LogFileAppender" />
      <appender-ref ref="ConsoleAppender" />
      <appender-ref ref="ErrorFileAppender" />
    </root>
    
    <!-- Configuración específica para capas -->
    <logger name="Business.Managers">
      <level value="DEBUG" />
    </logger>
    
    <logger name="Data.Repositorio">
      <level value="INFO" />
    </logger>
    
    <logger name="WebApi.Controllers">
      <level value="INFO" />
    </logger>
  </log4net>
</configuration>
```

### 2. Configurar Global.asax.cs

```csharp
using System;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using log4net.Config;

namespace WebApi
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            // INICIALIZAR LOG4NET PRIMERO
            XmlConfigurator.Configure();
            
            // Resto de la configuración
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }
    }
}
```

### 3. Crear Directorio de Logs

```bash
# Crear directorio Logs en la raíz del proyecto
mkdir Logs
# Dar permisos de escritura al directorio
```

### 4. Corregir TuFacturaAppManager

Cambiar las claves de configuración de TF_* a las correctas:

```csharp
// ANTES (INCORRECTO)
private static readonly string API_KEY = ConfigurationManager.AppSettings["TF_API_KEY"];
private static readonly string API_TOKEN = ConfigurationManager.AppSettings["TF_API_TOKEN"];
private static readonly string USER_TOKEN = ConfigurationManager.AppSettings["TF_USER_TOKEN"];
private static readonly string WEBHOOK_TOKEN = ConfigurationManager.AppSettings["TF_WEBHOOK_TOKEN"];

// DESPUÉS (CORRECTO)
private static readonly string API_KEY = ConfigurationManager.AppSettings["API_KEY"];
private static readonly string API_TOKEN = ConfigurationManager.AppSettings["API_TOKEN"];
private static readonly string USER_TOKEN = ConfigurationManager.AppSettings["USER_TOKEN"];
private static readonly string WEBHOOK_TOKEN = ConfigurationManager.AppSettings["WEBHOOK_TOKEN"];
```

### 5. Verificar Paquetes NuGet

Asegurarse de que log4net esté instalado en todas las capas:
- Business/packages.config
- Data/packages.config  
- Entities/packages.config
- WebApi/packages.config

### 6. Configurar App.config en Capas

Para cada capa (Business, Data, Entities) agregar en App.config:

```xml
<configuration>
  <configSections>
    <section name="log4net" type="log4net.Config.Log4NetConfigurationSectionHandler, log4net" />
  </configSections>
  
  <log4net>
    <appender name="LogFileAppender" type="log4net.Appender.FileAppender">
      <param name="File" value="../../Logs/MuebleriaBack.log" />
      <param name="AppendToFile" value="true" />
      <layout type="log4net.Layout.PatternLayout">
        <param name="ConversionPattern" value="%d{yyyy-MM-dd HH:mm:ss} [%t] %-5p %c{1} - %m%n" />
      </layout>
    </appender>
    
    <root>
      <level value="INFO" />
      <appender-ref ref="LogFileAppender" />
    </root>
  </log4net>
</configuration>
```

### 7. Verificar Inicialización

Después de la configuración, verificar que log4net funcione:

```csharp
// En cualquier manager o controlador
private static readonly ILog log4 = LogManager.GetLogger(typeof(NombreClase));

// Probar logging
log4.Info("Log4net configurado correctamente");
log4.Error("Test de error");
```

## ARCHIVOS A MODIFICAR

1. **WebApi/Web.config** - Configuración principal de log4net
2. **WebApi/Global.asax.cs** - Inicialización de log4net
3. **Business/App.config** - Configuración para capa Business
4. **Data/App.config** - Configuración para capa Data
5. **Entities/App.config** - Configuración para capa Entities
6. **Business/Managers/TuFacturaAppManager.cs** - Corregir claves de configuración

## VERIFICACIÓN

Después de aplicar todos los cambios:

1. Compilar el proyecto
2. Verificar que no haya errores de compilación
3. Ejecutar la aplicación
4. Verificar que se creen los archivos de log en la carpeta Logs/
5. Verificar que los managers puedan escribir logs sin errores

## NOTAS IMPORTANTES

- **Siempre inicializar log4net ANTES** de cualquier otra configuración en Application_Start
- Los archivos de log se crean automáticamente en la primera ejecución
- Verificar permisos de escritura en la carpeta Logs/
- Las configuraciones de log4net son jerárquicas (Web.config tiene prioridad)

---

**ESTADO ACTUAL**: ❌ LOG4NET NO CONFIGURADO
**ESTADO DESPUÉS DE CONFIGURACIÓN**: ✅ LOG4NET FUNCIONANDO

---

*Documento generado para la configuración del sistema MuebleriaBack*
*Fecha: Enero 2025*

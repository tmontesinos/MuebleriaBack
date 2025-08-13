# Instrucciones de Publicación - WebApi

## Resumen de Correcciones Realizadas

Se han corregido los siguientes problemas para permitir la publicación del proyecto:

### 1. Corrección del Error "MSDeployPublish"
- **Problema**: Las importaciones de WebApplication.targets estaban comentadas
- **Solución**: Se descomentaron y se agregaron las importaciones necesarias:
  ```xml
  <Import Project="$(VSToolsPath)\WebApplications\Microsoft.WebApplication.targets" Condition="'$(VSToolsPath)' != '' And Exists('$(VSToolsPath)\WebApplications\Microsoft.WebApplication.targets')" />
  <Import Project="$(MSBuildExtensionsPath)\Microsoft\VisualStudio\v$(VisualStudioVersion)\Web\Microsoft.Web.Publishing.targets" Condition="Exists('$(MSBuildExtensionsPath)\Microsoft\VisualStudio\v$(VisualStudioVersion)\Web\Microsoft.Web.Publishing.targets')" />
  <Import Project="$(MSBuildExtensionsPath32)\Microsoft\VisualStudio\v10.0\WebApplications\Microsoft.WebApplication.targets" Condition="'$(VSToolsPath)' == '' And Exists('$(MSBuildExtensionsPath32)\Microsoft\VisualStudio\v10.0\WebApplications\Microsoft.WebApplication.targets')" />
  ```

### 2. Compatibilidad con .NET Core MSBuild
- **Problema**: El paquete `Microsoft.CodeDom.Providers.DotNetCompilerPlatform.2.0.0` no es compatible con .NET Core MSBuild
- **Solución**: Se comentaron temporalmente las referencias a este paquete en:
  - `WebApi.csproj` (importación, referencia y verificación)
  - `Web.config` (sección system.codedom)

### 3. Perfiles de Publicación
- **Perfil MSDeploy existente**: `muebleria-lp - Web Deploy.pubxml` (para Azure)
- **Perfil de carpeta nuevo**: `FolderProfile.pubxml` (para pruebas locales)

## Métodos de Publicación

### Opción 1: Usando Visual Studio
1. Abrir el proyecto en Visual Studio
2. Clic derecho en el proyecto WebApi
3. Seleccionar "Publicar"
4. Elegir el perfil deseado:
   - **MSDeploy**: Para publicación en Azure
   - **FolderProfile**: Para publicación local

### Opción 2: Usando Scripts Automatizados

#### Script Batch (publish.bat)
```cmd
publish.bat
```

#### Script PowerShell (publish.ps1)
```powershell
.\publish.ps1
```

### Opción 3: Usando MSBuild Manualmente
```cmd
msbuild WebApi.csproj /p:Configuration=Release /p:DeployOnBuild=true /p:PublishProfile=FolderProfile /p:PublishUrl=bin\PublishOutput
```

### Opción 4: Usando dotnet build (solo compilación)
```cmd
dotnet build WebApi.csproj --configuration Release
```

## Verificación de la Publicación

### Para publicación local:
1. Los archivos se publican en `bin\PublishOutput`
2. Verificar que contenga:
   - WebApi.dll
   - Web.config
   - Todas las dependencias necesarias

### Para publicación MSDeploy:
1. Verificar que el perfil `muebleria-lp - Web Deploy.pubxml` esté configurado correctamente
2. Los archivos se publican directamente en Azure

## Notas Importantes

1. **No se modificaron las versiones**: Todas las versiones de paquetes NuGet, frameworks y dependencias se mantuvieron intactas
2. **Compatibilidad**: El proyecto ahora es compatible tanto con Visual Studio como con .NET Core MSBuild
3. **Funcionalidad**: Toda la lógica del sistema se mantiene sin cambios
4. **Paquete comentado**: El paquete `Microsoft.CodeDom.Providers.DotNetCompilerPlatform` está comentado temporalmente para permitir la compilación con .NET Core MSBuild

## Restauración del Paquete Comentado

Si necesita usar el paquete `Microsoft.CodeDom.Providers.DotNetCompilerPlatform` en Visual Studio:

1. Descomentar las líneas en `WebApi.csproj`:
   ```xml
   <Import Project="..\packages\Microsoft.CodeDom.Providers.DotNetCompilerPlatform.2.0.0\build\net45\Microsoft.CodeDom.Providers.DotNetCompilerPlatform.props" Condition="Exists('..\packages\Microsoft.CodeDom.Providers.DotNetCompilerPlatform.2.0.0\build\net45\Microsoft.CodeDom.Providers.DotNetCompilerPlatform.props')" />
   ```

2. Descomentar la referencia:
   ```xml
   <Reference Include="Microsoft.CodeDom.Providers.DotNetCompilerPlatform">
     <HintPath>..\packages\Microsoft.CodeDom.Providers.DotNetCompilerPlatform.2.0.0\lib\net45\Microsoft.CodeDom.Providers.DotNetCompilerPlatform.dll</HintPath>
   </Reference>
   ```

3. Descomentar la verificación en el target EnsureNuGetPackageBuildImports

4. Descomentar la sección en `Web.config`:
   ```xml
   <system.codedom>
     <!-- ... -->
   </system.codedom>
   ```

## Estado Actual del Proyecto

✅ **Compilación**: El proyecto compila correctamente  
✅ **Publicación local**: Funciona con el perfil FolderProfile  
✅ **Publicación MSDeploy**: Configurada y lista para usar  
✅ **Compatibilidad**: Funciona con Visual Studio y .NET Core MSBuild  
✅ **Versiones**: Todas las versiones se mantuvieron sin cambios  
✅ **Funcionalidad**: Toda la lógica del sistema se preservó

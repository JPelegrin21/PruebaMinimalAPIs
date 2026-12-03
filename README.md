# PruebaMinimalAPIs

Prueba de concepto en **ASP.NET Core 8** para organizar *Minimal APIs* en grupos de rutas anidados, con registro automático de endpoints mediante reflexión.

## Qué resuelve

En una Minimal API, `Program.cs` tiende a crecer con cientos de `app.MapGet(...)`. Este proyecto define un pequeño "framework" para que cada endpoint viva en su propia clase y declare a qué grupo pertenece:

```csharp
public class MyRouteGroup : IRouteGroup
{
    public RouteGroupBuilder Group(IEndpointRouteBuilder b) => b.MapGroup("/mygroup").WithTags("1");
}

public class MySubRouteGroup : IRouteGroup<MyRouteGroup>   // subgrupo de /mygroup
{
    public RouteGroupBuilder Group(IEndpointRouteBuilder b) => b.MapGroup("/mysubgroup").WithTags("2");
}

public class MyEndpoint : IEndpoint<MySubRouteGroup>        // queda en /mygroup/mysubgroup/...
{
    public void MapEndpoint(IEndpointRouteBuilder b) => b.MapGet("/hello", () => "Hola");
}
```

Al arrancar, `app.MapEndpoints()` recorre el ensamblado, construye la jerarquía de grupos y registra cada endpoint en su sitio.

## Interfaces

| Interfaz | Uso |
|---|---|
| `IEndpoint` | Endpoint registrado en la raíz |
| `IEndpoint<TRouteGroup>` | Endpoint registrado dentro de un grupo |
| `IRouteGroup` | Grupo de primer nivel |
| `IRouteGroup<TParent>` | Grupo anidado dentro de otro |

Este patrón es la base que reutilizo después en otros proyectos (spotifyOrg.Server, Animalitous-back, MongoData).

## Ejecutar

```bash
dotnet run --project PruebaMinimalAPIs
```

Swagger queda disponible en `/swagger` en entorno de desarrollo. También incluye `Dockerfile`.

## Stack

.NET 8 · ASP.NET Core Minimal APIs · Swashbuckle (Swagger) · Docker

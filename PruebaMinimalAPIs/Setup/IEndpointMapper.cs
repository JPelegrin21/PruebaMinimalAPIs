
using System.Reflection;

namespace PruebaMinimalAPIs.Setup
{
    public interface IEndpoint
    {
        void MapEndpoint(IEndpointRouteBuilder builder);
    }

    public interface IEndpoint<TRouteGroup> : IEndpoint
        where TRouteGroup : IRouteGroup, new();

    public interface IRouteGroup
    {
        RouteGroupBuilder Group(IEndpointRouteBuilder builder);
    }

    public interface IRouteGroup<TRouteGroup> : IRouteGroup
        where TRouteGroup : IRouteGroup, new();

    public static class EndpointMapperExtensions
    {
        public static void MapEndpoints(this IEndpointRouteBuilder builder)
        {
            var assembly = Assembly.GetExecutingAssembly();
            var endpointTypes = assembly.GetTypes().Where(t => typeof(IEndpoint).IsAssignableFrom(t) && !t.IsInterface);
            var routeGroupTypes = assembly.GetTypes().Where(t => typeof(IRouteGroup).IsAssignableFrom(t) && !t.IsInterface);

            var routeGroups = new Dictionary<Type, IRouteGroup>();

            // Crear instancias de los grupos de rutas
            foreach (var routeGroupType in routeGroupTypes)
            {
                var routeGroupInstance = (IRouteGroup)Activator.CreateInstance(routeGroupType)!;
                routeGroups[routeGroupType] = routeGroupInstance;
            }

            // Mapear los grupos de rutas
            var groupBuilders = new Dictionary<Type, RouteGroupBuilder>();
            foreach (var routeGroupType in routeGroupTypes)
            {
                var routeGroupInstance = routeGroups[routeGroupType];
                var routeGroupBuilder = routeGroupInstance.Group(builder);
                groupBuilders[routeGroupType] = routeGroupBuilder;
            }

            // Mapear los subgrupos dentro de sus grupos principales
            foreach (var routeGroupType in routeGroupTypes)
            {
                var routeGroupInterface = routeGroupType.GetInterfaces().FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRouteGroup<>));
                if (routeGroupInterface != null)
                {
                    var parentGroupType = routeGroupInterface.GetGenericArguments()[0];
                    if (groupBuilders.TryGetValue(parentGroupType, out var parentGroupBuilder))
                    {
                        var routeGroupInstance = routeGroups[routeGroupType];
                        var routeGroupBuilder = routeGroupInstance.Group(parentGroupBuilder);
                        groupBuilders[routeGroupType] = routeGroupBuilder;
                    }
                }
            }

            // Mapear los endpoints a sus grupos
            foreach (var endpointType in endpointTypes)
            {
                var endpointInstance = (IEndpoint)Activator.CreateInstance(endpointType)!;
                var endpointInterface = endpointType.GetInterfaces().FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEndpoint<>));

                if (endpointInterface != null)
                {
                    var routeGroupType = endpointInterface.GetGenericArguments()[0];
                    if (groupBuilders.TryGetValue(routeGroupType, out var routeGroupBuilder))
                    {
                        endpointInstance.MapEndpoint(routeGroupBuilder);
                    }
                }
                else
                {
                    // Si el endpoint no tiene grupo, mapearlo directamente
                    endpointInstance.MapEndpoint(builder);
                }
            }
        }
    }
}

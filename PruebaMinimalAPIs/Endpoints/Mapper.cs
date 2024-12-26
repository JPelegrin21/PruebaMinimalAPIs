using PruebaMinimalAPIs.Setup;

namespace PruebaMinimalAPIs.Endpoints
{
    public class XD
    {

        public class MyRouteGroup : IRouteGroup
        {
            public RouteGroupBuilder Group(IEndpointRouteBuilder builder)
            {
                return builder.MapGroup("/mygroup").WithTags("1");
            }
        }

        public class MySubRouteGroup : IRouteGroup<MyRouteGroup>
        {
            public RouteGroupBuilder Group(IEndpointRouteBuilder builder)
            {
                return builder.MapGroup("/mysubgroup").WithTags("2");
            }
        }

        public class MyEndpoint : IEndpoint<MyRouteGroup>
        {
            public void MapEndpoint(IEndpointRouteBuilder builder)
            {
                builder.MapGet("/myendpoint", () => "Hello from MyEndpoint!");
                builder.MapGet("/myendpoint2", () => "Hello from MyEndpoint!");
            }
        }

        public class MySubEndpoint : IEndpoint<MySubRouteGroup>
        {
            public void MapEndpoint(IEndpointRouteBuilder builder)
            {
                builder.MapGet("/mysubendpoint", () => "Hello from MySubEndpoint!");
                builder.MapGet("/mysubendpoint2", () => "Hello from MyEndpoint!");
            }
        }

        public class UnGroupedEndpoint : IEndpoint
        {
            public void MapEndpoint(IEndpointRouteBuilder builder)
            {
                builder.MapGet("/ungrouped", () => "Hello from UnGroupedEndpoint!");
                builder.MapGet("/ungrouped2", () => "Hello from UnGroupedEndpoint!");
            }
        }
    }
}

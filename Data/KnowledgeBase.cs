namespace RagDemo.Data;

public static class KnowledgeBase
{
    public static Dictionary<string, string> GetDocuments() => new()
    {
        ["minimal-apis"] = """
            Minimal APIs in .NET were introduced in .NET 6 and provide a simplified approach to building HTTP APIs
            with minimal code and dependencies. They are defined directly in the Program.cs file without the need
            for controllers or the MVC framework. A basic Minimal API is created by calling methods such as
            MapGet, MapPost, MapPut, and MapDelete on the WebApplication instance.

            Minimal APIs support route parameters, query strings, request body binding, and dependency injection.
            Services registered in the DI container can be injected directly into the route handler delegate as
            parameters. For example: app.MapGet("/products/{id}", (int id, IProductService service) => service.GetById(id)).

            In .NET 10, Minimal APIs continue to be a first-class feature with improvements in performance and
            OpenAPI integration. You can use the AddOpenApi() extension method to add OpenAPI support and expose
            a /openapi/v1.json endpoint automatically. Scalar and Swagger UI can be integrated as middleware.

            Minimal APIs are ideal for small services, microservices, and scenarios where the overhead of the
            full MVC pipeline is not needed. For large applications with many endpoints, controllers may still
            be preferred for better code organization.
            """,

        ["entity-framework-core"] = """
            Entity Framework Core (EF Core) is an open-source, cross-platform object-relational mapper (ORM)
            for .NET. It allows developers to work with databases using .NET objects, eliminating the need to
            write most of the data access code. EF Core supports SQL Server, PostgreSQL, MySQL, SQLite, and
            other database providers through a provider model.

            The central class in EF Core is DbContext, which represents a session with the database. You define
            DbSet<T> properties on your DbContext for each entity type you want to query or save. EF Core uses
            these to generate SQL queries and map results back to .NET objects.

            Migrations in EF Core allow you to evolve your database schema over time as your model changes.
            You create a migration using the dotnet ef migrations add command, and apply it using dotnet ef
            database update. Each migration generates Up and Down methods to apply and revert the change.

            In .NET 10, EF Core 10 introduces improvements such as better LINQ translation, ExecuteUpdateAsync
            and ExecuteDeleteAsync for bulk operations without loading entities, and enhanced support for
            complex types and owned entities. The performance of query compilation has also been improved.

            EF Core supports both Code-First and Database-First approaches. In Code-First, you define your
            model in C# and EF Core generates the database. In Database-First, you scaffold your context
            and models from an existing database using the dotnet ef dbcontext scaffold command.
            """,

        ["async-await"] = """
            Asynchronous programming with async and await in .NET allows you to write non-blocking code that
            can improve the responsiveness and scalability of your applications. When you mark a method with
            the async keyword, you can use the await keyword inside it to asynchronously wait for a Task to
            complete without blocking the calling thread.

            The Task and Task<T> types represent asynchronous operations. Task<T> represents an operation that
            returns a value of type T, while Task represents an operation with no return value. Methods that
            perform I/O-bound operations, such as reading from a file, making HTTP requests, or querying a
            database, should be written as async methods to avoid blocking threads.

            ValueTask and ValueTask<T> are lightweight alternatives to Task that avoid heap allocations when
            the operation completes synchronously, which is useful in high-performance scenarios. They are
            commonly used in hot paths where most calls return synchronously.

            Common mistakes with async/await include using async void (except for event handlers), blocking
            on async code with .Result or .Wait() which can cause deadlocks, and not using ConfigureAwait(false)
            in library code. In ASP.NET Core, you do not need ConfigureAwait(false) because there is no
            SynchronizationContext.

            In .NET 10, the async/await infrastructure continues to be refined for performance. IAsyncEnumerable<T>
            allows you to stream data asynchronously using await foreach, which is useful for scenarios where
            you produce or consume data incrementally, such as reading large files or streaming API responses.
            """,

        ["linq"] = """
            Language Integrated Query (LINQ) is a set of features in C# and .NET that adds query capabilities
            to the language. LINQ provides a consistent query experience for objects (LINQ to Objects), relational
            databases (LINQ to Entities via EF Core), XML (LINQ to XML), and other data sources.

            LINQ queries can be written in two styles: query syntax (similar to SQL) and method syntax (using
            extension methods). Method syntax is more commonly used in modern .NET code. Key LINQ operators
            include Where (filtering), Select (projection), OrderBy and OrderByDescending (sorting), GroupBy
            (grouping), Join (joining sequences), First, FirstOrDefault, Single, SingleOrDefault (element
            selection), Any, All, Count (quantification and aggregation), and Take and Skip (pagination).

            In .NET 9, new LINQ methods were introduced: Index() adds an index to each element of a sequence,
            and CountBy() counts elements by key. In .NET 10, further improvements are made to LINQ performance
            and new overloads are provided for existing operators.

            Deferred execution is an important concept in LINQ. Most LINQ operators are lazy and do not execute
            until the query is iterated (for example, with foreach or ToList). This allows you to compose
            complex queries without executing them multiple times. To force immediate execution, you use methods
            like ToList(), ToArray(), ToDictionary(), or First().

            LINQ also works with IAsyncEnumerable<T> through the System.Linq.Async NuGet package, enabling
            asynchronous querying of async streams.
            """,

        ["dependency-injection"] = """
            Dependency Injection (DI) is a design pattern and technique in which an object receives its
            dependencies from an external source rather than creating them itself. In .NET, the built-in
            DI container is provided through Microsoft.Extensions.DependencyInjection and is integrated into
            ASP.NET Core, Worker Services, and other host-based applications.

            Services are registered in the DI container using the IServiceCollection interface, which is
            available in the ConfigureServices method or directly in Program.cs. The three service lifetimes
            are Transient (a new instance is created each time the service is requested), Scoped (one instance
            is created per HTTP request or scope), and Singleton (one instance is shared throughout the
            application lifetime).

            Constructor injection is the most common form of DI in .NET. A class declares its dependencies
            as constructor parameters, and the DI container resolves and injects them automatically. Property
            injection is also supported but is less common. In .NET 8 and later, keyed services allow you to
            register multiple implementations of the same interface and resolve them by a key.

            In .NET 10, DI performance continues to be improved. The IServiceProviderIsService interface
            allows you to check at runtime whether a service is registered. Keyed services introduced in
            .NET 8 are now used in more framework components, and the DI container supports registering
            services from assemblies using attribute-based discovery.
            """,
    };
}

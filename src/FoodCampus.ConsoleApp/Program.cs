using Microsoft.Extensions.DependencyInjection;
using FoodCampus.Application.Interfaces;
using FoodCampus.Application.UseCases;
using FoodCampus.Infrastructure.Repositories;
using FoodCampus.Domain.Entities;
using System.Globalization;

namespace FoodCampus.ConsoleApp;

class Program
{
    private static IServiceProvider _serviceProvider = null!;
    private const string ConnectionString = "Server=your_server;Database=your_db;User Id=your_user;Password=your_password;TrustServerCertificate=True;";

    static async Task Main(string[] args)
    {
        ConfigureServices();

        bool salir = false;
        while (!salir)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("       FOODCAMPUS - MENU PRINCIPAL      ");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine("1. Registrar restaurante");
            Console.WriteLine("2. Consultar restaurantes");
            Console.WriteLine("3. Agregar platillo a restaurante");
            Console.WriteLine("4. Ver menú de restaurante");
            Console.WriteLine("5. Registrar pedido");
            Console.WriteLine("6. Consultar pedidos por usuario");
            Console.WriteLine("7. Salir");
            Console.WriteLine("========================================");
            Console.Write("Seleccione una opción: ");

            if (!int.TryParse(Console.ReadLine(), out int opcion))
            {
                MostrarError("Opción inválida. Ingrese un número.");
                continue;
            }

            try
            {
                switch (opcion)
                {
                    case 1: await RegistrarRestauranteUI(); break;
                    case 2: await ConsultarRestaurantesUI(); break;
                    case 3: await AgregarPlatilloUI(); break;
                    case 4: await VerMenuRestauranteUI(); break;
                    case 5: await RegistrarPedidoUI(); break;
                    case 6: await ConsultarPedidosUI(); break;
                    case 7: salir = true; break;
                    default: MostrarError("Opción fuera de rango."); break;
                }
            }
            catch (Exception ex)
            {
                MostrarError($"Error inesperado: {ex.Message}");
            }

            if (!salir)
            {
                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }
    }

    private static void ConfigureServices()
    {
        var services = new ServiceCollection();

        // Repositorios
        services.AddSingleton<IRestauranteRepository>(new RestauranteRepository(ConnectionString));
        services.AddSingleton<IPlatilloRepository>(new PlatilloRepository(ConnectionString));
        services.AddSingleton<IPedidoRepository>(new PedidoRepository(ConnectionString));
        services.AddSingleton<IDetallePedidoRepository>(new DetallePedidoRepository(ConnectionString));

        // Casos de Uso
        services.AddTransient<RegistrarRestaurante>();
        services.AddTransient<ConsultarRestaurantes>();
        services.AddTransient<AgregarPlatillo>();
        services.AddTransient<RegistrarPedido>();
        services.AddTransient<ConsultarPedidosPorUsuario>();
        services.AddTransient<ConsultarMenuDeRestaurante>();

        _serviceProvider = services.BuildServiceProvider();
    }

    private static void MostrarError(string mensaje)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n[ERROR] {mensaje}");
        Console.ResetColor();
    }

    private static async Task RegistrarRestauranteUI()
    {
        Console.WriteLine("\n--- REGISTRAR RESTAURANTE ---");
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine() ?? "";
        Console.Write("Especialidad: ");
        string especialidad = Console.ReadLine() ?? "";
        Console.Write("Horario Apertura (HH:mm): ");
        if (!TimeOnly.TryParse(Console.ReadLine(), out var apertura)) apertura = new TimeOnly(8, 0);
        Console.Write("Horario Cierre (HH:mm): ");
        if (!TimeOnly.TryParse(Console.ReadLine(), out var cierre)) cierre = new TimeOnly(20, 0);

        var restaurante = new Restaurante { Nombre = nombre, Especialidad = especialidad, HorarioApertura = apertura, HorarioCierre = cierre };
        var uc = _serviceProvider.GetRequiredService<RegistrarRestaurante>();
        int id = await uc.Ejecutar(restaurante);
        Console.WriteLine($"Restaurante registrado con ID: {id}");
    }

    private static async Task ConsultarRestaurantesUI()
    {
        Console.WriteLine("\n--- LISTADO DE RESTAURANTES ---");
        var uc = _serviceProvider.GetRequiredService<ConsultarRestaurantes>();
        var lista = await uc.Ejecutar();
        foreach (var r in lista)
        {
            Console.WriteLine($"[{r.Id}] {r.Nombre} - {r.Especialidad} ({r.HorarioApertura} - {r.HorarioCierre})");
        }
    }

    private static async Task AgregarPlatilloUI()
    {
        Console.Write("\nID del Restaurante: ");
        if (!int.TryParse(Console.ReadLine(), out int restId)) { MostrarError("ID inválido."); return; }
        Console.Write("Nombre del Platillo: ");
        string nombre = Console.ReadLine() ?? "";
        Console.Write("Precio: ");
        if (!decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out decimal precio)) { MostrarError("Precio inválido."); return; }

        var platillo = new Platillo { RestauranteId = restId, Nombre = nombre, Precio = precio };
        var uc = _serviceProvider.GetRequiredService<AgregarPlatillo>();
        int id = await uc.Ejecutar(platillo);
        Console.WriteLine($"Platillo agregado con ID: {id}");
    }

    private static async Task VerMenuRestauranteUI()
    {
        Console.Write("\nID del Restaurante: ");
        if (!int.TryParse(Console.ReadLine(), out int restId)) { MostrarError("ID inválido."); return; }
        var uc = _serviceProvider.GetRequiredService<ConsultarMenuDeRestaurante>();
        var menu = await uc.Ejecutar(restId);
        foreach (var p in menu)
        {
            Console.WriteLine($"[{p.Id}] {p.Nombre} - ${p.Precio} ({(p.Disponible ? "Disponible" : "Agotado")})");
        }
    }

    private static async Task RegistrarPedidoUI()
    {
        Console.Write("\nID de Usuario: ");
        if (!int.TryParse(Console.ReadLine(), out int userId)) { MostrarError("ID inválido."); return; }
        Console.Write("Costo de Envío: ");
        if (!decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out decimal envio)) envio = 0;

        var pedido = new Pedido { IdUsuario = userId, CostoEnvio = envio, FechaHora = DateTime.Now };
        var detalles = new List<DetallePedido>();

        bool masPlatillos = true;
        while (masPlatillos)
        {
            Console.Write("ID Platillo: ");
            if (int.TryParse(Console.ReadLine(), out int platId))
            {
                Console.Write("Cantidad: ");
                if (int.TryParse(Console.ReadLine(), out int cant))
                {
                    Console.Write("Subtotal: ");
                    if (decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out decimal sub))
                    {
                        detalles.Add(new DetallePedido { IdPlatillo = platId, Cantidad = cant, Subtotal = sub });
                    }
                }
            }
            Console.Write("¿Agregar otro? (s/n): ");
            masPlatillos = Console.ReadLine()?.ToLower() == "s";
        }

        if (detalles.Count > 0)
        {
            var uc = _serviceProvider.GetRequiredService<RegistrarPedido>();
            int pedidoId = await uc.Ejecutar(pedido, detalles);
            Console.WriteLine($"Pedido registrado exitosamente con ID: {pedidoId}");
        }
    }

    private static async Task ConsultarPedidosUI()
    {
        Console.Write("\nID de Usuario: ");
        if (!int.TryParse(Console.ReadLine(), out int userId)) { MostrarError("ID inválido."); return; }
        var uc = _serviceProvider.GetRequiredService<ConsultarPedidosPorUsuario>();
        var pedidos = await uc.Ejecutar(userId);
        foreach (var p in pedidos)
        {
            Console.WriteLine($"Pedido #{p.IdPedido} - Fecha: {p.FechaHora} - Envío: ${p.CostoEnvio}");
        }
    }
}

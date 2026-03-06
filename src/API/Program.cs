using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Data.SqlClient;
using FoodCampus.Application.Interfaces;
using FoodCampus.Application.UseCases;
using FoodCampus.Infrastructure.Repositories;
using FoodCampus.Domain.Entities;

namespace FoodCampus.API
{
    class Program
    {
        static async Task Main(string[] args)
        {
            string connectionString = "workstation id=develop_utm_LMLH.mssql.somee.com;packet size=4096;user id=Leonardo_UTM_iniciales;pwd=leonardo2527;data source=develop_utm_LMLH.mssql.somee.com;persist security info=False;initial catalog=develop_utm_LMLH;TrustServerCertificate=True";

            var serviceCollection = new ServiceCollection();

            // Configuración de Repositorios (Infrastructure)
            serviceCollection.AddScoped<IRestauranteRepository>(s => new RestauranteRepository(connectionString));
            serviceCollection.AddScoped<IPlatilloRepository>(s => new PlatilloRepository(connectionString));
            serviceCollection.AddScoped<IPedidoRepository>(s => new PedidoRepository(connectionString));
            serviceCollection.AddScoped<IDetallePedidoRepository>(s => new DetallePedidoRepository(connectionString));

            // Configuración de Casos de Uso (Application)
            serviceCollection.AddScoped<RegistrarRestaurante>();
            serviceCollection.AddScoped<ConsultarRestaurantes>();
            serviceCollection.AddScoped<AgregarPlatillo>();
            serviceCollection.AddScoped<ConsultarMenuDeRestaurante>();
            serviceCollection.AddScoped<RegistrarPedido>();
            serviceCollection.AddScoped<ConsultarPedidosPorUsuario>();

            var serviceProvider = serviceCollection.BuildServiceProvider();

            bool salir = false;
            while (!salir)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine("--- SISTEMA FOODCAMPUS ---");
                    Console.WriteLine("1 Registrar restaurante");
                    Console.WriteLine("2 Consultar restaurantes y sus menús");
                    Console.WriteLine("3 Agregar platillo a restaurante");
                    Console.WriteLine("4 Registrar pedido");
                    Console.WriteLine("5 Consultar pedidos por usuario");
                    Console.WriteLine("6 Salir");
                    Console.Write("\nSeleccione una opción: ");

                    if (!int.TryParse(Console.ReadLine(), out int opcion))
                    {
                        Console.WriteLine("Por favor, ingrese un número válido.");
                        Console.ReadKey();
                        continue;
                    }

                    using (var scope = serviceProvider.CreateScope())
                    {
                        switch (opcion)
                        {
                            case 1:
                                await MenuRegistrarRestaurante(scope.ServiceProvider.GetRequiredService<RegistrarRestaurante>());
                                break;
                            case 2:
                                await MenuConsultarRestaurantesYMenus(
                                    scope.ServiceProvider.GetRequiredService<ConsultarRestaurantes>(),
                                    scope.ServiceProvider.GetRequiredService<ConsultarMenuDeRestaurante>());
                                break;
                            case 3:
                                await MenuAgregarPlatillo(
                                    scope.ServiceProvider.GetRequiredService<ConsultarRestaurantes>(),
                                    scope.ServiceProvider.GetRequiredService<AgregarPlatillo>());
                                break;
                            case 4:
                                await MenuRegistrarPedido(
                                    scope.ServiceProvider.GetRequiredService<ConsultarRestaurantes>(),
                                    scope.ServiceProvider.GetRequiredService<ConsultarMenuDeRestaurante>(),
                                    scope.ServiceProvider.GetRequiredService<RegistrarPedido>());
                                break;
                            case 5:
                                await MenuConsultarPedidosPorUsuario(scope.ServiceProvider.GetRequiredService<ConsultarPedidosPorUsuario>());
                                break;
                            case 6:
                                salir = true;
                                break;
                            default:
                                Console.WriteLine("Opción no válida.");
                                break;
                        }
                    }

                    if (!salir)
                    {
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nOcurrió un error: {ex.Message}");
                    Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        static async Task MenuRegistrarRestaurante(RegistrarRestaurante registrarRestaurante)
        {
            Console.WriteLine("\n--- REGISTRAR RESTAURANTE ---");
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine() ?? "";
            Console.Write("Especialidad: ");
            string especialidad = Console.ReadLine() ?? "";
            Console.Write("Horario Apertura (HH:mm): ");
            TimeOnly horarioApertura = TimeOnly.Parse(Console.ReadLine() ?? "08:00");
            Console.Write("Horario Cierre (HH:mm): ");
            TimeOnly horarioCierre = TimeOnly.Parse(Console.ReadLine() ?? "20:00");

            var restaurante = new Restaurante
            {
                Nombre = nombre,
                Especialidad = especialidad,
                HorarioApertura = horarioApertura,
                HorarioCierre = horarioCierre
            };

            int id = await registrarRestaurante.Ejecutar(restaurante);
            Console.WriteLine($"Restaurante registrado con éxito. ID: {id}");
        }

        static async Task MenuConsultarRestaurantesYMenus(ConsultarRestaurantes consultarRestaurantes, ConsultarMenuDeRestaurante consultarMenu)
        {
            Console.WriteLine("\n--- LISTADO DE RESTAURANTES ---");
            var restaurantes = await consultarRestaurantes.Ejecutar();

            foreach (var r in restaurantes)
            {
                Console.WriteLine($"\nID: {r.Id} | Nombre: {r.Nombre} | Especialidad: {r.Especialidad}");
                Console.WriteLine($"Horario: {r.HorarioApertura} - {r.HorarioCierre}");
                Console.WriteLine("Menú:");
                var menu = await consultarMenu.Ejecutar(r.Id);
                if (!menu.Any())
                {
                    Console.WriteLine("  (Sin platillos registrados)");
                }
                foreach (var p in menu)
                {
                    Console.WriteLine($"  - [ID: {p.Id}] {p.Nombre}: ${p.Precio:F2}");
                }
            }
        }

        static async Task MenuAgregarPlatillo(ConsultarRestaurantes consultarRestaurantes, AgregarPlatillo agregarPlatillo)
        {
            Console.WriteLine("\n--- AGREGAR PLATILLO ---");
            var restaurantes = await consultarRestaurantes.Ejecutar();
            foreach (var r in restaurantes)
            {
                Console.WriteLine($"{r.Id}. {r.Nombre}");
            }

            Console.Write("\nSeleccione el ID del restaurante: ");
            if (!int.TryParse(Console.ReadLine(), out int restauranteId)) return;

            Console.Write("Nombre del platillo: ");
            string nombre = Console.ReadLine() ?? "";
            Console.Write("Precio: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal precio)) return;

            var platillo = new Platillo
            {
                RestauranteId = restauranteId,
                Nombre = nombre,
                Precio = precio,
                Disponible = true
            };

            int id = await agregarPlatillo.Ejecutar(platillo);
            Console.WriteLine($"Platillo agregado con éxito. ID: {id}");
        }

        static async Task MenuRegistrarPedido(ConsultarRestaurantes consultarRestaurantes, ConsultarMenuDeRestaurante consultarMenu, RegistrarPedido registrarPedido)
        {
            Console.WriteLine("\n--- REGISTRAR PEDIDO ---");
            Console.Write("ID Usuario: ");
            if (!int.TryParse(Console.ReadLine(), out int idUsuario)) return;

            var restaurantes = await consultarRestaurantes.Ejecutar();
            foreach (var r in restaurantes)
            {
                Console.WriteLine($"{r.Id}. {r.Nombre}");
            }

            Console.Write("\nSeleccione el ID del restaurante: ");
            if (!int.TryParse(Console.ReadLine(), out int restauranteId)) return;

            var menu = (await consultarMenu.Ejecutar(restauranteId)).ToList();
            if (!menu.Any())
            {
                Console.WriteLine("Este restaurante no tiene platillos disponibles.");
                return;
            }

            var detalles = new List<DetallePedido>();
            bool agregarMas = true;
            decimal costoEnvio = 15.00m; // Costo fijo de envío como ejemplo

            while (agregarMas)
            {
                Console.WriteLine("\nMenú disponible:");
                foreach (var p in menu)
                {
                    Console.WriteLine($"{p.Id}. {p.Nombre} (${p.Precio:F2})");
                }

                Console.Write("\nSeleccione el ID del platillo: ");
                if (!int.TryParse(Console.ReadLine(), out int platilloId)) break;

                var platillo = menu.FirstOrDefault(m => m.Id == platilloId);
                if (platillo == null)
                {
                    Console.WriteLine("Platillo no válido.");
                    continue;
                }

                Console.Write("Cantidad: ");
                if (!int.TryParse(Console.ReadLine(), out int cantidad)) break;

                detalles.Add(new DetallePedido
                {
                    IdPlatillo = platilloId,
                    Cantidad = cantidad,
                    Subtotal = platillo.Precio * cantidad
                });

                Console.Write("¿Desea agregar otro platillo? (S/N): ");
                agregarMas = (Console.ReadLine() ?? "").ToUpper() == "S";
            }

            if (detalles.Any())
            {
                var pedido = new Pedido
                {
                    IdUsuario = idUsuario,
                    FechaHora = DateTime.Now,
                    CostoEnvio = costoEnvio
                };

                int idPedido = await registrarPedido.Ejecutar(pedido, detalles);
                decimal subtotalTotal = detalles.Sum(d => d.Subtotal);
                Console.WriteLine($"Pedido registrado con éxito. ID Pedido: {idPedido} | Subtotal: ${subtotalTotal:F2} | Envío: ${costoEnvio:F2} | Total: ${(subtotalTotal + costoEnvio):F2}");
            }
        }

        static async Task MenuConsultarPedidosPorUsuario(ConsultarPedidosPorUsuario consultarPedidos)
        {
            Console.WriteLine("\n--- CONSULTAR PEDIDOS POR USUARIO ---");
            Console.Write("Ingrese su ID de Usuario: ");
            if (!int.TryParse(Console.ReadLine(), out int idUsuario)) return;

            var pedidos = await consultarPedidos.Ejecutar(idUsuario);

            if (!pedidos.Any())
            {
                Console.WriteLine("No se encontraron pedidos para este usuario.");
                return;
            }

            foreach (var p in pedidos)
            {
                Console.WriteLine($"ID Pedido: {p.IdPedido} | Fecha: {p.FechaHora} | Costo Envío: ${p.CostoEnvio:F2}");
            }
        }
    }
}

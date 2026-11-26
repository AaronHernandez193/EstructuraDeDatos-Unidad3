using System;

namespace _10.__Sistema_de_gestion_de_pedidos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ListaProductos inventario = new ListaProductos();
            ColaPedidos pedidosNormales = new ColaPedidos();
            ColaPrioridadPedidos pedidosUrgentes = new ColaPrioridadPedidos();
            PilaHistorial historial = new PilaHistorial();

            // Datos iniciales de prueba
            inventario.Insertar(new Producto(1, "Laptop Gamer", 18500.00, 5, "Cómputo"));
            inventario.Insertar(new Producto(2, "Mouse Inalámbrico", 450.00, 20, "Accesorios"));
            inventario.Insertar(new Producto(3, "Teclado Mecánico", 1200.00, 12, "Accesorios"));
            historial.Push("Sistema iniciado con 3 productos base.");

            int contadorProductos = 4;
            int contadorPedidos = 1001;

            // Variables para estadísticas
            int totalProcesados = 0;
            int totalCancelados = 0;
            double ingresosTotales = 0;

            int opcion = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA DE GESTIÓN DE PEDIDOS - TIENDA EN LÍNEA ===");
                Console.WriteLine("1. Registrar producto");
                Console.WriteLine("2. Buscar producto");
                Console.WriteLine("3. Eliminar producto");
                Console.WriteLine("4. Registrar pedido");
                Console.WriteLine("5. Cancelar pedido");
                Console.WriteLine("6. Procesar pedido (Cola normal)");
                Console.WriteLine("7. Atender pedido urgente (Cola de prioridad)");
                Console.WriteLine("8. Mostrar pedidos pendientes");
                Console.WriteLine("9. Mostrar historial (Pila)");
                Console.WriteLine("10. Consultar inventario (Lista enlazada)");
                Console.WriteLine("11. Buscar cliente");
                Console.WriteLine("12. Mostrar estadísticas");
                Console.WriteLine("13. Salir");
                Console.Write("\nSelecciona una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("\nPor favor, ingresa un número válido.");
                    Console.ReadKey();
                    continue;
                }

                Console.WriteLine();

                switch (opcion)
                {
                    case 1: // Registrar producto
                        Console.Write("Nombre del producto: ");
                        string nombreProd = Console.ReadLine();
                        Console.Write("Categoría: ");
                        string categoria = Console.ReadLine();
                        Console.Write("Precio: ");
                        double.TryParse(Console.ReadLine(), out double precio);
                        Console.Write("Existencias iniciales: ");
                        int.TryParse(Console.ReadLine(), out int stock);

                        if (!string.IsNullOrWhiteSpace(nombreProd) && precio > 0 && stock >= 0)
                        {
                            Producto nuevoProd = new Producto(contadorProductos++, nombreProd, precio, stock, categoria);
                            inventario.Insertar(nuevoProd);
                            historial.Push($"Producto registrado: {nuevoProd.Nombre} (ID: {nuevoProd.Id})");
                            Console.WriteLine("\nProducto registrado exitosamente.");
                        }
                        else
                        {
                            Console.WriteLine("\nDatos inválidos. Verifica nombre, precio y existencias.");
                        }
                        break;

                    case 2: // Buscar producto
                        Console.Write("Ingresa el ID del producto: ");
                        if (int.TryParse(Console.ReadLine(), out int idBuscar))
                        {
                            Producto prod = inventario.Buscar(idBuscar);
                            Console.WriteLine(prod != null ? $"\n{prod}" : "\nProducto no encontrado.");
                        }
                        break;

                    case 3: // Eliminar producto
                        Console.Write("Ingresa el ID del producto a eliminar: ");
                        if (int.TryParse(Console.ReadLine(), out int idEliminar))
                        {
                            if (inventario.Eliminar(idEliminar))
                            {
                                historial.Push($"Producto eliminado del catálogo (ID: {idEliminar})");
                                Console.WriteLine("\nProducto eliminado del inventario.");
                            }
                            else
                            {
                                Console.WriteLine("\nNo se encontró un producto con ese ID.");
                            }
                        }
                        break;

                    case 4: // Registrar pedido
                        Console.Write("Nombre del cliente: ");
                        string cliente = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(cliente))
                        {
                            Console.WriteLine("El nombre del cliente es obligatorio.");
                            break;
                        }

                        Console.WriteLine("Tipo de envío / Prioridad:");
                        Console.WriteLine("1 - Urgente Express (Prioridad Alta)");
                        Console.WriteLine("2 - Urgente Mismo Día (Prioridad Media)");
                        Console.WriteLine("3 - Envío Estándar (Cola Normal)");
                        Console.Write("Selecciona prioridad (1-3): ");

                        if (!int.TryParse(Console.ReadLine(), out int prioridad) || prioridad < 1 || prioridad > 3)
                        {
                            Console.WriteLine("Prioridad inválida.");
                            break;
                        }

                        Pedido nuevoPedido = new Pedido(contadorPedidos++, cliente, prioridad);
                        bool agregarMas = true;
                        int itemsAgregados = 0;

                        while (agregarMas)
                        {
                            Console.WriteLine("\n--- Catálogo disponible ---");
                            inventario.Mostrar();
                            Console.Write("\nID del producto a agregar (0 para finalizar pedido): ");

                            if (!int.TryParse(Console.ReadLine(), out int idProd) || idProd == 0)
                            {
                                agregarMas = false;
                                continue;
                            }

                            Producto prodSeleccionado = inventario.Buscar(idProd);
                            if (prodSeleccionado == null)
                            {
                                Console.WriteLine("Producto no existe.");
                                continue;
                            }

                            Console.Write($"Cantidad (Disponibles: {prodSeleccionado.Existencias}): ");
                            if (int.TryParse(Console.ReadLine(), out int cantidad) && cantidad > 0 && cantidad <= prodSeleccionado.Existencias)
                            {
                                nuevoPedido.AgregarProducto(prodSeleccionado, cantidad);
                                itemsAgregados++;
                                Console.WriteLine("Producto añadido al pedido.");
                            }
                            else
                            {
                                Console.WriteLine("Cantidad inválida o stock insuficiente.");
                            }
                        }

                        if (itemsAgregados > 0)
                        {
                            if (prioridad < 3)
                            {
                                pedidosUrgentes.Insertar(nuevoPedido);
                                historial.Push($"Pedido URGENTE #{nuevoPedido.Numero} registrado para {cliente} (${nuevoPedido.Total:F2})");
                                Console.WriteLine($"\nPedido #{nuevoPedido.Numero} enviado a COLA DE PRIORIDAD.");
                            }
                            else
                            {
                                pedidosNormales.Encolar(nuevoPedido);
                                historial.Push($"Pedido Normal #{nuevoPedido.Numero} registrado para {cliente} (${nuevoPedido.Total:F2})");
                                Console.WriteLine($"\nPedido #{nuevoPedido.Numero} enviado a COLA DE PEDIDOS PENDIENTES.");
                            }
                        }
                        else
                        {
                            contadorPedidos--;
                            Console.WriteLine("\nPedido descartado por no contener productos.");
                        }
                        break;

                    case 5: // Cancelar pedido
                        Console.Write("Ingresa el número de pedido a cancelar: ");
                        if (int.TryParse(Console.ReadLine(), out int numCancelar))
                        {
                            Pedido cancelado = pedidosUrgentes.CancelarPorNumero(numCancelar);
                            if (cancelado == null)
                            {
                                cancelado = pedidosNormales.CancelarPorNumero(numCancelar);
                            }

                            if (cancelado != null)
                            {
                                cancelado.Estado = "Cancelado";
                                cancelado.Productos.DevolverStock(inventario);
                                totalCancelados++;
                                historial.Push($"Pedido #{cancelado.Numero} CANCELADO (Stock restaurado)");
                                Console.WriteLine($"\nPedido #{cancelado.Numero} cancelado y existencias devueltas al inventario.");
                            }
                            else
                            {
                                Console.WriteLine("\nNo se encontró ningún pedido pendiente con ese número.");
                            }
                        }
                        break;

                    case 6: // Procesar pedido normal
                        Pedido procesadoNormal = pedidosNormales.Desencolar();
                        if (procesadoNormal != null)
                        {
                            procesadoNormal.Estado = "Procesado";
                            totalProcesados++;
                            ingresosTotales += procesadoNormal.Total;
                            historial.Push($"Pedido Normal #{procesadoNormal.Numero} PROCESADO (${procesadoNormal.Total:F2})");
                            Console.WriteLine($"Pedido normal procesado con éxito:\n{procesadoNormal}");
                        }
                        else
                        {
                            Console.WriteLine("No hay pedidos normales pendientes en la cola.");
                        }
                        break;

                    case 7: // Atender pedido urgente
                        Pedido procesadoUrgente = pedidosUrgentes.Atender();
                        if (procesadoUrgente != null)
                        {
                            procesadoUrgente.Estado = "Procesado";
                            totalProcesados++;
                            ingresosTotales += procesadoUrgente.Total;
                            historial.Push($"Pedido URGENTE #{procesadoUrgente.Numero} ATENDIDO (${procesadoUrgente.Total:F2})");
                            Console.WriteLine($"Pedido urgente atendido con éxito:\n{procesadoUrgente}");
                        }
                        else
                        {
                            Console.WriteLine("No hay pedidos urgentes en la cola de prioridad.");
                        }
                        break;

                    case 8: // Mostrar pedidos pendientes
                        Console.WriteLine("=== PEDIDOS URGENTES (COLA DE PRIORIDAD) ===");
                        pedidosUrgentes.Mostrar();

                        Console.WriteLine("\n=== PEDIDOS NORMALES (COLA FIFO) ===");
                        pedidosNormales.Mostrar();
                        break;

                    case 9: // Mostrar historial
                        Console.WriteLine("=== HISTORIAL DE OPERACIONES (PILA LIFO) ===");
                        historial.Mostrar();
                        break;

                    case 10: // Consultar inventario
                        Console.WriteLine("=== INVENTARIO DE LA TIENDA (LISTA ENLAZADA) ===");
                        inventario.Mostrar();
                        break;

                    case 11: // Buscar cliente
                        Console.Write("Ingresa el nombre del cliente a buscar: ");
                        string nombreBuscar = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(nombreBuscar))
                        {
                            Console.WriteLine("\n--- Resultados en Pedidos Urgentes ---");
                            pedidosUrgentes.BuscarPorCliente(nombreBuscar);
                            Console.WriteLine("\n--- Resultados en Pedidos Normales ---");
                            pedidosNormales.BuscarPorCliente(nombreBuscar);
                        }
                        break;

                    case 12: // Mostrar estadísticas
                        Console.WriteLine("=== ESTADÍSTICAS GENERALES DE LA TIENDA ===");
                        Console.WriteLine($"Productos distintos en catálogo : {inventario.ContarProductos()}");
                        Console.WriteLine($"Pedidos urgentes en espera      : {pedidosUrgentes.Contar()}");
                        Console.WriteLine($"Pedidos normales en espera      : {pedidosNormales.Contar()}");
                        Console.WriteLine($"Pedidos procesados (completados): {totalProcesados}");
                        Console.WriteLine($"Pedidos cancelados              : {totalCancelados}");
                        Console.WriteLine($"Ingresos totales facturados     : ${ingresosTotales:F2}");
                        break;

                    case 13:
                        Console.WriteLine("Cerrando sistema de gestión de pedidos...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                if (opcion != 13)
                {
                    Console.WriteLine("\nPresiona cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 13);
        }
    }
}
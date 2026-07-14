using HotelReservationSystem.Models;
using HotelReservationSystem.Patterns;
using HotelReservationSystem.Patterns.Observer;
using HotelReservationSystem.Patterns.Repository;

// Patrón Repository
ReservationRepository repository = new ReservationRepository();
ReservationService service = new ReservationService(repository);

// Patrón Observer
GuestNotifier guestNotifier = new GuestNotifier();
HousekeepingNotifier housekeepingNotifier = new HousekeepingNotifier();
AuditLogNotifier auditLogNotifier = new AuditLogNotifier();

// Suscribir los tres observadores.
service.Subscribe(guestNotifier);
service.Subscribe(housekeepingNotifier);
service.Subscribe(auditLogNotifier);

Console.WriteLine("===============================================");
Console.WriteLine("SISTEMA DE GESTIÓN DE RESERVAS - HOTEL");
Console.WriteLine("===============================================");

// Crear las 3 reservas usando la fábrica y las estrategias.
Console.WriteLine(">>> CREANDO RESERVAS CON LA FÁBRICA...");
service.CreateReservation("RES-001", "Laura Gómez", "simple", 3, 50, "baja");
service.CreateReservation("RES-002", "Pedro Salas", "double", 2, 90, "alta");
service.CreateReservation("RES-003", "Carmen Ruiz", "suite", 5, 200, "feriado");

// Mostrar resumen de las reservas creadas.
Console.WriteLine("\n>>> RESUMEN DE RESERVAS CREADAS: \n");
service.PrintReservationSummary("RES-001");
Console.WriteLine();
service.PrintReservationSummary("RES-002");
Console.WriteLine();
service.PrintReservationSummary("RES-003");
Console.WriteLine();

// Cambios de estado según el escenario de prueba.
Console.WriteLine("\n>>> ACTUALIZANDO ESTADOS DE RESERVAS: \n");
service.UpdateReservationStatus("RES-001", ReservationStatus.Confirmed);
Console.WriteLine();
service.UpdateReservationStatus("RES-001", ReservationStatus.CheckedIn);
Console.WriteLine();
service.UpdateReservationStatus("RES-002", ReservationStatus.Cancelled);
Console.WriteLine();

// Desuscribir HousekeepingNotifier.
Console.WriteLine("\n>>> DESUSCRIBIENDO EL NOTIFICADOR DE LIMPIEZA... \n");
service.Unsubscribe(housekeepingNotifier);

// Cambiar RES-003 a Confirmed (Housekeeping NO recibe esta notificación)
service.UpdateReservationStatus("RES-003", ReservationStatus.Confirmed);
Console.WriteLine();

// Resumen final
Console.WriteLine("\n>>> ESTADO FINAL DE TODAS LAS RESERVAS: \n");
service.PrintReservationSummary("RES-001");
Console.WriteLine();
service.PrintReservationSummary("RES-002");
Console.WriteLine();
service.PrintReservationSummary("RES-003");
Console.WriteLine();

Console.WriteLine("===============================================");
Console.WriteLine("FIN DE LA EJECUCIÓN DEL SISTEMA");
Console.WriteLine("===============================================");
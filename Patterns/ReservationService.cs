namespace HotelReservationSystem.Patterns;

using System;
using System.Collections.Generic;
using HotelReservationSystem.Interfaces;
using HotelReservationSystem.Models;
using HotelReservationSystem.Patterns.Factory;
using HotelReservationSystem.Patterns.Strategy;


    // Servicio que orquesta todas las operaciones.
    public class ReservationService
    {
        private readonly IReservationRepository _repository;
        private readonly List<IReservationObserver> _observers = new List<IReservationObserver>();

        public ReservationService(IReservationRepository repository)
        {
            _repository = repository;
        }

        // Suscribir un observador.
        public void Subscribe(IReservationObserver observer)
        {
            _observers.Add(observer);
            string name = observer.GetType().Name;
            Console.WriteLine($"[Servicio] Observador {name} suscrito correctamente.");
        }

        // Desuscribir un observador.
        public void Unsubscribe(IReservationObserver observer)
        {
            _observers.Remove(observer);
            string name = observer.GetType().Name;
            Console.WriteLine($"[Servicio] Observador {name} eliminado correctamente.");
        }

        // Crea una reserva usando la fábrica y el mapeo de temporada a estrategia.
        public Reservation CreateReservation(string id, string guestName, string roomType, int nights, decimal basePrice, string season)
        {
            // Seleccionar la estrategia según la temporada
            IPricingStrategy strategy = season.ToLower() switch
            {
                "baja" => new LowSeasonPricing(),
                "alta" => new HighSeasonPricing(),
                "feriado" => new HolidaySeasonPricing(),
                _ => throw new ArgumentException("Temporada no válida.")
            };

            // Llamar a la fábrica para crear la reserva.
            var reservation = ReservationFactory.CreateReservation(roomType, guestName, nights, strategy);
            // Sobrescribir el ID generado por el proporcionado.
            reservation.Id = id;

            // Mostrar cálculo de la estrategia
            reservation.PrintCalculation();

            // Guardar en el repositorio.
            _repository.Save(reservation);

            // Notificar a los observadores (creación = estado Pending)
            NotifyObservers(reservation, "Pending", "Pending");

            return reservation;
        }

        // Imprime un resumen detallado de una reserva
        public void PrintReservationSummary(string id)
        {
            var reservation = _repository.GetById(id);
            if (reservation == null)
            {
                Console.WriteLine($"Reserva {id} no encontrada.");
                return;
            }

            decimal total = reservation.CalculateTotal();
            Console.WriteLine("___________________________");
            Console.WriteLine($"   RESUMEN DE RESERVA {reservation.Id}");
            Console.WriteLine("___________________________");
            Console.WriteLine($"Huésped:  {reservation.GuestName}");
            Console.WriteLine($"Habitación:  {reservation.RoomType}");
            Console.WriteLine($"Noches:  {reservation.Nights}");
            Console.WriteLine($"Precio base/noche:  ${reservation.BasePrice:F2}");
            Console.WriteLine($"Costo total:  ${total:F2}");
            Console.WriteLine($"Estado:  {reservation.Status}");
            Console.WriteLine("___________________________");
        }

        // Actualiza el estado de una reserva y notifica a los observadores.
        public void UpdateReservationStatus(string id, ReservationStatus newStatus)
        {
            var reservation = _repository.GetById(id);
            if (reservation == null)
            {
                Console.WriteLine($"Reserva {id} no encontrada.");
                return;
            }

            string oldStatusStr = reservation.Status.ToString();
            string newStatusStr = newStatus.ToString();

            if (oldStatusStr == newStatusStr)
                return;
            
             // Actualizar en repositorio.
            _repository.UpdateStatus(id, newStatusStr);
            // Actualizar objeto local.
            reservation.Status = newStatus;

            // Notificar a todos los observadores suscritos.
            NotifyObservers(reservation, oldStatusStr, newStatusStr);
        }

        private void NotifyObservers(Reservation reservation, string oldStatus, string newStatus)
        {
            foreach (var observer in _observers)
            {
                observer.Update(reservation, oldStatus, newStatus);
            }
        }

        // Obtiene todas las reservas
        public IEnumerable<Reservation> GetAllReservations()
        {
            return _repository.GetAll();
        }
    }
namespace HotelReservationSystem.Patterns.Factory;

using System;
using HotelReservationSystem.Models;
using HotelReservationSystem.Interfaces;

    // Fábrica centralizada para crear reservas.
    public static class ReservationFactory
    {
        private static int _counter = 0;

        // Crea una reserva según el tipo de habitación, asignando el precio base correspondiente.
        public static Reservation CreateReservation(string roomType, string guestName, int nights, IPricingStrategy strategy)
        {
            var reservation = new Reservation
            {
                Id = GenerateReservationId(),
                GuestName = guestName,
                RoomType = roomType,
                Nights = nights,
                PricingStrategy = strategy,
                Status = ReservationStatus.Pending
            };
            // Asignar precio base según el tipo de habitación.
            switch (roomType.ToLower())
            {
                case "simple":
                    reservation.BasePrice = 50m;
                    break;
                case "double":
                    reservation.BasePrice = 90m;
                    break;
                case "suite":
                    reservation.BasePrice = 200m;
                    break;
                default:
                    throw new ArgumentException("Tipo de habitación no válido.");
            }

            //Mensaje de creación
            Console.WriteLine($"[Fabrica] Reserva {reservation.Id} creada para {guestName} | Tipo: {roomType} | Noches: {nights}");

            return reservation;
        }

        // Genera un ID único con formato RES-001, RES-002, ...
        private static string GenerateReservationId()
        {
            _counter++;
            return $"RES-{_counter:D3}";
        }
    }
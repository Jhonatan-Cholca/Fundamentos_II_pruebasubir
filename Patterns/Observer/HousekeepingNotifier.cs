namespace HotelReservationSystem.Patterns.Observer;

using System;
using HotelReservationSystem.Interfaces;
using HotelReservationSystem.Models;

// Observador que notifica al personal de limpieza por SMS.
    public class HousekeepingNotifier : IReservationObserver
    {
        public void Update(Reservation reservation, string oldStatus, string newStatus)
        {
            Console.WriteLine($"[SMS] Hola {reservation.GuestName}: su reserva {reservation.Id} ahora está en estado {newStatus}, Gracias por su compra.");
        }
    }
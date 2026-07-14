namespace HotelReservationSystem.Patterns.Observer;

using System;
using HotelReservationSystem.Interfaces;
using HotelReservationSystem.Models;

    // Observador que registra los cambios en un log con timestamp.
    public class AuditLogNotifier : IReservationObserver
    {
        public void Update(Reservation reservation, string oldStatus, string newStatus)
        {
            Console.WriteLine($"[Log - {DateTime.Now:yyyy-MM-dd HH:mm:ss}] Reserva: {reservation.Id} | Cliente: {reservation.GuestName} | Estado anterior: {oldStatus} | Nuevo estado: {newStatus}");
        }
    }
namespace HotelReservationSystem.Patterns.Observer;

using System;
using HotelReservationSystem.Interfaces;
using HotelReservationSystem.Models;

    // Observador que notifica al huésped por correo
    public class GuestNotifier : IReservationObserver
    {
        public void Update(Reservation reservation, string oldStatus, string newStatus)
        {
            Console.WriteLine($"[Email Estimado] {reservation.GuestName}: su reserva {reservation.Id} ({reservation.RoomType}) cambió el estado: {newStatus}.");
        }
    }
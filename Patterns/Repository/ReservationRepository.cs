namespace HotelReservationSystem.Patterns.Repository;

using System;
using System.Collections.Generic;
using System.Linq;
using HotelReservationSystem.Models;
using HotelReservationSystem.Interfaces;

    // Repositorio en memoria que implementa IReservationRepository (Patrón Repository)
    public class ReservationRepository : IReservationRepository
    {
        private readonly Dictionary<string, Reservation> _store = new Dictionary<string, Reservation>();
        // Guarda una reserva en el diccionario.
        public void Save(Reservation reservation)
        {
            _store[reservation.Id] = reservation;
            Console.WriteLine($"[Repositorio] Reserva {reservation.Id} guardada correctamente.");
        }

        // Busca una reserva por ID; devuelve null si no existe.
        public Reservation? GetById(string id)
        {
            if (_store.TryGetValue(id, out Reservation? reservation))
                return reservation;
            return null;
        }
        // Devuelve todas las reservas.
        public IEnumerable<Reservation> GetAll()
        {
            return _store.Values.ToList();
        }

        // Actualiza el estado de una reserva existente.
        public void UpdateStatus(string id, string newStatus)
        {
            var reservation = GetById(id);
            if (reservation != null)
            {
                // Convierte el string a enum y actualiza.
                if (Enum.TryParse<ReservationStatus>(newStatus, true, out var status))
                {
                    reservation.Status = status;
                    Console.WriteLine($"[Repositorio] Reserva {id} actualizada a estado: {newStatus}.");
                }
            }
        }
    }
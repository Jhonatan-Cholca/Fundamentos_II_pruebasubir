namespace HotelReservationSystem.Interfaces;

using System.Collections.Generic;
using HotelReservationSystem.Models;

    // Interfaz del repositorio para el almacenamiento de reservas (Patrón Repository).
    public interface IReservationRepository
    {
        // Guarda una reserva.
        void Save(Reservation reservation);
        //Busca una reserva específica por su identificador único.
        Reservation? GetById(string id);
        //Obtiene todas las reservas registradas en el sistema.
        IEnumerable<Reservation> GetAll();
        // Actualiza el estado de una reserva específica.
        void UpdateStatus(string id, string newStatus);
    }
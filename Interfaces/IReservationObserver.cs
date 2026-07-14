namespace HotelReservationSystem.Interfaces;

// Define el contrato del observador para los cambios de estado de la reserva.
    public interface IReservationObserver
    {
        // Método llamado automáticamente cuando cambia el estado de una reserva.
        void Update(Models.Reservation reservation, string oldStatus, string newStatus);
    }

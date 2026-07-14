namespace HotelReservationSystem.Models;

using HotelReservationSystem.Interfaces;
using HotelReservationSystem.Patterns.Strategy;

// Definición de los posibles estados de una reserva 
    public enum ReservationStatus
    {
        Pending,
        Confirmed,
        CheckedIn,
        CheckedOut,
        Cancelled
    }

    // Clase que representa una reserva.
    public class Reservation
    {
        // Propiedades inicializadas para evitar advertencias de nulabilidad.
        public string Id { get; set; } = string.Empty;
        public string GuestName { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty; // "simple", "double", "suite"
        public decimal BasePrice { get; set; }
        public int Nights { get; set; }
        public IPricingStrategy PricingStrategy { get; set; } = new LowSeasonPricing();
        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

        // Calcula el precio total utilizando la estrategia asignada.
        public decimal CalculateTotal()
        {
            return PricingStrategy.CalculatePrice(BasePrice, Nights);
        }

        // Muestra el cálculo detallado para la salida en consola.
        public void PrintCalculation()
        {
            PricingStrategy.PrintCalculation(BasePrice, Nights);
        }
    }
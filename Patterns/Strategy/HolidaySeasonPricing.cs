namespace HotelReservationSystem.Patterns.Strategy;

using System;
using HotelReservationSystem.Interfaces;

    // Estrategia para temporada de feriado: doble precio + $30 adicionales.
    public class HolidaySeasonPricing : IPricingStrategy
    {
        public decimal CalculatePrice(decimal basePrice, int nights)
        {
            return (basePrice * nights * 2.0m) + 30m;
        }
        // Muestra el cálculo en consola.
        public void PrintCalculation(decimal basePrice, int nights)
        {
            decimal total = CalculatePrice(basePrice, nights);
            Console.WriteLine($"[Estrategia Feriado] Precio base ${basePrice} x {nights} noches x 2.0 + $30 = ${total:F2}");
        }
    }
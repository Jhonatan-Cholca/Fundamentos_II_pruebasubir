namespace HotelReservationSystem.Patterns.Strategy;

using System;
using HotelReservationSystem.Interfaces;

    // Estrategia para temporada alta: 50% de recargo.
    public class HighSeasonPricing : IPricingStrategy
    {
        public decimal CalculatePrice(decimal basePrice, int nights)
        {
            return basePrice * nights * 1.5m;
        }
        // Muestra el cálculo en consola.
        public void PrintCalculation(decimal basePrice, int nights)
        {
            decimal total = CalculatePrice(basePrice, nights);
            Console.WriteLine($"[Estrategia Alta] Precio base ${basePrice} x {nights} noches x 1.5 = ${total:F2}");
        }
    }
namespace HotelReservationSystem.Patterns.Strategy;

using System;
using HotelReservationSystem.Interfaces;

    // Estrategia para temporada baja: 20% de descuento.
    public class LowSeasonPricing : IPricingStrategy
    {
        public decimal CalculatePrice(decimal basePrice, int nights)
        {
            return basePrice * nights * 0.8m;
        }
        // Muestra el cálculo en consola.
        public void PrintCalculation(decimal basePrice, int nights)
        {
            decimal total = CalculatePrice(basePrice, nights);
            Console.WriteLine($"[Estrategia Baja] Precio base ${basePrice} x {nights} noches x 0.8 = ${total:F2}");
        }
    }

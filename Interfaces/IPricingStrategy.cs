namespace HotelReservationSystem.Interfaces;

// Define el contrato para las estrategias de precios.
    public interface IPricingStrategy
    {
        // Calcula el precio total en función del precio base por noche y el número de noches.
        decimal CalculatePrice(decimal basePrice, int nights);
        
        // Muestra en consola el detalle del cálculo
        void PrintCalculation(decimal basePrice, int nights);
        //test para validar el cambio
    }
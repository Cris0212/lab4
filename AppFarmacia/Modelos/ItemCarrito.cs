namespace FarmaciaApp.Modelos
{
    public class ItemCarrito
    {
        public int IdMedicamento { get; set; }
        public string Nombre { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}

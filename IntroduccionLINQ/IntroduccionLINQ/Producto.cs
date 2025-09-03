namespace IntroduccionLINQ
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }

        public override string ToString() => $"{Id}: {Nombre} - ({Categoria}) - {Precio}";

    }
}

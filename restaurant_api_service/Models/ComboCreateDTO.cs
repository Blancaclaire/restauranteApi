using Models;

public class ComboCreateDTO : Producto
{
    public int PlatoPrincipalId { get; set; }
    public int BebidaId { get; set; }
    public int PostreId { get; set; }
    public double Descuento { get; set; }


    public ComboCreateDTO()
    {

    }


    //Constructor para Repository
    public ComboCreateDTO(int platoPrincipalId, int bebidaId, int postreId, double descuento)
    {
        PlatoPrincipalId = platoPrincipalId;
        BebidaId = bebidaId;
        PostreId = postreId;
        Descuento = descuento;
    }
    

    //Constructor para Service
     public ComboCreateDTO(string nombre, double precio, int platoPrincipalId, int bebidaId, int postreId, double descuento) : base(nombre, precio)
    {
        PlatoPrincipalId = platoPrincipalId;
        BebidaId = bebidaId;
        PostreId = postreId;
        Descuento = descuento;
        Precio = 0;
        Nombre = " ";
    }

    public override void MostrarDetalles()
    {
        Console.WriteLine("\n-------Combo------");
        Console.WriteLine($"IdPlatoPrincipal: {PlatoPrincipalId}");
        Console.WriteLine($"BebidaId: {BebidaId}");
        Console.WriteLine($"PostreId: {PostreId}");
        Console.WriteLine($"Descuento aplicado: {Descuento * 100} %");
        //Console.WriteLine($"Plato principal: {Nombre}, Precio {Precio:C}, Ingredientes {} ");
    }

}



using Models;

public class MenuDia : Producto
{

    public PlatoPrincipal? PlatoPrincipal { get; set; }
    public Bebida? Bebida { get; set; }
    public Postre? Postre { get; set; }
    public DateTime Fecha { get; set; }
 

    public MenuDia() { }
    public MenuDia(PlatoPrincipal platoPrincipal, Bebida bebida, Postre postre) : base("Menu del Día", 0) 
    {
        PlatoPrincipal = platoPrincipal;
        Bebida = bebida;
        Postre = postre;
        Fecha = DateTime.Now;

    }

    public override void MostrarDetalles()
    {
        throw new NotImplementedException();
    }
}
namespace Models;

public class MenuDiaCreateDTO : Producto
{

    public int PlatoPrincipalId { get; set; }
    public int BebidaId { get; set; }
    public int PostreId { get; set; }
    public DateTime Fecha { get; set; }



    public List<int> listaIds = new List<int>();

    public MenuDiaCreateDTO()
    {

    }


    public MenuDiaCreateDTO(int platoPrincipalId, int bebidaId, int postreId, DateTime fecha): base("Menu del Dia", 0)
    {
        PlatoPrincipalId = platoPrincipalId;
        BebidaId = bebidaId;
        PostreId = postreId;
        Fecha = fecha;
        Precio = 0;
    }

    public override void MostrarDetalles()
    {
        throw new NotImplementedException();
    }
}
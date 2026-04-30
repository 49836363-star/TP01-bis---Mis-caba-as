namespace Tp1Bis.Models;
public class Cabaña
{
    private string nombre;
    private int id;
    private string descripcion;
    private int capacidad;
    private string fotoPrincipal;
    private List<string> fotos;
    private List<string> ambientes;

    public Cabaña(string nombre, int id, string descripcion, int capacidad, string fotoPrincipal, List<string> fotos, List<string> ambientes)
    {
        this.nombre = nombre;
        this.id = id;
        this.descripcion = descripcion;
        this.capacidad = capacidad;
        this.fotoPrincipal= fotoPrincipal;
        this.fotos = fotos;
        this.ambientes = ambientes;
    }
    public string GetNombre()
    {
        return this.nombre;
    }
    public int GetId()
    {
        return this.id;
    }
    public string GetDescripcion()
    {
        return this.descripcion;
    }
    public int GetCapacidad()
    {
        return this.capacidad;
    }
    public string GetFotoPrincipal()
    {
        return this.fotoPrincipal;
    }
    public List<string> GetFotos()
    {
        return this.fotos;
    }
    public List<string> GetAmbientes()
    {
        return this.ambientes;
    }
}   
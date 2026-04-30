namespace Tp1Bis.Models;
public class Complejo
{
  
    private Dictionary<int,Cabaña> Cabañas;
   

    public Complejo ()
    {

        Cabañas= new Dictionary<int, Cabaña>();
        CargaDatosManual();
        
    }
    public void CargaDatosManual()
    {
        List<string> fotos1 = new List <string> {"/imagenes/cocina1.jpg", "/imagenes/saladeestar1.webp"};
        List<string> fotos2 = new List <string> {"/imagenes/cocina2.avif", "/imagenes/patioconparrilla.webp"};
        List<string> fotos3 = new List <string> {"/imagenes/cabaña3.webp", "/imagenes/cocina3.avif", "/imagenes/habitacionMatrimonial.jpg"};
        List<string> ambientes1 = new List<string> {"Cocina equipada", "Dos habitaciones", "Baño completo", "Sala de estar",};
        List<string> ambientes2 = new List<string> {"Cocina equipada", "Habitación principal", "Baño completo", "Patio con parrilla"};
        List<string> ambientes3 = new List<string> {"Cocina equipada", "Habitación matrimonial", "Baño completo", "Living comedor"};
        Cabaña c1= new Cabaña ("Cabaña Bosque Azul", 1, "Cabaña cómoda rodeada de naturaleza.", 4,"/imagenes/cabaña1.jpg", fotos1, ambientes1  );
        Cabaña c2= new Cabaña ("Cabaña Lago Escondido", 2, "Ideal para descansar con vista al lago.", 6, "/imagenes/cabaña2.jpg", fotos2, ambientes2);
        Cabaña c3= new Cabaña ("Cabaña Montaña Verde", 3, "Espacio cálido y tranquilo para familias.", 5,"/imagenes/cabaña3.webp" ,fotos3, ambientes3);
        
        Cabañas.Add(c1.GetId(), c1);
        Cabañas.Add(c2.GetId(), c2);
        Cabañas.Add(c3.GetId(), c3);
    }
    public Dictionary<int, Cabaña> DevolverCabañas()
    {
        return this.Cabañas;
    }
    public Cabaña GetCabaña(int id)
    {
        if(Cabañas.ContainsKey(id))
        {
            return Cabañas[id];
        } 
        else 
        {
            return null;
        }
    }
   
}
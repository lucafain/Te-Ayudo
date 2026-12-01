namespace TeAyudo.Models;

public class Mensaje
{
    public int IdMensaje { get; set; }
    public string Contenido { get; set; } = "";
    public DateTime FechaEnvio { get; set; }
    public int IdEmisor { get; set; }
    public int IdReceptor { get; set; }
}

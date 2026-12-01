namespace TeAyudo.Models;

public class Conversacion
{
    public int IdUsuario { get; set; }
    public string Nombre { get; set; } = "";
    public string Apellido { get; set; } = "";
    public string FotoPerfil { get; set; } = "";
    public DateTime FechaUltimoMensaje { get; set; }
}

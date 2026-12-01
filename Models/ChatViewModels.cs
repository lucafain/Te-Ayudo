namespace TeAyudo.Models;

public class ConversacionesViewModel
{
    public string RutaFotoNav { get; set; } = "/img/user.svg";
    public bool TieneFotoPropia { get; set; }
    public string EstiloSinResultados { get; set; } = "";
    public List<ConversacionItemViewModel> Conversaciones { get; set; } = new List<ConversacionItemViewModel>();
}

public class ConversacionItemViewModel
{
    public int IdUsuario { get; set; }
    public string Nombre { get; set; } = "";
    public string Foto { get; set; } = "/img/user.svg";
    public string Dia { get; set; } = "";
}

public class ChatDetalleViewModel
{
    public bool TieneFotoPropia { get; set; }
    public string RutaFotoNav { get; set; } = "/img/user.svg";
    public string NombreChat { get; set; } = "";
    public string FotoChat { get; set; } = "/img/user.svg";
    public int IdUsuarioChat { get; set; }
    public List<MensajeItemViewModel> Mensajes { get; set; } = new List<MensajeItemViewModel>();
}

public class MensajeItemViewModel
{
    public string Clase { get; set; } = "";
    public string Fecha { get; set; } = "";
    public string Contenido { get; set; } = "";
}

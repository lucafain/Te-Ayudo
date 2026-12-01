namespace TeAyudo.Models;

public class HomeIndexViewModel
{
    public List<string> Presentacion { get; set; } = new List<string>();
    public List<string> SobreNosotros { get; set; } = new List<string>();
    public List<HomeStepViewModel> Pasos { get; set; } = new List<HomeStepViewModel>();
    public List<HomeValueViewModel> Valores { get; set; } = new List<HomeValueViewModel>();
    public List<ContenidoItem> Preguntas { get; set; } = new List<ContenidoItem>();
}

public class HomeStepViewModel
{
    public string Numero { get; set; } = "";
    public string Titulo { get; set; } = "";
    public string Texto { get; set; } = "";
    public string Icono { get; set; } = "";
}

public class HomeValueViewModel
{
    public string Titulo { get; set; } = "";
    public string Icono { get; set; } = "";
    public string Texto { get; set; } = "";
}

public class NavigationViewModel
{
    public string RutaFoto { get; set; } = "/img/user.svg";
    public bool TieneFoto { get; set; }
}

public class PersonDisplayViewModel
{
    public int IdUsuario { get; set; }
    public string Nombre { get; set; } = "";
    public string Foto { get; set; } = "/img/user.svg";
    public int Posicion { get; set; }
}

public class ExplorarViewModel
{
    public bool EsJoven { get; set; }
    public int CantidadAyudas { get; set; }
    public string NombreUsuario { get; set; } = "Usuario de la comunidad";
    public string FotoUsuario { get; set; } = "/img/user.svg";
    public NavigationViewModel Navegacion { get; set; } = new NavigationViewModel();
    public List<PersonDisplayViewModel> Personas { get; set; } = new List<PersonDisplayViewModel>();
}

public class DetalleAyudaViewModel
{
    public int IdTarea { get; set; }
    public string Titulo { get; set; } = "";
    public string Lugar { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public string Aclaracion { get; set; } = "";
    public string FechaHora { get; set; } = "";
    public string NombreSolicitante { get; set; } = "Adulto mayor";
    public string FotoSolicitante { get; set; } = "/img/user.svg";
    public NavigationViewModel Navegacion { get; set; } = new NavigationViewModel();
}

public class MisAyudasViewModel
{
    public NavigationViewModel Navegacion { get; set; } = new NavigationViewModel();
    public List<MisAyudaItemViewModel> Tareas { get; set; } = new List<MisAyudaItemViewModel>();
}

public class MisAyudaItemViewModel
{
    public Tareas Tarea { get; set; } = new Tareas();
    public int Postulantes { get; set; }
    public bool Finalizada { get; set; }
    public bool TieneJovenAsignado { get; set; }
    public string NombreJovenAsignado { get; set; } = "";
    public string FechaCreacion { get; set; } = "";
    public string FechaOrden { get; set; } = "";
    public string PrecioOrden { get; set; } = "";
    public string TipoAyuda { get; set; } = "activa";
    public bool PuedeModificar { get; set; }
    public bool PuedeVerPostulantes { get; set; }
}

public class ModificarTareaViewModel
{
    public NavigationViewModel Navegacion { get; set; } = new NavigationViewModel();
    public int IdTarea { get; set; }
    public string Titulo { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public string Lugar { get; set; } = "";
    public string Barrio { get; set; } = "";
    public string TipoLugar { get; set; } = "Casa";
    public string Aclaracion { get; set; } = "";
    public string DiaHora { get; set; } = "";
}

public class ActividadViewModel
{
    public int IdUsuario { get; set; }
    public string Titulo { get; set; } = "";
    public string NombreUsuario { get; set; } = "";
    public string FotoUsuario { get; set; } = "/img/user.svg";
    public string Monto { get; set; } = "";
    public string Fecha { get; set; } = "";
}

public class PrincipalViewModel
{
    public string NombreUsuario { get; set; } = "";
    public NavigationViewModel Navegacion { get; set; } = new NavigationViewModel();
    public List<ActividadViewModel> Actividades { get; set; } = new List<ActividadViewModel>();
}

public class RealizarAyudasViewModel
{
    public string NombreJoven { get; set; } = "Joven Voluntario";
    public NavigationViewModel Navegacion { get; set; } = new NavigationViewModel();
    public List<RealizarAyudaItemViewModel> Tareas { get; set; } = new List<RealizarAyudaItemViewModel>();
}

public class RealizarAyudaItemViewModel
{
    public Tareas Tarea { get; set; } = new Tareas();
    public string DistanciaTexto { get; set; } = "";
    public string Estado { get; set; } = "";
    public string ClaseEstado { get; set; } = "";
    public string TipoTarea { get; set; } = "activa";
    public string Lugar { get; set; } = "Ubicación cercana";
    public string FechaCreacion { get; set; } = "";
    public string FechaOrden { get; set; } = "";
    public string PrecioOrden { get; set; } = "";
}

public class SolicitarTareaViewModel
{
    public string Titulo { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public string Lugar { get; set; } = "";
    public string Barrio { get; set; } = "";
    public string Aclaracion { get; set; } = "";
    public string DiaHora { get; set; } = "";
    public string DiaHoraVisible { get; set; } = "";
    public double Monto { get; set; }
}

public class TicketAyudaViewModel
{
    public int IdTarea { get; set; }
    public string IdTicket { get; set; } = "";
    public string TituloTarea { get; set; } = "";
    public string Direccion { get; set; } = "";
    public string Monto { get; set; } = "";
    public string Fecha { get; set; } = "";
    public string HoraInicio { get; set; } = "";
    public string HoraFin { get; set; } = "";
    public string NombreCliente { get; set; } = "";
    public string NombreJoven { get; set; } = "";
    public NavigationViewModel Navegacion { get; set; } = new NavigationViewModel();
    public List<int> Estrellas { get; set; } = new List<int>();
}

public class PostuladosViewModel
{
    public string TituloTarea { get; set; } = "esta ayuda";
    public NavigationViewModel Navegacion { get; set; } = new NavigationViewModel();
    public List<PersonDisplayViewModel> Postulados { get; set; } = new List<PersonDisplayViewModel>();
}

public class PostulantesTareaViewModel
{
    public int IdTarea { get; set; }
    public bool TieneTarea { get; set; }
    public string TituloTarea { get; set; } = "esta ayuda";
    public string Descripcion { get; set; } = "";
    public string Precio { get; set; } = "";
    public string Lugar { get; set; } = "";
    public string Barrio { get; set; } = "";
    public bool TieneLugar { get; set; }
    public bool TieneBarrio { get; set; }
    public NavigationViewModel Navegacion { get; set; } = new NavigationViewModel();
    public List<PersonDisplayViewModel> Postulantes { get; set; } = new List<PersonDisplayViewModel>();
}

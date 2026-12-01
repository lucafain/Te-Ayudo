using System.Diagnostics;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TeAyudo.Models;

namespace TeAyudo.Controllers;

public class HomeController : Controller
{
    private IWebHostEnvironment _environment;

    public HomeController(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        string action = Convert.ToString(context.RouteData.Values["action"]) ?? "";
        switch (action)
        {
            case "Index": ViewData["Title"] = "Inicio"; break;
            case "Login": ViewData["Title"] = "Login"; break;
            case "SolicitarTarea": ViewData["Title"] = "Solicitar Ayuda"; break;
            case "Trabajar": ViewData["Title"] = "Trabajá con nosotros"; break;
            case "RegistroJoven": ViewData["Title"] = "Trabajá con nosotros"; break;
            case "RegistroMayor": ViewData["Title"] = "Registrarse"; break;
            case "OlvideContrasena": ViewData["Title"] = "Olvidé mi contraseña"; break;
            case "Perfil": ViewData["Title"] = "Perfil"; break;
            case "PrincipalJoven": ViewData["Title"] = "Inicio Joven"; break;
            case "PrincipalAdulto": ViewData["Title"] = "Inicio Adulto"; break;
            case "Explorar": ViewData["Title"] = "Explorá"; break;
            case "RealizarAyudas": ViewData["Title"] = "Ayudas Para Realizar"; break;
            case "DetalleAyuda": ViewData["Title"] = "Detalle de la ayuda"; break;
            case "Postulados": ViewData["Title"] = "Postulados"; break;
            case "MisAyudas": ViewData["Title"] = "Ayudas pedidas"; break;
            case "TicketAyuda": ViewData["Title"] = "Ticket de Ayuda realizada"; break;
            case "ModificarTarea": ViewData["Title"] = "Modificar ayuda"; break;
            case "PostulantesTarea": ViewData["Title"] = "Postulantes"; break;
            case "Privacy": ViewData["Title"] = "Políticas de privacidad"; break;
            case "Error": ViewData["Title"] = "Error"; break;
        }
        base.OnActionExecuting(context);
    }

    public IActionResult Index()
    {
        Dictionary<string, string> textosHome = new Dictionary<string, string>();
        textosHome.Add("Titulo", "Dónde encontrás lo que buscás");
        textosHome.Add("AyudaTitulo", "Recibí la ayuda que buscás");
        textosHome.Add("AyudaTexto", "Seleccionamos a quienes pueden acompañarte.");
        textosHome.Add("TrabajoTitulo", "¿Sos joven y querés ganar experiencia laboral?");
        textosHome.Add("TrabajoTexto", "Formá parte de las historias de Te Ayudo.");

        if (textosHome.ContainsKey("Titulo"))
        {
            ViewBag.Titulo = textosHome["Titulo"];
        }
        if (textosHome.ContainsKey("AyudaTitulo"))
        {
            ViewBag.AyudaTitulo = textosHome["AyudaTitulo"];
        }
        if (textosHome.ContainsKey("AyudaTexto"))
        {
            ViewBag.AyudaTexto = textosHome["AyudaTexto"];
        }
        if (textosHome.ContainsKey("TrabajoTitulo"))
        {
            ViewBag.TrabajoTitulo = textosHome["TrabajoTitulo"];
        }
        if (textosHome.ContainsKey("TrabajoTexto"))
        {
            ViewBag.TrabajoTexto = textosHome["TrabajoTexto"];
        }

        string[] arrayPresentacion = new string[2];
        arrayPresentacion[0] = "Jóvenes brindan ayuda a adultos que lo requieran a cambio de inclusión laboral";
        arrayPresentacion[1] = "Adultos reciben asistencia a cambio de montos accesibles";

        List<string> listaPresentacion = new List<string>();
        foreach (string item in arrayPresentacion)
        {
            listaPresentacion.Add(item);
        }
        ViewBag.Presentacion = listaPresentacion;

        List<string> listaSobreNosotros = new List<string>();
        listaSobreNosotros.Add("En Te Ayudo creemos que ayudarnos entre generaciones puede cambiar la forma en la que vivimos.");
        listaSobreNosotros.Add("Creamos un espacio que conecta a jóvenes universitarios con adultos para que puedan ayudarse en tareas cotidianas.");
        listaSobreNosotros.Add("Los jóvenes tienen la posibilidad de ganar experiencia y aprender, mientras que los adultos encuentran una forma sencilla y segura de recibir la ayuda que necesitan.");
        listaSobreNosotros.Add("Buscamos acompañar a quien lo necesita y a quien puede ayudar, con el cuidado que las personas de nuestra comunidad merecen.");
        ViewBag.SobreNosotros = listaSobreNosotros;

        List<ContenidoItem> listaPasos = new List<ContenidoItem>();
        listaPasos.Add(new ContenidoItem("Publicá", "Publicás la ayuda que precisás y elegís un momento.", "Publica.png"));
        listaPasos.Add(new ContenidoItem("Encontrá", "Buscás a alguien que pueda ayudarte.", "Encontra.png"));
        listaPasos.Add(new ContenidoItem("Conectate", "Coordinás los detalles entre ambas partes.", "Conectate.png"));
        ViewBag.Pasos = listaPasos;

        List<ContenidoItem> listaValores = new List<ContenidoItem>();
        listaValores.Add(new ContenidoItem("Seguridad", "Tu tranquilidad es nuestra prioridad. Promovemos el respeto y el cuidado entre las personas de nuestra comunidad.", "Seguridad.png"));
        listaValores.Add(new ContenidoItem("Confianza", "Creemos en la confianza entre las personas. Cada encuentro es una oportunidad para conocerse y construir una buena relación.", "Confianza.png"));
        listaValores.Add(new ContenidoItem("Comunicación", "Todo es más fácil cuando nos entendemos. Conversá para coordinar la ayuda, acordar los detalles y resolver cualquier duda.", "Comunicacion.png"));
        ViewBag.Valores = listaValores;

        List<ContenidoItem> listaPreguntas = new List<ContenidoItem>();
        listaPreguntas.Add(new ContenidoItem("¿Qué es Te Ayudo?", "Un espacio que conecta a jóvenes con adultos que necesitan ayuda con tareas cotidianas."));
        listaPreguntas.Add(new ContenidoItem("¿Cómo solicito ayuda?", "Desde Solicitar ayuda podés acceder al formulario de solicitud o al registro para adultos mayores."));
        listaPreguntas.Add(new ContenidoItem("¿Cómo puedo sumarme?", "Desde Trabajá con nosotros podés acceder al registro para jóvenes."));
        ViewBag.Preguntas = listaPreguntas;

        HomeIndexViewModel model = new HomeIndexViewModel
        {
            Presentacion = listaPresentacion,
            SobreNosotros = listaSobreNosotros,
            Pasos = new List<HomeStepViewModel>(),
            Valores = new List<HomeValueViewModel>(),
            Preguntas = listaPreguntas
        };
        for (int i = 0; i < listaPasos.Count; i++)
        {
            ContenidoItem paso = listaPasos[i];
            model.Pasos.Add(new HomeStepViewModel
            {
                Numero = (i + 1).ToString(),
                Titulo = paso.Titulo,
                Texto = paso.Texto,
                Icono = Url.Content("~/img/" + paso.Icono)
            });
        }
        foreach (ContenidoItem valor in listaValores)
        {
            model.Valores.Add(new HomeValueViewModel
            {
                Titulo = valor.Titulo,
                Icono = Url.Content("~/img/" + valor.Icono),
                Texto = valor.Texto
            });
        }

        return View(model);
    }

    public IActionResult Ingresar()
    {
        return RedirectToAction("Login", "Home");
    }

    public IActionResult Login(string mensaje = "")
    {
        if (mensaje != "")
        {
            ViewBag.SuccessMessage = mensaje;
        }
        return View();
    }

    [HttpPost]
    public IActionResult Login(string Email = "", string Contrasena = "")
    {
        if (Email == null || Email.Length == 0)
        {
            ViewBag.ErrorMessage = "Debe completar el email.";
            return View("Login");
        }

        if (Email.IndexOf("@") == -1)
        {
            ViewBag.ErrorMessage = "El email ingresado no es válido.";
            return View("Login");
        }

        if (Contrasena == null || Contrasena.Length == 0)
        {
            ViewBag.ErrorMessage = "Debe completar la contraseña.";
            return View("Login");
        }

        string emailLimpio = Email.Replace(" ", "").ToLower();
        Usuarios usuario = BD.ObtenerUsuarioPorCredenciales(emailLimpio, Contrasena);

        if (usuario == null)
        {
            ViewBag.ErrorMessage = "Email o contraseña incorrectos.";
            return View("Login");
        }

        HttpContext.Session.SetString("EmailLogueado", usuario.Email);
        HttpContext.Session.SetInt32("IdUsuarioLogueado", usuario.IdUsuario);
        return RedirectToAction("Perfil", "Home");
    }

    [HttpGet]
    public IActionResult SolicitarTarea(int idTarea = 0)
    {
        Usuarios usuario = ObtenerUsuarioSesion();
        if (usuario == null)
        {
            return RedirectToAction("Login", "Home");
        }
        if (usuario.esJoven)
        {
            return RedirectToAction("PrincipalJoven", "Home");
        }

        SolicitarTareaViewModel model = CrearSolicitudViewModel(usuario, null);
        if (idTarea > 0)
        {
            try
            {
                Tareas tarea = BD.ObtenerTareaPorId(idTarea);
                if (tarea != null && tarea.IdUsuarioSolicitante == usuario.IdUsuario)
                {
                    model = CrearSolicitudViewModel(usuario, tarea);
                }
            }
            catch
            {
                ViewBag.TareaRepetir = null;
                ViewBag.ErrorMessage = "No se pudo cargar la tarea cancelada. Podés completar una solicitud nueva.";
            }
        }
        return View(model);
    }

    [HttpPost]
    public IActionResult SolicitarTarea(string Titulo = "", string Descripcion = "", string Lugar = "", string Barrio = "", string DiaHora = "", string Aclaracion = "", string TipoLugar = "Domicilio", double Monto = 0)
    {
        Usuarios usuarioActual = ObtenerUsuarioSesion();
        if (usuarioActual == null)
        {
            return RedirectToAction("Login", "Home");
        }
        if (usuarioActual.esJoven)
        {
            return RedirectToAction("PrincipalJoven", "Home");
        }

        SolicitarTareaViewModel model = CrearSolicitudViewModel(usuarioActual, null);

        if (Titulo == null) Titulo = "";
        if (Descripcion == null) Descripcion = "";
        if (Lugar == null) Lugar = "";
        if (Barrio == null) Barrio = "";
        if (DiaHora == null) DiaHora = "";
        if (Aclaracion == null) Aclaracion = "";
        if (TipoLugar == null || TipoLugar == "") TipoLugar = "Domicilio";

        if (Titulo == "" || Descripcion == "" || Lugar == "" || DiaHora == "")
        {
            ViewBag.ErrorMessage = "Por favor complete el nombre de la ayuda, la descripción, el lugar y la fecha/hora.";
            return View(model);
        }

        if (Titulo.Length > 50) Titulo = Titulo.Substring(0, 50);
        if (Descripcion.Length > 500) Descripcion = Descripcion.Substring(0, 500);
        if (Lugar.Length > 50) Lugar = Lugar.Substring(0, 50);
        if (Barrio.Length > 50) Barrio = Barrio.Substring(0, 50);
        if (TipoLugar.Length > 50) TipoLugar = TipoLugar.Substring(0, 50);

        DateTime fechaTarea = DateTime.Now;
        TimeSpan horaTarea = new TimeSpan(10, 0, 0);

        if (DateTime.TryParse(DiaHora, out DateTime fechaHoraCompleta))
        {
            fechaTarea = fechaHoraCompleta.Date;
            horaTarea = fechaHoraCompleta.TimeOfDay;
        }

        string textoFechaHora = fechaTarea.ToString("dd/MM/yyyy") + " " + horaTarea.ToString(@"hh\:mm");
        string aclaracionFinal = "";
        if (Aclaracion == "")
        {
            aclaracionFinal = "Día y hora: " + textoFechaHora;
        }
        else
        {
            aclaracionFinal = Aclaracion + " (Día y hora: " + textoFechaHora + ")";
        }

        Tareas nuevaTarea = new Tareas();
        nuevaTarea.Titulo = Titulo;
        nuevaTarea.Descripcion = Descripcion;
        nuevaTarea.Estado = true;
        nuevaTarea.FechaCreacion = DateTime.Now;
        nuevaTarea.Lugar = Lugar;
        nuevaTarea.Barrio = Barrio;
        nuevaTarea.DiaTarea = fechaTarea;
        nuevaTarea.HoraTarea = horaTarea;
        nuevaTarea.Aclaracion = aclaracionFinal;
        nuevaTarea.Monto = Monto;
        nuevaTarea.TipoLugar = TipoLugar;
        nuevaTarea.IdUsuarioSolicitante = usuarioActual.IdUsuario;

        bool resultado = BD.GuardarTarea(nuevaTarea);
        if (!resultado)
        {
            ViewBag.ErrorMessage = "No se pudo guardar la tarea.";
            return View(model);
        }

        return RedirectToAction("MisAyudas", "Home", new { mensaje = "¡Tu solicitud de ayuda (" + Titulo + ") ha sido publicada!" });
    }

    public IActionResult Trabajar()
    {
        return View();
    }

    public IActionResult RegistroJoven()
    {
        ViewBag.Title = "Registro para jóvenes";
        return View("Trabajar");
    }

    public IActionResult RegistroMayor()
    {
        ViewBag.Title = "Registro para solicitar ayuda";
        return View("Registro");
    }

    [HttpPost]
    public IActionResult GuardarRegistroMayor(string Nombre = "", string Apellido = "", string Email = "", string Provincia = "", string Calle = "", int Direccion = 0, string CodigoPostal = "", string Telefono = "", string Contrasena = "", IFormFile FotoPerfil = null, bool AceptaTerminos = true)
    {
        if (Nombre == null) Nombre = "";
        if (Apellido == null) Apellido = "";
        if (Email == null) Email = "";
        if (Provincia == null) Provincia = "";
        if (Calle == null) Calle = "";
        if (CodigoPostal == null) CodigoPostal = "";
        if (Telefono == null) Telefono = "";
        if (Contrasena == null) Contrasena = "";

        if (Nombre == "" || Email == "" || Contrasena == "")
        {
            ViewBag.ErrorMessage = "Por favor complete los campos obligatorios (*).";
            return View("Registro");
        }

        if (Email.IndexOf("@") == -1)
        {
            ViewBag.ErrorMessage = "El correo electrónico no es válido.";
            return View("Registro");
        }

        if (Contrasena.Length < 4)
        {
            ViewBag.ErrorMessage = "La contraseña debe tener al menos 4 caracteres.";
            return View("Registro");
        }

        string codigoPostalFinal = CodigoPostal;
        if (codigoPostalFinal == "")
        {
            codigoPostalFinal = Telefono;
        }
        if (codigoPostalFinal.Length > 8)
        {
            codigoPostalFinal = codigoPostalFinal.Substring(0, 8);
        }

        string rutaFoto = GuardarArchivo(FotoPerfil, "uploads/perfiles");
        if (rutaFoto == "")
        {
            rutaFoto = "/img/user.svg";
        }

        Usuarios user = new Usuarios();
        user.Nombre = Nombre;
        user.Apellido = Apellido;
        user.Email = Email.Replace(" ", "").ToLower();
        user.Provincia = Provincia;
        user.Calle = Calle;
        user.Direccion = Direccion;
        user.CodigoPostal = codigoPostalFinal;
        user.FechaRegistro = DateTime.Now;
        user.esJoven = false;
        user.Contrasena = Contrasena;
        user.AceptaTerminos = AceptaTerminos;
        user.FotoPerfil = rutaFoto;

        bool resultado = BD.GuardarUsuario(user);
        if (resultado)
        {
            Usuarios usuarioGuardado = BD.ObtenerUsuarioPorEmail(user.Email);
            if (usuarioGuardado != null)
            {
                HttpContext.Session.SetString("EmailLogueado", usuarioGuardado.Email);
                HttpContext.Session.SetInt32("IdUsuarioLogueado", usuarioGuardado.IdUsuario);
            }
            return RedirectToAction("Perfil", "Home");
        }

        ViewBag.ErrorMessage = "El email ya existe o no se pudo guardar el registro.";
        return View("Registro");
    }

    [HttpPost]
    public IActionResult GuardarRegistroJoven(string Nombre = "", string Apellido = "", string Email = "", string Provincia = "", string Calle = "", int Direccion = 0, string CodigoPostal = "", string Contrasena = "", IFormFile FotoPerfil = null, bool AceptaTerminos = false)
    {
        if (Nombre == null) Nombre = "";
        if (Apellido == null) Apellido = "";
        if (Email == null) Email = "";
        if (Provincia == null) Provincia = "";
        if (Calle == null) Calle = "";
        if (CodigoPostal == null) CodigoPostal = "";
        if (Contrasena == null) Contrasena = "";

        if (Nombre == "" || Apellido == "" || Email == "" || Contrasena == "")
        {
            ViewBag.ErrorMessage = "Debe completar los datos obligatorios del registro.";
            return View("Trabajar");
        }

        if (Email.IndexOf("@") == -1)
        {
            ViewBag.ErrorMessage = "Debe ingresar un correo electrónico válido.";
            return View("Trabajar");
        }

        if (Contrasena.Length < 4)
        {
            ViewBag.ErrorMessage = "Debe ingresar una contraseña de al menos 4 caracteres.";
            return View("Trabajar");
        }

        if (!AceptaTerminos)
        {
            ViewBag.ErrorMessage = "Debe aceptar los términos y condiciones.";
            return View("Trabajar");
        }

        string rutaFoto = GuardarArchivo(FotoPerfil, "uploads/perfiles");
        if (rutaFoto == "")
        {
            rutaFoto = "/img/user.svg";
        }

        Usuarios user = new Usuarios();
        user.Nombre = Nombre;
        user.Apellido = Apellido;
        user.Email = Email.Replace(" ", "").ToLower();
        user.Provincia = Provincia;
        user.Calle = Calle;
        user.Direccion = Direccion;
        user.CodigoPostal = CodigoPostal;
        user.FechaRegistro = DateTime.Now;
        user.esJoven = true;
        user.Contrasena = Contrasena;
        user.AceptaTerminos = AceptaTerminos;
        user.FotoPerfil = rutaFoto;

        bool resultado = BD.GuardarUsuario(user);
        if (resultado)
        {
            Usuarios usuarioGuardado = BD.ObtenerUsuarioPorEmail(user.Email);
            if (usuarioGuardado != null)
            {
                HttpContext.Session.SetString("EmailLogueado", usuarioGuardado.Email);
                HttpContext.Session.SetInt32("IdUsuarioLogueado", usuarioGuardado.IdUsuario);
            }
            return RedirectToAction("Perfil", "Home");
        }

        ViewBag.ErrorMessage = "El email ya existe. Por favor, elegí otro.";
        return View("Trabajar");
    }

    public IActionResult OlvideContrasena()
    {
        return View("olvideContraseña");
    }

    [HttpPost]
    public IActionResult OlvideContrasena(string Email = "")
    {
        if (Email == null || Email == "" || Email.IndexOf("@") == -1)
        {
            ViewBag.ErrorMessage = "Debe ingresar un email válido.";
            return View("olvideContraseña");
        }

        string emailLimpio = Email.Replace(" ", "").ToLower();
        Usuarios usuario = BD.ObtenerUsuarioPorEmail(emailLimpio);

        if (usuario == null)
        {
            ViewBag.ErrorMessage = "No existe un usuario con ese email.";
            return View("olvideContraseña");
        }

        ViewBag.Contrasena = usuario.Contrasena;
        ViewData["Title"] = "Tu contraseña";
        return View("MostrarContraseña");
    }

    public IActionResult Perfil(string mensaje = "")
    {
        Usuarios usuario = ObtenerUsuarioSesion();
        if (usuario == null)
        {
            return RedirectToAction("Login", "Home");
        }

        if (mensaje != "")
        {
            ViewBag.SuccessMessage = mensaje;
        }
        ViewBag.Nombre = usuario.Nombre;
        ViewBag.Apellido = usuario.Apellido;
        ViewBag.Email = usuario.Email;
        ViewBag.Provincia = usuario.Provincia;
        ViewBag.Calle = usuario.Calle;
        ViewBag.Direccion = usuario.Direccion;
        ViewBag.CodigoPostal = usuario.CodigoPostal;
        ViewBag.EsJoven = usuario.esJoven;
        if (usuario.esJoven)
        {
            ViewBag.TipoUsuario = "Joven";
        }
        else
        {
            ViewBag.TipoUsuario = "Adulto mayor";
        }
        ViewBag.FotoPerfil = RutaFoto(usuario.FotoPerfil);

        return View("perfil");
    }

    [HttpPost]
    public IActionResult ActualizarFotoPerfil(IFormFile FotoPerfil = null)
    {
        Usuarios usuario = ObtenerUsuarioSesion();
        if (usuario == null)
        {
            return RedirectToAction("Login", "Home");
        }

        string rutaNueva = GuardarArchivo(FotoPerfil, "uploads/perfiles");
        if (rutaNueva != "")
        {
            BD.ActualizarFotoPerfil(usuario.IdUsuario, rutaNueva);
            return RedirectToAction("Perfil", "Home", new { mensaje = "¡Foto de perfil actualizada y guardada exitosamente!" });
        }

        return RedirectToAction("Perfil", "Home");
    }

    public IActionResult PrincipalJoven()
    {
        Usuarios joven = ObtenerUsuarioSesion();
        if (joven == null)
        {
            return RedirectToAction("Login", "Home");
        }
        if (!joven.esJoven)
        {
            return RedirectToAction("PrincipalAdulto", "Home");
        }

        List<TareaConUsuario> tareasRealizadas = BD.ObtenerTareasRealizadasConSolicitante(joven.IdUsuario);

        PrincipalViewModel model = new PrincipalViewModel
        {
            NombreUsuario = NombreUsuario(joven, "Usuario"),
            Navegacion = CrearNavegacion(joven.FotoPerfil)
        };
        foreach (TareaConUsuario tareaConUsuario in tareasRealizadas)
        {
            Tareas tarea = tareaConUsuario.Tarea;
            Usuarios solicitante = tareaConUsuario.Usuario;
            DateTime fecha = tarea.FechaCreacion;
            if (tarea.DiaTarea.Year > 1)
            {
                fecha = tarea.DiaTarea;
            }
            model.Actividades.Add(new ActividadViewModel
            {
                IdUsuario = tarea.IdUsuarioSolicitante,
                Titulo = tarea.Titulo,
                NombreUsuario = NombreUsuario(solicitante, "Adulto mayor"),
                FotoUsuario = FotoPersona(solicitante),
                Monto = tarea.Monto.ToString(),
                Fecha = fecha.ToString("d/M/yy")
            });
        }

        return View("PrincipalJoven", model);
    }

    public IActionResult PrincipalAdulto()
    {
        Usuarios adulto = ObtenerUsuarioSesion();
        if (adulto == null)
        {
            return RedirectToAction("Login", "Home");
        }
        if (adulto.esJoven)
        {
            return RedirectToAction("PrincipalJoven", "Home");
        }

        List<Tareas> misTareas = BD.ObtenerTareasPorSolicitante(adulto.IdUsuario);
        List<TareaConUsuario> tareasConJoven = BD.ObtenerTareasConJovenAsignado(adulto.IdUsuario);

        ViewBag.Jovenes = BD.ObtenerJovenesDisponibles();
        ViewBag.MisTareas = misTareas;
        ViewBag.PersonasQueAyudaron = BD.ObtenerPersonasQueAyudaron(adulto.IdUsuario);

        PrincipalViewModel model = new PrincipalViewModel
        {
            NombreUsuario = NombreUsuario(adulto, "Adulto"),
            Navegacion = CrearNavegacion(adulto.FotoPerfil)
        };
        foreach (TareaConUsuario tareaConUsuario in tareasConJoven)
        {
            Tareas tarea = tareaConUsuario.Tarea;
            Usuarios joven = tareaConUsuario.Usuario;
            DateTime fecha = tarea.FechaCreacion;
            if (tarea.DiaTarea.Year > 1)
            {
                fecha = tarea.DiaTarea;
            }
            model.Actividades.Add(new ActividadViewModel
            {
                IdUsuario = joven == null ? 0 : joven.IdUsuario,
                Titulo = tarea.Titulo,
                NombreUsuario = NombreUsuario(joven, "Joven voluntario"),
                FotoUsuario = FotoPersona(joven),
                Monto = tarea.Monto.ToString(),
                Fecha = fecha.ToString("d/M/yy")
            });
        }

        return View("PrincipalAdulto", model);
    }

    public IActionResult Explorar()
    {
        Usuarios usuario = ObtenerUsuarioSesion();
        if (usuario == null)
        {
            return RedirectToAction("Login", "Home");
        }

        ExplorarViewModel model = new ExplorarViewModel
        {
            EsJoven = usuario.esJoven,
            NombreUsuario = NombreUsuario(usuario, "Usuario de la comunidad"),
            FotoUsuario = FotoPersona(usuario),
            Navegacion = CrearNavegacion(usuario.FotoPerfil)
        };
        List<Usuarios> personas;
        if (usuario.esJoven)
        {
            personas = BD.ObtenerUltimosAyudados(usuario.IdUsuario);
            model.CantidadAyudas = BD.ContarAyudasRealizadas(usuario.IdUsuario);
            ViewBag.TareasDisponibles = BD.ObtenerTareasDisponibles();
        }
        else
        {
            personas = BD.ObtenerPersonasQueAyudaron(usuario.IdUsuario);
            List<Tareas> misTareas = BD.ObtenerTareasPorSolicitante(usuario.IdUsuario);
            model.CantidadAyudas = misTareas.Count;
            ViewBag.TareasDisponibles = misTareas;
        }

        int posicion = 1;
        if (personas != null)
        {
            foreach (Usuarios persona in personas)
            {
                model.Personas.Add(new PersonDisplayViewModel
                {
                    IdUsuario = persona.IdUsuario,
                    Nombre = NombreUsuario(persona, "Usuario de la comunidad"),
                    Foto = FotoPersona(persona),
                    Posicion = posicion
                });
                posicion++;
            }
        }

        return View("Explorar", model);
    }

    public IActionResult RealizarAyudas(string mensaje = "")
    {
        Usuarios joven = ObtenerUsuarioSesion();
        if (joven == null)
        {
            return RedirectToAction("Login", "Home");
        }
        if (!joven.esJoven)
        {
            return RedirectToAction("PrincipalAdulto", "Home");
        }

        List<Tareas> listaOriginal = BD.ObtenerTareasPendientes(joven.IdUsuario, joven.Barrio);
        Dictionary<int, int> distanciasTareas = new Dictionary<int, int>();

        foreach (Tareas t in listaOriginal)
        {
            distanciasTareas.Add(t.IdTarea, t.DistanciaKm);
        }

        if (mensaje != "")
        {
            ViewBag.SuccessMessage = mensaje;
        }
        Dictionary<int, string> estadosPostulacion = BD.ObtenerEstadosPostulacionesJoven(joven.IdUsuario);
        RealizarAyudasViewModel model = new RealizarAyudasViewModel
        {
            NombreJoven = NombreUsuario(joven, "Joven Voluntario"),
            Navegacion = CrearNavegacion(joven.FotoPerfil)
        };
        foreach (Tareas tarea in listaOriginal)
        {
            int distancia = distanciasTareas.ContainsKey(tarea.IdTarea)
                ? distanciasTareas[tarea.IdTarea]
                : 2;
            string estado = estadosPostulacion != null && estadosPostulacion.ContainsKey(tarea.IdTarea)
                ? estadosPostulacion[tarea.IdTarea]
                : "";
            string claseEstado = "";
            if (estado == "Aceptada") claseEstado = "is-aceptada";
            else if (estado == "Rechazada") claseEstado = "is-rechazada";
            else if (estado == "Finalizada") claseEstado = "is-finalizada";

            string tipoTarea = "activa";
            if (estado == "Rechazada") tipoTarea = "cancelada";
            else if (estado == "Finalizada") tipoTarea = "finalizada";

            string fechaCreacion = "";
            string fechaOrden = "";
            if (tarea.FechaCreacion.Year > 1)
            {
                fechaCreacion = tarea.FechaCreacion.ToString("dd/MM/yyyy");
                fechaOrden = tarea.FechaCreacion.ToString("yyyyMMddHHmmssfff");
            }
            model.Tareas.Add(new RealizarAyudaItemViewModel
            {
                Tarea = tarea,
                DistanciaTexto = distancia.ToString() + "km",
                Estado = estado,
                ClaseEstado = claseEstado,
                TipoTarea = tipoTarea,
                Lugar = LugarTarea(tarea),
                FechaCreacion = fechaCreacion,
                FechaOrden = fechaOrden,
                PrecioOrden = tarea.Monto.ToString(CultureInfo.InvariantCulture)
            });
        }
        return View("RealizarAyudas", model);
    }

    public IActionResult DetalleAyuda(int idTarea)
    {
        Usuarios joven = ObtenerUsuarioSesion();
        if (joven == null)
        {
            return RedirectToAction("Login", "Home");
        }
        if (!joven.esJoven)
        {
            return RedirectToAction("PrincipalAdulto", "Home");
        }

        Tareas tarea = BD.ObtenerTareaPorId(idTarea);
        if (tarea == null)
        {
            return RedirectToAction("RealizarAyudas", "Home");
        }

        Usuarios solicitante = BD.ObtenerUsuarioPorId(tarea.IdUsuarioSolicitante);
        DateTime fecha = DateTime.Now;
        if (tarea.DiaTarea.Year > 1) fecha = tarea.DiaTarea;
        else if (tarea.FechaCreacion.Year > 1) fecha = tarea.FechaCreacion;
        return View("DetalleAyuda", new DetalleAyudaViewModel
        {
            IdTarea = tarea.IdTarea,
            Titulo = tarea.Titulo,
            Lugar = tarea.Lugar,
            Descripcion = tarea.Descripcion,
            Aclaracion = tarea.Aclaracion ?? "",
            FechaHora = fecha.ToString("dd/MM/yyyy") + " " + tarea.HoraTarea.ToString(@"hh\:mm"),
            NombreSolicitante = NombreUsuario(solicitante, "Adulto mayor"),
            FotoSolicitante = FotoPersona(solicitante),
            Navegacion = CrearNavegacion(joven.FotoPerfil)
        });
    }

    [HttpGet]
    public IActionResult ObtenerDetalleTareaJson(int idTarea)
    {
        if (ObtenerUsuarioSesion() == null)
        {
            return Json(null);
        }

        Tareas tarea = BD.ObtenerTareaPorId(idTarea);
        if (tarea == null)
        {
            return Json(null);
        }

        Usuarios solicitante = BD.ObtenerUsuarioPorId(tarea.IdUsuarioSolicitante);
        DateTime fechaMostrar = tarea.FechaCreacion;
        if (tarea.DiaTarea.Year > 1)
        {
            fechaMostrar = tarea.DiaTarea;
        }

        string nombreSolicitante = "Adulto mayor";
        string fotoSolicitante = "/img/user.svg";
        if (solicitante != null)
        {
            nombreSolicitante = solicitante.Nombre + " " + solicitante.Apellido;
            if (nombreSolicitante.Replace(" ", "") == "")
            {
                nombreSolicitante = solicitante.Email;
            }
            if (solicitante.FotoPerfil != null && solicitante.FotoPerfil != "")
            {
                fotoSolicitante = solicitante.FotoPerfil;
            }
        }

        string[] diasSemana = new string[7];
        diasSemana[0] = "Domingo";
        diasSemana[1] = "Lunes";
        diasSemana[2] = "Martes";
        diasSemana[3] = "Miércoles";
        diasSemana[4] = "Jueves";
        diasSemana[5] = "Viernes";
        diasSemana[6] = "Sábado";

        string nombreDia = diasSemana[(int)fechaMostrar.DayOfWeek];
        string fechaDiaTexto = nombreDia + " " + fechaMostrar.ToString("dd/MM");

        string aclaracionBruta = "";
        if (tarea.Aclaracion != null)
        {
            aclaracionBruta = tarea.Aclaracion;
        }
        string aclaracionLimpia = aclaracionBruta;
        int idxParentesis = aclaracionBruta.IndexOf(" (Día y hora: ");
        if (idxParentesis >= 0)
        {
            aclaracionLimpia = aclaracionBruta.Substring(0, idxParentesis);
        }
        else if (aclaracionBruta.IndexOf("Día y hora: ") == 0)
        {
            aclaracionLimpia = "";
        }

        string montoTexto = "5000";
        if (tarea.Monto > 0)
        {
            montoTexto = tarea.Monto.ToString("0");
        }

        string horaTexto = fechaMostrar.ToString("HH:mm");
        if (tarea.HoraTarea.TotalMinutes > 0)
        {
            horaTexto = tarea.HoraTarea.ToString(@"hh\:mm");
        }

        string barrioTexto = "";
        if (tarea.Barrio != null)
        {
            barrioTexto = tarea.Barrio;
        }

        return Json(new
        {
            idTarea = tarea.IdTarea,
            titulo = tarea.Titulo,
            descripcion = tarea.Descripcion,
            lugar = tarea.Lugar,
            barrio = barrioTexto,
            monto = montoTexto,
            fecha = fechaMostrar.ToString("dd/MM/yyyy"),
            fechaDia = fechaDiaTexto,
            hora = horaTexto,
            aclaracion = aclaracionLimpia,
            nombreSolicitante = nombreSolicitante,
            fotoSolicitante = fotoSolicitante
        });
    }

    [HttpPost]
    public IActionResult EliminarTareaRechazada(int idTarea)
    {
        Usuarios joven = ObtenerUsuarioSesion();
        if (joven == null || !joven.esJoven)
        {
            return Json(new { ok = false });
        }

        bool ok = BD.RechazarTarea(idTarea, joven.IdUsuario);
        return Json(new { ok = ok });
    }

    [HttpPost]
    public IActionResult FinalizarTareaAceptada(int idTarea)
    {
        Usuarios joven = ObtenerUsuarioSesion();
        if (joven == null || !joven.esJoven)
        {
            return Json(new { ok = false });
        }

        bool ok = BD.FinalizarTareaAceptada(idTarea, joven.IdUsuario);
        return Json(new { ok = ok });
    }

    [HttpPost]
    public IActionResult Postularse(int idTarea)
    {
        Usuarios joven = ObtenerUsuarioSesion();
        if (joven == null)
        {
            return RedirectToAction("Login", "Home");
        }
        if (!joven.esJoven)
        {
            return RedirectToAction("PrincipalAdulto", "Home");
        }

        Postulaciones nuevaPostulacion = new Postulaciones(joven.IdUsuario, idTarea, "Pendiente", 0, true);
        BD.GuardarPostulacion(nuevaPostulacion);

        return RedirectToAction("Postulados", "Home", new { idTarea = idTarea });
    }

    [HttpPost]
    public IActionResult PostularseJson(int idTarea)
    {
        Usuarios joven = ObtenerUsuarioSesion();
        if (joven == null || !joven.esJoven)
        {
            return Json(null);
        }

        Postulaciones nuevaPostulacion = new Postulaciones(joven.IdUsuario, idTarea, "Pendiente", 0, true);
        BD.GuardarPostulacion(nuevaPostulacion);

        Tareas tarea = BD.ObtenerTareaPorId(idTarea);
        List<Usuarios> postulados = BD.ObtenerPostuladosPorTarea(idTarea);

        string titulo = "esta ayuda";
        if (tarea != null)
        {
            titulo = tarea.Titulo;
        }

        return Json(new
        {
            tituloTarea = titulo,
            postulados = postulados
        });
    }

    public IActionResult Postulados(int idTarea)
    {
        Usuarios joven = ObtenerUsuarioSesion();
        if (joven == null)
        {
            return RedirectToAction("Login", "Home");
        }
        if (!joven.esJoven)
        {
            return RedirectToAction("PrincipalAdulto", "Home");
        }

        Tareas tarea = BD.ObtenerTareaPorId(idTarea);
        List<Usuarios> postulados = BD.ObtenerPostuladosPorTarea(idTarea);
        PostuladosViewModel model = new PostuladosViewModel
        {
            TituloTarea = tarea != null && tarea.Titulo != null && tarea.Titulo != ""
                ? tarea.Titulo
                : "esta ayuda",
            Navegacion = CrearNavegacion(joven.FotoPerfil)
        };
        if (postulados != null)
        {
            foreach (Usuarios persona in postulados)
            {
                model.Postulados.Add(new PersonDisplayViewModel
                {
                    IdUsuario = persona.IdUsuario,
                    Nombre = NombreUsuario(persona, ""),
                    Foto = FotoPersona(persona)
                });
            }
        }
        return View("Postulados", model);
    }

    [HttpPost]
    public IActionResult AceptarTarea(int idTarea)
    {
        Usuarios joven = ObtenerUsuarioSesion();
        if (joven == null)
        {
            return RedirectToAction("Login", "Home");
        }
        if (!joven.esJoven)
        {
            return RedirectToAction("PrincipalAdulto", "Home");
        }

        BD.AceptarTarea(idTarea);
        return RedirectToAction("RealizarAyudas", "Home", new { mensaje = "¡Aceptaste la ayuda correctamente!" });
    }

    [HttpPost]
    public IActionResult RechazarTarea(int idTarea)
    {
        Usuarios joven = ObtenerUsuarioSesion();
        if (joven == null || !joven.esJoven)
        {
            return Json(new { ok = false });
        }

        bool ok = BD.RechazarTarea(idTarea, joven.IdUsuario);
        return Json(new { ok = ok });
    }

    public IActionResult MisAyudas(string mensaje = "")
    {
        Usuarios adulto = ObtenerUsuarioSesion();
        if (adulto == null)
        {
            return RedirectToAction("Login", "Home");
        }
        if (adulto.esJoven)
        {
            return RedirectToAction("PrincipalJoven", "Home");
        }

        List<Tareas> misTareas = BD.ObtenerTareasPorSolicitante(adulto.IdUsuario);

        Dictionary<int, int> cantidadPostulantes = new Dictionary<int, int>();
        Dictionary<int, Usuarios> jovenesAsignados = new Dictionary<int, Usuarios>();
        Dictionary<int, bool> tareasFinalizadas = new Dictionary<int, bool>();

        foreach (Tareas tarea in misTareas)
        {
            if (!cantidadPostulantes.ContainsKey(tarea.IdTarea))
            {
                cantidadPostulantes.Add(tarea.IdTarea, BD.ContarPostulantes(tarea.IdTarea));
            }
            if (!jovenesAsignados.ContainsKey(tarea.IdTarea))
            {
                jovenesAsignados.Add(tarea.IdTarea, BD.ObtenerJovenAceptadoPorTarea(tarea.IdTarea));
            }
            if (!tareasFinalizadas.ContainsKey(tarea.IdTarea))
            {
                tareasFinalizadas.Add(tarea.IdTarea, BD.EsTareaFinalizada(tarea.IdTarea));
            }
        }

        ViewBag.Adulto = adulto;
        if (mensaje != "")
        {
            ViewBag.SuccessMessage = mensaje;
        }
        MisAyudasViewModel model = new MisAyudasViewModel
        {
            Navegacion = CrearNavegacion(adulto.FotoPerfil)
        };
        foreach (Tareas tarea in misTareas)
        {
            int postulantes = cantidadPostulantes.ContainsKey(tarea.IdTarea)
                ? cantidadPostulantes[tarea.IdTarea]
                : 0;
            Usuarios jovenAsignado = jovenesAsignados.ContainsKey(tarea.IdTarea)
                ? jovenesAsignados[tarea.IdTarea]
                : null;
            bool finalizada = tareasFinalizadas.ContainsKey(tarea.IdTarea)
                && tareasFinalizadas[tarea.IdTarea];
            string fechaCreacion = "";
            string fechaOrden = "";
            if (tarea.FechaCreacion.Year > 1)
            {
                fechaCreacion = tarea.FechaCreacion.ToString("dd/MM/yyyy");
                fechaOrden = tarea.FechaCreacion.ToString("yyyyMMddHHmmssfff");
            }
            model.Tareas.Add(new MisAyudaItemViewModel
            {
                Tarea = tarea,
                Postulantes = postulantes,
                Finalizada = finalizada,
                TieneJovenAsignado = jovenAsignado != null,
                NombreJovenAsignado = NombreUsuario(jovenAsignado, ""),
                FechaCreacion = fechaCreacion,
                FechaOrden = fechaOrden,
                PrecioOrden = tarea.Monto.ToString(CultureInfo.InvariantCulture),
                TipoAyuda = !tarea.Estado && jovenAsignado == null ? "cancelada" : "activa",
                PuedeModificar = tarea.Estado && postulantes == 0 && jovenAsignado == null,
                PuedeVerPostulantes = tarea.Estado || jovenAsignado != null
            });
        }
        return View("MisAyudas", model);
    }

    [HttpPost]
    public IActionResult EliminarTareaFinalizada(int idTarea)
    {
        Usuarios adulto = ObtenerUsuarioSesion();
        if (adulto == null)
        {
            return RedirectToAction("Login", "Home");
        }
        if (adulto.esJoven)
        {
            return RedirectToAction("PrincipalJoven", "Home");
        }

        Tareas tarea = BD.ObtenerTareaPorId(idTarea);
        if (tarea == null || tarea.IdUsuarioSolicitante != adulto.IdUsuario)
        {
            return RedirectToAction("MisAyudas", "Home");
        }

        BD.EliminarTareaFinalizadaAdulto(idTarea);
        return RedirectToAction("MisAyudas", "Home", new { mensaje = "La tarea finalizada fue eliminada de tu lista." });
    }

    [HttpGet]
    public IActionResult TicketAyuda(int idTarea)
    {
        Usuarios adulto = ObtenerUsuarioSesion();
        if (adulto == null)
        {
            return RedirectToAction("Login", "Home");
        }
        if (adulto.esJoven)
        {
            return RedirectToAction("PrincipalJoven", "Home");
        }

        Tareas tarea = BD.ObtenerTareaPorId(idTarea);
        if (tarea == null || tarea.IdUsuarioSolicitante != adulto.IdUsuario)
        {
            return RedirectToAction("MisAyudas", "Home");
        }

        Usuarios jovenAsignado = BD.ObtenerJovenAceptadoPorTarea(idTarea);
        Usuarios solicitante = BD.ObtenerUsuarioPorId(tarea.IdUsuarioSolicitante);
        if (solicitante == null)
        {
            solicitante = adulto;
        }

        DateTime fechaBase = DateTime.Now;
        if (tarea.DiaTarea.Year > 1) fechaBase = tarea.DiaTarea;
        else if (tarea.FechaCreacion.Year > 1) fechaBase = tarea.FechaCreacion;
        TimeSpan horaInicio = tarea.HoraTarea.TotalMinutes > 0
            ? tarea.HoraTarea
            : new TimeSpan(15, 0, 0);
        TimeSpan horaFin = horaInicio.Add(new TimeSpan(1, 20, 0));
        TicketAyudaViewModel model = new TicketAyudaViewModel
        {
            IdTarea = tarea.IdTarea,
            IdTicket = "T-" + (84900 + tarea.IdTarea),
            TituloTarea = tarea.Titulo != null && tarea.Titulo != "" ? tarea.Titulo : "Hacer las compras",
            Direccion = tarea.Lugar != null && tarea.Lugar != ""
                ? tarea.Lugar
                : tarea.Barrio != null && tarea.Barrio != "" ? tarea.Barrio : "CABA",
            Monto = tarea.Monto > 0 ? tarea.Monto.ToString("0") : "5000",
            Fecha = fechaBase.ToString("dd/MM/yy"),
            HoraInicio = horaInicio.ToString(@"hh\:mm") + "hs",
            HoraFin = horaFin.ToString(@"hh\:mm") + "hs",
            NombreCliente = NombreUsuario(solicitante, "Adulto mayor"),
            NombreJoven = NombreUsuario(jovenAsignado, "Tobías"),
            Navegacion = CrearNavegacion(adulto.FotoPerfil)
        };
        for (int i = 1; i <= 5; i++)
        {
            model.Estrellas.Add(i);
        }
        return View("TicketAyuda", model);
    }

    [HttpPost]
    public IActionResult GuardarValoracion(int idTarea, double Calificacion = 5, bool Puntual = true, string Comentario = "")
    {
        Usuarios adulto = ObtenerUsuarioSesion();
        if (adulto == null)
        {
            return RedirectToAction("Login", "Home");
        }
        if (adulto.esJoven)
        {
            return RedirectToAction("PrincipalJoven", "Home");
        }

        Tareas tarea = BD.ObtenerTareaPorId(idTarea);
        if (tarea == null || tarea.IdUsuarioSolicitante != adulto.IdUsuario)
        {
            return RedirectToAction("MisAyudas", "Home");
        }

        if (Calificacion < 1) Calificacion = 1;
        if (Calificacion > 5) Calificacion = 5;

        BD.GuardarValoracionJoven(idTarea, Calificacion, Puntual);

        Usuarios joven = BD.ObtenerJovenAceptadoPorTarea(idTarea);
        string nombreJoven = "el joven";
        if (joven != null)
        {
            nombreJoven = joven.Nombre + " " + joven.Apellido;
            if (nombreJoven.Replace(" ", "") == "")
            {
                nombreJoven = joven.Email;
            }
        }

        return RedirectToAction("MisAyudas", "Home", new { mensaje = "¡Gracias por tu devolución! Se guardó la calificación para " + nombreJoven + "." });
    }

    [HttpPost]
    public IActionResult CancelarTarea(int idTarea)
    {
        Usuarios adulto = ObtenerUsuarioSesion();
        if (adulto == null)
        {
            return RedirectToAction("Login", "Home");
        }
        if (adulto.esJoven)
        {
            return RedirectToAction("PrincipalJoven", "Home");
        }

        Tareas tarea = BD.ObtenerTareaPorId(idTarea);
        if (tarea == null || tarea.IdUsuarioSolicitante != adulto.IdUsuario)
        {
            return RedirectToAction("MisAyudas", "Home", new { mensaje = "No se encontró la ayuda." });
        }

        bool cancelada = BD.CancelarTarea(idTarea);
        string mensaje = "No se pudo cancelar la ayuda.";
        if (cancelada)
        {
            mensaje = "La ayuda fue cancelada y las postulaciones asociadas fueron rechazadas.";
        }
        return RedirectToAction("MisAyudas", "Home", new { mensaje = mensaje });
    }

    [HttpGet]
    public IActionResult ModificarTarea(int idTarea)
    {
        Usuarios adulto = ObtenerUsuarioSesion();
        if (adulto == null)
        {
            return RedirectToAction("Login", "Home");
        }
        if (adulto.esJoven)
        {
            return RedirectToAction("PrincipalJoven", "Home");
        }

        Tareas tarea = BD.ObtenerTareaPorId(idTarea);
        if (tarea == null || tarea.IdUsuarioSolicitante != adulto.IdUsuario)
        {
            return RedirectToAction("MisAyudas", "Home", new { mensaje = "No se encontró la ayuda." });
        }

        if (!tarea.Estado || BD.ContarPostulantes(idTarea) > 0 || BD.ObtenerJovenAceptadoPorTarea(idTarea) != null)
        {
            return RedirectToAction("MisAyudas", "Home", new { mensaje = "No se puede modificar una ayuda que ya tiene postulantes o aceptados." });
        }

        return View("ModificarTarea", CrearModificarTareaViewModel(tarea, null, adulto));
    }

    [HttpPost]
    public IActionResult ModificarTarea(int IdTarea, string Titulo = "", string Descripcion = "", string Lugar = "", string Barrio = "", string TipoLugar = "Casa", string DiaHora = "", string Aclaracion = "", string ConfirmacionModificar = "")
    {
        Usuarios adulto = ObtenerUsuarioSesion();
        if (adulto == null)
        {
            return RedirectToAction("Login", "Home");
        }
        if (adulto.esJoven)
        {
            return RedirectToAction("PrincipalJoven", "Home");
        }

        Tareas actual = BD.ObtenerTareaPorId(IdTarea);
        if (actual == null || actual.IdUsuarioSolicitante != adulto.IdUsuario)
        {
            return RedirectToAction("MisAyudas", "Home", new { mensaje = "No se encontró la ayuda." });
        }

        if (!actual.Estado || BD.ContarPostulantes(IdTarea) > 0 || BD.ObtenerJovenAceptadoPorTarea(IdTarea) != null)
        {
            return RedirectToAction("MisAyudas", "Home", new { mensaje = "No se puede modificar una ayuda que ya tiene postulantes o aceptados." });
        }

        if (Titulo == null) Titulo = "";
        if (Descripcion == null) Descripcion = "";
        if (Lugar == null) Lugar = "";
        if (Barrio == null) Barrio = "";
        if (TipoLugar == null || TipoLugar == "") TipoLugar = "Casa";
        if (DiaHora == null) DiaHora = "";
        if (Aclaracion == null) Aclaracion = "";
        if (ConfirmacionModificar == null) ConfirmacionModificar = "";

        string confirmacionLimpia = ConfirmacionModificar.Replace(" ", "").ToLower();

        actual.Titulo = Titulo;
        actual.Descripcion = Descripcion;
        actual.Lugar = Lugar;
        actual.Barrio = Barrio;
        actual.TipoLugar = TipoLugar;
        actual.Aclaracion = Aclaracion;
        ViewBag.DiaHoraTexto = DiaHora;
        ViewBag.Tarea = actual;

        if (Titulo == "" || Descripcion == "" || Lugar == "" || DiaHora == "")
        {
            ViewBag.ErrorMessage = "Por favor completá el título, la descripción, el lugar y el día/hora.";
            return View("ModificarTarea", CrearModificarTareaViewModel(actual, DiaHora, adulto));
        }

        if (confirmacionLimpia != "modificar")
        {
            ViewBag.ErrorMessage = "Debés escribir la palabra \"modificar\" abajo de todo para confirmar los cambios.";
            return View("ModificarTarea", CrearModificarTareaViewModel(actual, DiaHora, adulto));
        }

        if (Titulo.Length > 50) Titulo = Titulo.Substring(0, 50);
        if (Descripcion.Length > 500) Descripcion = Descripcion.Substring(0, 500);
        if (Lugar.Length > 50) Lugar = Lugar.Substring(0, 50);
        if (Barrio.Length > 50) Barrio = Barrio.Substring(0, 50);
        if (TipoLugar.Length > 50) TipoLugar = TipoLugar.Substring(0, 50);

        DateTime fechaTarea = DateTime.Now.Date;
        if (actual.DiaTarea.Year > 1)
        {
            fechaTarea = actual.DiaTarea.Date;
        }
        TimeSpan horaTarea = new TimeSpan(17, 30, 0);
        if (actual.HoraTarea.TotalMinutes > 0)
        {
            horaTarea = actual.HoraTarea;
        }

        if (DateTime.TryParse(DiaHora, out DateTime fechaParseada))
        {
            fechaTarea = fechaParseada.Date;
            horaTarea = fechaParseada.TimeOfDay;
        }

        string textoFechaHora = fechaTarea.ToString("dd/MM/yyyy") + " " + horaTarea.ToString(@"hh\:mm");
        string aclaracionFinal = "";
        if (Aclaracion == "")
        {
            aclaracionFinal = "Día y hora: " + textoFechaHora;
        }
        else
        {
            aclaracionFinal = Aclaracion + " (Día y hora: " + textoFechaHora + ")";
        }
        if (aclaracionFinal.Length > 500)
        {
            aclaracionFinal = aclaracionFinal.Substring(0, 500);
        }

        actual.Titulo = Titulo;
        actual.Descripcion = Descripcion;
        actual.Lugar = Lugar;
        actual.Barrio = Barrio;
        actual.TipoLugar = TipoLugar;
        actual.DiaTarea = fechaTarea;
        actual.HoraTarea = horaTarea;
        actual.Aclaracion = aclaracionFinal;

        bool modificado = BD.ModificarTarea(actual);
        if (!modificado)
        {
            ViewBag.ErrorMessage = "No se pudo modificar la ayuda.";
            return View("ModificarTarea", CrearModificarTareaViewModel(actual, DiaHora, adulto));
        }

        return RedirectToAction("MisAyudas", "Home", new { mensaje = "¡La ayuda (" + Titulo + ") fue modificada correctamente!" });
    }

    public IActionResult PostulantesTarea(int idTarea)
    {
        Usuarios adulto = ObtenerUsuarioSesion();
        if (adulto == null)
        {
            return RedirectToAction("Login", "Home");
        }
        if (adulto.esJoven)
        {
            return RedirectToAction("PrincipalJoven", "Home");
        }

        Tareas tarea = BD.ObtenerTareaPorId(idTarea);
        if (tarea == null || tarea.IdUsuarioSolicitante != adulto.IdUsuario)
        {
            return RedirectToAction("MisAyudas", "Home");
        }

        List<Usuarios> postulantes = BD.ObtenerPostuladosPorTarea(idTarea);
        PostulantesTareaViewModel model = new PostulantesTareaViewModel
        {
            IdTarea = tarea.IdTarea,
            TieneTarea = tarea != null,
            TituloTarea = tarea.Titulo != null && tarea.Titulo != "" ? tarea.Titulo : "esta ayuda",
            Descripcion = tarea.Descripcion,
            Precio = tarea.Monto.ToString(),
            Lugar = tarea.Lugar,
            Barrio = tarea.Barrio,
            TieneLugar = tarea.Lugar != null && tarea.Lugar != "",
            TieneBarrio = tarea.Barrio != null && tarea.Barrio != "",
            Navegacion = CrearNavegacion(adulto.FotoPerfil)
        };
        if (postulantes != null)
        {
            foreach (Usuarios persona in postulantes)
            {
                model.Postulantes.Add(new PersonDisplayViewModel
                {
                    IdUsuario = persona.IdUsuario,
                    Nombre = NombreUsuario(persona, ""),
                    Foto = FotoPersona(persona)
                });
            }
        }
        return View("PostulantesTarea", model);
    }

    [HttpGet]
    public IActionResult ObtenerDetallePostulanteJson(int idUsuario)
    {
        if (ObtenerUsuarioSesion() == null)
        {
            return Json(null);
        }

        Usuarios joven = BD.ObtenerUsuarioPorId(idUsuario);
        if (joven == null)
        {
            return Json(null);
        }

        string nombre = joven.Nombre + " " + joven.Apellido;
        if (nombre.Replace(" ", "") == "")
        {
            nombre = joven.Email;
        }

        string foto = "/img/user.svg";
        if (joven.FotoPerfil != null && joven.FotoPerfil != "")
        {
            foto = joven.FotoPerfil;
        }

        return Json(new
        {
            idUsuario = joven.IdUsuario,
            nombre = nombre,
            foto = foto,
            ayudasRealizadas = BD.ContarAyudasRealizadas(idUsuario),
            valoracion = BD.ObtenerValoracionPromedio(idUsuario),
            puntual = BD.EsPuntual(idUsuario)
        });
    }

    [HttpPost]
    public IActionResult AceptarPostulante(int idTarea, int idUsuario)
    {
        Usuarios adulto = ObtenerUsuarioSesion();
        if (adulto == null || adulto.esJoven)
        {
            return Json(new { ok = false });
        }

        Tareas tarea = BD.ObtenerTareaPorId(idTarea);
        if (tarea == null || tarea.IdUsuarioSolicitante != adulto.IdUsuario)
        {
            return Json(new { ok = false });
        }

        bool ok = BD.AceptarPostulante(idTarea, idUsuario);
        return Json(new { ok = ok });
    }

    [HttpPost]
    public IActionResult RechazarPostulante(int idTarea, int idUsuario)
    {
        Usuarios adulto = ObtenerUsuarioSesion();
        if (adulto == null || adulto.esJoven)
        {
            return Json(new { ok = false });
        }

        Tareas tarea = BD.ObtenerTareaPorId(idTarea);
        if (tarea == null || tarea.IdUsuarioSolicitante != adulto.IdUsuario)
        {
            return Json(new { ok = false });
        }

        bool ok = BD.RechazarPostulante(idTarea, idUsuario);
        return Json(new { ok = ok });
    }

    private NavigationViewModel CrearNavegacion(string fotoPerfil)
    {
        string ruta = RutaFoto(fotoPerfil);
        return new NavigationViewModel
        {
            RutaFoto = ruta,
            TieneFoto = ruta != "/img/user.svg"
        };
    }

    private string RutaFoto(string fotoPerfil)
    {
        return fotoPerfil != null && fotoPerfil != "" ? fotoPerfil : "/img/user.svg";
    }

    private string FotoPersona(Usuarios usuario)
    {
        return usuario == null ? "/img/user.svg" : RutaFoto(usuario.FotoPerfil);
    }

    private string NombreUsuario(Usuarios usuario, string nombrePredeterminado)
    {
        if (usuario == null)
        {
            return nombrePredeterminado;
        }

        string nombre = usuario.Nombre + " " + usuario.Apellido;
        return nombre.Replace(" ", "") == "" ? usuario.Email : nombre;
    }

    private SolicitarTareaViewModel CrearSolicitudViewModel(Usuarios usuario, Tareas tarea)
    {
        SolicitarTareaViewModel model = new SolicitarTareaViewModel();
        if (usuario != null && usuario.Calle != null && usuario.Calle != "")
        {
            model.Lugar = usuario.Calle + " " + usuario.Direccion;
        }

        if (tarea != null)
        {
            model.Titulo = tarea.Titulo;
            model.Descripcion = tarea.Descripcion;
            model.Lugar = tarea.Lugar;
            model.Barrio = tarea.Barrio;
            model.Aclaracion = tarea.Aclaracion ?? "";
            model.Monto = tarea.Monto;
            model.DiaHora = tarea.DiaTarea.ToString("yyyy-MM-dd") + "T" + tarea.HoraTarea.ToString(@"hh\:mm");
            model.DiaHoraVisible = tarea.DiaTarea.ToString("dd/MM/yyyy") + " · " + tarea.HoraTarea.ToString(@"hh\:mm");
        }
        return model;
    }

    private ModificarTareaViewModel CrearModificarTareaViewModel(Tareas tarea, string diaHoraTexto, Usuarios adulto)
    {
        ModificarTareaViewModel model = new ModificarTareaViewModel
        {
            Navegacion = CrearNavegacion(adulto == null ? "" : adulto.FotoPerfil)
        };

        if (tarea != null)
        {
            model.IdTarea = tarea.IdTarea;
            model.Titulo = tarea.Titulo ?? "";
            model.Descripcion = tarea.Descripcion ?? "";
            model.Lugar = tarea.Lugar ?? "";
            model.Barrio = tarea.Barrio ?? "";
            model.TipoLugar = tarea.TipoLugar != null && tarea.TipoLugar != "" ? tarea.TipoLugar : "Casa";
            string aclaracionBruta = tarea.Aclaracion ?? "";
            model.Aclaracion = aclaracionBruta;
            string fechaExtraidaDeAclaracion = "";

            int idxParentesis = aclaracionBruta.IndexOf(" (Día y hora: ");
            if (idxParentesis >= 0)
            {
                model.Aclaracion = aclaracionBruta.Substring(0, idxParentesis);
                int inicioFecha = idxParentesis + 14;
                int finFecha = aclaracionBruta.IndexOf(")", inicioFecha);
                if (finFecha > inicioFecha)
                {
                    fechaExtraidaDeAclaracion = aclaracionBruta.Substring(inicioFecha, finFecha - inicioFecha);
                }
            }
            else if (aclaracionBruta.IndexOf("Día y hora: ") == 0)
            {
                model.Aclaracion = "";
                fechaExtraidaDeAclaracion = aclaracionBruta.Substring(12);
            }

            if (diaHoraTexto != null)
            {
                model.DiaHora = diaHoraTexto;
            }
            if (model.DiaHora == "")
            {
                if (tarea.DiaTarea.Year > 1)
                {
                    TimeSpan hora = new TimeSpan(17, 30, 0);
                    if (tarea.HoraTarea.TotalMinutes > 0)
                    {
                        hora = tarea.HoraTarea;
                    }
                    model.DiaHora = tarea.DiaTarea.ToString("dd/MM/yyyy") + " " + hora.ToString(@"hh\:mm");
                }
                else if (fechaExtraidaDeAclaracion != "")
                {
                    model.DiaHora = fechaExtraidaDeAclaracion;
                }
                else
                {
                    model.DiaHora = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                }
            }
        }
        return model;
    }

    private string LugarTarea(Tareas tarea)
    {
        string lugar = "Ubicación cercana";
        bool barrioEncontrado = false;
        if (tarea.Barrio != null && tarea.Barrio != "")
        {
            lugar = tarea.Barrio;
            barrioEncontrado = true;
        }
        else if (tarea.Lugar != null && tarea.Lugar != "")
        {
            int inicioBarrio = tarea.Lugar.IndexOf("(");
            int finBarrio = tarea.Lugar.IndexOf(")");
            if (inicioBarrio != -1 && finBarrio != -1 && finBarrio > inicioBarrio)
            {
                lugar = tarea.Lugar.Substring(inicioBarrio + 1, finBarrio - inicioBarrio - 1);
                barrioEncontrado = true;
            }
        }

        if (barrioEncontrado && lugar != "")
        {
            string[] palabrasBarrio = lugar.Trim().Split(' ');
            lugar = "";
            for (int i = 0; i < palabrasBarrio.Length; i++)
            {
                string palabra = palabrasBarrio[i].ToLower();
                if (palabra != "")
                {
                    palabra = palabra.Substring(0, 1).ToUpper() + palabra.Substring(1);
                    if (lugar != "")
                    {
                        lugar += " ";
                    }
                    lugar += palabra;
                }
            }
        }
        return lugar;
    }

    private Usuarios ObtenerUsuarioSesion()
    {
        int? idSesion = HttpContext.Session.GetInt32("IdUsuarioLogueado");
        if (idSesion != null)
        {
            Usuarios u = BD.ObtenerUsuarioPorId(idSesion.Value);
            if (u != null)
            {
                ViewBag.UsuarioSesion = u;
                if (u.FotoPerfil != null && u.FotoPerfil != "")
                {
                    ViewBag.FotoPerfilSesion = u.FotoPerfil;
                }
                else
                {
                    ViewBag.FotoPerfilSesion = "/img/user.svg";
                }
                return u;
            }
        }

        string emailSesion = HttpContext.Session.GetString("EmailLogueado");
        if (emailSesion != null && emailSesion != "")
        {
            Usuarios u = BD.ObtenerUsuarioPorEmail(emailSesion);
            if (u != null)
            {
                ViewBag.UsuarioSesion = u;
                if (u.FotoPerfil != null && u.FotoPerfil != "")
                {
                    ViewBag.FotoPerfilSesion = u.FotoPerfil;
                }
                else
                {
                    ViewBag.FotoPerfilSesion = "/img/user.svg";
                }
                return u;
            }
        }

        return null;
    }

    public IActionResult CerrarSesion()
    {
        HttpContext.Session.Remove("EmailLogueado");
        HttpContext.Session.Remove("IdUsuarioLogueado");
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult VerDetalleAyudado(int idUsuario)
    {
        if (ObtenerUsuarioSesion() == null)
        {
            return Json(null);
        }

        Usuarios usuario = BD.ObtenerUsuarioPorId(idUsuario);
        return Json(usuario);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private string GuardarArchivo(IFormFile archivo, string subcarpeta)
    {
        if (archivo == null || archivo.Length == 0)
        {
            return "";
        }

        string folderPath = Path.Combine(_environment.WebRootPath, subcarpeta);
        Directory.CreateDirectory(folderPath);

        string nombreArchivo = archivo.FileName.Replace(" ", "_");
        string fullPath = Path.Combine(folderPath, nombreArchivo);

        using (FileStream stream = System.IO.File.Create(fullPath))
        {
            archivo.CopyTo(stream);
        }

        return "/" + subcarpeta + "/" + nombreArchivo;
    }

    public IActionResult Testing()
    {
        Usuarios? joven = ObtenerUsuarioSesion();

        ViewBag.Joven = joven;
        ViewBag.TareasPendientes = new List<Tareas>();
        ViewBag.DistanciasTareas = new Dictionary<int, int>();
        ViewBag.EstadosPostulacion = new Dictionary<int, string>();

        return View("Testing");
    }

 public IActionResult Conversaciones()
 {
     Usuarios usuario = ObtenerUsuarioSesion();
     if (usuario == null)
     {
         return RedirectToAction("Login", "Home");
     }

     List<Conversacion> conversaciones = BD.ObtenerConversaciones(usuario.IdUsuario);
     ConversacionesViewModel model = CrearConversacionesViewModel(usuario, conversaciones);
     model.EstiloSinResultados = model.Conversaciones.Count == 0 ? "" : "display: none;";
     ViewData["Title"] = "Conversaciones";

     if (usuario.esJoven)
     {
         return View("ConversacionesJoven", model);
     }

     return View("ConversacionesAdulto", model);
 }

 public IActionResult ChatDetalle(int idUsuario)
 {
     Usuarios usuario = ObtenerUsuarioSesion();
     if (usuario == null)
     {
         return RedirectToAction("Login", "Home");
     }

     Usuarios? contacto = ObtenerContactoChat(usuario, idUsuario);
     if (contacto == null)
     {
         return NotFound();
     }

     ViewData["Title"] = "Chat";
     ViewBag.ErrorChat = TempData["ErrorChat"] as string;
     List<Mensaje> mensajes = BD.ObtenerMensajesConversacion(usuario.IdUsuario, contacto.IdUsuario);
     ChatDetalleViewModel model = CrearChatDetalleViewModel(usuario, contacto, mensajes);

     return View(usuario.esJoven ? "ChatDetalleJoven" : "ChatDetalleAdulto", model);
 }

 [HttpPost]
 [ValidateAntiForgeryToken]
 public IActionResult EnviarMensaje(int idUsuario, string? contenido)
 {
     Usuarios usuario = ObtenerUsuarioSesion();
     if (usuario == null)
     {
         return RedirectToAction("Login", "Home");
     }

     Usuarios? contacto = ObtenerContactoChat(usuario, idUsuario);
     if (contacto == null)
     {
         return NotFound();
     }

     string mensaje = contenido?.Trim() ?? "";
     if (mensaje == "")
     {
         TempData["ErrorChat"] = "Escribí un mensaje antes de enviarlo.";
         return RedirectToAction(nameof(ChatDetalle), new { idUsuario = contacto.IdUsuario });
     }

     if (!BD.GuardarMensaje(mensaje, usuario.IdUsuario, contacto.IdUsuario))
     {
         TempData["ErrorChat"] = "No se pudo enviar el mensaje. Intentá nuevamente.";
     }

     return RedirectToAction(nameof(ChatDetalle), new { idUsuario = contacto.IdUsuario });
 }

 private Usuarios? ObtenerContactoChat(Usuarios usuario, int idUsuario)
 {
     if (idUsuario <= 0 || idUsuario == usuario.IdUsuario)
     {
         return null;
     }

     Usuarios? contacto = BD.ObtenerUsuarioPorId(idUsuario);
     if (contacto == null || contacto.esJoven == usuario.esJoven)
     {
         return null;
     }

     return BD.ExisteConversacion(usuario.IdUsuario, contacto.IdUsuario) ? contacto : null;
 }

 private ConversacionesViewModel CrearConversacionesViewModel(Usuarios usuario, List<Conversacion> conversaciones)
 {
     bool tieneFotoPropia = usuario.FotoPerfil != null
         && usuario.FotoPerfil != ""
         && usuario.FotoPerfil != "/img/user.svg";

     ConversacionesViewModel model = new ConversacionesViewModel
     {
         TieneFotoPropia = tieneFotoPropia,
         RutaFotoNav = tieneFotoPropia ? usuario.FotoPerfil : "/img/user.svg"
     };

     DateTime hoy = DateTime.Today;
     foreach (Conversacion conversacion in conversaciones)
     {
         DateTime fecha = conversacion.FechaUltimoMensaje.Date;
         string dia = fecha == hoy
             ? "Hoy"
             : fecha == hoy.AddDays(-1)
                 ? "Ayer"
                 : fecha >= hoy.AddDays(-6)
                     ? conversacion.FechaUltimoMensaje.ToString("dddd", new CultureInfo("es-AR"))
                     : conversacion.FechaUltimoMensaje.ToString("dd/MM/yyyy");

         model.Conversaciones.Add(new ConversacionItemViewModel
         {
             IdUsuario = conversacion.IdUsuario,
             Nombre = conversacion.Nombre + " " + conversacion.Apellido,
             Foto = string.IsNullOrWhiteSpace(conversacion.FotoPerfil)
                 ? "/img/user.svg"
                 : conversacion.FotoPerfil,
             Dia = dia
         });
     }

     return model;
 }

 private ChatDetalleViewModel CrearChatDetalleViewModel(Usuarios usuario, Usuarios contacto, List<Mensaje> mensajes)
 {
     bool tieneFotoPropia = usuario.FotoPerfil != null
         && usuario.FotoPerfil != ""
         && usuario.FotoPerfil != "/img/user.svg";
     ChatDetalleViewModel model = new ChatDetalleViewModel
     {
         TieneFotoPropia = tieneFotoPropia,
         RutaFotoNav = tieneFotoPropia ? usuario.FotoPerfil : "/img/user.svg",
         NombreChat = contacto.Nombre + " " + contacto.Apellido,
         FotoChat = string.IsNullOrWhiteSpace(contacto.FotoPerfil)
             ? "/img/user.svg"
             : contacto.FotoPerfil,
         IdUsuarioChat = contacto.IdUsuario
     };

     string clasePropia = usuario.esJoven
         ? "chat-burbuja chat-burbuja--derecha chat-burbuja--verde"
         : "chat-burbuja chat-burbuja--izquierda chat-burbuja--verde";
     string claseRecibida = usuario.esJoven
         ? "chat-burbuja chat-burbuja--izquierda chat-burbuja--gris"
         : "chat-burbuja chat-burbuja--derecha chat-burbuja--gris";

     foreach (Mensaje mensaje in mensajes)
     {
         model.Mensajes.Add(new MensajeItemViewModel
         {
             Clase = mensaje.IdEmisor == usuario.IdUsuario ? clasePropia : claseRecibida,
             Fecha = mensaje.FechaEnvio.ToString("g"),
             Contenido = mensaje.Contenido
         });
     }

     return model;
 }
}
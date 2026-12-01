using Microsoft.Data.SqlClient;
using Dapper;
using System.Collections.Generic;
using System.Data;

namespace TeAyudo.Models;

public static class BD
{
    private static string _connectionString = @"Server=localhost\SQLEXPRESS;DataBase=Te_Ayudo;Integrated Security=True;TrustServerCertificate=True;";

    public static Usuarios ObtenerUsuarioPorEmail(string email)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.QueryFirstOrDefault<Usuarios>(
                "ObtenerUsuarioPorEmail",
                new { email },
                commandType: CommandType.StoredProcedure);
        }
    }

    public static Usuarios ObtenerUsuarioPorCredenciales(string email, string contrasena)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.QueryFirstOrDefault<Usuarios>(
                "ObtenerUsuarioPorCredenciales",
                new { email, contrasena },
                commandType: CommandType.StoredProcedure);
        }
    }

    public static Usuarios ObtenerUsuarioPorId(int id)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.QueryFirstOrDefault<Usuarios>(
                "ObtenerUsuarioPorId",
                new { id },
                commandType: CommandType.StoredProcedure);
        }
    }

    public static Usuarios ObtenerPrimerUsuario()
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.QueryFirstOrDefault<Usuarios>(
                "ObtenerPrimerUsuario",
                commandType: CommandType.StoredProcedure);
        }
    }

    public static bool GuardarUsuario(Usuarios usuario)
    {
        if (usuario == null || usuario.Email == "")
        {
            return false;
        }

        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            int registrosAfectados = connection.Execute(
                "RegistrarUsuario",
                new
                {
                    nombre = usuario.Nombre,
                    apellido = usuario.Apellido,
                    email = usuario.Email,
                    provincia = usuario.Provincia,
                    direccion = usuario.Direccion,
                    calle = usuario.Calle,
                    codigoPostal = usuario.CodigoPostal,
                    esJoven = usuario.esJoven,
                    contrasena = usuario.Contrasena,
                    aceptaTerminos = usuario.AceptaTerminos,
                    fotoPerfil = usuario.FotoPerfil
                },
                commandType: CommandType.StoredProcedure);

            return registrosAfectados > 0;
        }
    }

    public static bool ActualizarFotoPerfil(int idUsuario, string fotoPerfil)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            int registrosAfectados = connection.Execute(
                "ActualizarFotoPerfil",
                new { pFoto = fotoPerfil, pId = idUsuario },
                commandType: CommandType.StoredProcedure);
            return registrosAfectados > 0;
        }
    }

    public static Usuarios ObtenerHistorialJoven(int idJoven)
    {
        return ObtenerUsuarioPorId(idJoven);
    }

    public static List<Usuarios> ObtenerPersonasQueAyudaron(int idAdulto)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.Query<Usuarios>(
                "ObtenerPersonasQueAyudaron",
                new { pIdAdulto = idAdulto },
                commandType: CommandType.StoredProcedure).AsList();
        }
    }

    public static List<Conversacion> ObtenerConversaciones(int idUsuario)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.Query<Conversacion>(
                "ObtenerConversaciones",
                new { pIdUsuario = idUsuario },
                commandType: CommandType.StoredProcedure).AsList();
        }
    }

    public static bool ExisteConversacion(int idUsuario1, int idUsuario2)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.ExecuteScalar<int>(
                "ExisteConversacion",
                new { pIdUsuario1 = idUsuario1, pIdUsuario2 = idUsuario2 },
                commandType: CommandType.StoredProcedure) > 0;
        }
    }

    public static List<Mensaje> ObtenerMensajesConversacion(int idUsuario1, int idUsuario2)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.Query<Mensaje>(
                "ObtenerMensajesConversacion",
                new { pIdUsuario1 = idUsuario1, pIdUsuario2 = idUsuario2 },
                commandType: CommandType.StoredProcedure).AsList();
        }
    }

    public static bool GuardarMensaje(string contenido, int idEmisor, int idReceptor)
    {
        if (string.IsNullOrWhiteSpace(contenido))
        {
            return false;
        }

        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            int registrosAfectados = connection.Execute(
                "EnviarMensaje",
                new { contenido, IdEmisor = idEmisor, IdReceptor = idReceptor },
                commandType: CommandType.StoredProcedure);
            return registrosAfectados > 0;
        }
    }

    public static List<Tareas> ObtenerTareasRealizadasPorJoven(int idJoven)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.Query<Tareas>(
                "ObtenerTareasRealizadasPorJoven",
                new { pIdJoven = idJoven },
                commandType: CommandType.StoredProcedure).AsList();
        }
    }

    public static List<TareaConUsuario> ObtenerTareasRealizadasConSolicitante(int idJoven)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.Query<Tareas, Usuarios, TareaConUsuario>(
                "ObtenerTareasRealizadasConSolicitante",
                (tarea, solicitante) => new TareaConUsuario { Tarea = tarea, Usuario = solicitante },
                new { pIdJoven = idJoven },
                splitOn: "IdUsuario",
                commandType: CommandType.StoredProcedure).AsList();
        }
    }

    public static List<TareaConUsuario> ObtenerTareasConJovenAsignado(int idAdulto)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.Query<Tareas, Usuarios, TareaConUsuario>(
                "ObtenerTareasConJovenAsignado",
                (tarea, joven) => new TareaConUsuario { Tarea = tarea, Usuario = joven },
                new { pIdAdulto = idAdulto },
                splitOn: "IdUsuario",
                commandType: CommandType.StoredProcedure).AsList();
        }
    }

    public static List<Usuarios> ObtenerJovenesDisponibles()
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.Query<Usuarios>(
                "ObtenerJovenesDisponibles",
                commandType: CommandType.StoredProcedure).AsList();
        }
    }

    public static bool GuardarTarea(Tareas tarea)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            int registrosAfectados = connection.Execute(
                "PublicarTarea",
                new
                {
                    titulo = tarea.Titulo,
                    descripcion = tarea.Descripcion,
                    direccion = tarea.Lugar,
                    barrio = tarea.Barrio,
                    diaTarea = tarea.DiaTarea,
                    horaTarea = tarea.HoraTarea,
                    aclaracion = tarea.Aclaracion,
                    monto = tarea.Monto,
                    tipoLugar = tarea.TipoLugar,
                    IdUsuarioSolicitante = tarea.IdUsuarioSolicitante
                },
                commandType: CommandType.StoredProcedure);

            return registrosAfectados > 0;
        }
    }

    public static bool ModificarTarea(Tareas tarea)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            int registrosAfectados = connection.Execute(
                "ModificarTarea",
                new
                {
                    IdTarea = tarea.IdTarea,
                    titulo = tarea.Titulo,
                    descripcion = tarea.Descripcion,
                    direccion = tarea.Lugar,
                    barrio = tarea.Barrio,
                    diaTarea = tarea.DiaTarea,
                    horaTarea = tarea.HoraTarea,
                    aclaracion = tarea.Aclaracion,
                    monto = tarea.Monto,
                    tipoLugar = tarea.TipoLugar
                },
                commandType: CommandType.StoredProcedure);

            return registrosAfectados > 0;
        }
    }

    public static List<Tareas> ObtenerTareasDisponibles()
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.Query<Tareas>(
                "ObtenerTareasDisponibles",
                commandType: CommandType.StoredProcedure).AsList();
        }
    }

    public static List<Tareas> ObtenerTareasPendientes(int idJoven, string barrioJoven)
    {
        DynamicParameters parametros = new DynamicParameters();
        parametros.Add("pIdJoven", idJoven, DbType.Int32);
        parametros.Add("pBarrioJoven", barrioJoven, DbType.AnsiString, size: 50);

        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.Query<Tareas>(
                "ObtenerTareasPendientes",
                parametros,
                commandType: CommandType.StoredProcedure).AsList();
        }
    }

    public static Dictionary<int, string> ObtenerEstadosPostulacionesJoven(int idJoven)
    {
        Dictionary<int, string> estados = new Dictionary<int, string>();
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            List<Postulaciones> lista = connection.Query<Postulaciones>(
                "ObtenerEstadosPostulacionesJoven",
                new { pIdJoven = idJoven },
                commandType: CommandType.StoredProcedure).AsList();
            foreach (Postulaciones p in lista)
            {
                estados.Add(p.IdTarea, p.Estado);
            }
        }
        return estados;
    }

    public static bool FinalizarTareaAceptada(int idTarea, int idJoven)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            int registrosAfectados = connection.Execute(
                "FinalizarTareaAceptada",
                new { pIdTarea = idTarea, pIdJoven = idJoven },
                commandType: CommandType.StoredProcedure);
            return registrosAfectados > 0;
        }
    }

    public static bool EsTareaFinalizada(int idTarea)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            Postulaciones postulacion = connection.QueryFirstOrDefault<Postulaciones>(
                "EsTareaFinalizada",
                new { pIdTarea = idTarea },
                commandType: CommandType.StoredProcedure);
            return postulacion != null;
        }
    }

    public static bool EliminarTareaFinalizadaAdulto(int idTarea)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            int registrosAfectados = connection.Execute(
                "EliminarTareaFinalizadaAdulto",
                new { pIdTarea = idTarea },
                commandType: CommandType.StoredProcedure);
            return registrosAfectados > 0;
        }
    }

    public static bool GuardarValoracionJoven(int idTarea, double calificacion, bool puntual)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            int registrosAfectados = connection.Execute(
                "GuardarValoracionJoven",
                new { pCalificacion = calificacion, pPuntual = puntual, pIdTarea = idTarea },
                commandType: CommandType.StoredProcedure);
            return registrosAfectados > 0;
        }
    }

    public static bool AceptarTarea(int idTarea)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            int registrosAfectados = connection.Execute(
                "CambiarEstadoTarea",
                new { IdTarea = idTarea, estado = false },
                commandType: CommandType.StoredProcedure);
            return registrosAfectados > 0;
        }
    }

    public static bool RechazarTarea(int idTarea, int idJoven)
    {
        Postulaciones descarte = new Postulaciones(idJoven, idTarea, "Descartada", 0, true);
        return GuardarPostulacion(descarte);
    }

    public static Tareas ObtenerTareaPorId(int idTarea)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.QueryFirstOrDefault<Tareas>(
                "ObtenerTareaPorId",
                new { idTarea },
                commandType: CommandType.StoredProcedure);
        }
    }

    public static bool GuardarPostulacion(Postulaciones postulacion)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            int registrosAfectados = connection.Execute(
                "GuardarPostulacion",
                new
                {
                    pIdUsuario = postulacion.IdUsuario,
                    pIdTarea = postulacion.IdTarea,
                    pEstado = postulacion.Estado,
                    pCalificacion = postulacion.Calificacion,
                    pPuntual = postulacion.Puntual
                },
                commandType: CommandType.StoredProcedure);

            return registrosAfectados > 0;
        }
    }

    public static List<Usuarios> ObtenerPostuladosPorTarea(int idTarea)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.Query<Usuarios>(
                "ObtenerPostuladosPorTarea",
                new { pIdTarea = idTarea },
                commandType: CommandType.StoredProcedure).AsList();
        }
    }

    public static int ContarPostulantes(int idTarea)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.ExecuteScalar<int>(
                "ContarPostulantes",
                new { idTarea },
                commandType: CommandType.StoredProcedure);
        }
    }

    public static bool CancelarTarea(int idTarea)
    {
        Tareas tarea = ObtenerTareaPorId(idTarea);
        if (tarea == null || !tarea.Estado)
        {
            return false;
        }

        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            int registrosAfectados = connection.Execute(
                "CancelarTarea",
                new { pId = idTarea },
                commandType: CommandType.StoredProcedure);
            return registrosAfectados > 0;
        }
    }

    public static bool AceptarPostulante(int idTarea, int idUsuario)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            int registrosAfectados = connection.Execute(
                "AceptarPostulante",
                new { pIdTarea = idTarea, pIdUsuario = idUsuario },
                commandType: CommandType.StoredProcedure);
            return registrosAfectados > 0;
        }
    }

    public static bool RechazarPostulante(int idTarea, int idUsuario)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            int registrosAfectados = connection.Execute(
                "RechazarPostulante",
                new { pIdTarea = idTarea, pIdUsuario = idUsuario },
                commandType: CommandType.StoredProcedure);
            return registrosAfectados > 0;
        }
    }

    public static List<Usuarios> ObtenerUltimosAyudados(int idJoven)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.Query<Usuarios>(
                "ObtenerUltimosAyudados",
                new { pIdJoven = idJoven },
                commandType: CommandType.StoredProcedure).AsList();
        }
    }

    public static List<Tareas> ObtenerTareasPorSolicitante(int idUsuarioSolicitante)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.Query<Tareas>(
                "ObtenerTareasPorSolicitante",
                new { idUsuarioSolicitante },
                commandType: CommandType.StoredProcedure).AsList();
        }
    }

    public static Usuarios ObtenerJovenAceptadoPorTarea(int idTarea)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.QueryFirstOrDefault<Usuarios>(
                "ObtenerJovenAceptadoPorTarea",
                new { idTarea },
                commandType: CommandType.StoredProcedure);
        }
    }

    public static int ContarAyudasRealizadas(int idUsuario)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.ExecuteScalar<int>(
                "ContarAyudasRealizadas",
                new { idUsuario },
                commandType: CommandType.StoredProcedure);
        }
    }

    public static double ObtenerValoracionPromedio(int idUsuario)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.ExecuteScalar<double>(
                "ObtenerValoracionPromedio",
                new { idUsuario },
                commandType: CommandType.StoredProcedure);
        }
    }

    public static bool EsPuntual(int idUsuario)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.ExecuteScalar<bool>(
                "EsPuntual",
                new { idUsuario },
                commandType: CommandType.StoredProcedure);
        }
    }
}

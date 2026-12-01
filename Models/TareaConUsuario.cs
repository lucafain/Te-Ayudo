namespace TeAyudo.Models;

public class TareaConUsuario
{
    public Tareas Tarea { get; set; } = new Tareas();
    public Usuarios Usuario { get; set; } = new Usuarios();
}

// Define el espacio de nombres donde vive esta clase.
// Esto permite que otras partes del proyecto la encuentren usando citas_medicas.Models.CitaMedica
namespace citas_medicas.Models;
// Esto nos va a definir la clase CitaMedica, que representa una cita médica en el sistema
public class CitaMedica
{
    // Este es el identificador de la cita
    public int Id { get; set; }

    // Inicializadas para evitar advertencias y facilitar el binding
    public string Paciente { get; set; } = string.Empty;
    public string Doctor { get; set; } = string.Empty;
    public string Motivo { get; set; } = string.Empty;

    // La Fecha y hora de la cita. Se inicializa con la fecha actual por defecto
    public DateTime Fecha { get; set; } = DateTime.Now;
    
    // LA lista estatica que va almacenar todas las citas creadas en memoria
    private static int contador = 1;

    private static List<CitaMedica> citas = new List<CitaMedica>();

    public static List<CitaMedica> GetCitas() => citas;

    public static CitaMedica ObtenerCitaPorId(int id) =>
        citas.First(c => c.Id == id);

    public static void AddCita(CitaMedica cita)
{
    cita.Id = contador++;
    citas.Add(cita);
}


    public static void DeleteCita(int id)
    {
        var cita = citas.FirstOrDefault(c => c.Id == id);
        if (cita != null)
        {
            citas.Remove(cita);
        }
    }

    public static void UpdateCita(CitaMedica cita)
    {
        var index = citas.FindIndex(c => c.Id == cita.Id);
        if (index != -1)
        {
            citas[index] = cita;
        }
    }
}

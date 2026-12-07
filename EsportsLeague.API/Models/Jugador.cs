namespace Models;

public class Jugador : EntityBase
{
    public string Nombre { get; set; } = string.Empty;
    public string Nick { get; set; } = string.Empty;
    public int Edad { get; set; }
    public string Rol { get; set; } = string.Empty;
    public decimal Salario { get; set; }
    public bool EsTitular { get; set; } = false;
    public int EquipoId { get; set; }
}
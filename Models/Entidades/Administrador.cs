namespace Models.Entidades
{
    public class Administrador
    {
        public int Id { get; set; }
        public string nomeAdmin { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public string senha { get; set; } = string.Empty;
    }
}
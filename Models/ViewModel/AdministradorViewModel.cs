using System.ComponentModel.DataAnnotations;

namespace Models.ViewModel
{
    public class AdministradorViewModel
    {
        [Display(Name = "ID")]
        public int Id { get; set; }
        [Display(Name = "Nome do Administrador")]
        public string nomeAdmin { get; set; } = string.Empty;
        [Display(Name = "Email")]
        public string email { get; set; } = string.Empty;
        [Display(Name = "Senha")]
        public string senha { get; set; } = string.Empty;
    }
}
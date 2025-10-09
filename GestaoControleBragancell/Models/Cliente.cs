using System.ComponentModel.DataAnnotations; 
using Microsoft.AspNetCore.Identity;

namespace GestaoControleBragancell.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O Nome é obrigatório.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "O Nome deve ter entre {2} e {1} caracteres.")]
        [Display(Name = "Nome Completo")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O CPF é obrigatório.")]
        [StringLength(14, MinimumLength = 11, ErrorMessage = "O CPF deve ter 11 a 14 caracteres.")]
        [Display(Name = "CPF")]
        public string Cpf { get; set; } = string.Empty;

        [Required(ErrorMessage = "O E-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "E-mail em formato inválido.")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "O Celular é obrigatório.")]
        [Phone(ErrorMessage = "Número de celular em formato inválido.")]
        [Display(Name = "Celular")]
        public string Celular { get; set; } = string.Empty;
    }
}
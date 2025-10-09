using GestaoControleBragancell.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Authorization;



namespace GestaoControleBragancell.Controllers
{


    [Route("Cliente")]
    [Authorize]
    public class PainelController : Controller
    {
        // Simulando um banco de dados
        private static List<Cliente> clientes = new List<Cliente>
        {
            new Cliente { Id = 1, Nome = "João", Email = "joao@email.com", Celular = "(11) 98765-4321" },
            new Cliente { Id = 1, Nome = "João Pedro", Email = "joao@email.com", Celular = "(11) 98765-4321" },
            new Cliente { Id = 2, Nome = "Maria", Email = "maria@email.com", Celular = "(11) 91234-5678" },
            new Cliente { Id = 3, Nome = "Pedro", Email = "pedro@email.com", Celular = "(11) 95555-5555" }
        };

        public IActionResult Index(string pesquisa)
        {
            // Se o usuário não estiver autenticado, redireciona para a página de login (ou Home)
            if (User?.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Index", "Home"); // Ajuste para a sua página de login
            }

            // Filtra os clientes por qualquer atributo: Id, Nome, Email ou Celular
            var resultado = string.IsNullOrEmpty(pesquisa)
     ? clientes
     : clientes.Where(c =>
         // Pesquisar por Id
         c.Id.ToString().Contains(pesquisa) ||

         // Pesquisar por Nome, Email e Celular (ignora maiúsculas/minúsculas)
         (!string.IsNullOrEmpty(c.Nome) && c.Nome.Contains(pesquisa, StringComparison.OrdinalIgnoreCase)) ||
         (!string.IsNullOrEmpty(c.Email) && c.Email.Contains(pesquisa, StringComparison.OrdinalIgnoreCase)) ||
         (!string.IsNullOrEmpty(c.Celular) && c.Celular.Contains(pesquisa, StringComparison.OrdinalIgnoreCase))
     ).ToList();


            return View(resultado);
        }
        }
    }




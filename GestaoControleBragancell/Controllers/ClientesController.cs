using GestaoControleBragancell.Data;
using GestaoControleBragancell.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace GestaoControleBragancell.Controllers
{
    public class ClientesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =======================================================
        // 1. Index (GET: /Clientes) - Listar e Pesquisar Clientes
        // =======================================================
        public async Task<IActionResult> Index(string termoPesquisa)
        {
            // Salva o termo de pesquisa atual para preencher o campo na View
            ViewData["FiltroAtual"] = termoPesquisa;

            var clientes = from c in _context.Clientes
                           select c;

            if (!string.IsNullOrEmpty(termoPesquisa))
            {
                var termo = termoPesquisa.ToUpper();

                // Filtro abrangente: busca por Nome, CPF, Email ou Celular (case-insensitive)
                clientes = clientes.Where(c => c.Nome.ToUpper().Contains(termo)
                                            || c.Cpf.ToUpper().Contains(termo)
                                            || c.Email.ToUpper().Contains(termo)
                                            || c.Celular.ToUpper().Contains(termo));
            }

            return View(await clientes.ToListAsync());
        }

        // =======================================================
        // 2. Details (GET: /Clientes/Details/{id}) - Exibir Detalhes
        // =======================================================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(m => m.Id == id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // =======================================================
        // 3. Create (GET: /Clientes/Create) - Exibir Formulário
        // =======================================================
        public IActionResult Create()
        {
            return View();
        }

        // =======================================================
        // 3. Create (POST: /Clientes/Create) - Processar Cadastro
        // =======================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Nome,Cpf,Email,Celular")] Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cliente);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(cliente);
        }

        // =======================================================
        // 4. Edit (GET: /Clientes/Edit/{id}) - Exibir Formulário de Edição
        // =======================================================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // =======================================================
        // 4. Edit (POST: /Clientes/Edit/{id}) - Processar Edição
        // =======================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,Nome,Cpf,Email,Celular")] Cliente cliente)
        {
            if (id != cliente.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cliente);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Clientes.Any(e => e.Id == cliente.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            return View(cliente);
        }

        // =======================================================
        // 5. Delete (GET: /Clientes/Delete/{id}) - Exibir Confirmação
        // =======================================================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(m => m.Id == id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente); // Views/Clientes/Delete.cshtml
        }

        // =======================================================
        // 5. Delete (POST: /Clientes/Delete/{id}) - Processar Exclusão
        // =======================================================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
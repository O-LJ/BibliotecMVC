using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ProjetoBibliotecMVC.Data;
using ProjetoBibliotecMVC.Models;

namespace ProjetoBibliotecMVC;

[Authorize(Roles = "Administrador, Aluno")]
public class LivroController : Controller
{
    private readonly AppDbContext _context;

    public LivroController(AppDbContext context)
    {
        _context = context;
    }

    //Lista os livros cadastrados no banco de dados
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        List<Livro> livros = await _context.Livro
        .Include(l => l.IdAutorNavigation)
        .Include(l => l.IdStatusNavigation)
        .Include(l => l.IdCategoria)
        .OrderBy(l => l.Titulo)
        .ToListAsync();

        if (User.IsInRole("Administrador"))
        {
            return View("ListagemAdministrador", livros);
        }

        return View("ListagemAluno", livros);
    }
}
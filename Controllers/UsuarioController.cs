
using System.Drawing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoBibliotecMVC.Data;
using ProjetoBibliotecMVC.Models;

namespace ProjetoBibliotecMVC.Controllers;

[Authorize(Roles = "Administrador")]
public class UsuarioController : Controller
{
    private readonly AppDbContext _context;

    //permite o acesso Às informações do ambiente da aplicação, como o caminha da pasta wwwroot
    private readonly IWebHostEnvironment _environment;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public UsuarioController(AppDbContext context, IWebHostEnvironment environment, IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _environment = environment;
        _passwordHasher = passwordHasher;
    }

    //carrega os cursos cadastrados no banco de dados
    //ViewBag -> uriliza tipagem dinamica, permitindo criar e acessar as prorpeidades sem precisar realizar uma conversão explícita de tipo
    private async Task CarregarCursos()
    {
        ViewBag.Cursos = await _context.Curso
        .OrderBy(c => c.Nome)
        .ToListAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Cadastrar()
    {
        //carrega os cursos cadastrados
        await CarregarCursos();

        return View(new CadastrarUsuarioViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Cadastrar(CadastrarUsuarioViewModel model)
    {
        if(model.TipoUsuario != "Aluno" && model.TipoUsuario != "Administrador")
        {
            ModelState.AddModelError("TipoUsuario", "Tipo de usuário inválido.");
        }   

        bool emailExiste = await _context.Usuario.AnyAsync(u => u.Email == model.Email);

        if (emailExiste)
        {
            ModelState.AddModelError("Emai", "Este E-mail já está cadastrado.");
        }

        //valida campos específicos de aluno
        if(model.TipoUsuario == "Aluno")
        {
            //Vali da se o cmapo está vazio ou se possui espaços em branco
            if (string.IsNullOrWhiteSpace(model.Matricula))
            {
                ModelState.AddModelError("Matricula", "Infomre a matrícula.");
            }
            else
            {
                bool matriculaExiste = await _context.Aluno.AnyAsync(a => a.Matricula == model.Matricula);
                if (matriculaExiste)
                {
                    ModelState.AddModelError("Matricula", "Esta matricula já está cadastrada");
                }

            }

            if(!model.DataNascimento.HasValue)
            {
                ModelState.AddModelError("DataNascimento", "Informe a data de nascimento.")
            }
            else if (model.DataNascimento.Value >= DateOnly.FromDateTime(DateTime.Today))
            {
                ModelState.AddModelError("DataNascimento", "Data de nascimento inválida");
            }
            bool CursoExiste = await _context.Aluno.AnyAsync(c => c.IdCurso == model.IdCurso);

            if(!CursoExiste)
            {
                ModelState.AddModelError("IdCurso", "Selecione um curso válido");
            }
        }
    }
}
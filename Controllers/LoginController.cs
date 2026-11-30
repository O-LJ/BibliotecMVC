
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoBibliotecMVC.Data;
using ProjetoBibliotecMVC.Models;
using ProjetoBibliotecMVC.ViewModels;

namespace ProjetoBibliotecMVC.Controllers;

public class LoginController : Controller
{
    private readonly AppDbContext _context;

    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public LoginController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Index(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        //Busca um usuário pelo Email informado e verifica se ele não esetá excluído
        //Se não encontrar nenhum usuário ou se estiver excluído -> retorna null
        Usuario usuario = await _context.Usuario.FirstOrDefaultAsync(u => u.Email == model.Email && u.Excluido == false);

        if (usuario == null)
        {
            ModelState.AddModelError("", "E-mail ou senha inválidos");
            return View(model);
        }

        var resultadoSenha = _passwordHasher.VerifyHashedPassword(
                usuario,        //objeto que representa o suuário encontrado no banco.
                usuario.Senha,  //hash da senha armazenada no banco de dados.
                model.Senha     //senha digitada pelo usuário no formulário de login.
        );

        //Verifica se a senha está incorreta
        if (resultadoSenha == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "E-mail ou senha inválidos");
            return View(model);
        }

        //Verifica se a senha está correta, mas o hash precisa ser atualizado
        if (resultadoSenha == PasswordVerificationResult.Success)
        {
            //gera um novo hash da senha utilizando as configurações de segurança atuais.
            usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);

            await _context.SaveChangesAsync();
        }

        //verifica se o usuário está cadastrado como administrador
        //verifica dentro da tabela de adm se o usuário possui registro
        //retorna true se existir pelo menos um registro que atende à condição informada.

        bool administrador = await _context.Administrador.AnyAsync(a => a.IdAdministrador == usuario.IdUsuario);

        bool aluno = await _context.Aluno.AnyAsync(a => a.IdAluno == usuario.IdUsuario);

        string? tipoUsuario = administrador ? "Administrador" : aluno ? "Aluno" : null;

        //Cria uma lista de claims com as informações do usuário autenticado
        //claims -> são informações do usuário que permitem identificar e cotrolar o acesso
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),

            new Claim(ClaimTypes.Name, usuario.Nome),

            new Claim(ClaimTypes.Email, usuario.Email),

            new Claim(ClaimTypes.Role, tipoUsuario)
        };

        var identidade = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        //representar o usuário autenticado
        //Classe do asp.net para representar o usuário
        var principal = new ClaimsPrincipal(identidade);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal
        );

        return RedirectToAction("Index", "Home");
    }
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Login");
    }
    [HttpGet]
    public IActionResult AcessoNegado()
    {
        return View();
    }
}

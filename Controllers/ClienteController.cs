using ClubeDaLeitura.WebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClubeLeitura_WebApp.Controllers
{
    public class ClienteController : Controller
    {
        public ClienteController()
        {
            
        }

        [HttpGet]
        public IActionResult Listar()
        {          
            Cliente[] Clientes = RepositorioCliente.SelecionarClientes();
            return View(Clientes);
        }

        [HttpGet]
        public IActionResult Cadastrar() 
        {       
            return View();
        }

        [HttpPost]
        public IActionResult Cadastrar(Cliente cliente)
        {
            RepositorioCliente.CadastrarCliente(cliente);
            return View("Listar");
        }

        public IActionResult Editar()
        {
            return View();
        }
    }
}

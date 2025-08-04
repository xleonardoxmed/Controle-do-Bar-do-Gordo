
namespace ClubeDaLeitura.WebApp.Models;

public class RepositorioCliente
{
    public static Cliente[] clientes = new Cliente[100];
    public static int contadorClientes = 0;

    public static void CadastrarCliente(Cliente novoCliente)
    {
        clientes[contadorClientes] = novoCliente;
        contadorClientes++;
        novoCliente.Id = contadorClientes;
    }

    public static bool EditarCliente(int idSelecionado, Cliente clienteAtualizado)
    {
        bool conseguiuEditar = false;

        for (int i = 0; i < clientes.Length; i++)
        {
            if (clientes[i] == null) continue;

            else if (clientes[i].Id == idSelecionado)
            {
                clientes[i].NomeCliente = clienteAtualizado.NomeCliente;
                clientes[i].NomeResponsavel = clienteAtualizado.NomeResponsavel;
                clientes[i].Telefone = clienteAtualizado.Telefone;

                conseguiuEditar = true;
            }
        }

        return conseguiuEditar;
    }

    public static bool ExcluirCliente(int idSelecionado)
    {
        bool conseguiuExcluir = false;

        for (int i = 0; i < clientes.Length; i++)
        {
            if (clientes[i] == null) continue;

            else if (clientes[i].Id == idSelecionado)
            {
                clientes[i] = null;

                conseguiuExcluir = true;
            }
        }

        return conseguiuExcluir;
    }

    public static Cliente[] SelecionarClientes()
    {
        return clientes;
    }

    public static Cliente SelecionarClientePorId(int idClienteSelecionado)
    {
        for (int i = 0; i < clientes.Length; i++)
        {
            Cliente cliente = clientes[i];

            if (cliente == null)
                continue;

            else if (cliente.Id == idClienteSelecionado)
                return cliente;
        }

        return null!;
    }

}

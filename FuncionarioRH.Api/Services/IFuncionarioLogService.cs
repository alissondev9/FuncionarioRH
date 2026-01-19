using FuncionarioRH.Api.Models;
using System.Threading.Tasks;

namespace FuncionarioRH.Api.Services
{
    public interface IFuncionarioLogService
    {
        Task RegistrarLogAsync(Funcionario funcionario, TipoAcao tipoAcao);
    }
}

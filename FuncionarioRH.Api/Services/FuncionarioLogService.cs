using Azure.Data.Tables;
using FuncionarioRH.Api.Models;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace FuncionarioRH.Api.Services
{
    public class FuncionarioLogService : IFuncionarioLogService
    {
        private readonly TableClient _tableClient;

        public FuncionarioLogService(IConfiguration configuration)
        {
            var connectionString = configuration["AzureTableStorage"];
            _tableClient = new TableClient(connectionString, "FuncionarioLogs");
            _tableClient.CreateIfNotExists();
        }

        public async Task RegistrarLogAsync(Funcionario funcionario, TipoAcao tipoAcao)
        {
            var log = new FuncionarioLog
            {
                Id = funcionario.Id,
                Nome = funcionario.Nome,
                Endereco = funcionario.Endereco,
                Ramal = funcionario.Ramal,
                EmailProfissional = funcionario.EmailProfissional,
                Departamento = funcionario.Departamento,
                Salario = funcionario.Salario,
                DataAdmissao = funcionario.DataAdmissao,
                TipoAcao = tipoAcao
            };

            await _tableClient.AddEntityAsync(log);
        }
    }
}

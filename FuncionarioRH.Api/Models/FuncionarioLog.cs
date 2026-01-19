using Azure;
using Azure.Data.Tables;
using System;

namespace FuncionarioRH.Api.Models
{
    public class FuncionarioLog : Funcionario, ITableEntity
    {
        public TipoAcao TipoAcao { get; set; }

        public string PartitionKey { get; set; } = "FuncionarioLog";
        public string RowKey { get; set; } = Guid.NewGuid().ToString();

        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }
}

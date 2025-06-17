using Nethereum.Contracts;

namespace wirachain_backend.Shared.Domain.Services.Blockchain;

public interface IEthereumService
{
    Task<Contract> GetContractByName(string contractName);
}
using Microsoft.Extensions.Options;
using Nethereum.Contracts;
using Nethereum.Web3;
using Nethereum.Web3.Accounts;
using wirachain_backend.Shared.Application.Requests.Blockchain;
using wirachain_backend.Shared.Domain.Managers;
using wirachain_backend.Shared.Integration.Ethereum.Domain.Events;
using wirachain_backend.Shared.Settings;

namespace wirachain_backend.Shared.Integration.Ethereum.Events;

public class GrantPermissionEventEmitter : IEventEmitter<GrantPermissionRequest>, IEventEmitter
{
    private readonly EthereumSettings _settings;
    private readonly IWalletManager _walletManager;
    private readonly HttpClient _httpClient;
    private readonly ILogger<GrantPermissionEventEmitter> _logger;

    public GrantPermissionEventEmitter(IOptions<EthereumSettings> options, IWalletManager walletManager,
        HttpClient httpClient, ILogger<GrantPermissionEventEmitter> logger)
    {
        _settings = options.Value;
        _walletManager = walletManager;
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task EmitEventAsync(int signerIndex, GrantPermissionRequest request)
    {
        var privateKey = _walletManager.GetAccountByIndex(signerIndex).PrivateKey;
        var account = new Account(privateKey);
        var blockchainBaseUrl = _settings.RpcUrl;
        var abiDispatcherUrl = _settings.AbiDispatcherUrl;

        // Port to enter to the blockchain node
        var web3 = new Web3(account, blockchainBaseUrl);
        
        var contractInSettings = _settings.Contracts["EventPermissions"];
        var contractAddress = contractInSettings.Address;
        
        // Retrieving ABI.
        var abiFromContract = await _httpClient.GetStringAsync($"{abiDispatcherUrl}/{contractInSettings.Path}");

        var contract = web3.Eth.GetContract(abiFromContract, contractAddress);

        Function function = contract.GetFunction("grantPatientPermission");

        // Transform GUID to String
        string patientGuidString = request.PatientId.ToString();

        // Estimate Gas
        var gasEstimate = await function.EstimateGasAsync(
            from: account.Address, gas: null, value: null,
            functionInput: [patientGuidString, request.ClinicId]);

        // Send transaction
        var txHash = await function.SendTransactionAsync(from: account.Address, gas: gasEstimate, value: null,
            functionInput: [patientGuidString, request.ClinicId]);
    }

    async Task IEventEmitter.EmitEventAsync(int signerIndex, object request) =>
        await EmitEventAsync(signerIndex, (GrantPermissionRequest)request);
}
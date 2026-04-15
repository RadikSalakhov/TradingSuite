// See https://aka.ms/new-console-template for more information
using Org.BouncyCastle.Crypto.Agreement.Srp;
using Solnet.Programs.Utilities;
using Solnet.Rpc;
using Solnet.Wallet;
using System.Buffers.Text;
using System.Security.Cryptography.X509Certificates;
using TradingCoins.Shared.Utilitis;

const string INTERNAL_PASSWORD = "{REPLACE_WITH_REAL_ONE}";

Console.WriteLine("Trading Coins Encryption Tool");

Console.Write("Enter string: ");

var sourceStr = Console.ReadLine();

if (string.IsNullOrWhiteSpace(sourceStr))
{
    Console.WriteLine("String Can't be empty");
    return;
}

string targetStr;
string checkStr;

string mnemonic;

try
{
    targetStr = EncryptionUtility.DecryptString(sourceStr, INTERNAL_PASSWORD);
    checkStr = EncryptionUtility.EncryptString(targetStr, INTERNAL_PASSWORD);

    mnemonic = targetStr;

    Console.WriteLine("Mode: Decryption");
}
catch
{
    targetStr = EncryptionUtility.EncryptString(sourceStr, INTERNAL_PASSWORD);
    checkStr = EncryptionUtility.DecryptString(targetStr, INTERNAL_PASSWORD);

    mnemonic = sourceStr;

    Console.WriteLine("Mode: Encryption");
}

Console.WriteLine($"Check: {checkStr}");

Console.WriteLine($"Target: {targetStr}");

var account = string.Empty;
decimal? balance = null;

try
{
    var rpcClient = ClientFactory.GetClient(Cluster.MainNet);

    var wallet = new Wallet(mnemonic);
    account = wallet.Account.PublicKey;

    var getBalanceResponse = await rpcClient.GetBalanceAsync(account);
    if (getBalanceResponse != null && getBalanceResponse.WasSuccessful)
        balance = SolHelper.ConvertToSol(getBalanceResponse.Result.Value);
}
catch
{
}
finally
{
    if (balance.HasValue)
        Console.WriteLine($"Account is Valid: {account} Balance: {balance.Value}");
    else
        Console.WriteLine("Account is NOT Valid");
}

Console.ReadLine();
BankTransferCOnfig bankTransferCOnfig = new BankTransferCOnfig();

double uangTransfer = 0;
double biayaTransfer = 0;
if (bankTransferCOnfig.config.lang == "en")
    {
        Console.WriteLine("Please insert the amount of money to transfer:");
        uangTransfer = Convert.ToDouble(Console.ReadLine());
    } else {
        Console.WriteLine("Masukkan jumlah uang yang akan di-transfer:");
        uangTransfer = Convert.ToDouble(Console.ReadLine());    
}

if (uangTransfer <= bankTransferCOnfig.config.transfer.threshold)
    {
        Console.WriteLine($"Transfer fee: {bankTransferCOnfig.config.transfer.low_fee}");
        biayaTransfer = bankTransferCOnfig.config.transfer.low_fee;
    } else {
        Console.WriteLine($"Transfer fee: {bankTransferCOnfig.config.transfer.high_fee}");
        biayaTransfer = bankTransferCOnfig.config.transfer.high_fee;
}

double totalBiya = uangTransfer+biayaTransfer;

if (bankTransferCOnfig.config.lang == "en")
{
    Console.WriteLine($"Transfer fee: {biayaTransfer} and {totalBiya}");
} else {
    Console.WriteLine($"Biaya transfer: {biayaTransfer} dan {totalBiya}");
}

Console.WriteLine("=>Transfer Fee = ");
Console.WriteLine("=>Amount = ");
Console.WriteLine("=>Select Transfer Method: ");


for (int i = 0; i <= 3; i++)
{
    Console.WriteLine($"{i+1}, {bankTransferCOnfig.config.methods[i]}");
}

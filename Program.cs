string FrasecomR, FraseComDislalia;
Console.Write("Texto:");
FrasecomR = Console.ReadLine();

FraseComDislalia = FrasecomR.Replace("r", "l");

Console.WriteLine(FraseComDislalia);
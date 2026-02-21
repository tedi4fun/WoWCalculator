


Console.Write(" Enter Character Name ");
string characterName = Console.ReadLine();
Console.Write(" Enter DMG");
int characterDMG = int.Parse(Console.ReadLine());
Console.Write(" Number of Attacks ");
int characterDPS = int.Parse(Console.ReadLine());

int warcraftLogs = characterDMG * characterDPS;
Console.WriteLine($"{characterName} Deals {warcraftLogs} Damage");


if (warcraftLogs <= 100 && warcraftLogs > 1)
{
    Console.WriteLine("🧙‍♂️👍 Mashallah");
}


if (warcraftLogs <= 300 && warcraftLogs > 100)
{
    Console.WriteLine("😎 Elhamdullillah");
}


if (warcraftLogs > 300) 
{
    Console.WriteLine("🦁💪AFERIM ORUSPU COCUGU");
}

if (warcraftLogs < 0)
{
    Console.WriteLine("setBossHPinf");
}
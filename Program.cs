// See https://aka.ms/new-console-template for more information

while (true)
{
    Console.WriteLine("Skriv in temperatur i grader celsius:");

    string? temperaturS1 = Console.ReadLine();
    bool success = int.TryParse(temperaturS1, out int temperaturN1); // her lages både success og temperaturN1
    if (success == false)
    {
        continue; //hopper over
    }
    if (temperaturN1 < -30)
    {
        Console.WriteLine("Du sier det er " + temperaturS1 + " grader celsius. BRRRR. Jeg ville blitt hjemme!");
    }
    if (temperaturN1 > -31 & temperaturN1 < -20)
    {
        Console.WriteLine("Du sier det er " + temperaturS1 + " grader celsius. Det er veldig kaldt!");
    }
    if (temperaturN1 > -21 & temperaturN1 < -10)
    {
        Console.WriteLine("Du sier det er " + temperaturS1 + " grader celsius.  Nå er det kaldt!");
    }
    if (temperaturN1 > -11 & temperaturN1 < 0)
    {
        Console.WriteLine("Du sier det er " + temperaturS1 + " grader celsius. Det er litt kaldt!");
    }
    if (temperaturN1 == 0)
    {
        Console.WriteLine("Du sier det er " + temperaturS1 + " grader celsius. 0 grader ja. Hva skal man si?");
    }
    if (temperaturN1 > 0 & temperaturN1 < 10)
    {
        Console.WriteLine("Du sier det er " + temperaturS1 + " grader celsius. bedre enn minus grader ihvertfall!");
    }
    if (temperaturN1 > 9 & temperaturN1 < 20)
    {
        Console.WriteLine("Du sier det er " + temperaturS1 + " grader celsius. Det begynner å bli litt varmt!");
    }
    if (temperaturN1 > 19 & temperaturN1 < 30)
    {
        Console.WriteLine("Du sier det er " + temperaturS1 + " grader celsius. Det begynner å bli litt varmt!");
    }
    if (temperaturN1 > 29 & temperaturN1 < 36)
    {
        Console.WriteLine("Du sier det er " + temperaturS1 + " grader celsius. Nå er det varmt!");
    }
    if (temperaturN1 > 35)
    {
        Console.WriteLine("Du sier det er " + temperaturS1 + " grader celsius. Nå er det veldig varmt! Pass på å få i deg nok væske.");
    }
    Console.WriteLine("Go again? (y/n): ");
    string? answer = Console.ReadLine();
    if (answer?.ToLower() == "y")
    {
        Console.WriteLine("Okay");
    }
    else
    {
        Console.WriteLine("Session ended");
        break;
    }
}
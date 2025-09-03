Console.WriteLine("ge mig ett tal mellan 1 och 100: ");
int tal = int.Parse(Console.ReadLine());
while (tal <= 102) 
{
    Console.WriteLine(tal + 1);
    tal = tal + 1;
    if (tal > 100)
    {
        break;  
    }
}


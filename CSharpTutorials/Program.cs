using System;

class Calculator1
{
    static void Main()
    {
        Console.Write("Enter your ID number: ");
        string ID = Console.ReadLine();

        if (!(string.IsNullOrEmpty(ID) && ID.Length > 15))


        {
            int gender = int.Parse(ID[6].ToString());

            if (gender < 5)
                Console.WriteLine("gender: Female");
            else
                Console.WriteLine("Gender: Male");
        }

        else
        {
            Console.WriteLine("Nomoro Yewe ase yona");
        }
    }
}

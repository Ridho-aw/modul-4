using System;
public class Program
{
    enum DoorState
    {
        Terkunci, terbuka, Keluar
    }
    public static void Main()
    {
        
        DoorTransition();
    }

    public static void DoorTransition()
    {
        DoorState state = DoorState.Terkunci;
        string[] doorEvent = { "Buka Pintu", "Kunci Pintu", "Keluar"};
        while (state != DoorState.Keluar)
        {
            Console.WriteLine($"Pintu {state}");
            Console.WriteLine("");
            Console.Write("event : ");

            string command = Console.ReadLine();
            Console.WriteLine("");

            switch (state)
            {
                case DoorState.Terkunci:
                    if (command == doorEvent[0])
                    {
                        state = DoorState.terbuka;
                    }
                    else
                    {
                        state = DoorState.Terkunci;
                    }
                    break;
                case DoorState.terbuka:
                    if (command == doorEvent[1])
                    {
                        state = DoorState.Terkunci;
                    }
                    else if (command == doorEvent[2])
                    {
                        state = DoorState.Keluar;
                    }
                    else
                    {
                        state = DoorState.terbuka;
                    }
                    break;
            }
        }
    }
}
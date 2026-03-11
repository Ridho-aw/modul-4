using System;
public class Program
{
    private static int[] KodePos = {40266, 40287, 40267, 40256, 40287, 40286, 40286, 40286, 40272, 40274, 40273};
    public enum Kelurahan
    {
        Batununggal, Kujangsari, Mengger, Wates, Cijaura, Jatisari, Margasari, sekejati, Kebonwaru, Maleer, Samoja
    }
    public static void Main()
    {
        int pos = 0;
        int gkodePos;
        foreach (Kelurahan kel in Enum.GetValues(typeof(Kelurahan)))
        {
            Console.WriteLine(kel.ToString());
        }
        Console.Write("Masukan kelurahan : ");
        String mKelurahan = Console.ReadLine();
        foreach (Kelurahan kel in Enum.GetValues(typeof(Kelurahan)))
        {
            if (mKelurahan.Equals(kel.ToString()))
            {
                gkodePos = getKodePos(pos);
                Console.WriteLine($"Kelurahan {mKelurahan} Kode Pos {gkodePos}");
                break;
            }
            else
            {
                pos++;
            }
        }
    }

    private static int getKodePos(int pos)
    {
        return KodePos[pos];
    }
}
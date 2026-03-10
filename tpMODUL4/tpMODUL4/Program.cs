using System;
public class Program
{

    private static int[] KodePos = {40266, 40287, 40267, 40256, 40287, 40286, 40286, 40272, 40274, 40273};
    public enum Kelurahan
    {
        Batununggal, Kujangsari, Mengger, Wates, Cijaura, Jatisari, Margasari, Kebonwaru, Maleer, Samoja
    }
    public static void Main()
    {
        var mKelurahan =  
    }

    private static int getKodePos(Kelurahan pos)
    {
        return KodePos[(int)pos];
    }
}
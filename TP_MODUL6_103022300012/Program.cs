using System;

class SayaMusicTrack
{
    private int id;
    private string title;
    private int playCount;

    public SayaMusicTrack(string title)
    {
        if (string.IsNullOrEmpty(title))
        {
            throw new ArgumentException("Title tidak boleh null atau kosong.");
        }

        if (title.Length > 100)
        {
            throw new ArgumentException("Title tidak boleh lebih dari 100 karakter.");
        }

        Random random = new Random();
        this.id = random.Next(10000, 100000);
        this.title = title;
        this.playCount = 0;
    }

    public void IncreasePlayCount(int count)
    {
        if (count < 0)
        {
            throw new ArgumentException("Play count tidak boleh negatif.");
        }

        if (count > 10000000)
        {
            throw new ArgumentException("Penambahan play count maksimal 10.000.000.");
        }

        try
        {
            checked
            {
                playCount += count;
            }
        }
        catch (OverflowException)
        {
            Console.WriteLine("Terjadi overflow: play count melebihi batas integer.");
        }
    }

    public void PrintTrackDetails()
    {
        Console.WriteLine("ID Track    : " + id);
        Console.WriteLine("Title Track : " + title);
        Console.WriteLine("Play Count  : " + playCount);
        Console.WriteLine();
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            SayaMusicTrack lagu1 = new SayaMusicTrack("Nina");
            SayaMusicTrack lagu2 = new SayaMusicTrack("Hati-Hati di Jalan");
            SayaMusicTrack lagu3 = new SayaMusicTrack("Sial");
            SayaMusicTrack lagu4 = new SayaMusicTrack("Tak Segampang Itu");
            SayaMusicTrack lagu5 = new SayaMusicTrack("Evaluasi");

            lagu1.IncreasePlayCount(5000);
            lagu2.IncreasePlayCount(12000);
            lagu3.IncreasePlayCount(300000);
            lagu4.IncreasePlayCount(7500000);
            lagu5.IncreasePlayCount(9999999);

            lagu1.PrintTrackDetails();
            lagu2.PrintTrackDetails();
            lagu3.PrintTrackDetails();
            lagu4.PrintTrackDetails();
            lagu5.PrintTrackDetails();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
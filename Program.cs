using MoreCSharpIntro;
internal class Program
{
    private static void Main(string[] args)
    {
        PrintStuff ps = new PrintStuff("KR");


        string name = "";

        System.Console.WriteLine("Please enter your name: ");
        name = System.Console.ReadLine();

        ps.PrintName(name);

    }


}
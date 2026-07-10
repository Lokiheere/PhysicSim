namespace Physics;

internal class MainClass
{
    public static void Main(string[] args)
    {
        using (var pipeline = new Pipeline(800, 600, "My physics lab"))
        {
            pipeline.Run();
        }
    }
}
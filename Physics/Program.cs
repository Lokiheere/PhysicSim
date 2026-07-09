namespace Physics
{
	class MainClass
	{
		public static void Main(string[] args)
		{
			using (Pipeline pipeline = new Pipeline(800, 600, "My physics lab")) {
				pipeline.Run();
			}
		}
	}
}
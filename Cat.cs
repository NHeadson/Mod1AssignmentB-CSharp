namespace AdvJavaAnimals
{
    public class Cat : ITalkable
    {
        public int MiceCaught { get; }
        public string Name { get; }

        public Cat(int miceCaught, string name)
        {
            MiceCaught = miceCaught;
            Name = name;
        }

        public string Talk() => $"Meow! ({MiceCaught} mice)";
    }
}

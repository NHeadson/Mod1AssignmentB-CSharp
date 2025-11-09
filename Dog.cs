namespace AdvJavaAnimals
{
    public class Dog : ITalkable
    {
        public bool IsGoodBoy { get; }
        public string Name { get; }

        public Dog(bool isGoodBoy, string name)
        {
            IsGoodBoy = isGoodBoy;
            Name = name;
        }

        public string Talk() => IsGoodBoy ? "Woof! (good dog)" : "Woof! (bad dog)";
    }
}

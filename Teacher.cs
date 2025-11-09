namespace AdvJavaAnimals
{
    public class Teacher : ITalkable
    {
        public int Age { get; }
        public string Name { get; }

        public Teacher(int age, string name)
        {
            Age = age;
            Name = name;
        }

        public string Talk() => $"('I am {Age} years old. Please stop asking...')";
    }
}

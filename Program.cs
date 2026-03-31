using System.Data;

namespace _01
{
    internal class Progran
    {
        static void Main(string[] args)
        {
            Student joe, mary;
            joe = new Student(1234, "AAA", 92, 88);

            Console.WriteLine(joe.GetStudent());
            //Console.WriteLine(Student.count.ToString());
            mary = new Student(1234, "AAA", 92, 88);

            //WriteLine(mary.count.Tostring());

            Console.WriteLine(Student.count.ToString());
        }
    }
}

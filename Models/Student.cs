namespace MyApp
{
    public class Student
    {
        public string Fullname { get; set; }
        public int Age { get; set; }
        public Student()
        {

        }
        public Student(string fullname, int age)
        {
            Fullname = fullname;
            Age = age;
        }

        public override string ToString()
        {
            return $"Fullname: {Fullname}, Age: {Age}";
        }
    }
}

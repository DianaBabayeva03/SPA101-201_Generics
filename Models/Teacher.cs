namespace MyApp
{
    public class Teacher:Person, IRun
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public Teacher()
        {
            
        }

        public void Run()
        {
            throw new NotImplementedException();
        }
    }
}
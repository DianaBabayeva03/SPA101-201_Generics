namespace MyApp
{
    public class DataStorage<T>
      where T : class
    {
        private List<T> items = new List<T>();

        public void AddItem(T item)
        {
            items.Add(item);
        }
        public void PrintAll()
        {
            foreach (var item in items)
            {
                Console.WriteLine(item);
            }
        }
    }
}
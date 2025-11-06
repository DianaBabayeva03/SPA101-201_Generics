namespace MyApp
{

    //constraint
    class AddToArray<T,U>
    //    where T : class
    // where T : struct
    // where T : new()
    // where T : Person 
    // where T : interfacein adi
    where T:U
    {
        public T[] arr;
        public AddToArray()
        {
            arr = new T[0];
        }
        public void AddElement(T item)
        {
            Array.Resize(ref arr, arr.Length + 1);
            arr[arr.Length - 1] = item;
        }
        public void Print()
        {
            foreach (T item in arr)
            {
                Console.WriteLine(item);
            }
        }

    }
}



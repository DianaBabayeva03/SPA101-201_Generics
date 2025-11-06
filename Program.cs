using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace MyApp
{
  internal class Program
  {
    static void Main()
    {
      // MyIntClass myIntClass = new MyIntClass();
      // myIntClass.AddElement(5);
      // myIntClass.AddElement(10);
      // myIntClass.AddElement(15);
      // myIntClass.Print();

      // MyStringClass myStringClass = new MyStringClass();
      // myStringClass.AddElement("Salam");
      // myStringClass.AddElement("Dunya");
      // myStringClass.AddElement("!");
      // myStringClass.Print();

      // AddToArray<int, object> myIntClass = new AddToArray<int, object>();
      // myIntClass.AddElement(5);
      // myIntClass.AddElement(10);
      // myIntClass.AddElement(15);
      // myIntClass.Print();

      // AddToArray<string, object> myStringClass = new AddToArray<string, object>();
      // myStringClass.AddElement("Salam");
      // myStringClass.AddElement("Dunya");
      // myStringClass.AddElement("!");
      // myStringClass.Print();

      // AddToArray<Student, object> myStudentClass = new AddToArray<Student, object>();
      // myStudentClass.AddElement(new Student("Kamran", 20));
      // myStudentClass.AddElement(new Student("Aysel", 22));
      // myStudentClass.AddElement(new Student("Rashad", 21));
      // myStudentClass.Print();

      // AddToArray<Teacher, object> myTeacherClass = new AddToArray<Teacher, object>();
      // myTeacherClass.AddElement(new Teacher());
      // myTeacherClass.AddElement(new Teacher());
      // myTeacherClass.Print();






      // DataStorage<T> class-ında:

      // List<T> tipində items adlı özəl (private) siyahı olsun.

      // AddItem(T item) metodu olsun – siyahıya element əlavə etsin.

      // PrintAll() metodu olsun – siyahıdakı bütün elementləri ekrana çap etsin.

      // Student adlı ayrıca bir class yaradın:

      // Property-lər: FullName (string), Age (int)

      // ToString() metodunu override edin ki, obyekt ekrana “Ad Soyad, Yaş yaş” formatında çap olunsun.

      // Main() metodunda:

      // DataStorage<Student> tipindən obyekt yaradın.

      // Ən azı 2 tələbə əlavə edin (AddItem() ilə).

      // PrintAll() metodu ilə tələbələrin siyahısını ekrana çıxarın.
DataStorage<Student> studentStorage = new DataStorage<Student>();
      studentStorage.AddItem(new Student("Kamran", 20));
      studentStorage.AddItem(new Student("Aysel", 22));
      studentStorage.PrintAll(); 
    } 
  }
}
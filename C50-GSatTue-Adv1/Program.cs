using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSatTue_Adv1
{
    #region Question 1
    //What is a generic class? Why use generics?
    
    //A generic class is a class with a type parameter, such as T,
    //that is replaced by a real type when you use it.
    //Generics give three benefits:
    //Type safety: wrong types are caught at compile time.
   //Reuse: one class works with many types.
  //Performance: value types avoid boxing, and no casts are needed.

    #endregion
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}

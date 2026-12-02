namespace GenericsFacrotyMethod
{
    public class MyClass<T> where T : new() //Тип повинен мати публічний конструктор без параметрів.
    {
        public static T FacrotyMethod()
        {
            return  new T();
        }
    }
}

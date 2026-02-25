namespace OOP03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part01

            #endregion
            #region Q1
            // a)Composition ,because the parts cannot exist without the whole

            // b)Association , because they are connected but independent

            // c) Inheritance ,because Dog is a type of Animal

            // d) Aggregation ,because players can exist separately

            // e) Dependency , because it is temporary usage
            #endregion
            #region Q2
            // a)
            // - a child class in a different assembly CAN access it,
            //   but only through inheritance (inside the derived class)

            // - it can't be accessed from outside using an object instance

            // b)
            // protected internal:
            // accessible from:
            // - any class in the same assembly
            // - oR any derived class

            // private protected:
            // Accessible only:
            // - inside the same assembly
            // - only in derived classes

            // c)
            // sealed class:
            // - can't be inherited 

            // sealed method:
            // - must be inside an overridden method
            // - prevents further overriding in child classes


            // d)
            // yes, we can create an object using new
            // because sealed only prevents inheritance,it doesn't prevent object creation

            #endregion
            #region part02
            #endregion
        }
    }
}

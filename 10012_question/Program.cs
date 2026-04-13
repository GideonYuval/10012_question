using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10012_question
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // סעיף א
            A a = new A();
            B b = new B();
            C c = new C();
            D d = new D();
            E e = new E();
            Console.WriteLine(GetType(a)); //should print 1
            Console.WriteLine(GetType(b)); //should print 2
            Console.WriteLine(GetType(c)); //should print 3
            Console.WriteLine(GetType(d)); //should print 4
            Console.WriteLine(GetType(e)); //should print 5




            //סעיף ב

            A a1 = new B();
            A a2 = new E();
            A a3 = new D();
            A a4 = new D(5);
            A a5 = new D(3, 7);


        }

        //assume - m is of type A/B/C/D/E
        //if m is type A, return 1. type B - return 2...type E - return 5
        //implement only using GetX, Bar and Foo. No usage of is, as and Object class methods allowed
        public static int GetType(Object m)
        {
            return 0;

        }



    }

    public class A
    {
        protected int x;
        public A()
        {
            this.x = 9;
            Console.WriteLine("A.x = " + this.x);
        }
        public A(int x)
        {
            this.x = x;
            Console.WriteLine("A.x = " + this.x);
        }
        public int GetX() { return this.x; }
        public virtual int Foo() { return this.x; } //return 9
    }

    public class B : A
    {
        public B() : base() { }
        public B(int x) : base(x) { }
        public override int Foo() { return this.x + 1; } //return 10
    }

    public class C : B
    {
        public C() : base() { }
        public C(int x) : base(x) { }
        public override int Foo() { return this.x + 2; }
        public virtual int Bar() { return this.x; }
    }

    public class D : C
    {
        public D() : base()
        {
            this.x++;
            Console.WriteLine("D.x = " + this.x);
        }
        public D(int x) : base(x)
        {
            Console.WriteLine("D.x = " + this.x);
        }
        public D(int x, int y) : base()
        {
            this.x = this.x + x + y;
            Console.WriteLine("D.x = " + this.x);
        }
        public override int Foo() { return this.x - 1; }
    }

    public class E : C
    {
        public E() : base() { }
        public override int Bar() { return this.x + 1; }
    }

}

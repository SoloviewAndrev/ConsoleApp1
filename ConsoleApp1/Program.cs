using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        class Person
        {
            public Person (string n,int a )
            {
                this.n = n;
                this.a = a;
            }
            public string n { get; set; }
            public int a { get; set; }
            public void ShowInfo()
            {
                Console.WriteLine("Молодой человек: имя - {0},возраст - {1}", n, a);
            }
        }

        class student : Person
        {
            public student(string n, int a, string c, int k): base(n, a)
            {
                if (k > 0) M = k;
                this.c = c;
            }
            public int M { get; set; } 
            public string c { get; set; }
            public new void ShowInfo()
            {
                Console.WriteLine("Студент: имя - {0},возраст - {1},колледж - {2}, курс -{3}", n, a,c,M);

            }
        }
        class worker : Person
        {
            public worker(string n, int a, string w) : base(n, a)
            {
                this.w = w;
            }
            public string w { get; set; }
            public new void ShowInfo()
            {
                Console.WriteLine("Рабочий: имя - {0},возраст - {1},место работы - {2}", n, a, w);
            }
        }

        static void Main(string[] args)
        {
            Person q = new Person("Саша", 30);
            student z = new student("Андрей", 19, "1 - МОК", 3);
            worker p = new worker("Артур", 20, "Freeлайинсер");
            q.ShowInfo();
            z.ShowInfo();
            p.ShowInfo();

            Console.ReadKey();
        }
    }
}

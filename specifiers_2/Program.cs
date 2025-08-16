using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace specifiers_2
{
    public class all
    {
        private void step1()
        {
            Console.WriteLine("this is private");
        }
        protected void step2()
        {
            Console.WriteLine("this is protected");
        }
        internal void step3()
        {
            Console.WriteLine("this is internal");
        }
        protected internal void step4()
        {
            Console.WriteLine("this is protected internal");
        }
        public void step5()
        {
            Console.WriteLine("this is public");
        }
        static void Main(string[] args)
        {
            all o= new all();   
            o.step1();o.step2();o.step3();o.step4();o.step5();
        }
    }
}

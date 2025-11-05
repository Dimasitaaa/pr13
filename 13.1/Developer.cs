using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13._1
{
    internal class Developer: Employee
    {
        private string language;
        public string Language
        {
            get { return language; }
            set { language = value; }
        }
        public Developer(string name, string post, double salary, string data, string language) : base(name, post, salary, data)
        {
            Language = language;
        }
        public void WriteCode()
        {
            Console.WriteLine($"Пишет код на {Language}");
        }
    }
}

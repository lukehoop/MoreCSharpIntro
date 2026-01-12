using System;
using System.Collections.Generic;
using System.Text;

namespace MoreCSharpIntro
{
    internal class PrintStuff
    {
        private string language;
        // constructor
        public PrintStuff()
        {
            language = "EN";
        }
        public PrintStuff(string temp)
        {
            language = temp;
        }
        public void PrintName(string n)
        {
            if (language == "EN")
            {
                System.Console.WriteLine("Hello, " + n + "!");
            }
            if (language == "KR")
            {
                System.Console.WriteLine("onyong, " + n + "!");
            }

        }
    }
}

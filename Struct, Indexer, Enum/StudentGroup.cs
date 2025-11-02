using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Struct__Indexer__Enum
{
    public class StudentGroup
    {
        private string[] students = new string[5];
        // private string[] students1 = new string[5];

        public string this[int index]
        {
            get
            {
                if (index < 0 || index >= students.Length)
                {
                    System.Console.WriteLine("Index out of range");
                    return null;
                }
                return students[index];
            }
            set
            {
                if (index < 0 || index >= students.Length)
                {
                    System.Console.WriteLine("Index out of range for set operation");
                }
                else
                    students[index] = value;
            }
        }
        // public string this[string index]
        // {
        //     get
        //     {
        //         return default;
        //     }
        //     set
        //     {
        //         return;
        //     }
        // }
    }
}
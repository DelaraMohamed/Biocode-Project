using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace My_project
{
    internal class DNA
    {
        private string dNASequence;
        //property to make encapsulation in case incorrect data is entered
        public string DNAsequence
        {
            set
            {
                if (value.Length == 0 || !value.All(C => "ACGT".Contains(C)))
                {
                    Console.WriteLine("Invalid DNA sequence. Only A, C, G, and T are allowed.");
                    return;
                }
                foreach(char b in value)
                {
                    if (b == 'U')
                    {
                       MessageBox.Show("Invalid DNA sequence. RNA base 'U' is not allowed in DNA.");
                        return;
                    }
                    
                }
             
                    dNASequence = value;
            }
            get
            {
                return dNASequence;
            }
        }
        //constructor to initialize the DNA sequence
        public DNA(string dNASequence)
        {
            DNAsequence = dNASequence; //BT5D EL DNA SEQUENCE USING THE PROPERTY TO VALIDATE IT
        }
        // method
        public string transcribe()
        {
            return dNASequence.Replace('T', 'U'); //BT7WLO L RNA SEQUENCE REPLACE T WITH U
        }
    }
} 

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace My_project
{
    internal class DNAComplement
    {
       

        public String GetComplement(string dnaSequence)
        {
            StringBuilder complement = new StringBuilder();
            foreach (char baseUnit in dnaSequence)
            {
                switch (baseUnit)
                {
                    case 'A': complement.Append('T'); break;
                    case 'T': complement.Append('A'); break;
                    case 'C': complement.Append('G'); break;
                    case 'G': complement.Append('C'); break;
                    default:
                        throw new ArgumentException($"Invalid DNA base: {baseUnit}");
                }
            }
            return complement.ToString();
        }
    }
}

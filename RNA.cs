using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace My_project
{
    internal class RNA
    {
        private string rNASequence;
        //property
        public string RNASequence
        {
            
            get //Read only
            {
                return rNASequence;
            }
        }
        public string[] translate (string rnaSequence)
        {
            int codonCount = rnaSequence.Length / 3; //7sbt 3dd el codon fe el RNAstrand
                string[] codon = new string [codonCount]; //3mlt array shila 3dd el codons
            for (int i = 0; i <=rnaSequence.Length-3; i += 3) //3mlt loop atl3 mnha kol tlata codon swa
            {
                    string currentcodon = rnaSequence.Substring(i, 3); //bt5d el current codon 3n treek el substring bdyto mn awl el i l7d tlata w y2s
                    string aminoAcid = CodonTable.GetAminoAcid(currentcodon); //Btdwr 3la EL AMINO ACID

                codon[i / 3] = aminoAcid; //3shan ana 3nde fe el codon b5d tlata tlata lkn el array el ana 3mlha
                                          //  bt3d 3ady 0,1,2 ..&so on fnaa3iza awl codon yb2a index 0 w tanny 1
               

            }
            return codon;
        }
    }
}

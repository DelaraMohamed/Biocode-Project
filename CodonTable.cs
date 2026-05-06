using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace My_project
{
    internal class CodonTable
    {
        private static readonly Dictionary<string, string> codonToAminoAcid = new Dictionary<string, string>
        { 
        // Alanine
        {"GCU", "Alanine"}, {"GCC", "Alanine"}, {"GCA", "Alanine"}, {"GCG", "Alanine"},
        // Arginine
        {"CGU", "Arginine"}, {"CGC", "Arginine"}, {"CGA", "Arginine"}, {"CGG", "Arginine"}, {"AGA", "Arginine"}, {"AGG", "Arginine"},
        // Asparagine
        {"AAU", "Asparagine"}, {"AAC", "Asparagine"},
        // Aspartic Acid
        {"GAU", "Aspartic Acid"}, {"GAC", "Aspartic Acid"},
        // Cysteine
        {"UGU", "Cysteine"}, {"UGC", "Cysteine"},
        // Glutamine
        {"CAA", "Glutamine"}, {"CAG", "Glutamine"},
        // Glutamic Acid
        {"GAA", "Glutamic Acid"}, {"GAG", "Glutamic Acid"},
        // Glycine
        {"GGU", "Glycine"}, {"GGC", "Glycine"}, {"GGA", "Glycine"}, {"GGG", "Glycine"},
        // Histidine
        {"CAU", "Histidine"}, {"CAC", "Histidine"},
        // Isoleucine
        {"AUU", "Isoleucine"}, {"AUC", "Isoleucine"}, {"AUA", "Isoleucine"},
        // Leucine
        {"UUA", "Leucine"}, {"UUG", "Leucine"}, {"CUU", "Leucine"}, {"CUC", "Leucine"}, {"CUA", "Leucine"}, {"CUG", "Leucine"},
        // Lysine
        {"AAA", "Lysine"}, {"AAG", "Lysine"},
        // Methionine (START)
        {"AUG", "Methionine"},
        // Phenylalanine
        {"UUU", "Phenylalanine"}, {"UUC", "Phenylalanine"},
        // Proline
        {"CCU", "Proline"}, {"CCC", "Proline"}, {"CCA", "Proline"}, {"CCG", "Proline"},
        // Serine
        {"UCU", "Serine"}, {"UCC", "Serine"}, {"UCA", "Serine"}, {"UCG", "Serine"}, {"AGU", "Serine"}, {"AGC", "Serine"},
        // Threonine
        {"ACU", "Threonine"}, {"ACC", "Threonine"}, {"ACA", "Threonine"}, {"ACG", "Threonine"},
        // Tryptophan
        {"UGG", "Tryptophan"},
        // Tyrosine
        {"UAU", "Tyrosine"}, {"UAC", "Tyrosine"},
        // Valine
        {"GUU", "Valine"}, {"GUC", "Valine"}, {"GUA", "Valine"}, {"GUG", "Valine"},
        // STOP Codons
        {"UAA", "STOP"}, {"UAG", "STOP"}, {"UGA", "STOP"}
    };

            public static string GetAminoAcid(string codon)
            {
                string upperCodon = codon.ToUpper().Trim();
                if (codonToAminoAcid.ContainsKey(upperCodon))
                {
                return codonToAminoAcid[upperCodon];
                }
                return "Unknown";
           
        }
        
        
    }
}


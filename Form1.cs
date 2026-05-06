using System.Text;
using System.Windows.Forms;
using ScottPlot;
using System.Drawing;
using System;


namespace My_project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }




        private void LbLRNA_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            formsPlotDNA.Plot.FigureBackground.Color = ScottPlot.Color.FromHex("#1c1c1c");
            formsPlotDNA.Plot.Axes.Color(ScottPlot.Color.FromHex("#ffffff"));
            formsPlotDNA.Refresh();
            

        }

        private void txtDNA_TextChanged(object sender, EventArgs e)
        {

        }

        private void DNACode_Click(object sender, EventArgs e)
        {
        }

        private void btnComplement_Click(object sender, EventArgs e)
        {
            DNAComplement CTool = new DNAComplement();
            string dnaInput = txtDNA.Text.ToUpper();
            DNAComplement dna = new DNAComplement();
            string complement = CTool.GetComplement(dnaInput);
            textBox1.Text = "Complement: " + complement;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string dnaInput = txtDNA.Text.ToUpper().Trim();
            if (string.IsNullOrEmpty(dnaInput))
            {
                MessageBox.Show("Please enter DNA sequence first!");
                return;
            }

            int N = dnaInput.Length;
            double[] xs = new double[N];
            double[] ys1 = new double[N];
            double[] ys2 = new double[N];

            for (int i = 0; i < N; i++)
            {
                xs[i] = i;
                double angle = i * 0.7;
                ys1[i] = Math.Sin(angle);
                ys2[i] = Math.Sin(angle + Math.PI);
            }

            formsPlotDNA.Plot.Clear();

            for (int i = 0; i < N; i++)
            {
                double[] barX = { i, i };
                double[] barY = { ys1[i], ys2[i] };
                var bridge = formsPlotDNA.Plot.Add.ScatterLine(barX, barY);
                bridge.Color = ScottPlot.Color.FromHex("#33ffffff");
                bridge.LineWidth = 1;

                var txt1 = formsPlotDNA.Plot.Add.Text(dnaInput[i].ToString(), i, ys1[i]);
                txt1.Color = ScottPlot.Color.FromHex("#000080");
                txt1.Size = 20;
                txt1.Bold = true;
                txt1.Alignment = ScottPlot.Alignment.LowerCenter;
                txt1.OffsetY = 15;

                char comp = dnaInput[i] == 'A' ? 'T' : dnaInput[i] == 'T' ? 'A' : dnaInput[i] == 'C' ? 'G' : 'C';

                var txt2 = formsPlotDNA.Plot.Add.Text(comp.ToString(), i, ys2[i]);
                txt2.Color = ScottPlot.Color.FromHex("#000080");
                txt2.Size = 20;
                txt2.Bold = true;
                txt2.Alignment = ScottPlot.Alignment.UpperCenter;
                txt2.OffsetY = -15;
            }

            var line1 = formsPlotDNA.Plot.Add.Scatter(xs, ys1);
            line1.Color = new ScottPlot.Color(0, 255, 255);
            line1.LineWidth = 2;
            line1.MarkerSize = 5;

            var line2 = formsPlotDNA.Plot.Add.Scatter(xs, ys2);
            line2.Color = new ScottPlot.Color(255, 105, 180);
            line2.LineWidth = 2;
            line2.MarkerSize = 5;

            formsPlotDNA.Plot.Title($"DNA Double Helix with Base Pairing ({N} BP)");
            formsPlotDNA.Plot.Axes.Margins(0.1, 0.5);
            formsPlotDNA.Plot.HideGrid();

            formsPlotDNA.Refresh();
        }
        private void btnShowRNA_Click(object sender, EventArgs e)
        {

            string rnaSeq = LbLRNA.Text.Replace("RNA Sequence: ", "").Trim().ToUpper();
            if (string.IsNullOrEmpty(rnaSeq)) return;

            int N = rnaSeq.Length;
            double[] xs = new double[N];
            double[] ys = new double[N];

            for (int i = 0; i < N; i++)
            {
                xs[i] = i;
                ys[i] = Math.Sin(i * 0.7);
            }

            formsPlotDNA.Plot.Clear();

            for (int i = 0; i < N; i++)
            {
                var txt = formsPlotDNA.Plot.Add.Text(rnaSeq[i].ToString(), i, ys[i]);
                txt.Color = ScottPlot.Color.FromHex("#000080");
                txt.Size = 18;
                txt.Bold = true;
                txt.Alignment = ScottPlot.Alignment.LowerCenter;
                txt.OffsetY = 15;
            }

            var line = formsPlotDNA.Plot.Add.Scatter(xs, ys);
            line.Color = ScottPlot.Color.FromHex("#00FFFF");
            line.LineWidth = 3;
            line.MarkerSize = 6;
            formsPlotDNA.Plot.Title($"RNA Sequence ({N} Nucleotides)");
            formsPlotDNA.Plot.Axes.Margins(0.1, 0.5);
            formsPlotDNA.Plot.HideGrid();
            formsPlotDNA.Refresh();
        }
        private void formsPlot2_Load(object sender, EventArgs e)
        {

        }


        private void btnShowProtein_Click(object sender, EventArgs e)
        {
            string proteinSeq = "";

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[1].Value != null)
                    proteinSeq += row.Cells[1].Value.ToString();
            }

            if (string.IsNullOrEmpty(proteinSeq)) return;

            int N = proteinSeq.Length;
            double[] xs = new double[N];
            double[] ys = new double[N];

            for (int i = 0; i < N; i++)
            {
                xs[i] = i;
                ys[i] = Math.Sin(i * 0.5);
            }

            formsPlotDNA.Plot.Clear();

            for (int i = 0; i < N; i++)
            {
                var txt = formsPlotDNA.Plot.Add.Text(proteinSeq[i].ToString(), i, ys[i]);
                txt.Color = ScottPlot.Color.FromHex("#000080");
                txt.Size = 16;
                txt.Bold = true;
                txt.Alignment = ScottPlot.Alignment.LowerCenter;
                txt.OffsetY = 15;
            }

            var line = formsPlotDNA.Plot.Add.Scatter(xs, ys);
            line.Color = ScottPlot.Color.FromHex("#00FFFF");
            line.LineWidth = 3;
            line.MarkerSize = 6;

            formsPlotDNA.Plot.Title($"Protein Sequence ({N} Amino Acids)");
            formsPlotDNA.Plot.Axes.Margins(0.1, 0.5);
            formsPlotDNA.Plot.HideGrid();
            formsPlotDNA.Refresh();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnTranslate_Click_1(object sender, EventArgs e)
        {
            //BT5D EL RNA SEQ MN EL LABEL
            dataGridView1.Rows.Clear();
            RNA rna = new RNA(); //object
            string rnaSequence = LbLRNA.Text.Replace("RNA Sequence: ", "");
            if (string.IsNullOrEmpty(rnaSequence))
            {
                MessageBox.Show("Please transcribe DNA to RNA first.");
                return;
            }

            int codonCount = rnaSequence.Length / 3; //7sbt 3dd el codon fe el RNAstrand
            string[] codon = new string[codonCount]; //3mlt array shila 3dd el codons
            for (int i = 0; i <= rnaSequence.Length - 3; i += 3) //3mlt loop atl3 mnha kol tlata codon swa
            {
                string currentcodon = rnaSequence.Substring(i, 3); //bt5d el current codon 3n treek el substring bdyto mn awl el i l7d tlata w y2s
                string aminoAcid = CodonTable.GetAminoAcid(currentcodon); //Btdwr 3la EL AMINO ACID

                codon[i / 3] = aminoAcid; //3shan ana 3nde fe el codon b5d tlata tlata lkn el array el ana 3mlha
                                          //  bt3d 3ady 0,1,2 ..&so on fnaa3iza awl codon yb2a index 0 w tanny 1


            }
            string[] AminoAcids = rna.translate(rnaSequence);

            for (int i = 0; i <= rnaSequence.Length - 3; i += 3)
            {

                string currentCodon = rnaSequence.Substring(i, 3);


                string aminoAcid = CodonTable.GetAminoAcid(currentCodon);

                dataGridView1.Rows.Add(currentCodon, aminoAcid);

            }
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
            LbLRNA.Focus();

        }

        private void btnTranscribe_Click_1(object sender, EventArgs e)
        {
            string dnaInput = txtDNA.Text.ToUpper(); //BT5D EL DNA SEQUENCE MN EL TEXTBOX W 7AWLO L UPPERCASe
            DNA dna = new DNA(dnaInput); //BT5D EL DNA OBJECT                                   //BT7WLO L RNA SEQUENCE REPLACE T WITH U
            LbLRNA.Text = "RNA Sequence: " + dna.transcribe(); //BT3RDO F EL LABEL TO SHOW THE RNA SEQUENCE

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

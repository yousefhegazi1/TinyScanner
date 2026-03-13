using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace TinyScanner
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            dgvTokens.Rows.Clear();

            string code = txtInput.Text;

            string pattern =
              @"(/\*.*?\*/)|" +
              @"(\bint\b|\bfloat\b|\bstring\b|\bread\b|\bwrite\b|\brepeat\b|\buntil\b|\bif\b|\belseif\b|\belse\b|\bthen\b|\breturn\b|\bendl\b)|" +
              @"(""[^""]*"")|" +
              @"([a-zA-Z][a-zA-Z0-9]*)|" +
              @"([0-9]+(\.[0-9]+)?)|" +
              @"(:=)|" +
              @"(\+|\-|\*|\/)|" +
              @"(<>|<|>|=)|" +
              @"(&&|\|\|)|" +
              @"(;|,|\(|\)|\{|\})";

            MatchCollection matches = Regex.Matches(code, pattern);

            foreach (Match m in matches)
            {
                string token = m.Value;
                string type = "";

                if (Regex.IsMatch(token, @"\b(int|float|string|read|write|repeat|until|if|elseif|else|then|return|endl)\b"))
                    type = "Keyword";
                else if (Regex.IsMatch(token, @"^[a-zA-Z][a-zA-Z0-9]*$"))
                    type = "Identifier";
                else if (Regex.IsMatch(token, @"^[0-9]+(\.[0-9]+)?$"))
                    type = "Number";
                else if (Regex.IsMatch(token, "^\"[^\"]*\"$"))
                    type = "String";
                else if (Regex.IsMatch(token, "^:=$"))
                    type = "Assignment";
                else if (Regex.IsMatch(token, @"^[+\-*/]$"))
                    type = "Arithmetic Operator";
                else if (Regex.IsMatch(token, @"^(<>|<|>|=)$"))
                    type = "Condition Operator";
                else if (Regex.IsMatch(token, @"^(&&|\|\|)$"))
                    type = "Boolean Operator";
                else if (Regex.IsMatch(token, @"^[;,\(\)\{\}]$"))
                    type = "Symbol";
                else if (Regex.IsMatch(token, @"^/\*.*\*/$"))
                    type = "Comment";

                dgvTokens.Rows.Add(token, type);
            }

            string[] lines = code.Split('\n');

            foreach (string line in lines)
            {
                string trimmed = line.Trim();

                // علشان ميهتمش بس بالسطور الفاضية
                if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith("/*"))
                    continue;

                // لو السطر فيه assignment أو read أو write أو return علشان 
                if ((trimmed.Contains(":=") ||
                     trimmed.StartsWith("read") ||
                     trimmed.StartsWith("write") ||
                     trimmed.StartsWith("return")) &&
                     !trimmed.EndsWith(";"))
                {
                    MessageBox.Show("Syntax Error: Missing semicolon (;) in line:\n" + trimmed);
                    break;
                }
            }

            string cleanedCode = Regex.Replace(code, pattern, "").Trim();

            if (!string.IsNullOrEmpty(cleanedCode))
            {
                MessageBox.Show("Lexical Error: Invalid token found -> " + cleanedCode);
            }
        }

        private void txtInput_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Life_Decision_Support_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
     
        private void ProcessEvaluation()
        {
            if (!ValidateInputs())
                return;

            double budget = double.Parse(txtBudget.Text.Trim());
            double cost = double.Parse(txtCost.Text.Trim());
            string urgency = cmbUrgency.SelectedItem?.ToString() ?? "Low";
            int importance = int.Parse(txtImportance.Text.Trim());
            string risk = cmbRisk.SelectedItem?.ToString() ?? "Low";

            string affordability = CheckAffordability(budget, cost);
            int priorityScore = ComputePriority(importance, urgency);
            string riskEval = EvaluateRisk(risk);
            string decision = GenerateDecision(affordability, priorityScore, riskEval);
            string explanation = GenerateExplanation(affordability, priorityScore, riskEval, budget, cost);

            DisplayResult(affordability, priorityScore, riskEval, decision, explanation);
        }


        private bool ValidateInputs()
        {
            if (IsEmpty(txtBudget.Text) || IsEmpty(txtCost.Text) || IsEmpty(txtImportance.Text) || cmbUrgency.SelectedIndex < 0 || cmbRisk.SelectedIndex < 0)
            {
                MessageBox.Show("Please fill in all fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!IsNumeric(txtBudget.Text) || !IsNumeric(txtCost.Text) || !IsNumeric(txtImportance.Text))
            {
                MessageBox.Show("Budget, Cost and Importance must be numeric.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            int importance = int.Parse(txtImportance.Text.Trim());
            if (importance < 1 || importance > 10)
            {
                MessageBox.Show("Importance must be between 1 and 10.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }


        private bool IsEmpty(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }

        private bool IsNumeric(string input)
        {
            double tmp;
            return double.TryParse(input, out tmp);
        }

        private string CheckAffordability(double budget, double cost)
        {
            if (cost <= budget)
                return "Affordable";
            if (cost <= budget * 1.25)
                return "Not Affordable";
            return "Critical";
        }

        private int ComputePriority(int importance, string urgency)
        {
            int weight = 1;
            switch (urgency?.ToLower())
            {
                case "low": weight = 1; break;
                case "medium": weight = 2; break;
                case "high": weight = 3; break;
                default: weight = 1; break;
            }
            return importance * weight;
        }


        private string EvaluateRisk(string riskLevel)
        {
            switch (riskLevel?.ToLower())
            {
                case "low": return "Safe";
                case "medium": return "Moderate";
                case "high": return "High Risk";
                default: return "Unknown";
            }
        }

     
        private string GenerateDecision(string affordability, int priorityScore, string riskEval)
        {
           
            if (affordability == "Critical")
                return "Not Recommended";

            if (affordability == "Affordable" && priorityScore >= 25 && riskEval == "Safe")
                return "Proceed Immediately";

            if (affordability == "Affordable" && priorityScore >= 15 && riskEval != "High Risk")
                return "Proceed with Caution";

            if (affordability == "Not Affordable" && priorityScore >= 28 && riskEval == "Safe")
                return "Proceed with Caution";

            if (priorityScore >= 30 && riskEval == "Safe")
                return "Proceed with Caution";

            return "Delay Decision";
        }

        private string GenerateExplanation(string affordability, int priorityScore, string riskEval, double budget, double cost)
        {
            var parts = new List<string>();
            parts.Add($"Affordability: {affordability} (Budget: {budget}, Cost: {cost})");
            parts.Add($"Priority score: {priorityScore}");
            parts.Add($"Risk assessment: {riskEval}");

            if (affordability == "Affordable")
                parts.Add("Financially feasible based on your budget.");
            else if (affordability == "Not Affordable")
                parts.Add("Cost exceeds budget; consider saving or reducing scope.");
            else
                parts.Add("Cost is critical compared to budget; not recommended now.");

            if (riskEval == "High Risk")
                parts.Add("High risk detected; consider alternatives or mitigation.");

            return string.Join(" \n", parts);
        }

        private void DisplayResult(string affordability, int priorityScore, string riskEval, string decision, string explanation)
        {
            lblAffordability.Text = affordability;
            lblPriorityScore.Text = priorityScore.ToString();
            lblRiskResult.Text = riskEval;
            lblDecision.Text = decision;
            lblExplanation.Text = explanation;
        }

  
        private void ResetForm()
        {
            txtBudget.Text = string.Empty;
            txtCost.Text = string.Empty;
            txtImportance.Text = string.Empty;
            cmbUrgency.SelectedIndex = -1;
            cmbRisk.SelectedIndex = -1;

            lblAffordability.Text = string.Empty;
            lblPriorityScore.Text = string.Empty;
            lblRiskResult.Text = string.Empty;
            lblDecision.Text = string.Empty;
            lblExplanation.Text = string.Empty;
        }

        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            ProcessEvaluation();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void grpResults_Enter(object sender, EventArgs e)
        {

        }
    }
}

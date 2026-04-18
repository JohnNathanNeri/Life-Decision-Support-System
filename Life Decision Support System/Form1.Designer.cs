namespace Life_Decision_Support_System
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
      
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

       
        private void InitializeComponent()
        {
            this.txtBudget = new System.Windows.Forms.TextBox();
            this.txtCost = new System.Windows.Forms.TextBox();
            this.cmbUrgency = new System.Windows.Forms.ComboBox();
            this.txtImportance = new System.Windows.Forms.TextBox();
            this.cmbRisk = new System.Windows.Forms.ComboBox();
            this.lblBudget = new System.Windows.Forms.Label();
            this.lblCost = new System.Windows.Forms.Label();
            this.lblUrgency = new System.Windows.Forms.Label();
            this.lblImportance = new System.Windows.Forms.Label();
            this.lblRisk = new System.Windows.Forms.Label();
            this.btnEvaluate = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.grpResults = new System.Windows.Forms.GroupBox();
            this.lblExplanation = new System.Windows.Forms.Label();
            this.lblDecision = new System.Windows.Forms.Label();
            this.lblRiskResult = new System.Windows.Forms.Label();
            this.lblPriorityScore = new System.Windows.Forms.Label();
            this.lblAffordability = new System.Windows.Forms.Label();
            this.lblAffordabilityTitle = new System.Windows.Forms.Label();
            this.lblPriorityTitle = new System.Windows.Forms.Label();
            this.lblRiskTitle = new System.Windows.Forms.Label();
            this.lblDecisionTitle = new System.Windows.Forms.Label();
            this.lblExplanationTitle = new System.Windows.Forms.Label();
            this.grpResults.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtBudget
            // 
            this.txtBudget.Location = new System.Drawing.Point(140, 24);
            this.txtBudget.Name = "txtBudget";
            this.txtBudget.Size = new System.Drawing.Size(150, 20);
            this.txtBudget.TabIndex = 0;
            // 
            // txtCost
            // 
            this.txtCost.Location = new System.Drawing.Point(140, 62);
            this.txtCost.Name = "txtCost";
            this.txtCost.Size = new System.Drawing.Size(150, 20);
            this.txtCost.TabIndex = 1;
            // 
            // cmbUrgency
            // 
            this.cmbUrgency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUrgency.FormattingEnabled = true;
            this.cmbUrgency.Items.AddRange(new object[] {
            "Low",
            "Medium",
            "High"});
            this.cmbUrgency.Location = new System.Drawing.Point(140, 100);
            this.cmbUrgency.Name = "cmbUrgency";
            this.cmbUrgency.Size = new System.Drawing.Size(150, 21);
            this.cmbUrgency.TabIndex = 2;
            // 
            // txtImportance
            // 
            this.txtImportance.Location = new System.Drawing.Point(140, 140);
            this.txtImportance.Name = "txtImportance";
            this.txtImportance.Size = new System.Drawing.Size(150, 20);
            this.txtImportance.TabIndex = 3;
            // 
            // cmbRisk
            // 
            this.cmbRisk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRisk.FormattingEnabled = true;
            this.cmbRisk.Items.AddRange(new object[] {
            "Low",
            "Medium",
            "High"});
            this.cmbRisk.Location = new System.Drawing.Point(140, 178);
            this.cmbRisk.Name = "cmbRisk";
            this.cmbRisk.Size = new System.Drawing.Size(150, 21);
            this.cmbRisk.TabIndex = 4;
            // 
            // lblBudget
            // 
            this.lblBudget.AutoSize = true;
            this.lblBudget.Location = new System.Drawing.Point(30, 27);
            this.lblBudget.Name = "lblBudget";
            this.lblBudget.Size = new System.Drawing.Size(44, 13);
            this.lblBudget.TabIndex = 10;
            this.lblBudget.Text = "Budget:";
            // 
            // lblCost
            // 
            this.lblCost.AutoSize = true;
            this.lblCost.Location = new System.Drawing.Point(30, 65);
            this.lblCost.Name = "lblCost";
            this.lblCost.Size = new System.Drawing.Size(80, 13);
            this.lblCost.TabIndex = 11;
            this.lblCost.Text = "Estimated Cost:";
            // 
            // lblUrgency
            // 
            this.lblUrgency.AutoSize = true;
            this.lblUrgency.Location = new System.Drawing.Point(30, 103);
            this.lblUrgency.Name = "lblUrgency";
            this.lblUrgency.Size = new System.Drawing.Size(50, 13);
            this.lblUrgency.TabIndex = 12;
            this.lblUrgency.Text = "Urgency:";
            // 
            // lblImportance
            // 
            this.lblImportance.AutoSize = true;
            this.lblImportance.Location = new System.Drawing.Point(30, 143);
            this.lblImportance.Name = "lblImportance";
            this.lblImportance.Size = new System.Drawing.Size(63, 13);
            this.lblImportance.TabIndex = 13;
            this.lblImportance.Text = "Importance:";
            // 
            // lblRisk
            // 
            this.lblRisk.AutoSize = true;
            this.lblRisk.Location = new System.Drawing.Point(30, 181);
            this.lblRisk.Name = "lblRisk";
            this.lblRisk.Size = new System.Drawing.Size(31, 13);
            this.lblRisk.TabIndex = 14;
            this.lblRisk.Text = "Risk:";
            // 
            // btnEvaluate
            // 
            this.btnEvaluate.Location = new System.Drawing.Point(33, 220);
            this.btnEvaluate.Name = "btnEvaluate";
            this.btnEvaluate.Size = new System.Drawing.Size(120, 30);
            this.btnEvaluate.TabIndex = 5;
            this.btnEvaluate.Text = "Evaluate";
            this.btnEvaluate.UseVisualStyleBackColor = true;
            this.btnEvaluate.Click += new System.EventHandler(this.btnEvaluate_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(170, 220);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(120, 30);
            this.btnReset.TabIndex = 6;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // grpResults
            // 
            this.grpResults.Controls.Add(this.lblExplanation);
            this.grpResults.Controls.Add(this.lblDecision);
            this.grpResults.Controls.Add(this.lblRiskResult);
            this.grpResults.Controls.Add(this.lblPriorityScore);
            this.grpResults.Controls.Add(this.lblAffordability);
            this.grpResults.Controls.Add(this.lblAffordabilityTitle);
            this.grpResults.Controls.Add(this.lblPriorityTitle);
            this.grpResults.Controls.Add(this.lblRiskTitle);
            this.grpResults.Controls.Add(this.lblDecisionTitle);
            this.grpResults.Controls.Add(this.lblExplanationTitle);
            this.grpResults.Location = new System.Drawing.Point(320, 24);
            this.grpResults.Name = "grpResults";
            this.grpResults.Size = new System.Drawing.Size(440, 260);
            this.grpResults.TabIndex = 20;
            this.grpResults.TabStop = false;
            this.grpResults.Text = "Results";
            this.grpResults.Enter += new System.EventHandler(this.grpResults_Enter);
            // 
            // lblExplanation
            // 
            this.lblExplanation.Location = new System.Drawing.Point(160, 150);
            this.lblExplanation.Name = "lblExplanation";
            this.lblExplanation.Size = new System.Drawing.Size(260, 80);
            this.lblExplanation.TabIndex = 0;
            // 
            // lblDecision
            // 
            this.lblDecision.AutoSize = true;
            this.lblDecision.Location = new System.Drawing.Point(160, 120);
            this.lblDecision.Name = "lblDecision";
            this.lblDecision.Size = new System.Drawing.Size(0, 13);
            this.lblDecision.TabIndex = 1;
            // 
            // lblRiskResult
            // 
            this.lblRiskResult.AutoSize = true;
            this.lblRiskResult.Location = new System.Drawing.Point(160, 90);
            this.lblRiskResult.Name = "lblRiskResult";
            this.lblRiskResult.Size = new System.Drawing.Size(0, 13);
            this.lblRiskResult.TabIndex = 2;
            // 
            // lblPriorityScore
            // 
            this.lblPriorityScore.AutoSize = true;
            this.lblPriorityScore.Location = new System.Drawing.Point(160, 60);
            this.lblPriorityScore.Name = "lblPriorityScore";
            this.lblPriorityScore.Size = new System.Drawing.Size(0, 13);
            this.lblPriorityScore.TabIndex = 3;
            // 
            // lblAffordability
            // 
            this.lblAffordability.AutoSize = true;
            this.lblAffordability.Location = new System.Drawing.Point(160, 30);
            this.lblAffordability.Name = "lblAffordability";
            this.lblAffordability.Size = new System.Drawing.Size(0, 13);
            this.lblAffordability.TabIndex = 4;
            // 
            // lblAffordabilityTitle
            // 
            this.lblAffordabilityTitle.AutoSize = true;
            this.lblAffordabilityTitle.Location = new System.Drawing.Point(20, 30);
            this.lblAffordabilityTitle.Name = "lblAffordabilityTitle";
            this.lblAffordabilityTitle.Size = new System.Drawing.Size(64, 13);
            this.lblAffordabilityTitle.TabIndex = 5;
            this.lblAffordabilityTitle.Text = "Affordability:";
            // 
            // lblPriorityTitle
            // 
            this.lblPriorityTitle.AutoSize = true;
            this.lblPriorityTitle.Location = new System.Drawing.Point(20, 60);
            this.lblPriorityTitle.Name = "lblPriorityTitle";
            this.lblPriorityTitle.Size = new System.Drawing.Size(72, 13);
            this.lblPriorityTitle.TabIndex = 6;
            this.lblPriorityTitle.Text = "Priority Score:";
            // 
            // lblRiskTitle
            // 
            this.lblRiskTitle.AutoSize = true;
            this.lblRiskTitle.Location = new System.Drawing.Point(20, 90);
            this.lblRiskTitle.Name = "lblRiskTitle";
            this.lblRiskTitle.Size = new System.Drawing.Size(31, 13);
            this.lblRiskTitle.TabIndex = 7;
            this.lblRiskTitle.Text = "Risk:";
            // 
            // lblDecisionTitle
            // 
            this.lblDecisionTitle.AutoSize = true;
            this.lblDecisionTitle.Location = new System.Drawing.Point(20, 120);
            this.lblDecisionTitle.Name = "lblDecisionTitle";
            this.lblDecisionTitle.Size = new System.Drawing.Size(51, 13);
            this.lblDecisionTitle.TabIndex = 8;
            this.lblDecisionTitle.Text = "Decision:";
            // 
            // lblExplanationTitle
            // 
            this.lblExplanationTitle.AutoSize = true;
            this.lblExplanationTitle.Location = new System.Drawing.Point(20, 150);
            this.lblExplanationTitle.Name = "lblExplanationTitle";
            this.lblExplanationTitle.Size = new System.Drawing.Size(65, 13);
            this.lblExplanationTitle.TabIndex = 9;
            this.lblExplanationTitle.Text = "Explanation:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 320);
            this.Controls.Add(this.grpResults);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnEvaluate);
            this.Controls.Add(this.lblRisk);
            this.Controls.Add(this.lblImportance);
            this.Controls.Add(this.lblUrgency);
            this.Controls.Add(this.lblCost);
            this.Controls.Add(this.lblBudget);
            this.Controls.Add(this.cmbRisk);
            this.Controls.Add(this.txtImportance);
            this.Controls.Add(this.cmbUrgency);
            this.Controls.Add(this.txtCost);
            this.Controls.Add(this.txtBudget);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Life Decision Support System";
            this.grpResults.ResumeLayout(false);
            this.grpResults.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.TextBox txtBudget;
        private System.Windows.Forms.TextBox txtCost;
        private System.Windows.Forms.ComboBox cmbUrgency;
        private System.Windows.Forms.TextBox txtImportance;
        private System.Windows.Forms.ComboBox cmbRisk;
        private System.Windows.Forms.Label lblBudget;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.Label lblUrgency;
        private System.Windows.Forms.Label lblImportance;
        private System.Windows.Forms.Label lblRisk;
        private System.Windows.Forms.Button btnEvaluate;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.GroupBox grpResults;
        private System.Windows.Forms.Label lblAffordability;
        private System.Windows.Forms.Label lblPriorityScore;
        private System.Windows.Forms.Label lblRiskResult;
        private System.Windows.Forms.Label lblDecision;
        private System.Windows.Forms.Label lblExplanation;
        private System.Windows.Forms.Label lblAffordabilityTitle;
        private System.Windows.Forms.Label lblPriorityTitle;
        private System.Windows.Forms.Label lblRiskTitle;
        private System.Windows.Forms.Label lblDecisionTitle;
        private System.Windows.Forms.Label lblExplanationTitle;

        #endregion
    }
}


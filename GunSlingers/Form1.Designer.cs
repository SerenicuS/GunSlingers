namespace GunSlingers;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        startMenuButton = new System.Windows.Forms.Button();
        helpMenuButton = new System.Windows.Forms.Button();
        label1 = new System.Windows.Forms.Label();
        SuspendLayout();
        // 
        // startMenuButton
        // 
        startMenuButton.Font = new System.Drawing.Font("Monaspace Radon Wide", 9F);
        startMenuButton.Location = new System.Drawing.Point(290, 158);
        startMenuButton.Name = "startMenuButton";
        startMenuButton.Size = new System.Drawing.Size(189, 89);
        startMenuButton.TabIndex = 1;
        startMenuButton.Text = "Start";
        startMenuButton.UseVisualStyleBackColor = true;
        // 
        // helpMenuButton
        // 
        helpMenuButton.Font = new System.Drawing.Font("Monaspace Radon Wide", 9F);
        helpMenuButton.Location = new System.Drawing.Point(290, 286);
        helpMenuButton.Name = "helpMenuButton";
        helpMenuButton.Size = new System.Drawing.Size(189, 89);
        helpMenuButton.TabIndex = 2;
        helpMenuButton.Text = "Help";
        helpMenuButton.UseVisualStyleBackColor = true;
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Monaspace Radon Wide", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.Location = new System.Drawing.Point(174, 52);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(406, 79);
        label1.TabIndex = 0;
        label1.Text = "GUNSLINGERS";
        label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // MenuForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(label1);
        Controls.Add(helpMenuButton);
        Controls.Add(startMenuButton);
        Name = "MenuForm";
        Text = "GunSlingers";
        ResumeLayout(false);
    }

    private System.Windows.Forms.Button startMenuButton;
    private System.Windows.Forms.Button helpMenuButton;
    private System.Windows.Forms.Label label1;

    #endregion
}
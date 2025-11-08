using System.ComponentModel;

namespace GunSlingers;

partial class StartGame
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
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
        shootButton = new System.Windows.Forms.Button();
        reloadButton = new System.Windows.Forms.Button();
        shieldButton = new System.Windows.Forms.Button();
        label1 = new System.Windows.Forms.Label();
        tablePanel = new System.Windows.Forms.Panel();
        enemyActionDes = new System.Windows.Forms.Label();
        playerActionDes = new System.Windows.Forms.Label();
        playerActionLabel = new System.Windows.Forms.Label();
        enemyActionLabel = new System.Windows.Forms.Label();
        playerAmmoLabel = new System.Windows.Forms.Label();
        playerAmmoCounter = new System.Windows.Forms.Label();
        turnLabel = new System.Windows.Forms.Label();
        turnCounter = new System.Windows.Forms.Label();
        enemyAmmoCounter = new System.Windows.Forms.Label();
        enemyAmmoLabel = new System.Windows.Forms.Label();
        tablePanel.SuspendLayout();
        SuspendLayout();
        // 
        // shootButton
        // 
        shootButton.Font = new System.Drawing.Font("Monaspace Krypton Wide", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        shootButton.Location = new System.Drawing.Point(37, 353);
        shootButton.Name = "shootButton";
        shootButton.Size = new System.Drawing.Size(113, 72);
        shootButton.TabIndex = 0;
        shootButton.Text = "Shoot";
        shootButton.UseVisualStyleBackColor = true;
        // 
        // reloadButton
        // 
        reloadButton.Font = new System.Drawing.Font("Monaspace Krypton Wide", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        reloadButton.Location = new System.Drawing.Point(156, 353);
        reloadButton.Name = "reloadButton";
        reloadButton.Size = new System.Drawing.Size(113, 72);
        reloadButton.TabIndex = 1;
        reloadButton.Text = "Reload";
        reloadButton.UseVisualStyleBackColor = true;
        // 
        // shieldButton
        // 
        shieldButton.Font = new System.Drawing.Font("Monaspace Krypton Wide", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        shieldButton.Location = new System.Drawing.Point(275, 353);
        shieldButton.Name = "shieldButton";
        shieldButton.Size = new System.Drawing.Size(113, 72);
        shieldButton.TabIndex = 2;
        shieldButton.Text = "Shield";
        shieldButton.UseVisualStyleBackColor = true;
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Monaspace Krypton Wide", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.Location = new System.Drawing.Point(647, 378);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(100, 23);
        label1.TabIndex = 3;
        label1.Text = "Health: 1";
        label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // tablePanel
        // 
        tablePanel.BackColor = System.Drawing.Color.Silver;
        tablePanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
        tablePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        tablePanel.Controls.Add(enemyActionDes);
        tablePanel.Controls.Add(playerActionDes);
        tablePanel.Controls.Add(playerActionLabel);
        tablePanel.Controls.Add(enemyActionLabel);
        tablePanel.Location = new System.Drawing.Point(78, 112);
        tablePanel.Name = "tablePanel";
        tablePanel.Size = new System.Drawing.Size(596, 195);
        tablePanel.TabIndex = 4;
        // 
        // enemyActionDes
        // 
        enemyActionDes.Font = new System.Drawing.Font("Monaspace Krypton Wide", 15.749998F);
        enemyActionDes.Location = new System.Drawing.Point(229, 22);
        enemyActionDes.Name = "enemyActionDes";
        enemyActionDes.Size = new System.Drawing.Size(194, 36);
        enemyActionDes.TabIndex = 3;
        enemyActionDes.Text = "None";
        enemyActionDes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // playerActionDes
        // 
        playerActionDes.Font = new System.Drawing.Font("Monaspace Krypton Wide", 15.749998F);
        playerActionDes.Location = new System.Drawing.Point(229, 145);
        playerActionDes.Name = "playerActionDes";
        playerActionDes.Size = new System.Drawing.Size(194, 36);
        playerActionDes.TabIndex = 2;
        playerActionDes.Text = "None";
        playerActionDes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // playerActionLabel
        // 
        playerActionLabel.Font = new System.Drawing.Font("Monaspace Krypton Wide", 15.749998F);
        playerActionLabel.Location = new System.Drawing.Point(29, 145);
        playerActionLabel.Name = "playerActionLabel";
        playerActionLabel.Size = new System.Drawing.Size(205, 36);
        playerActionLabel.TabIndex = 1;
        playerActionLabel.Text = "Player Used:";
        playerActionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // enemyActionLabel
        // 
        enemyActionLabel.Font = new System.Drawing.Font("Monaspace Krypton Wide", 15.749998F);
        enemyActionLabel.Location = new System.Drawing.Point(29, 22);
        enemyActionLabel.Name = "enemyActionLabel";
        enemyActionLabel.Size = new System.Drawing.Size(205, 36);
        enemyActionLabel.TabIndex = 0;
        enemyActionLabel.Text = "Enemy Used:";
        enemyActionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // playerAmmoLabel
        // 
        playerAmmoLabel.Font = new System.Drawing.Font("Monaspace Krypton Wide", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        playerAmmoLabel.Location = new System.Drawing.Point(174, 327);
        playerAmmoLabel.Name = "playerAmmoLabel";
        playerAmmoLabel.Size = new System.Drawing.Size(58, 23);
        playerAmmoLabel.TabIndex = 5;
        playerAmmoLabel.Text = "Ammo:";
        playerAmmoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // playerAmmoCounter
        // 
        playerAmmoCounter.Font = new System.Drawing.Font("Monaspace Krypton Wide", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        playerAmmoCounter.Location = new System.Drawing.Point(229, 327);
        playerAmmoCounter.Name = "playerAmmoCounter";
        playerAmmoCounter.Size = new System.Drawing.Size(58, 23);
        playerAmmoCounter.TabIndex = 6;
        playerAmmoCounter.Text = "0";
        playerAmmoCounter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // turnLabel
        // 
        turnLabel.Font = new System.Drawing.Font("Monaspace Krypton Wide", 15.749998F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        turnLabel.Location = new System.Drawing.Point(530, 41);
        turnLabel.Name = "turnLabel";
        turnLabel.Size = new System.Drawing.Size(144, 59);
        turnLabel.TabIndex = 7;
        turnLabel.Text = "Turn:";
        turnLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // turnCounter
        // 
        turnCounter.Font = new System.Drawing.Font("Monaspace Krypton Wide", 15.749998F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        turnCounter.Location = new System.Drawing.Point(618, 41);
        turnCounter.Name = "turnCounter";
        turnCounter.Size = new System.Drawing.Size(56, 59);
        turnCounter.TabIndex = 8;
        turnCounter.Text = "0";
        turnCounter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // enemyAmmoCounter
        // 
        enemyAmmoCounter.Font = new System.Drawing.Font("Monaspace Krypton Wide", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        enemyAmmoCounter.Location = new System.Drawing.Point(229, 63);
        enemyAmmoCounter.Name = "enemyAmmoCounter";
        enemyAmmoCounter.Size = new System.Drawing.Size(58, 23);
        enemyAmmoCounter.TabIndex = 10;
        enemyAmmoCounter.Text = "0";
        enemyAmmoCounter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // enemyAmmoLabel
        // 
        enemyAmmoLabel.Font = new System.Drawing.Font("Monaspace Krypton Wide", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        enemyAmmoLabel.Location = new System.Drawing.Point(174, 63);
        enemyAmmoLabel.Name = "enemyAmmoLabel";
        enemyAmmoLabel.Size = new System.Drawing.Size(58, 23);
        enemyAmmoLabel.TabIndex = 9;
        enemyAmmoLabel.Text = "Ammo:";
        enemyAmmoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // StartGame
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(enemyAmmoCounter);
        Controls.Add(enemyAmmoLabel);
        Controls.Add(turnCounter);
        Controls.Add(turnLabel);
        Controls.Add(playerAmmoCounter);
        Controls.Add(playerAmmoLabel);
        Controls.Add(tablePanel);
        Controls.Add(label1);
        Controls.Add(shieldButton);
        Controls.Add(reloadButton);
        Controls.Add(shootButton);
        Text = "StartGame";
        tablePanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label playerActionLabel;
    private System.Windows.Forms.Label playerActionDes;
    private System.Windows.Forms.Label enemyActionDes;

    private System.Windows.Forms.Label enemyActionLabel;

    private System.Windows.Forms.Label enemyAmmoCounter;
    private System.Windows.Forms.Label enemyAmmoLabel;

    private System.Windows.Forms.Label turnCounter;

    private System.Windows.Forms.Label turnLabel;

    private System.Windows.Forms.Label playerAmmoCounter;

    private System.Windows.Forms.Label playerAmmoLabel;

    private System.Windows.Forms.Panel tablePanel;

    private System.Windows.Forms.Button reloadButton;
    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.Button shootButton;
    private System.Windows.Forms.Button shieldButton;

    #endregion
}
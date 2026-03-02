namespace Zombie_Survival_Game_2
{
    partial class MapApartment
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ButtonExplore = new Button();
            PanelMapApartment = new Panel();
            buttonUsePotion = new Button();
            labelCurrentGameProgress = new Label();
            labelCurrentStageSelected = new Label();
            labelCurrentEnemySelected = new Label();
            richTextBoxMain = new RichTextBox();
            panel2 = new Panel();
            labelEnemy = new Label();
            labelCurrentEnemyHP = new Label();
            labelEnemyHP = new Label();
            panel1 = new Panel();
            labelCurrentHealthPotions = new Label();
            labelHealthPotions = new Label();
            labelCurrentGold = new Label();
            labelGold = new Label();
            labelPlayer = new Label();
            labelCurrentHP = new Label();
            labelHP = new Label();
            buttonAttack = new Button();
            pictureBoxEnemy = new PictureBox();
            PanelMapApartment.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxEnemy).BeginInit();
            SuspendLayout();
            // 
            // ButtonExplore
            // 
            ButtonExplore.Location = new Point(186, 353);
            ButtonExplore.Name = "ButtonExplore";
            ButtonExplore.Size = new Size(75, 23);
            ButtonExplore.TabIndex = 0;
            ButtonExplore.Text = "Explore";
            ButtonExplore.UseVisualStyleBackColor = true;
            ButtonExplore.Click += ButtonExplore_Click;
            // 
            // PanelMapApartment
            // 
            PanelMapApartment.BackgroundImage = Properties.Resources.MapApartment;
            PanelMapApartment.BackgroundImageLayout = ImageLayout.Stretch;
            PanelMapApartment.Controls.Add(buttonUsePotion);
            PanelMapApartment.Controls.Add(labelCurrentGameProgress);
            PanelMapApartment.Controls.Add(labelCurrentStageSelected);
            PanelMapApartment.Controls.Add(labelCurrentEnemySelected);
            PanelMapApartment.Controls.Add(richTextBoxMain);
            PanelMapApartment.Controls.Add(panel2);
            PanelMapApartment.Controls.Add(panel1);
            PanelMapApartment.Controls.Add(buttonAttack);
            PanelMapApartment.Controls.Add(pictureBoxEnemy);
            PanelMapApartment.Controls.Add(ButtonExplore);
            PanelMapApartment.Dock = DockStyle.Fill;
            PanelMapApartment.Location = new Point(0, 0);
            PanelMapApartment.Name = "PanelMapApartment";
            PanelMapApartment.Size = new Size(959, 545);
            PanelMapApartment.TabIndex = 1;
            PanelMapApartment.Paint += PanelMapApartment_Paint;
            // 
            // buttonUsePotion
            // 
            buttonUsePotion.Location = new Point(267, 308);
            buttonUsePotion.Name = "buttonUsePotion";
            buttonUsePotion.Size = new Size(167, 68);
            buttonUsePotion.TabIndex = 13;
            buttonUsePotion.Text = "Use Potion";
            buttonUsePotion.UseVisualStyleBackColor = true;
            buttonUsePotion.Click += buttonUsePotion_Click;
            // 
            // labelCurrentGameProgress
            // 
            labelCurrentGameProgress.AutoSize = true;
            labelCurrentGameProgress.Location = new Point(943, 453);
            labelCurrentGameProgress.Name = "labelCurrentGameProgress";
            labelCurrentGameProgress.Size = new Size(13, 15);
            labelCurrentGameProgress.TabIndex = 12;
            labelCurrentGameProgress.Text = "1";
            labelCurrentGameProgress.Visible = false;
            // 
            // labelCurrentStageSelected
            // 
            labelCurrentStageSelected.AutoSize = true;
            labelCurrentStageSelected.Location = new Point(943, 480);
            labelCurrentStageSelected.Name = "labelCurrentStageSelected";
            labelCurrentStageSelected.Size = new Size(13, 15);
            labelCurrentStageSelected.TabIndex = 11;
            labelCurrentStageSelected.Text = "1";
            labelCurrentStageSelected.Visible = false;
            // 
            // labelCurrentEnemySelected
            // 
            labelCurrentEnemySelected.AutoSize = true;
            labelCurrentEnemySelected.Location = new Point(943, 502);
            labelCurrentEnemySelected.Name = "labelCurrentEnemySelected";
            labelCurrentEnemySelected.Size = new Size(13, 15);
            labelCurrentEnemySelected.TabIndex = 10;
            labelCurrentEnemySelected.Text = "1";
            labelCurrentEnemySelected.Visible = false;
            // 
            // richTextBoxMain
            // 
            richTextBoxMain.Location = new Point(930, 520);
            richTextBoxMain.Name = "richTextBoxMain";
            richTextBoxMain.Size = new Size(100, 96);
            richTextBoxMain.TabIndex = 9;
            richTextBoxMain.Text = "";
            richTextBoxMain.Visible = false;
            // 
            // panel2
            // 
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Controls.Add(labelEnemy);
            panel2.Controls.Add(labelCurrentEnemyHP);
            panel2.Controls.Add(labelEnemyHP);
            panel2.Location = new Point(544, 23);
            panel2.Name = "panel2";
            panel2.Size = new Size(227, 139);
            panel2.TabIndex = 7;
            // 
            // labelEnemy
            // 
            labelEnemy.AutoSize = true;
            labelEnemy.BackColor = Color.Transparent;
            labelEnemy.Font = new Font("Script MT Bold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelEnemy.ForeColor = Color.Gold;
            labelEnemy.Location = new Point(42, 29);
            labelEnemy.Name = "labelEnemy";
            labelEnemy.Size = new Size(110, 38);
            labelEnemy.TabIndex = 2;
            labelEnemy.Text = "Enemy:";
            // 
            // labelCurrentEnemyHP
            // 
            labelCurrentEnemyHP.AutoSize = true;
            labelCurrentEnemyHP.BackColor = Color.Transparent;
            labelCurrentEnemyHP.Font = new Font("Script MT Bold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelCurrentEnemyHP.ForeColor = Color.Gold;
            labelCurrentEnemyHP.Location = new Point(124, 81);
            labelCurrentEnemyHP.Name = "labelCurrentEnemyHP";
            labelCurrentEnemyHP.Size = new Size(30, 38);
            labelCurrentEnemyHP.TabIndex = 1;
            labelCurrentEnemyHP.Text = "1";
            // 
            // labelEnemyHP
            // 
            labelEnemyHP.AutoSize = true;
            labelEnemyHP.BackColor = Color.Transparent;
            labelEnemyHP.Font = new Font("Script MT Bold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelEnemyHP.ForeColor = Color.Gold;
            labelEnemyHP.Location = new Point(42, 81);
            labelEnemyHP.Name = "labelEnemyHP";
            labelEnemyHP.Size = new Size(76, 38);
            labelEnemyHP.TabIndex = 0;
            labelEnemyHP.Text = "HP:";
            // 
            // panel1
            // 
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Controls.Add(labelCurrentHealthPotions);
            panel1.Controls.Add(labelHealthPotions);
            panel1.Controls.Add(labelCurrentGold);
            panel1.Controls.Add(labelGold);
            panel1.Controls.Add(labelPlayer);
            panel1.Controls.Add(labelCurrentHP);
            panel1.Controls.Add(labelHP);
            panel1.Location = new Point(13, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(325, 196);
            panel1.TabIndex = 6;
            // 
            // labelCurrentHealthPotions
            // 
            labelCurrentHealthPotions.AutoSize = true;
            labelCurrentHealthPotions.BackColor = Color.Transparent;
            labelCurrentHealthPotions.Font = new Font("Script MT Bold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelCurrentHealthPotions.ForeColor = Color.Gold;
            labelCurrentHealthPotions.Location = new Point(228, 139);
            labelCurrentHealthPotions.Name = "labelCurrentHealthPotions";
            labelCurrentHealthPotions.Size = new Size(30, 38);
            labelCurrentHealthPotions.TabIndex = 7;
            labelCurrentHealthPotions.Text = "1";
            // 
            // labelHealthPotions
            // 
            labelHealthPotions.AutoSize = true;
            labelHealthPotions.BackColor = Color.Transparent;
            labelHealthPotions.Font = new Font("Script MT Bold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelHealthPotions.ForeColor = Color.Gold;
            labelHealthPotions.Location = new Point(12, 139);
            labelHealthPotions.Name = "labelHealthPotions";
            labelHealthPotions.Size = new Size(220, 38);
            labelHealthPotions.TabIndex = 6;
            labelHealthPotions.Text = "Health Potions:";
            // 
            // labelCurrentGold
            // 
            labelCurrentGold.AutoSize = true;
            labelCurrentGold.BackColor = Color.Transparent;
            labelCurrentGold.Font = new Font("Script MT Bold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelCurrentGold.ForeColor = Color.Gold;
            labelCurrentGold.Location = new Point(94, 101);
            labelCurrentGold.Name = "labelCurrentGold";
            labelCurrentGold.Size = new Size(30, 38);
            labelCurrentGold.TabIndex = 5;
            labelCurrentGold.Text = "1";
            // 
            // labelGold
            // 
            labelGold.AutoSize = true;
            labelGold.BackColor = Color.Transparent;
            labelGold.Font = new Font("Script MT Bold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelGold.ForeColor = Color.Gold;
            labelGold.Location = new Point(12, 101);
            labelGold.Name = "labelGold";
            labelGold.Size = new Size(87, 38);
            labelGold.TabIndex = 4;
            labelGold.Text = "Gold:";
            // 
            // labelPlayer
            // 
            labelPlayer.AutoSize = true;
            labelPlayer.BackColor = Color.Transparent;
            labelPlayer.Font = new Font("Script MT Bold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPlayer.ForeColor = Color.Gold;
            labelPlayer.Location = new Point(12, 11);
            labelPlayer.Name = "labelPlayer";
            labelPlayer.Size = new Size(116, 38);
            labelPlayer.TabIndex = 3;
            labelPlayer.Text = "Player:";
            // 
            // labelCurrentHP
            // 
            labelCurrentHP.AutoSize = true;
            labelCurrentHP.BackColor = Color.Transparent;
            labelCurrentHP.Font = new Font("Script MT Bold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelCurrentHP.ForeColor = Color.Gold;
            labelCurrentHP.Location = new Point(94, 63);
            labelCurrentHP.Name = "labelCurrentHP";
            labelCurrentHP.Size = new Size(30, 38);
            labelCurrentHP.TabIndex = 1;
            labelCurrentHP.Text = "1";
            // 
            // labelHP
            // 
            labelHP.AutoSize = true;
            labelHP.BackColor = Color.Transparent;
            labelHP.Font = new Font("Script MT Bold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelHP.ForeColor = Color.Gold;
            labelHP.Location = new Point(12, 63);
            labelHP.Name = "labelHP";
            labelHP.Size = new Size(76, 38);
            labelHP.TabIndex = 0;
            labelHP.Text = "HP:";
            // 
            // buttonAttack
            // 
            buttonAttack.Location = new Point(13, 308);
            buttonAttack.Name = "buttonAttack";
            buttonAttack.Size = new Size(167, 68);
            buttonAttack.TabIndex = 5;
            buttonAttack.Text = "Attack";
            buttonAttack.UseVisualStyleBackColor = true;
            buttonAttack.Click += buttonAttack_Click;
            // 
            // pictureBoxEnemy
            // 
            pictureBoxEnemy.Anchor = AnchorStyles.None;
            pictureBoxEnemy.BackColor = Color.Transparent;
            pictureBoxEnemy.BackgroundImage = Properties.Resources.EnemyZombieShambler;
            pictureBoxEnemy.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBoxEnemy.Location = new Point(544, 205);
            pictureBoxEnemy.Name = "pictureBoxEnemy";
            pictureBoxEnemy.Size = new Size(170, 233);
            pictureBoxEnemy.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxEnemy.TabIndex = 1;
            pictureBoxEnemy.TabStop = false;
            // 
            // MapApartment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            Controls.Add(PanelMapApartment);
            Name = "MapApartment";
            Size = new Size(959, 545);
            Load += MapApartment_Load;
            PanelMapApartment.ResumeLayout(false);
            PanelMapApartment.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxEnemy).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button ButtonExplore;
        private Panel PanelMapApartment;
        private PictureBox pictureBoxEnemy;
        private Button buttonAttack;
        private Panel panel2;
        private Label labelEnemy;
        private Label labelCurrentEnemyHP;
        private Label labelEnemyHP;
        private Panel panel1;
        private Label labelCurrentHealthPotions;
        private Label labelHealthPotions;
        private Label labelCurrentGold;
        private Label labelGold;
        private Label labelPlayer;
        private Label labelCurrentHP;
        private Label labelHP;
        private Label labelCurrentGameProgress;
        private Label labelCurrentStageSelected;
        private Label labelCurrentEnemySelected;
        private RichTextBox richTextBoxMain;
        private Button buttonUsePotion;
    }
}

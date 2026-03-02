namespace Zombie_Survival_Game_2
{
    partial class Explore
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
            ButtonApartments = new Button();
            ButtonFireStation = new Button();
            PanelExplore = new Panel();
            ButtonGarage = new Button();
            ButtonGroceryStore = new Button();
            ButtonHospital = new Button();
            ButtonLighthouse = new Button();
            ButtonLumberyard = new Button();
            ButtonPoliceStation = new Button();
            ButtonRestaurant = new Button();
            ButtonSawmill = new Button();
            PanelExplore.SuspendLayout();
            SuspendLayout();
            // 
            // ButtonApartments
            // 
            ButtonApartments.Location = new Point(13, 13);
            ButtonApartments.Name = "ButtonApartments";
            ButtonApartments.Size = new Size(85, 23);
            ButtonApartments.TabIndex = 0;
            ButtonApartments.Text = "Apartments";
            ButtonApartments.UseVisualStyleBackColor = true;
            ButtonApartments.Click += ButtonApartments_Click;
            // 
            // ButtonFireStation
            // 
            ButtonFireStation.Location = new Point(104, 13);
            ButtonFireStation.Name = "ButtonFireStation";
            ButtonFireStation.Size = new Size(85, 23);
            ButtonFireStation.TabIndex = 1;
            ButtonFireStation.Text = "FireStation";
            ButtonFireStation.UseVisualStyleBackColor = true;
            ButtonFireStation.Click += ButtonFireStation_Click;
            // 
            // PanelExplore
            // 
            PanelExplore.BackgroundImage = Properties.Resources.MapTown;
            PanelExplore.BackgroundImageLayout = ImageLayout.Stretch;
            PanelExplore.Controls.Add(ButtonSawmill);
            PanelExplore.Controls.Add(ButtonRestaurant);
            PanelExplore.Controls.Add(ButtonPoliceStation);
            PanelExplore.Controls.Add(ButtonLumberyard);
            PanelExplore.Controls.Add(ButtonLighthouse);
            PanelExplore.Controls.Add(ButtonHospital);
            PanelExplore.Controls.Add(ButtonGroceryStore);
            PanelExplore.Controls.Add(ButtonGarage);
            PanelExplore.Controls.Add(ButtonFireStation);
            PanelExplore.Controls.Add(ButtonApartments);
            PanelExplore.Dock = DockStyle.Fill;
            PanelExplore.Location = new Point(0, 0);
            PanelExplore.Name = "PanelExplore";
            PanelExplore.Size = new Size(824, 478);
            PanelExplore.TabIndex = 2;
            // 
            // ButtonGarage
            // 
            ButtonGarage.Location = new Point(13, 42);
            ButtonGarage.Name = "ButtonGarage";
            ButtonGarage.Size = new Size(85, 23);
            ButtonGarage.TabIndex = 2;
            ButtonGarage.Text = "Garage";
            ButtonGarage.UseVisualStyleBackColor = true;
            ButtonGarage.Click += ButtonGarage_Click;
            // 
            // ButtonGroceryStore
            // 
            ButtonGroceryStore.Location = new Point(104, 42);
            ButtonGroceryStore.Name = "ButtonGroceryStore";
            ButtonGroceryStore.Size = new Size(85, 23);
            ButtonGroceryStore.TabIndex = 3;
            ButtonGroceryStore.Text = "Grocery Store";
            ButtonGroceryStore.UseVisualStyleBackColor = true;
            ButtonGroceryStore.Click += ButtonGroceryStore_Click;
            // 
            // ButtonHospital
            // 
            ButtonHospital.Location = new Point(195, 42);
            ButtonHospital.Name = "ButtonHospital";
            ButtonHospital.Size = new Size(85, 23);
            ButtonHospital.TabIndex = 4;
            ButtonHospital.Text = "Hospital";
            ButtonHospital.UseVisualStyleBackColor = true;
            ButtonHospital.Click += ButtonHospital_Click;
            // 
            // ButtonLighthouse
            // 
            ButtonLighthouse.Location = new Point(286, 42);
            ButtonLighthouse.Name = "ButtonLighthouse";
            ButtonLighthouse.Size = new Size(85, 23);
            ButtonLighthouse.TabIndex = 5;
            ButtonLighthouse.Text = "Lighthouse";
            ButtonLighthouse.UseVisualStyleBackColor = true;
            ButtonLighthouse.Click += ButtonLighthouse_Click;
            // 
            // ButtonLumberyard
            // 
            ButtonLumberyard.Location = new Point(377, 42);
            ButtonLumberyard.Name = "ButtonLumberyard";
            ButtonLumberyard.Size = new Size(85, 23);
            ButtonLumberyard.TabIndex = 6;
            ButtonLumberyard.Text = "Lumberyard";
            ButtonLumberyard.UseVisualStyleBackColor = true;
            ButtonLumberyard.Click += ButtonLumberyard_Click;
            // 
            // ButtonPoliceStation
            // 
            ButtonPoliceStation.Location = new Point(468, 42);
            ButtonPoliceStation.Name = "ButtonPoliceStation";
            ButtonPoliceStation.Size = new Size(85, 23);
            ButtonPoliceStation.TabIndex = 7;
            ButtonPoliceStation.Text = "Police Station";
            ButtonPoliceStation.UseVisualStyleBackColor = true;
            ButtonPoliceStation.Click += ButtonPoliceStation_Click;
            // 
            // ButtonRestaurant
            // 
            ButtonRestaurant.Location = new Point(559, 42);
            ButtonRestaurant.Name = "ButtonRestaurant";
            ButtonRestaurant.Size = new Size(85, 23);
            ButtonRestaurant.TabIndex = 8;
            ButtonRestaurant.Text = "Restaurant";
            ButtonRestaurant.UseVisualStyleBackColor = true;
            ButtonRestaurant.Click += ButtonRestaurant_Click;
            // 
            // ButtonSawmill
            // 
            ButtonSawmill.Location = new Point(650, 42);
            ButtonSawmill.Name = "ButtonSawmill";
            ButtonSawmill.Size = new Size(85, 23);
            ButtonSawmill.TabIndex = 9;
            ButtonSawmill.Text = "Sawmill";
            ButtonSawmill.UseVisualStyleBackColor = true;
            ButtonSawmill.Click += ButtonSawmill_Click;
            // 
            // Explore
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            Controls.Add(PanelExplore);
            Name = "Explore";
            Size = new Size(824, 478);
            PanelExplore.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button ButtonApartments;
        private Button ButtonFireStation;
        private Panel PanelExplore;
        private Button ButtonSawmill;
        private Button ButtonRestaurant;
        private Button ButtonPoliceStation;
        private Button ButtonLumberyard;
        private Button ButtonLighthouse;
        private Button ButtonHospital;
        private Button ButtonGroceryStore;
        private Button ButtonGarage;
    }
}

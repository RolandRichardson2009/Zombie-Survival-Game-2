using CurrentMenuEngine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Zombie_Survival_Game_2
{
    public partial class Explore : UserControl
    {
        MenuSwitcher menuSwitcher = new MenuSwitcher();//create instance of dll
        public Explore()
        {
            InitializeComponent();
        }
        private void ButtonApartments_Click(object sender, EventArgs e)
        {
            try
            {
                string path = @"../menuData.txt";//set file path
                if (File.Exists(path))//check if file exists
                {
                    TextWriter tw = new StreamWriter("../menuData.txt");//create a new textwriter object with the given file path.
                    tw.Write("MapApartment");//write contents of richtextboxmain to file
                    tw.Close();//close file
                }
            }
            catch (Exception ex)//catch exception value
            {
                MessageBox.Show(ex.Message);//display exception value
            }
            var panelContainer = this.Parent as Panel;
            var form1 = panelContainer.TopLevelControl as FormMain;
            MapApartment mapApartment = new MapApartment();
            mapApartment.Dock = DockStyle.Fill;
            form1.AddControlsProgrammatically("MapApartment");
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Clear();
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Add(mapApartment);
        }
        private void ButtonFireStation_Click(object sender, EventArgs e)
        {
            try
            {
                string path = @"../menuData.txt";//set file path
                if (File.Exists(path))//check if file exists
                {
                    TextWriter tw = new StreamWriter("../menuData.txt");//create a new textwriter object with the given file path.
                    tw.Write("MapFireStation");//write contents of richtextboxmain to file
                    tw.Close();//close file
                }
            }
            catch (Exception ex)//catch exception value
            {
                MessageBox.Show(ex.Message);//display exception value
            }
            var panelContainer = this.Parent as Panel;
            var form1 = panelContainer.TopLevelControl as FormMain;
            MapFireStation mapFireStation = new MapFireStation();
            mapFireStation.Dock = DockStyle.Fill;
            form1.AddControlsProgrammatically("MapFireStation");
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Clear();
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Add(mapFireStation);
        }

        private void ButtonGarage_Click(object sender, EventArgs e)
        {
            try
            {
                string path = @"../menuData.txt";//set file path
                if (File.Exists(path))//check if file exists
                {
                    TextWriter tw = new StreamWriter("../menuData.txt");//create a new textwriter object with the given file path.
                    tw.Write("MapGarage");//write contents of richtextboxmain to file
                    tw.Close();//close file
                }
            }
            catch (Exception ex)//catch exception value
            {
                MessageBox.Show(ex.Message);//display exception value
            }
            var panelContainer = this.Parent as Panel;
            var form1 = panelContainer.TopLevelControl as FormMain;
            MapGarage mapGarage = new MapGarage();
            mapGarage.Dock = DockStyle.Fill;
            form1.AddControlsProgrammatically("MapGarage");
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Clear();
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Add(mapGarage);
        }

        private void ButtonGroceryStore_Click(object sender, EventArgs e)
        {
            try
            {
                string path = @"../menuData.txt";//set file path
                if (File.Exists(path))//check if file exists
                {
                    TextWriter tw = new StreamWriter("../menuData.txt");//create a new textwriter object with the given file path.
                    tw.Write("MapGroceryStore");//write contents of richtextboxmain to file
                    tw.Close();//close file
                }
            }
            catch (Exception ex)//catch exception value
            {
                MessageBox.Show(ex.Message);//display exception value
            }
            var panelContainer = this.Parent as Panel;
            var form1 = panelContainer.TopLevelControl as FormMain;
            MapGroceryStore mapGroceryStore = new MapGroceryStore();
            mapGroceryStore.Dock = DockStyle.Fill;
            form1.AddControlsProgrammatically("MapGroceryStore");
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Clear();
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Add(mapGroceryStore);
        }

        private void ButtonHospital_Click(object sender, EventArgs e)
        {
            try
            {
                string path = @"../menuData.txt";//set file path
                if (File.Exists(path))//check if file exists
                {
                    TextWriter tw = new StreamWriter("../menuData.txt");//create a new textwriter object with the given file path.
                    tw.Write("MapHospital");//write contents of richtextboxmain to file
                    tw.Close();//close file
                }
            }
            catch (Exception ex)//catch exception value
            {
                MessageBox.Show(ex.Message);//display exception value
            }
            var panelContainer = this.Parent as Panel;
            var form1 = panelContainer.TopLevelControl as FormMain;
            MapHospital mapHospital = new MapHospital();
            mapHospital.Dock = DockStyle.Fill;
            form1.AddControlsProgrammatically("MapHospital");
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Clear();
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Add(mapHospital);
        }

        private void ButtonLighthouse_Click(object sender, EventArgs e)
        {
            try
            {
                string path = @"../menuData.txt";//set file path
                if (File.Exists(path))//check if file exists
                {
                    TextWriter tw = new StreamWriter("../menuData.txt");//create a new textwriter object with the given file path.
                    tw.Write("MapLighthouse");//write contents of richtextboxmain to file
                    tw.Close();//close file
                }
            }
            catch (Exception ex)//catch exception value
            {
                MessageBox.Show(ex.Message);//display exception value
            }
            var panelContainer = this.Parent as Panel;
            var form1 = panelContainer.TopLevelControl as FormMain;
            MapLighthouse mapLighthouse = new MapLighthouse();
            mapLighthouse.Dock = DockStyle.Fill;
            form1.AddControlsProgrammatically("MapLighthouse");
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Clear();
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Add(mapLighthouse);
        }

        private void ButtonLumberyard_Click(object sender, EventArgs e)
        {
            try
            {
                string path = @"../menuData.txt";//set file path
                if (File.Exists(path))//check if file exists
                {
                    TextWriter tw = new StreamWriter("../menuData.txt");//create a new textwriter object with the given file path.
                    tw.Write("MapLumberyard");//write contents of richtextboxmain to file
                    tw.Close();//close file
                }
            }
            catch (Exception ex)//catch exception value
            {
                MessageBox.Show(ex.Message);//display exception value
            }
            var panelContainer = this.Parent as Panel;
            var form1 = panelContainer.TopLevelControl as FormMain;
            MapLumberyard mapLumberyard = new MapLumberyard();
            mapLumberyard.Dock = DockStyle.Fill;
            form1.AddControlsProgrammatically("MapLumberyard");
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Clear();
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Add(mapLumberyard);
        }

        private void ButtonPoliceStation_Click(object sender, EventArgs e)
        {
            try
            {
                string path = @"../menuData.txt";//set file path
                if (File.Exists(path))//check if file exists
                {
                    TextWriter tw = new StreamWriter("../menuData.txt");//create a new textwriter object with the given file path.
                    tw.Write("MapPoliceStation");//write contents of richtextboxmain to file
                    tw.Close();//close file
                }
            }
            catch (Exception ex)//catch exception value
            {
                MessageBox.Show(ex.Message);//display exception value
            }
            var panelContainer = this.Parent as Panel;
            var form1 = panelContainer.TopLevelControl as FormMain;
            MapPoliceStation mapPoliceStation = new MapPoliceStation();
            mapPoliceStation.Dock = DockStyle.Fill;
            form1.AddControlsProgrammatically("MapPoliceStation");
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Clear();
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Add(mapPoliceStation);
        }

        private void ButtonRestaurant_Click(object sender, EventArgs e)
        {
            try
            {
                string path = @"../menuData.txt";//set file path
                if (File.Exists(path))//check if file exists
                {
                    TextWriter tw = new StreamWriter("../menuData.txt");//create a new textwriter object with the given file path.
                    tw.Write("MapRestaurant");//write contents of richtextboxmain to file
                    tw.Close();//close file
                }
            }
            catch (Exception ex)//catch exception value
            {
                MessageBox.Show(ex.Message);//display exception value
            }
            var panelContainer = this.Parent as Panel;
            var form1 = panelContainer.TopLevelControl as FormMain;
            MapRestaurant mapRestaurant = new MapRestaurant();
            mapRestaurant.Dock = DockStyle.Fill;
            form1.AddControlsProgrammatically("MapFireStation");
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Clear();
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Add(mapRestaurant);
        }

        private void ButtonSawmill_Click(object sender, EventArgs e)
        {
            try
            {
                string path = @"../menuData.txt";//set file path
                if (File.Exists(path))//check if file exists
                {
                    TextWriter tw = new StreamWriter("../menuData.txt");//create a new textwriter object with the given file path.
                    tw.Write("MapSawmill");//write contents of richtextboxmain to file
                    tw.Close();//close file
                }
            }
            catch (Exception ex)//catch exception value
            {
                MessageBox.Show(ex.Message);//display exception value
            }
            var panelContainer = this.Parent as Panel;
            var form1 = panelContainer.TopLevelControl as FormMain;
            MapSawmill mapSawmill = new MapSawmill();
            mapSawmill.Dock = DockStyle.Fill;
            form1.AddControlsProgrammatically("MapSawmill");
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Clear();
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Add(mapSawmill);
        }
    }
}

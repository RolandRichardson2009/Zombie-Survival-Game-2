using CurrentMenuEngine;
using System.Data;
using System.Reflection;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Zombie_Survival_Game_2
{
    public partial class FormMain : Form
    {
        private Explore explore;
        MenuSwitcher menuSwitcher = new MenuSwitcher();//create instance of dll
        public FormMain()
        {
            InitializeComponent();
        }
        private void FormMain_Load(object sender, EventArgs e)
        {
            string path = @"../menuData.txt";//set file path
            if (File.Exists(path))//check if file exists
            {
                var list = menuSwitcher.RefreshMenu();//create list to be filled by datatable
                for (int i = 0; i < list.Count; i++)//execute based on length of list
                {
                    DataTable dt = new DataTable();//create new instance of data table
                    AddControlsProgrammatically(list[0].CurrentMenu);
                    dt.Columns.Add("CurrentMenu");//add column to data table
                    try
                    {
                        dt.Rows.Add(new object[]
                        {
                            list[i].CurrentMenu
                        }
                        );//add new row to data table using values from list
                        AddControlsProgrammatically(list[0].CurrentMenu);
                    }
                    catch (Exception ex)//catch exception value
                    {
                        MessageBox.Show(ex.Message);//display exception value
                    }
                }
            }
            else
            {
                TextWriter tw = new StreamWriter("../menuData.txt");//create a new textwriter object with the given file path. to be used if file is already open
                tw.Close();//close file
            }

        }

        public void AddControlsProgrammatically(string currentMenu)
        {
            string controlTypeName = "Zombie_Survival_Game_2."+currentMenu; // Or your custom control's full name
            Type type = Type.GetType(controlTypeName);
            if (type != null && typeof(Control).IsAssignableFrom(type))
            {
                Control newControl = (Control)Activator.CreateInstance(type);
                newControl.Dock = DockStyle.Fill;

                // Assuming 'this' is a Form or other container
                PanelMain.Controls.Add(newControl);
            }
        }
    }
}

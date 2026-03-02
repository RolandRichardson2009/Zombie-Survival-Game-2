using DungeonCrawlerEngine;
using EnemyDataEngine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Zombie_Survival_Game_2
{
    public partial class MapApartment : UserControl
    {
        PullCharacterData pullCharacterData = new PullCharacterData();//create instance of dll
        int currentEnemyHP = 0;
        PullEnemyData.EnemyZombieBleeder? enemyZombieBleederObject;
        PullEnemyData.EnemyZombieBrute? enemyZombieBruteObject;
        PullEnemyData.EnemyZombieBurning? enemyZombieBurningObject;
        PullEnemyData.EnemyZombieHazmat? enemyZombieHazmatObject;
        PullEnemyData.EnemyZombieInfected? enemyZombieInfectedObject;
        PullEnemyData.EnemyZombieLumberjack? enemyZombieLumberjackObject;
        PullEnemyData.EnemyZombieRunner? enemyZombieRunnerObject;
        PullEnemyData.EnemyZombieScreamer? enemyZombieScreamerObject;
        PullEnemyData.EnemyZombieShambler? enemyZombieShamblerObject;
        PullEnemyData.EnemyZombieStalker? enemyZombieStalkerObject;
        string? enemyName = "";
        string? backgroundName = "";
        int currentHP = 0;
        public MapApartment()
        {
            InitializeComponent();
        }
        private void ButtonExplore_Click(object sender, EventArgs e)
        {
            try
            {
                string path = @"../menuData.txt";//set file path
                if (File.Exists(path))//check if file exists
                {
                    TextWriter tw = new StreamWriter("../menuData.txt");//create a new textwriter object with the given file path.
                    tw.Write("Explore");//write contents of richtextboxmain to file
                    tw.Close();//close file
                }
            }
            catch (Exception ex)//catch exception value
            {
                MessageBox.Show(ex.Message);//display exception value
            }
            var panelContainer = this.Parent as Panel;
            var form1 = panelContainer.TopLevelControl as FormMain;
            Explore explore = new Explore();
            explore.Dock = DockStyle.Fill;
            form1.AddControlsProgrammatically("Explore");
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Clear();
            ((Panel)form1.Controls.Find("PanelMain", true)[0]).Controls.Add(explore);
        }
        private void buttonAttack_Click(object sender, EventArgs e)
        {
            if (int.Parse(labelCurrentHP.Text) > 0)//only allow attacking if players current hp is above 0
            {
                try
                {
                    string path = @"../saveData.txt";//set file path
                    if (File.Exists(path))//check if file exists
                    {
                        int currentGold = (int.Parse(labelCurrentGold.Text));//set var of current gold to value stored in label

                        int currentHealthPotions = (int.Parse(labelCurrentHealthPotions.Text));
                        if (enemyName == "EnemyZombieBleeder")//Check if current enemy matches, then damage enemy, damage player, and set currentEnemyHP Var to current hp of enemy
                        {
                            enemyZombieBleederObject.TakeDamage();
                            currentHP = (int.Parse(labelCurrentHP.Text) - (int.Parse(enemyZombieBleederObject.DisplayDamage())));
                            currentEnemyHP = int.Parse(enemyZombieBleederObject.DisplayHP());
                        }
                        if (enemyName == "EnemyZombieBrute")//Check if current enemy matches, then damage enemy, damage player, and set currentEnemyHP Var to current hp of enemy
                        {
                            enemyZombieBruteObject.TakeDamage();
                            currentHP = (int.Parse(labelCurrentHP.Text) - (int.Parse(enemyZombieBruteObject.DisplayDamage())));
                            currentEnemyHP = int.Parse(enemyZombieBruteObject.DisplayHP());
                        }
                        if (enemyName == "EnemyZombieBurning")//Check if current enemy matches, then damage enemy, damage player, and set currentEnemyHP Var to current hp of enemy
                        {
                            enemyZombieBurningObject.TakeDamage();
                            currentHP = (int.Parse(labelCurrentHP.Text) - (int.Parse(enemyZombieBurningObject.DisplayDamage())));
                            currentEnemyHP = int.Parse(enemyZombieBurningObject.DisplayHP());
                        }
                        if (enemyName == "EnemyZombieHazmat")//Check if current enemy matches, then damage enemy, damage player, and set currentEnemyHP Var to current hp of enemy
                        {
                            enemyZombieHazmatObject.TakeDamage();
                            currentHP = (int.Parse(labelCurrentHP.Text) - (int.Parse(enemyZombieHazmatObject.DisplayDamage())));
                            currentEnemyHP = int.Parse(enemyZombieHazmatObject.DisplayHP());
                        }
                        if (enemyName == "EnemyZombieInfected")//Check if current enemy matches, then damage enemy, damage player, and set currentEnemyHP Var to current hp of enemy
                        {
                            enemyZombieInfectedObject.TakeDamage();
                            currentHP = (int.Parse(labelCurrentHP.Text) - (int.Parse(enemyZombieInfectedObject.DisplayDamage())));
                            currentEnemyHP = int.Parse(enemyZombieInfectedObject.DisplayHP());
                        }
                        if (enemyName == "EnemyZombieLumberjack")//Check if current enemy matches, then damage enemy, damage player, and set currentEnemyHP Var to current hp of enemy
                        {
                            enemyZombieLumberjackObject.TakeDamage();
                            currentHP = (int.Parse(labelCurrentHP.Text) - (int.Parse(enemyZombieLumberjackObject.DisplayDamage())));
                            currentEnemyHP = int.Parse(enemyZombieLumberjackObject.DisplayHP());
                        }
                        if (enemyName == "EnemyZombieRunner")//Check if current enemy matches, then damage enemy, damage player, and set currentEnemyHP Var to current hp of enemy
                        {
                            enemyZombieRunnerObject.TakeDamage();
                            currentHP = (int.Parse(labelCurrentHP.Text) - (int.Parse(enemyZombieRunnerObject.DisplayDamage())));
                            currentEnemyHP = int.Parse(enemyZombieRunnerObject.DisplayHP());
                        }
                        if (enemyName == "EnemyZombieScreamer")//Check if current enemy matches, then damage enemy, damage player, and set currentEnemyHP Var to current hp of enemy
                        {
                            enemyZombieScreamerObject.TakeDamage();
                            currentHP = (int.Parse(labelCurrentHP.Text) - (int.Parse(enemyZombieScreamerObject.DisplayDamage())));
                            currentEnemyHP = int.Parse(enemyZombieScreamerObject.DisplayHP());
                        }
                        if (enemyName == "EnemyZombieShambler")//Check if current enemy matches, then damage enemy, damage player, and set currentEnemyHP Var to current hp of enemy
                        {
                            enemyZombieShamblerObject.TakeDamage();
                            currentHP = (int.Parse(labelCurrentHP.Text) - (int.Parse(enemyZombieShamblerObject.DisplayDamage())));
                            currentEnemyHP = int.Parse(enemyZombieShamblerObject.DisplayHP());
                        }
                        if (enemyName == "EnemyZombieStalker")//Check if current enemy matches, then damage enemy, damage player, and set currentEnemyHP Var to current hp of enemy
                        {
                            enemyZombieStalkerObject.TakeDamage();
                            currentHP = (int.Parse(labelCurrentHP.Text) - (int.Parse(enemyZombieStalkerObject.DisplayDamage())));
                            currentEnemyHP = int.Parse(enemyZombieStalkerObject.DisplayHP());
                        }
                        labelCurrentEnemyHP.Text = currentEnemyHP.ToString();//set label to currentEnemyHP value
                        int currentEnemySelected = (int.Parse(labelCurrentEnemySelected.Text));//set variable to appropriate label value
                        int currentStageSelected = (int.Parse(labelCurrentStageSelected.Text));//set variable to appropriate label value
                        int currentGameProgress = (int.Parse(labelCurrentGameProgress.Text));//set variable to appropriate label value
                        var fileLocation = File.ReadAllLines("../saveData.txt"); //get file location of declared file name
                        List<string> lines = new List<string>(fileLocation);//create a new list object to hold contents of txt document
                        richTextBoxMain.Text = "";//Clear richtextboxmain
                        richTextBoxMain.Text = //richtextbox used to store info to be saved to file to organize it, it is hidden so user will not see
                                     currentGold.ToString()
                            + ", " + currentHP.ToString()
                            + ", " + currentHealthPotions.ToString()
                            + ", " + currentEnemyHP.ToString()
                            + ", " + labelCurrentEnemySelected.Text
                            + ", " + labelCurrentStageSelected.Text
                            + ", " + currentGameProgress.ToString()
                            + "\n"; //richtextbox used to store info to be saved to file to organize it, it is hidden so user will not see
                        TextWriter tw = new StreamWriter("../saveData.txt");//create a new textwriter object with the given file path.
                        tw.Write(richTextBoxMain.Text);//write contents of richtextboxmain to file
                        tw.Close();//close file
                        richTextBoxMain.Text = "";//Clear richtextboxmain
                        if (File.Exists(path))//check if file exists
                        {
                            var list = pullCharacterData.RefreshCharacterData();//create list to be filled by datatable
                            for (int i = 0; i < list.Count; i++)//execute based on length of list
                            {
                                DataTable dt = new DataTable();//create new instance of data table
                                dt.Columns.Add("Gold");//add column to data table
                                dt.Columns.Add("HP");//add column to data table
                                dt.Columns.Add("HealthPotions");//add column to data table
                                dt.Columns.Add("EnemyHP");//add column to data table
                                dt.Columns.Add("CurrentEnemySelected");//add column to data table
                                dt.Columns.Add("CurrentStageSelected");//add column to data table
                                dt.Columns.Add("CurrentGameProgress");//add column to data table
                                dt.Rows.Add(new object[] {
                            list[i].Gold,//add new row to data table using values from list
                            list[i].HP,//add new row to data table using values from list
                            list[i].HealthPotions,//add new row to data table using values from list
                            list[i].EnemyHP,//add new row to data table using values from list
                            list[i].CurrentEnemySelected,//add new row to data table using values from list
                            list[i].CurrentStageSelected,//add new row to data table using values from list
                            list[i].CurrentGameProgress//add new row to data table using values from list
                            });//add new row to data table using values from list
                                labelCurrentGold.Text = dt.Rows[i]["Gold"].ToString();//set label value to datatable value
                                labelCurrentHP.Text = dt.Rows[i]["HP"].ToString();//set label value to datatable value
                                labelCurrentHealthPotions.Text = dt.Rows[i]["HealthPotions"].ToString();//set label value to datatable value
                                labelCurrentEnemyHP.Text = dt.Rows[i]["EnemyHP"].ToString();//set label value to datatable value
                                labelCurrentEnemySelected.Text = dt.Rows[i]["CurrentEnemySelected"].ToString();//set label value to datatable value
                                labelCurrentStageSelected.Text = dt.Rows[i]["CurrentStageSelected"].ToString();//set label value to datatable value
                                labelCurrentGameProgress.Text = dt.Rows[i]["CurrentGameProgress"].ToString();//set label value to datatable value
                                if (int.Parse(labelCurrentEnemyHP.Text) <= 0)
                                {
                                    if (enemyName == "EnemyZombieBleeder")//If enemy type matches, set object to null
                                    {
                                        enemyZombieBleederObject = null;
                                    }
                                    if (enemyName == "EnemyZombieBrute")//If enemy type matches, set object to null
                                    {
                                        enemyZombieBruteObject = null;
                                    }
                                    if (enemyName == "EnemyZombieBurning")//If enemy type matches, set object to null
                                    {
                                        enemyZombieBurningObject = null;
                                    }
                                    if (enemyName == "EnemyZombieHazmat")//If enemy type matches, set object to null
                                    {
                                        enemyZombieHazmatObject = null;
                                    }
                                    if (enemyName == "EnemyZombieInfected")//If enemy type matches, set object to null
                                    {
                                        enemyZombieInfectedObject = null;
                                    }
                                    if (enemyName == "EnemyZombieLumberjack")//If enemy type matches, set object to null
                                    {
                                        enemyZombieLumberjackObject = null;
                                    }
                                    if (enemyName == "EnemyZombieRunner")//If enemy type matches, set object to null
                                    {
                                        enemyZombieRunnerObject = null;
                                    }
                                    if (enemyName == "EnemyZombieScreamer")//If enemy type matches, set object to null
                                    {
                                        enemyZombieScreamerObject = null;
                                    }
                                    if (enemyName == "EnemyZombieShambler")//If enemy type matches, set object to null
                                    {
                                        enemyZombieShamblerObject = null;
                                    }
                                    if (enemyName == "EnemyZombieStalker")//If enemy type matches, set object to null
                                    {
                                        enemyZombieStalkerObject = null;
                                    }

                                    Random _random = new Random();//create new random number variable
                                    int randomNumber = _random.Next(0, 9);// set random number to a number between 0 and 9
                                    enemyName = Enum.GetName(typeof(DungeonCrawlerEngine.PullCharacterData.CharacterData.CurrentEnemySelectedEnum), randomNumber);//select a enemy from the Enum list, use the random number to select which one
                                    string filePath = $@"C:\Users\Desktop\source\repos\Zombie Survival Game 2\Zombie Survival Game 2\Resources\{enemyName}.png";//use the name grabbed from the enum list as part of the file name
                                    pictureBoxEnemy.BackgroundImage = Image.FromFile(filePath);//set enemy image to image from file path

                                    if (enemyName == "EnemyZombieBleeder")//if enemy name matches given name:
                                    {
                                        enemyZombieBleederObject = new PullEnemyData.EnemyZombieBleeder();//assign to enemy type object to new instance of that enemy
                                        currentEnemyHP = int.Parse(enemyZombieBleederObject.DisplayHP());//set currentEnemyHP Var to new objects HP value
                                    }
                                    if (enemyName == "EnemyZombieBrute")//if enemy name matches given name:
                                    {
                                        enemyZombieBruteObject = new PullEnemyData.EnemyZombieBrute();//assign to enemy type object to new instance of that enemy
                                        currentEnemyHP = int.Parse(enemyZombieBruteObject.DisplayHP());//set currentEnemyHP Var to new objects HP value
                                    }
                                    if (enemyName == "EnemyZombieBurning")//if enemy name matches given name:
                                    {
                                        enemyZombieBurningObject = new PullEnemyData.EnemyZombieBurning();//assign to enemy type object to new instance of that enemy
                                        currentEnemyHP = int.Parse(enemyZombieBurningObject.DisplayHP());//set currentEnemyHP Var to new objects HP value
                                    }
                                    if (enemyName == "EnemyZombieHazmat")//if enemy name matches given name:
                                    {
                                        enemyZombieHazmatObject = new PullEnemyData.EnemyZombieHazmat();//assign to enemy type object to new instance of that enemy
                                        currentEnemyHP = int.Parse(enemyZombieHazmatObject.DisplayHP());//set currentEnemyHP Var to new objects HP value
                                    }
                                    if (enemyName == "EnemyZombieInfected")//if enemy name matches given name:
                                    {
                                        enemyZombieInfectedObject = new PullEnemyData.EnemyZombieInfected();//assign to enemy type object to new instance of that enemy
                                        currentEnemyHP = int.Parse(enemyZombieInfectedObject.DisplayHP());//set currentEnemyHP Var to new objects HP value
                                    }
                                    if (enemyName == "EnemyZombieLumberjack")//if enemy name matches given name:
                                    {
                                        enemyZombieLumberjackObject = new PullEnemyData.EnemyZombieLumberjack();//assign to enemy type object to new instance of that enemy
                                        currentEnemyHP = int.Parse(enemyZombieLumberjackObject.DisplayHP());//set currentEnemyHP Var to new objects HP value
                                    }
                                    if (enemyName == "EnemyZombieRunner")//if enemy name matches given name:
                                    {
                                        enemyZombieRunnerObject = new PullEnemyData.EnemyZombieRunner();//assign to enemy type object to new instance of that enemy
                                        currentEnemyHP = int.Parse(enemyZombieRunnerObject.DisplayHP());//set currentEnemyHP Var to new objects HP value
                                    }
                                    if (enemyName == "EnemyZombieScreamer")//if enemy name matches given name:
                                    {
                                        enemyZombieScreamerObject = new PullEnemyData.EnemyZombieScreamer();//assign to enemy type object to new instance of that enemy
                                        currentEnemyHP = int.Parse(enemyZombieScreamerObject.DisplayHP());//set currentEnemyHP Var to new objects HP value
                                    }
                                    if (enemyName == "EnemyZombieShambler")//if enemy name matches given name:
                                    {
                                        enemyZombieShamblerObject = new PullEnemyData.EnemyZombieShambler();//assign to enemy type object to new instance of that enemy
                                        currentEnemyHP = int.Parse(enemyZombieShamblerObject.DisplayHP());//set currentEnemyHP Var to new objects HP value
                                    }
                                    if (enemyName == "EnemyZombieStalker")//if enemy name matches given name:
                                    {
                                        enemyZombieStalkerObject = new PullEnemyData.EnemyZombieStalker();//assign to enemy type object to new instance of that enemy
                                        currentEnemyHP = int.Parse(enemyZombieStalkerObject.DisplayHP());//set currentEnemyHP Var to new objects HP value
                                    }
                                    labelCurrentEnemyHP.Text = currentEnemyHP.ToString();//set label value to currentEnemyHP var value
                                    randomNumber = _random.Next(0, 9);//assign new random number to var
                                    backgroundName = Enum.GetName(typeof(DungeonCrawlerEngine.PullCharacterData.CharacterData.CurrentStageSelectedEnum), randomNumber);//get background name from Enum at location provided by random number
                                    filePath = $@"C:\Users\Desktop\source\repos\Zombie Survival Game 2\Zombie Survival Game 2\Resources\{backgroundName}.png";//use background name for file path
                                    this.BackgroundImage = System.Drawing.Image.FromFile(filePath);//set background image to image at file path
                                    object enumObjectEnemy = Enum.Parse(typeof(DungeonCrawlerEngine.PullCharacterData.CharacterData.CurrentEnemySelectedEnum), enemyName);//get enum value at specified location
                                    labelCurrentEnemySelected.Text = ((int)enumObjectEnemy).ToString();//assign int value of enum to label
                                    object enumObjectBackground = Enum.Parse(typeof(DungeonCrawlerEngine.PullCharacterData.CharacterData.CurrentStageSelectedEnum), backgroundName);//get enum value at specified location
                                    labelCurrentStageSelected.Text = ((int)enumObjectBackground).ToString();//assign int value of enum to label
                                    try
                                    {
                                        path = @"../saveData.txt";//set file path
                                        if (File.Exists(path))//check if file exists
                                        {
                                            currentGold = (int.Parse(labelCurrentGold.Text) + 10);//increase current gold by 10
                                            currentHP = (int.Parse(labelCurrentHP.Text));//set variable to label value
                                            currentHealthPotions = (int.Parse(labelCurrentHealthPotions.Text));//set variable to label value
                                            currentEnemyHP = int.Parse(labelCurrentEnemyHP.Text);//set variable to label value
                                            currentEnemySelected = (int.Parse(labelCurrentEnemySelected.Text));//set variable to label value
                                            currentStageSelected = (int.Parse(labelCurrentStageSelected.Text));//set variable to label value
                                            currentGameProgress = (int.Parse(labelCurrentGameProgress.Text) + 1);//advance game progress by 1
                                            fileLocation = File.ReadAllLines("../saveData.txt"); //get file location of declared file name
                                            lines = new List<string>(fileLocation);//create a new list object to hold contents of txt document
                                            richTextBoxMain.Text = "";//Clear richtextboxmain
                                            richTextBoxMain.Text =
                                                       currentGold.ToString() +//add value to Rich Text Box
                                                ", " + currentHP.ToString() +//add value to Rich Text Box
                                                ", " + currentHealthPotions.ToString() +//add value to Rich Text Box
                                                ", " + currentEnemyHP.ToString() +//add value to Rich Text Box
                                                ", " + currentEnemySelected.ToString() +//add value to Rich Text Box
                                                ", " + currentStageSelected.ToString() +//add value to Rich Text Box
                                                ", " + currentGameProgress.ToString() +//add value to Rich Text Box
                                              "\n";//richtextbox used to store info to be saved to file to organize it, it is hidden so user will not see
                                            tw = new StreamWriter("../saveData.txt");//create a new textwriter object with the given file path.
                                            tw.Write(richTextBoxMain.Text);//write contents of richtextboxmain to file
                                            tw.Close();//close file
                                            richTextBoxMain.Text = "";//Clear richtextboxmain
                                            if (File.Exists(path))//check if file exists
                                            {
                                                list = pullCharacterData.RefreshCharacterData();//create list to be filled by datatable
                                                for (i = 0; i < list.Count; i++)//execute based on length of list
                                                {
                                                    dt = new DataTable();//create new instance of data table
                                                    dt.Columns.Add("Gold");//add column to data table
                                                    dt.Columns.Add("HP");//add column to data table
                                                    dt.Columns.Add("HealthPotions");//add column to data table
                                                    dt.Columns.Add("EnemyHP");//add column to data table
                                                    dt.Columns.Add("CurrentEnemySelected");//add column to data table
                                                    dt.Columns.Add("CurrentStageSelected");//add column to data table
                                                    dt.Columns.Add("CurrentGameProgress");//add column to data table
                                                    dt.Rows.Add(new object[]
                                                    {
                                                        list[i].Gold,//add new row to data table using values from list
                                                        list[i].HP,//add new row to data table using values from list
                                                        list[i].HealthPotions,//add new row to data table using values from list
                                                        list[i].EnemyHP,//add new row to data table using values from list
                                                        list[i].CurrentEnemySelected,//add new row to data table using values from list
                                                        list[i].CurrentStageSelected,//add new row to data table using values from list
                                                        list[i].CurrentGameProgress//add new row to data table using values from list
                                                    });//add new row to data table using values from list
                                                    labelCurrentGold.Text = dt.Rows[i]["Gold"].ToString();//set label to value in data table
                                                    labelCurrentHP.Text = dt.Rows[i]["HP"].ToString();//set label to value in data table
                                                    labelCurrentHealthPotions.Text = dt.Rows[i]["HealthPotions"].ToString();//set label to value in data table
                                                    labelCurrentEnemyHP.Text = dt.Rows[i]["EnemyHP"].ToString();//set label to value in data table
                                                    labelCurrentEnemySelected.Text = dt.Rows[i]["CurrentEnemySelected"].ToString();//set label to value in data table
                                                    labelCurrentStageSelected.Text = dt.Rows[i]["CurrentStageSelected"].ToString();//set label to value in data table
                                                    labelCurrentGameProgress.Text = dt.Rows[i]["CurrentGameProgress"].ToString();//set label to value in data table
                                                }
                                            }
                                        }
                                        else
                                        {
                                            tw = new StreamWriter("../saveData.txt");//create a new textwriter object with the given file path. to be used if file is already open
                                            tw.Close();//close file
                                        }
                                    }

                                    catch (Exception ex)//catch exception value
                                    {
                                        MessageBox.Show(ex.Message);//display exception value
                                    }
                                }
                            }
                        }
                    }

                }
                catch (Exception ex)//catch exception value
                {
                    MessageBox.Show(ex.Message);//display exception value
                }
            }
            else
            {
                MessageBox.Show("You must rest before you can continue fighting.");//display this if player health is 0 or below
            }
        }

        private void PanelMapApartment_Paint(object sender, PaintEventArgs e)
        {

        }

        private void MapApartment_Load(object sender, EventArgs e)
        {
            string path = @"../saveData.txt";//set file path
            if (File.Exists(path))//check if file exists
            {
                var list = pullCharacterData.RefreshCharacterData();//create list to be filled by datatable

                for (int i = 0; i < list.Count; i++)//execute based on length of list
                {
                    DataTable dt = new DataTable();//create new instance of data table
                    dt.Columns.Add("Gold");//add column to data table
                    dt.Columns.Add("HP");//add column to data table
                    dt.Columns.Add("HealthPotions");//add column to data table
                    dt.Columns.Add("EnemyHP");//add column to data table
                    dt.Columns.Add("CurrentEnemySelected");//add column to data table
                    dt.Columns.Add("CurrentStageSelected");//add column to data table
                    dt.Columns.Add("CurrentGameProgress");//add column to data table
                    dt.Rows.Add(new object[] {
                        list[i].Gold,//add new row to data table using values from list
                            list[i].HP,//add new row to data table using values from list
                            list[i].HealthPotions,//add new row to data table using values from list
                            list[i].EnemyHP,//add new row to data table using values from list
                            list[i].CurrentEnemySelected,//add new row to data table using values from list
                            list[i].CurrentStageSelected,//add new row to data table using values from list
                            list[i].CurrentGameProgress//add new row to data table using values from list
                            });//add new row to data table using values from list
                    labelCurrentGold.Text = dt.Rows[i]["Gold"].ToString();//set label value to datatable value
                    labelCurrentHP.Text = dt.Rows[i]["HP"].ToString();//set label value to datatable value
                    labelCurrentHealthPotions.Text = dt.Rows[i]["HealthPotions"].ToString();//set label value to datatable value
                    labelCurrentEnemyHP.Text = dt.Rows[i]["EnemyHP"].ToString();//set label value to datatable value
                    labelCurrentEnemySelected.Text = dt.Rows[i]["CurrentEnemySelected"].ToString();//set label value to datatable value
                    labelCurrentStageSelected.Text = dt.Rows[i]["CurrentStageSelected"].ToString();//set label value to datatable value
                    backgroundName = (Enum.GetName(typeof(DungeonCrawlerEngine.PullCharacterData.CharacterData.CurrentStageSelectedEnum), int.Parse(labelCurrentStageSelected.Text)).ToString());//set background name to value stored in enum at given location
                    labelCurrentGameProgress.Text = dt.Rows[i]["CurrentGameProgress"].ToString();//set label value to datatable value
                    try
                    {
                        enemyName = Enum.GetName(typeof(DungeonCrawlerEngine.PullCharacterData.CharacterData.CurrentEnemySelectedEnum), int.Parse(labelCurrentEnemySelected.Text));//set enemy name to value stored in enum at given location
                        string filePath = $@"C:\Users\Desktop\source\repos\Zombie Survival Game 2\Zombie Survival Game 2\Resources\{enemyName}.png";//use enemy name in file path
                        pictureBoxEnemy.BackgroundImage = Image.FromFile(filePath);//set enemy image to image at file path











                        if (enemyName == "EnemyZombieBleeder")//if enemy name matches given name
                        {
                            enemyZombieBleederObject = new PullEnemyData.EnemyZombieBleeder();//assign to object new instance of object
                            enemyZombieBleederObject.OverrideHP(labelCurrentEnemyHP.Text);//If form is reloaded, set object HP to value at given label
                        }
                        if (enemyName == "EnemyZombieBrute")//if enemy name matches given name
                        {
                            enemyZombieBruteObject = new PullEnemyData.EnemyZombieBrute();//assign to object new instance of object
                            enemyZombieBruteObject.OverrideHP(labelCurrentEnemyHP.Text);//If form is reloaded, set object HP to value at given label
                        }
                        if (enemyName == "EnemyZombieBurning")//if enemy name matches given name
                        {
                            enemyZombieBurningObject = new PullEnemyData.EnemyZombieBurning();//assign to object new instance of object
                            enemyZombieBurningObject.OverrideHP(labelCurrentEnemyHP.Text);//If form is reloaded, set object HP to value at given label
                        }
                        if (enemyName == "EnemyZombieHazmat")//if enemy name matches given name
                        {
                            enemyZombieHazmatObject = new PullEnemyData.EnemyZombieHazmat();//assign to object new instance of object
                            enemyZombieHazmatObject.OverrideHP(labelCurrentEnemyHP.Text);//If form is reloaded, set object HP to value at given label
                        }
                        if (enemyName == "EnemyZombieInfected")//if enemy name matches given name
                        {
                            enemyZombieInfectedObject = new PullEnemyData.EnemyZombieInfected();//assign to object new instance of object
                            enemyZombieInfectedObject.OverrideHP(labelCurrentEnemyHP.Text);//If form is reloaded, set object HP to value at given label
                        }
                        if (enemyName == "EnemyZombieLumberjack")//if enemy name matches given name
                        {
                            enemyZombieLumberjackObject = new PullEnemyData.EnemyZombieLumberjack();//assign to object new instance of object
                            enemyZombieLumberjackObject.OverrideHP(labelCurrentEnemyHP.Text);//If form is reloaded, set object HP to value at given label
                        }
                        if (enemyName == "EnemyZombieRunner")//if enemy name matches given name
                        {
                            enemyZombieRunnerObject = new PullEnemyData.EnemyZombieRunner();//assign to object new instance of object
                            enemyZombieRunnerObject.OverrideHP(labelCurrentEnemyHP.Text);//If form is reloaded, set object HP to value at given label
                        }
                        if (enemyName == "EnemyZombieScreamer")//if enemy name matches given name
                        {
                            enemyZombieScreamerObject = new PullEnemyData.EnemyZombieScreamer();//assign to object new instance of object
                            enemyZombieScreamerObject.OverrideHP(labelCurrentEnemyHP.Text);//If form is reloaded, set object HP to value at given label
                        }
                        if (enemyName == "EnemyZombieShambler")//if enemy name matches given name
                        {
                            enemyZombieShamblerObject = new PullEnemyData.EnemyZombieShambler();//assign to object new instance of object
                            enemyZombieShamblerObject.OverrideHP(labelCurrentEnemyHP.Text);//If form is reloaded, set object HP to value at given label
                        }
                        if (enemyName == "EnemyZombieStalker")//if enemy name matches given name
                        {
                            enemyZombieStalkerObject = new PullEnemyData.EnemyZombieStalker();//assign to object new instance of object
                            enemyZombieStalkerObject.OverrideHP(labelCurrentEnemyHP.Text);//If form is reloaded, set object HP to value at given label
                        }

                        backgroundName = Enum.GetName(typeof(DungeonCrawlerEngine.PullCharacterData.CharacterData.CurrentStageSelectedEnum), int.Parse(labelCurrentStageSelected.Text));//set background name to value from Enum at given location
                        filePath = $@"C:\Users\Desktop\source\repos\Zombie Survival Game 2\Zombie Survival Game 2\Resources\{backgroundName}.png";//use background name for file path
                        this.BackgroundImage = System.Drawing.Image.FromFile(filePath);//set background image based on file path
                    }
                    catch (Exception ex)//catch exception value
                    {
                        MessageBox.Show(ex.Message);//display exception value
                    }
                }
            }
            else
            {
                TextWriter tw = new StreamWriter("../saveData.txt");//create a new textwriter object with the given file path. to be used if file is already open
                tw.Close();//close file
            }
        }

        private void buttonUsePotion_Click(object sender, EventArgs e)
        {
            if (int.Parse(labelCurrentHealthPotions.Text) > 0)//if potions greater than 0
            {
                try
                {
                    string path = @"../saveData.txt";//set file path
                    if (File.Exists(path))//check if file exists
                    {
                        int currentGold = (int.Parse(labelCurrentGold.Text));
                        int currentHP = 100;
                        int currentHealthPotions = (int.Parse(labelCurrentHealthPotions.Text) - 1);
                        int currentEnemyHP = ((int.Parse(labelCurrentEnemyHP.Text)));
                        int currentEnemySelected = (int.Parse(labelCurrentEnemySelected.Text));
                        int currentStageSelected = (int.Parse(labelCurrentStageSelected.Text));
                        int currentGameProgress = (int.Parse(labelCurrentGameProgress.Text));
                        var fileLocation = File.ReadAllLines("../saveData.txt"); //get file location of declared file name
                        List<string> lines = new List<string>(fileLocation);//create a new list object to hold contents of txt document
                        richTextBoxMain.Text = "";//Clear richtextboxmain
                        richTextBoxMain.Text = currentGold.ToString() + ", " + currentHP.ToString() + ", " + currentHealthPotions.ToString() + ", "//richtextbox used to store info to be saved to file to organize it, it is hidden so user will not see
                          + currentEnemyHP.ToString() + ", " +
                          currentEnemySelected.ToString() + ", " +
                          currentStageSelected.ToString() + ", " +
                          currentGameProgress.ToString() +
                          "\n";//richtextbox used to store info to be saved to file to organize it, it is hidden so user will not see
                        TextWriter tw = new StreamWriter("../saveData.txt");//create a new textwriter object with the given file path.
                        tw.Write(richTextBoxMain.Text);//write contents of richtextboxmain to file
                        tw.Close();//close file
                        richTextBoxMain.Text = "";//Clear richtextboxmain
                        if (File.Exists(path))//check if file exists
                        {
                            var list = pullCharacterData.RefreshCharacterData();//create list to be filled by datatable
                            for (int i = 0; i < list.Count; i++)//execute based on length of list
                            {
                                DataTable dt = new DataTable();//create new instance of data table
                                dt.Columns.Add("Gold");//add column to data table
                                dt.Columns.Add("HP");//add column to data table
                                dt.Columns.Add("HealthPotions");//add column to data table
                                dt.Columns.Add("EnemyHP");//add column to data table
                                dt.Columns.Add("CurrentEnemySelected");
                                dt.Columns.Add("CurrentStageSelected");
                                dt.Columns.Add("CurrentGameProgress");
                                dt.Rows.Add(new object[] {
                            list[i].Gold,
                            list[i].HP,
                            list[i].HealthPotions,//add new row to data table using values from list
                            list[i].EnemyHP,//add new row to data table using values from list
                            list[i].CurrentEnemySelected,
                            list[i].CurrentStageSelected,
                            list[i].CurrentGameProgress
                            });//add new row to data table using values from list
                                labelCurrentGold.Text = dt.Rows[i]["Gold"].ToString();
                                labelCurrentHP.Text = dt.Rows[i]["HP"].ToString();
                                labelCurrentHealthPotions.Text = dt.Rows[i]["HealthPotions"].ToString();
                                labelCurrentEnemyHP.Text = dt.Rows[i]["EnemyHP"].ToString();
                                labelCurrentEnemySelected.Text = dt.Rows[i]["CurrentEnemySelected"].ToString();
                                labelCurrentStageSelected.Text = dt.Rows[i]["CurrentStageSelected"].ToString();
                                labelCurrentGameProgress.Text = dt.Rows[i]["CurrentGameProgress"].ToString();
                                if (int.Parse(labelCurrentEnemyHP.Text) <= 0)
                                {

                                    Random _random = new Random();
                                    int randomNumber = _random.Next(0, 9);
                                    enemyName = Enum.GetName(typeof(DungeonCrawlerEngine.PullCharacterData.CharacterData.CurrentEnemySelectedEnum), randomNumber);
                                    string filePath = $@"C:\Users\Desktop\source\repos\Zombie Survival Game 2\Zombie Survival Game 2\Resources\{enemyName}.png";
                                    pictureBoxEnemy.BackgroundImage = Image.FromFile(filePath);
                                    randomNumber = _random.Next(0, 9);
                                    string? backgroundName = Enum.GetName(typeof(DungeonCrawlerEngine.PullCharacterData.CharacterData.CurrentStageSelectedEnum), randomNumber);
                                    filePath = $@"C:\Users\Desktop\source\repos\Zombie Survival Game 2\Zombie Survival Game 2\Resources\{backgroundName}.png";
                                    this.BackgroundImage = System.Drawing.Image.FromFile(filePath);
                                    try
                                    {
                                        path = @"../saveData.txt";//set file path
                                        if (File.Exists(path))//check if file exists
                                        {
                                            currentGold = (int.Parse(labelCurrentGold.Text) + 10);
                                            currentHP = (int.Parse(labelCurrentHP.Text));
                                            currentHealthPotions = (int.Parse(labelCurrentHealthPotions.Text));
                                            currentEnemyHP = 100;
                                            currentEnemySelected = (int.Parse(labelCurrentEnemySelected.Text));
                                            currentStageSelected = (int.Parse(labelCurrentStageSelected.Text));
                                            currentGameProgress = (int.Parse(labelCurrentGameProgress.Text) + 1);
                                            fileLocation = File.ReadAllLines("../saveData.txt"); //get file location of declared file name
                                            lines = new List<string>(fileLocation);//create a new list object to hold contents of txt document
                                            richTextBoxMain.Text = "";//Clear richtextboxmain
                                            richTextBoxMain.Text = currentGold.ToString() + ", " + currentHP.ToString() + ", " + currentHealthPotions.ToString() + ", "//richtextbox used to store info to be saved to file to organize it, it is hidden so user will not see
                                              + currentEnemyHP.ToString() + ", " +
                                              currentEnemySelected.ToString() + ", " +
                                              currentStageSelected.ToString() + ", " +
                                              currentGameProgress.ToString() +
                                              "\n";//richtextbox used to store info to be saved to file to organize it, it is hidden so user will not see
                                            tw = new StreamWriter("../saveData.txt");//create a new textwriter object with the given file path.
                                            tw.Write(richTextBoxMain.Text);//write contents of richtextboxmain to file
                                            tw.Close();//close file
                                            richTextBoxMain.Text = "";//Clear richtextboxmain
                                            if (File.Exists(path))//check if file exists
                                            {
                                                list = pullCharacterData.RefreshCharacterData();//create list to be filled by datatable
                                                for (i = 0; i < list.Count; i++)//execute based on length of list
                                                {
                                                    dt = new DataTable();//create new instance of data table
                                                    dt.Columns.Add("Gold");//add column to data table
                                                    dt.Columns.Add("HP");//add column to data table
                                                    dt.Columns.Add("HealthPotions");//add column to data table
                                                    dt.Columns.Add("EnemyHP");//add column to data table
                                                    dt.Columns.Add("CurrentEnemySelected");
                                                    dt.Columns.Add("CurrentStageSelected");
                                                    dt.Columns.Add("CurrentGameProgress");
                                                    dt.Rows.Add(new object[]
                                                    {
                                                        list[i].Gold,
                                                        list[i].HP,
                                                        list[i].HealthPotions,//add new row to data table using values from list
                                                        list[i].EnemyHP,//add new row to data table using values from list
                                                        list[i].CurrentEnemySelected,
                                                        list[i].CurrentStageSelected,
                                                        list[i].CurrentGameProgress
                                                    });//add new row to data table using values from list
                                                    labelCurrentGold.Text = dt.Rows[i]["Gold"].ToString();
                                                    labelCurrentHP.Text = dt.Rows[i]["HP"].ToString();
                                                    labelCurrentHealthPotions.Text = dt.Rows[i]["HealthPotions"].ToString();
                                                    labelCurrentEnemyHP.Text = dt.Rows[i]["EnemyHP"].ToString();
                                                    labelCurrentEnemySelected.Text = dt.Rows[i]["CurrentEnemySelected"].ToString();
                                                    labelCurrentStageSelected.Text = dt.Rows[i]["CurrentStageSelected"].ToString();
                                                    labelCurrentGameProgress.Text = dt.Rows[i]["CurrentGameProgress"].ToString();
                                                }
                                            }
                                        }
                                        else
                                        {
                                            tw = new StreamWriter("../saveData.txt");//create a new textwriter object with the given file path. to be used if file is already open
                                            tw.Close();//close file
                                        }
                                    }

                                    catch (Exception ex)//catch exception value
                                    {
                                        MessageBox.Show(ex.Message);//display exception value
                                    }
                                }
                            }
                        }
                    }

                }
                catch (Exception ex)//catch exception value
                {
                    MessageBox.Show(ex.Message);//display exception value
                }
            }
            }
    }
}



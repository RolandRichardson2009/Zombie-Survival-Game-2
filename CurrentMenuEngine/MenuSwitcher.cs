namespace CurrentMenuEngine
{
    public class MenuSwitcher
    {
        public class Menu
        {
            public string? CurrentMenu { get; internal set; }

            public string GetCurrentMenu()
            {
                if (CurrentMenu != null)
                {
                    return CurrentMenu;
                }
                else return "";
            }

            public void SetCurrentMenu(string menu)
            {
                CurrentMenu = menu;
            }
        }

        public List<MenuSwitcher.Menu> RefreshMenu()
        {
            string path = @"../menuData.txt";//set sting path
            var list = new List<Menu>();//create new list that holds CharacterData data type
            if (File.Exists(path))//check if file exists
            {
                var lines = File.ReadAllLines("../menuData.txt");//read all data in save file
                foreach (var line in lines)//add every line of file to list
                {
                    var values = line.Split(',');//each variable will be separated by comma
                    if (values.Length == 1)//there are 1 values to look through before moving on
                    {
                        var menu = new Menu()//fill the characterData object with provided values
                        {
                            CurrentMenu = values[0],
                            

                        };
                        list.Add(menu);//add values from object to list
                    }
                }
                return list;//return list
            }
            else
            {
                TextWriter tw = new StreamWriter("../menuData.txt");//create a new textwriter object with the given file path. to be used if file is already open
                tw.Close();//close file
                return list;//return list
            }
        }
    }
}

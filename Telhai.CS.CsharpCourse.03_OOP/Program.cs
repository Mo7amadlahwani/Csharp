namespace Telhai.CS.CsharpCourse._03_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PlayList l1= new PlayList();
            Type type = l1.GetType();
            type.ToString();

            //we need validation here
            //l1.name = string.Empty;
            //l1.Name = "CHIL_OUT";
            var name_PlayList = l1.Name;//get
            l1.Name += " Playlist";//set + get 
            l1.Name = l1.Name + " PlayList";
            int count = l1.Count;//get


            PlayList l2 = new PlayList();  
            l2.Name = "TECHNO";
            l2.Id = 1000;
            PlayList l3 = new PlayList("AMBIENT");


            //--Initializer syntax
            PlayList l4 = new PlayList { Id=1001 , Name="LOAZIT"};
            string userName = Environment.UserName;
            string machineName = Environment.MachineName;
            string OSVersion = Environment.OSVersion.ToString();
            Console.WriteLine("User Name: " + userName);
            Console.WriteLine("Machine Name: " + machineName);
            Console.WriteLine("Operating System: " + OSVersion);
            Console.WriteLine("---------------------");
            Console.ReadKey();

        }
    }
}
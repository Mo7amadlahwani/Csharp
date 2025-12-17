using Telhai.CS.Csharp.DesignPatterns.CompositeDrawing;
using Telhai.CS.Csharp.DesignPatterns.CompositePattern;

namespace Telhai.CS.Csharp.DesignPatterns
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string userName = Environment.UserName;
            string machineName = Environment.MachineName;
            string osVersion = Environment.OSVersion.ToString();

            Console.WriteLine("User Name: " + userName);
            Console.WriteLine("Machine Name: " + machineName);
            Console.WriteLine("Operating System: " + osVersion);
            Console.WriteLine("---------------------");


            //Client client = new Client();

            //// This way the client code can support the simple leaf
            //// components...
            //Leaf leaf = new Leaf();
            //Console.WriteLine("Client: I get a simple component:");
            //client.ClientCode(leaf);

            //// ...as well as the complex composites.
            //Composite tree = new Composite();
            //Composite branch1 = new Composite();
            //branch1.Add(new Leaf());
            //branch1.Add(new Leaf());
            //Composite branch2 = new Composite();
            //branch2.Add(new Leaf());
            //tree.Add(branch1);
            //tree.Add(branch2);
            //Console.WriteLine("Client: Now I've got a composite tree:");
            //client.ClientCode(tree);

            //Console.Write("Client: I don't need to check the components classes even when managing the tree:\n");
            //client.ClientCode2(tree, leaf);


            // Create a tree structure 
            CompositeElement root = new CompositeElement("Picture");
            root.Add(new PrimitiveElement("Red Line"));
            root.Add(new PrimitiveElement("Blue Circle"));
            root.Add(new PrimitiveElement("Green Box"));
            // Create a branch
            CompositeElement comp = new CompositeElement("Two Circles");
            comp.Add(new PrimitiveElement("Black Circle"));
            comp.Add(new PrimitiveElement("White Circle"));
            root.Add(comp);
            // Add and remove a PrimitiveElement
            PrimitiveElement pe = new PrimitiveElement("Yellow Line");
            root.Add(pe);
            root.Remove(pe);
            // Recursively display nodes
            root.Display(1);
            // Wait for user
            Console.ReadKey();



        }
    }
}

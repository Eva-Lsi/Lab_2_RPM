using System;
namespace Lab_2
{
    class Program
    {
        static void Main()
        {
            var customPc = new ComputerBuilder()
                .WithCPU("meowCustom")
                .WithRAM(16)
                .WithGPU("zzCustom")
                .WithComponent("aaCustom")
                .Build();
            customPc.Display("Custom PC");

            IComputerFactory factory = new GamingComputerFactory();
            var gamingPc = factory.Construct();
            gamingPc.Display("Gaming PC");

            var shallow = gamingPc.ShallowCopy();
            shallow.AdditionalComponents.Add("extra1");
            gamingPc.Display("Original after shallow copy");
            shallow.Display("Shallow copy");


            var deep = gamingPc.DeepCopy();
            deep.AdditionalComponents.Add("extra2");
            gamingPc.Display("Original after deep copy");
            deep.Display("Deep copy");

            var reg1 = PrototypeRegistry.Instance;
            var reg2 = PrototypeRegistry.Instance;
            Console.WriteLine("Singleton check:");
            Console.WriteLine(ReferenceEquals(reg1, reg2));
            Console.WriteLine();

            var proto1 = reg1.GetPrototype("gaming");
            proto1.RAM = 64;
            proto1.AdditionalComponents.Add("extraBlock");
            proto1.Display("Modified prototype copy");

            var proto2 = reg1.GetPrototype("gaming");
            proto2.Display("Original prototype from registry again");
        }
    }
}
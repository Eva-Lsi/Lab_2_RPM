namespace Lab_2
{
    public interface IComputerFactory
    {
        Computer Construct();
    }

    public class OfficeComputerFactory : IComputerFactory
    {
        public Computer Construct()
        {
            return new ComputerBuilder()
                .WithCPU("meow1")
                .WithRAM(8)
                .WithGPU("zz1")
                .WithComponent("aa1")
                .Build();
        }
    }
    public class GamingComputerFactory : IComputerFactory
    {
        public Computer Construct()
        {
            return new ComputerBuilder()
                .WithCPU("meowX")
                .WithRAM(32)
                .WithGPU("zzX")
                .WithComponent("aaX")
                .WithComponent("bbX")
                .Build();
        }
    }
    public class HomeComputerFactory : IComputerFactory
    {
        public Computer Construct()
        {
            return new ComputerBuilder()
                .WithCPU("meow2")
                .WithRAM(16)
                .WithGPU("zz2")
                .WithComponent("aa2")
                .Build();
        }
    }
}
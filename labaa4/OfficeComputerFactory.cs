namespace Computer
{
    public class OfficeComputerFactory : IComputerFactory
    {
        public Computer Construct()
        {
            return new ComputerBuilder()
                .WithCPU("Intel Core i3")
                .WithRAM(8)
                .WithGPU("Integrated Intel UHD")
                .WithComponent("Офисная мышь")
                .WithComponent("Клавиатура")
                .Build();
        }
    }
}

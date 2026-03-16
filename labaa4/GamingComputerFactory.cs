namespace Computer
{
    public class GamingComputerFactory : IComputerFactory
    {
        public Computer Construct()
        {
            return new ComputerBuilder()
                .WithCPU("AMD Ryzen 7 5800X")
                .WithRAM(32)
                .WithGPU("NVIDIA RTX 4070")
                .WithComponent("RGB Подсветка")
                .WithComponent("Механическая клавиатура")
                .Build();
        }
    }
}

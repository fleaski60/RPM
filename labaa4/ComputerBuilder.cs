namespace Computer
{
    public class ComputerBuilder
    {
        private Computer _computer;

        public ComputerBuilder()
        {
            Reset();
        }

        public void Reset()
        {
            _computer = new Computer();
        }

        public ComputerBuilder WithCPU(string cpu)
        {
            _computer.CPU = cpu;
            return this;
        }

        public ComputerBuilder WithRAM(int ram)
        {
            _computer.RAM = ram;
            return this;
        }

        public ComputerBuilder WithGPU(string gpu)
        {
            _computer.GPU = gpu;
            return this;
        }

        public ComputerBuilder WithComponent(string component)
        {
            _computer.AdditionalComponents.Add(component);
            return this;
        }

        public Computer Build()
        {
            Computer result = _computer;
            Reset();
            return result;
        }
    }
}
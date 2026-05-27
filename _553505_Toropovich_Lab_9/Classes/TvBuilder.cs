using _553505_Toropovich_Lab_9.Interfaces;

namespace _553505_Toropovich_Lab_9.Classes
{
    public abstract class TvBuilder
    {
        private protected string? _model;
        private protected ISignalSource? _signalSource;

        public TvBuilder SetModel(string model)
        {
            _model = model;
            return this;
        }

        public TvBuilder SetSignalSource(ISignalSource signalSource)
        {
            _signalSource = signalSource;
            return this;
        }

        public abstract TV Build();
    }
}

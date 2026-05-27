using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _553505_Toropovich_Lab_9.Classes
{
    public class PlasmaTvBuilder : TvBuilder
    {
        public override TV Build()
        {
            string model = _model ?? "Неизвестная модель";
            return new PlasmaTV(model, _signalSource);
        }
    }
}

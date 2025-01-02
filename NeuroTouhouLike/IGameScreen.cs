using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroTouhouLike
{
    internal interface IGameScreen
    {
        public void Draw();
        public void Proccess(float delta);
    }
}

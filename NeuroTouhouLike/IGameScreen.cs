using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroTouhouLike
{
    internal interface IGameScreen
    {   
        /// <summary>
        /// Main game loop method used for graphic updates
        /// </summary>
        public void Draw();
        /// <summary>
        /// Main game loop method used for controls and collision updates 
        /// </summary>
        public void Process(float delta);
    }
}

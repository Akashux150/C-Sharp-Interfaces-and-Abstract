using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayDemo
{
    // Interface: capability contract
    public interface IPlayable
    {
        void Play();
        void Pause();
    }
}

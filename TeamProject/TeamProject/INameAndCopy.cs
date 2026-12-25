using System;
using System.Collections.Generic;
using System.Text;

namespace TeamProject
{
    interface INameAndCopy
    {
        string Name { get; set; }
        object DeepCopy();
    }
}

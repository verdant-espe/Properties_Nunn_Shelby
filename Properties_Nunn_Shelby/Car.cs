using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Properties_Nunn_Shelby
{
    internal class Car
    {
        // Defines a private string
        private string model;

        // Defines a property for the model field with a getter and setter
        public string Model { get { return model; } set { model = value; } }

        // Defines another property using automatic properties
        public string Make { get; set; }
    }
}

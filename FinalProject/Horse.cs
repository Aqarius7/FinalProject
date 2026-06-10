using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FinalProject
{
    public class Horse : Animal
    {
        public string Color { get; set; }
        public string Breed { get; set; }
        
        public override string ToString()
        {
            return $"Horse - Name: {Name}, Year of Birth: {BirthYear}\n Color: {Color}, Breed: {Breed}\n";
        }

        public override AnimalType AnimalType => AnimalType.Horse;
        
        public string Serialize()
        {
            return JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true, 
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull  } );
        }

        public static Horse Deserialize(string s)
        {
            return JsonSerializer.Deserialize<Horse>(s);
        }
    }
}

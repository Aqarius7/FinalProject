using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FinalProject
{
    public class Donkey : Animal
    {
        public double Height { get; set; }
        public string Species { get; set; }

        public override string ToString()
        {
            return $"Donkey - Name: {Name}, Year of Birth: {BirthYear}\n Species: {Species}, Height: {Height}\n";
        }
        
        public override AnimalType AnimalType => AnimalType.Donkey;
        
        public string Serialize()
        {
            return JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true, 
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull  } );
        }

        public static Donkey Deserialize(string s)
        {
            return JsonSerializer.Deserialize<Donkey>(s);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace FinalProject
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(Horse), "Horse")]
    [JsonDerivedType(typeof(Donkey), "Donkey")]
    public abstract class Animal
    {
        public string Name { get; set; }
        public int BirthYear { get; set; }

        public abstract AnimalType AnimalType { get; }
    }
}

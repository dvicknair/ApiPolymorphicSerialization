using System.Text.Json.Serialization;

namespace ApiPolymorphicSerialization.Models
{
    [JsonDerivedType(typeof(Dog), "dog")]
    [JsonDerivedType(typeof(Cat), "cat")]
    public class Animal
    {
        public string Name { get; set; }
    }
}

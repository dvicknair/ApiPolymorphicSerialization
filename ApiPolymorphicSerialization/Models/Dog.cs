using System.Text.Json.Serialization;

namespace ApiPolymorphicSerialization.Models
{
    [JsonDerivedType(typeof(Dog), "dog")]
    public class Dog : Animal
    {
        public string Toy { get; set; }
    }
}

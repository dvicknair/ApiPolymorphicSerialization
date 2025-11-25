using System.Text.Json.Serialization;

namespace ApiPolymorphicSerialization.Models
{
    [JsonDerivedType(typeof(Cat), "cat")]
    public class Cat : Animal
    {
        public string LitterBox { get; set; }
    }
}

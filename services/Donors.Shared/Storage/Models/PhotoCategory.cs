using System.Text.Json.Serialization;

namespace Donors.Shared.Storage.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PhotoCategory { Main = 1, Gallery = 2, Childhood = 3 }

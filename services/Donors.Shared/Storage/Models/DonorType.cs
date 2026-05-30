using System.Text.Json.Serialization;

namespace Donors.Shared.Storage.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum DonorType { Sperm = 1, Egg = 2 }

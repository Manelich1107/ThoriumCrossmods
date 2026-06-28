using System;

namespace ThoriumMod;

/// <summary>
/// Marker for localizing enums, automatically registered (<see cref="M:ThoriumMod.ThoriumLocalization.RegisterEnumText(System.String,System.String)" />) and accessible (<see cref="M:ThoriumMod.ThoriumLocalization.GetEnumText``1(``0)" />)
/// </summary>
[AttributeUsage(AttributeTargets.Enum)]
public class LocalizeEnumAttribute : Attribute
{
	/// <summary>
	/// Can be null. Type name is always appended, otherwise defaults to type name
	/// </summary>
	public string Category { get; init; }
}

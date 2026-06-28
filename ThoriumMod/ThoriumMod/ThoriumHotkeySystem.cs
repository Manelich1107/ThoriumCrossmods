using Terraria.ModLoader;

namespace ThoriumMod;

[Autoload(/*Could not decode attribute arguments.*/)]
public class ThoriumHotkeySystem : ModSystem
{
	public static ModKeybind ArmorKey;

	public static ModKeybind AccessoryKey;

	public static ModKeybind ThrowingTechniqueKey;

	public static ModKeybind EncaseKey;

	public override void OnModLoad()
	{
		ArmorKey = KeybindLoader.RegisterKeybind(((ModType)this).Mod, "ArmorAbility", "G");
		AccessoryKey = KeybindLoader.RegisterKeybind(((ModType)this).Mod, "AccessoryAbility", "G");
		ThrowingTechniqueKey = KeybindLoader.RegisterKeybind(((ModType)this).Mod, "ThrowingTechnique", "Mouse3");
		EncaseKey = KeybindLoader.RegisterKeybind(((ModType)this).Mod, "Encase", "U");
	}

	public override void OnModUnload()
	{
		ArmorKey = null;
		AccessoryKey = null;
		ThrowingTechniqueKey = null;
		EncaseKey = null;
	}
}

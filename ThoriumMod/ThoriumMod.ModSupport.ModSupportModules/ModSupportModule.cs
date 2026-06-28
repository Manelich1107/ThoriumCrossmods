using Terraria.ModLoader;

namespace ThoriumMod.ModSupport.ModSupportModules;

/// <summary>
/// This class will not be loaded if the specified mod is not enabled.
/// Use this to facilitate actions based on the presence of another mod.
/// </summary>
public abstract class ModSupportModule : ModSystem
{
	/// <summary>
	/// The internal name of the other mod
	/// </summary>
	public string ModName { get; init; }

	/// <summary>
	/// The other mod instance. Will always be not-null
	/// </summary>
	public Mod OtherMod { get; private set; }

	/// <summary>
	/// Mandatory constructor, use it in the inheriting classes to create a parameterless constructor for tmls autoload to pick it up
	/// </summary>
	public ModSupportModule(string modName)
	{
		ModName = modName;
	}

	public sealed override void Load()
	{
		OtherMod = ModLoader.GetMod(ModName);
		SafeLoad();
	}

	public virtual void SafeLoad()
	{
	}

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod(ModName);
	}
}

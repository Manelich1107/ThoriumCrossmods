using Terraria.ModLoader;

namespace ThoriumMod;

/// <summary>
/// Base class for all thorium damage classes to easier reference them (via <see cref="P:ThoriumMod.ThoriumDamageBase`1.Instance" />)
/// </summary>
/// <typeparam name="T">The class itself (used to access Instance with)</typeparam>
public abstract class ThoriumDamageBase<T> : DamageClass where T : DamageClass
{
	private static T instance;

	public static T Instance => instance ?? (instance = ModContent.GetInstance<T>());

	public sealed override void Unload()
	{
		SafeUnload();
		instance = default(T);
	}

	public virtual void SafeUnload()
	{
	}
}

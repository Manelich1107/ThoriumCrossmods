using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ThoriumRework;

public class ImpulseAmplifier : GlobalProjectile
{
	public override bool AppliesToEntity(Projectile projectile, bool lateInstatiation)
	{
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && thorium.Call(new object[2] { "IsBardProjectile", projectile }) is (bool, byte) { Item1: not false, Item2: 5 })
		{
			return true;
		}
		return false;
	}

	public override void OnSpawn(Projectile projectile, IEntitySource source)
	{
		EntitySource_Parent parent = (EntitySource_Parent)(object)((source is EntitySource_Parent) ? source : null);
		if (parent != null)
		{
			Entity entity = parent.Entity;
			Player player = (Player)(object)((entity is Player) ? entity : null);
			if (player != null && player.GetModPlayer<ThoriumPlayer>().impulseAmp && projectile.extraUpdates < projectile.timeLeft)
			{
				projectile.extraUpdates++;
			}
		}
	}
}

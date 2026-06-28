using Terraria;
using Terraria.ModLoader;
using ThoriumRework.Projectiles;

namespace ThoriumRework.Buffs;

public class StarCalled : ModBuff
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
	}

	public override void SetStaticDefaults()
	{
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		if (player.ownedProjectileCounts[ModContent.ProjectileType<StarCore>()] > 0)
		{
			player.buffTime[buffIndex] = 2;
		}
	}
}

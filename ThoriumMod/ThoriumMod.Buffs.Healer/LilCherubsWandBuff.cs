using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class LilCherubsWandBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.ownedProjectileCounts[ModContent.ProjectileType<LilCherubsWandPro>()] > 0)
		{
			modPlayer.minionLilCherubsWand = true;
		}
		if (!modPlayer.minionLilCherubsWand)
		{
			player.DelBuff(buffIndex);
			buffIndex--;
		}
		else
		{
			player.buffTime[buffIndex] = 18000;
		}
	}
}

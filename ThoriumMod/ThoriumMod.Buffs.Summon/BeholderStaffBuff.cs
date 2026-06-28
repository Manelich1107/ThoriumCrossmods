using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Summon;

public class BeholderStaffBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.detectCreature = true;
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.ownedProjectileCounts[ModContent.ProjectileType<BeholderStaffPro>()] > 0)
		{
			modPlayer.minionBeholderStaff = true;
		}
		if (!modPlayer.minionBeholderStaff)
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

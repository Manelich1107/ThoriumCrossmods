using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Summon;

public class DraconicMagmaStaffBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.ownedProjectileCounts[ModContent.ProjectileType<DraconicMagmaStaffPro>()] > 0)
		{
			modPlayer.minionDraconicMagmaStaff = true;
		}
		if (!modPlayer.minionDraconicMagmaStaff)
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

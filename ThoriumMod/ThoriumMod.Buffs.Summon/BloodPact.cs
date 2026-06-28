using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Summon;

public class BloodPact : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.ownedProjectileCounts[ModContent.ProjectileType<HiredDemon>()] > 0)
		{
			modPlayer.hiredPet = true;
			player.buffTime[buffIndex] = 120;
		}
		else if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int damage = 35;
			Projectile.NewProjectileDirect(player.GetSource_Buff(buffIndex), ((Entity)player).Center, Vector2.Zero, ModContent.ProjectileType<HiredDemon>(), damage, 1f, ((Entity)player).whoAmI, 0f, 0f, 0f).originalDamage = damage;
		}
	}
}

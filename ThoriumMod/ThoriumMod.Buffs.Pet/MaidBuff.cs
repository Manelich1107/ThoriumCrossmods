using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Pets;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Pet;

public class MaidBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.vanityPet[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		player.buffTime[buffIndex] = 18000;
		player.GetThoriumPlayer().petMaid = true;
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			bool petProjectileNotSpawned = true;
			int maid1 = ModContent.ProjectileType<Maid1>();
			int maid2 = ModContent.ProjectileType<Maid2>();
			if (player.ownedProjectileCounts[maid1] > 0 || player.ownedProjectileCounts[maid2] > 0)
			{
				petProjectileNotSpawned = false;
			}
			if (petProjectileNotSpawned)
			{
				Projectile.NewProjectile(player.GetSource_Buff(buffIndex), ((Entity)player).Center, Vector2.Zero, Utils.NextBool(Main.rand, 2) ? maid1 : maid2, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
		}
	}
}

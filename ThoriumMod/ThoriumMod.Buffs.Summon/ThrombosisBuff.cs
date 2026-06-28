using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Minions;

namespace ThoriumMod.Buffs.Summon;

public class ThrombosisBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == ModContent.ProjectileType<ThrombosisPro2>())
			{
				projectile.timeLeft = 2;
			}
		}
	}
}

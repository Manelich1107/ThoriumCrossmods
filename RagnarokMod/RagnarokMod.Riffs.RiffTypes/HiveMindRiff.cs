using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.BardPro.Riffs;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;

namespace RagnarokMod.Riffs.RiffTypes;

public class HiveMindRiff : Riff
{
	public override float Range => 1200f;

	public override int CooldownTicks => 5400;

	public override void SetStaticDefaults()
	{
		base.Empowerments.Add<ResourceMaximum>((byte)2);
		base.Empowerments.Add<ResourceGrabRange>((byte)2);
		base.Empowerments.Add<ResourceConsumptionChance>((byte)2);
	}

	public override void SafeOnStart(Player bardPlayer, Player target)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((Entity)bardPlayer).whoAmI)
		{
			return;
		}
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			if (((Entity)Main.projectile[i]).active && Main.projectile[i].type == ModContent.ProjectileType<InfectedSporeCloud>() && Main.projectile[i].owner == ((Entity)bardPlayer).whoAmI)
			{
				Main.projectile[i].Kill();
			}
		}
		Projectile.NewProjectile(((Entity)bardPlayer).GetSource_Misc("HiveMindRiff"), ((Entity)bardPlayer).Center, Vector2.Zero, ModContent.ProjectileType<InfectedSporeCloud>(), 15, bardPlayer.HeldItem.knockBack, ((Entity)bardPlayer).whoAmI, 0f, 0f, 0f);
	}
}

using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Dusts;
using ThoriumMod.Projectiles.Scythe;

namespace CalamityBardHealer.Projectiles;

public class HyphaeBaton : ScythePro
{
	public override void SafeSetDefaults()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(102f);
		base.dustType = ModContent.DustType<MushroomDust>();
		base.dustOffset = new Vector2(-8f, 8f);
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && Main.player[((ModProjectile)this).Projectile.owner].GetModPlayer<ThoriumPlayer>().soulEssence > 4)
		{
			for (int i = 0; i < 16; i++)
			{
				Vector2 spawnPos = Utils.NextVector2Circular(Main.rand, 102f, 102f);
				int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)((ModProjectile)this).Projectile).Center + spawnPos, spawnPos * 0.1f, ModContent.ProjectileType<HyphaeBatonSporeCloud>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
		}
	}

	public override void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		dust.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).Center - dust.position) - (float)Math.PI / 2f;
	}
}

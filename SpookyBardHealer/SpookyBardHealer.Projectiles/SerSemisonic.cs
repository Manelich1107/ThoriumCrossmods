using System;
using Microsoft.Xna.Framework;
using SpookyBardHealer.Buffs;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace SpookyBardHealer.Projectiles;

public class SerSemisonic : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 34;
		((Entity)((ModProjectile)this).Projectile).height = 36;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.light = 1f;
	}

	public override void AI()
	{
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter >= 12)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		((ModProjectile)this).Projectile.frame = ((ModProjectile)this).Projectile.frameCounter / 3;
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.HasBuff(ModContent.BuffType<global::SpookyBardHealer.Buffs.SerSemisonic>()))
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
			((ModProjectile)this).Projectile.localAI[1] += player.GetModPlayer<ThoriumPlayer>().inspirationRegenBonus;
			if (((Entity)player).whoAmI == Main.myPlayer && ((ModProjectile)this).Projectile.localAI[1] > 20f)
			{
				int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Normalize(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center) * 14f, ModContent.ProjectileType<CursedNote>(), player.GetModPlayer<ThoriumPlayer>().bardResourceMax2 * 2, 4f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
				((ModProjectile)this).Projectile.localAI[1] = 0f;
			}
			((ModProjectile)this).Projectile.localAI[0] += 0.1f;
			((Entity)((ModProjectile)this).Projectile).Center = ((player.gravDir < 0f) ? ((Entity)player).Bottom : ((Entity)player).Top) - Utils.RotatedBy(Vector2.UnitY, (double)player.fullRotation, default(Vector2)) * (float)((double)(((Entity)((ModProjectile)this).Projectile).height / 2) + Math.Sin(((ModProjectile)this).Projectile.localAI[0] * 0.1f * ((float)Math.PI / 4f))) * player.gravDir;
			((ModProjectile)this).Projectile.rotation = player.fullRotation + (float)Math.Sin(((ModProjectile)this).Projectile.localAI[0] * 0.1f * (float)Math.PI) * ((float)Math.PI / 4f) * 0.2f;
			if (player.gravDir < 0f)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.rotation += (float)Math.PI;
			}
		}
		else
		{
			player.AddBuff(ModContent.BuffType<SerSemisonicCooldown>(), 1800, true, false);
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}

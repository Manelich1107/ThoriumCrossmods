using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Healer;

public class HeartWandPro : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 10;
	}

	public override void AI()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.timeLeft = 2;
		player.itemTime = 2;
		player.itemAnimation = 2;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		((Entity)((ModProjectile)this).Projectile).position.Y += -48f;
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && (!player.channel || player.noItems || player.CCed))
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (((ModProjectile)this).Projectile.ai[1] % 10f == 0f)
		{
			float num102 = 25f;
			for (int i = 0; (float)i < num102; i++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(18f, 18f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 90, 0f, 0f, 0, default(Color), 0.75f);
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = ((Entity)((ModProjectile)this).Projectile).Center + vector12;
				Main.dust[num104].velocity = -(((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 2f);
			}
		}
		int interval = (int)(30f / player.GetTotalAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance));
		if (!(((ModProjectile)this).Projectile.ai[1] >= (float)interval))
		{
			return;
		}
		((ModProjectile)this).Projectile.ai[1] = 0f;
		for (int k = 0; k < 10; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 90, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 125, default(Color), 0.75f);
			Main.dust[dust].noGravity = true;
		}
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		if (!player.CheckMana(player.HeldItem, -1, true, false))
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center;
		if (Collision.SolidCollision(position, 1, 1))
		{
			position.Y += 16f;
		}
		int heartWand2Type = ModContent.ProjectileType<HeartWandPro2>();
		List<Projectile> list = new List<Projectile>();
		for (int j = 0; j < Main.maxProjectiles; j++)
		{
			Projectile otherProj = Main.projectile[j];
			if (((Entity)otherProj).active && otherProj.owner == ((Entity)player).whoAmI && otherProj.type == heartWand2Type)
			{
				list.Add(Main.projectile[j]);
			}
		}
		int totalIterations = 0;
		while (list.Count > 10)
		{
			if (++totalIterations >= Main.maxProjectiles)
			{
				return;
			}
			Projectile heart = list[0];
			for (int l = 1; l < list.Count; l++)
			{
				if (list[l].timeLeft < heart.timeLeft)
				{
					heart = list[l];
				}
			}
			heart.Kill();
			list.Remove(heart);
		}
		player.manaRegenDelay = (int)player.maxRegenDelay;
		Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), position.X, position.Y, Utils.NextFloat(Main.rand, -3f, 3f), -3f, heartWand2Type, 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
	}
}

using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Summon;

namespace ThoriumMod.Projectiles.Minions;

public class ThrombosisPro : ThoriumProjectile
{
	private float Timer
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public override void SetStaticDefaults()
	{
		Sets.IsAWhip[((ModProjectile)this).Type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.SummonMeleeSpeed;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		((ModProjectile)this).Projectile.WhipSettings.Segments = 50;
		((ModProjectile)this).Projectile.WhipSettings.RangeMultiplier = 1.5f;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		target.AddBuff(ModContent.BuffType<ThrombosisDebuff>(), 240, false);
		player.MinionAttackTargetNPC = ((Entity)target).whoAmI;
		((ModProjectile)this).Projectile.damage = (int)((float)((ModProjectile)this).Projectile.damage * 0.5f);
		if (!player.HasBuff(ModContent.BuffType<ThrombosisBuff>()))
		{
			SoundEngine.PlaySound(ref SoundID.NPCHit20, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			for (int u = 0; u < 10; u++)
			{
				Dust.NewDust(((Entity)target).Center, 12, 12, 5, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 125, default(Color), 2f);
			}
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			int type = ModContent.ProjectileType<ThrombosisPro2>();
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile proj = Main.projectile[i];
				if (((Entity)proj).active && proj.owner == ((ModProjectile)this).Projectile.owner && ((ModProjectile)this).Projectile.type == type)
				{
					proj.Kill();
				}
			}
			Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y, 0f, -2f, type, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack / 2f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
		player.AddBuff(ModContent.BuffType<ThrombosisBuff>(), 300, true, false);
	}

	public override void AI()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
		((Entity)((ModProjectile)this).Projectile).Center = Main.GetPlayerArmPosition(((ModProjectile)this).Projectile) + ((Entity)((ModProjectile)this).Projectile).velocity * Timer;
		((ModProjectile)this).Projectile.spriteDirection = ((((Entity)((ModProjectile)this).Projectile).velocity.X >= 0f) ? 1 : (-1));
		Timer++;
		float swingTime = owner.itemAnimationMax * ((ModProjectile)this).Projectile.MaxUpdates;
		if (Timer >= swingTime || owner.itemAnimation <= 0)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		owner.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		if (Timer == swingTime / 2f)
		{
			List<Vector2> points = ((ModProjectile)this).Projectile.WhipPointsForCollision;
			Projectile.FillWhipControlPoints(((ModProjectile)this).Projectile, points);
			SoundEngine.PlaySound(ref SoundID.Item153, (Vector2?)points[points.Count - 1], (SoundUpdateCallback)null);
		}
		float swingProgress = Timer / swingTime;
		if (Utils.GetLerpValue(0.1f, 0.7f, swingProgress, true) * Utils.GetLerpValue(0.9f, 0.7f, swingProgress, true) > 0.5f && !Utils.NextBool(Main.rand, 3))
		{
			List<Vector2> points2 = ((ModProjectile)this).Projectile.WhipPointsForCollision;
			points2.Clear();
			Projectile.FillWhipControlPoints(((ModProjectile)this).Projectile, points2);
			int pointIndex = Main.rand.Next(points2.Count - 10, points2.Count);
			Rectangle spawnArea = Utils.CenteredRectangle(points2[pointIndex], new Vector2(30f, 30f));
			Dust obj = Dust.NewDustDirect(Utils.TopLeft(spawnArea), spawnArea.Width, spawnArea.Height, 5, 0f, 0f, 150, default(Color), 1f);
			obj.position = points2[pointIndex];
			obj.fadeIn = 0.3f;
			Vector2 spinningPoint = points2[pointIndex] - points2[pointIndex - 1];
			obj.noGravity = true;
			obj.velocity *= 0.5f;
			obj.velocity += Utils.RotatedBy(spinningPoint, (double)((float)((Entity)owner).direction * ((float)Math.PI / 2f)), default(Vector2));
			obj.velocity *= 0.5f;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		List<Vector2> list = new List<Vector2>();
		Projectile.FillWhipControlPoints(((ModProjectile)this).Projectile, list);
		SpriteEffects flip = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection >= 0);
		Main.instance.LoadProjectile(((ModProjectile)this).Type);
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Type].Value;
		Vector2 pos = list[0];
		Rectangle frame = default(Rectangle);
		Vector2 origin = default(Vector2);
		float timeToFlyOut = default(float);
		int num = default(int);
		float num2 = default(float);
		for (int i = 0; i < list.Count - 1; i++)
		{
			((Rectangle)(ref frame))._002Ector(0, 0, 22, 20);
			((Vector2)(ref origin))._002Ector(8f, 2f);
			float scale = 1f;
			if (i == list.Count - 2)
			{
				frame.Y = 44;
				frame.Height = 20;
				Projectile.GetWhipSettings(((ModProjectile)this).Projectile, ref timeToFlyOut, ref num, ref num2);
				float t = Timer / timeToFlyOut;
				scale = MathHelper.Lerp(0.5f, 1.5f, Utils.GetLerpValue(0.1f, 0.7f, t, true) * Utils.GetLerpValue(0.9f, 0.7f, t, true));
			}
			else if (i > 10)
			{
				frame.Y = 36;
				frame.Height = 8;
			}
			else if (i > 5)
			{
				frame.Y = 28;
				frame.Height = 8;
			}
			else if (i > 0)
			{
				frame.Y = 20;
				frame.Height = 8;
			}
			Vector2 element = list[i];
			Vector2 diff = list[i + 1] - element;
			float rotation = Utils.ToRotation(diff) - (float)Math.PI / 2f;
			Color color = Lighting.GetColor(Utils.ToTileCoordinates(element));
			Main.EntitySpriteDraw(texture, pos - Main.screenPosition, (Rectangle?)frame, color, rotation, origin, scale, flip, 0f);
			pos += diff;
		}
		return false;
	}
}

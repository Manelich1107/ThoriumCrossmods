using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Boss;

public class VoidLaserPro : ModProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static TileActionAttempt _003C0_003E__CutTiles;
	}

	internal const float charge = 20f;

	public const float LaserLengthMax = 1000f;

	private int multiplier = 1;

	public int ParentIdentity
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value + 1;
		}
	}

	public int ChargeTimer
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[1];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value;
		}
	}

	public float LaserLength
	{
		get
		{
			return ((ModProjectile)this).Projectile.localAI[0];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = value;
		}
	}

	public int ParentIndex
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[1] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = value + 1;
		}
	}

	public override void SetStaticDefaults()
	{
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Projectile.type] = 1000;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.timeLeft = 7200;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}

	public override void OnSpawn(IEntitySource source)
	{
		EntitySource_Parent parentSource = (EntitySource_Parent)(object)((source is EntitySource_Parent) ? source : null);
		if (parentSource != null)
		{
			Entity entity = parentSource.Entity;
			Projectile parent = (Projectile)(object)((entity is Projectile) ? entity : null);
			if (parent != null)
			{
				ParentIdentity = parent.identity;
			}
		}
	}

	public override void AI()
	{
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		if (ParentIdentity <= -1 || ParentIdentity > Main.maxProjectiles)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Projectile parent = null;
		if (ParentIndex <= -1 && ProjectileHelper.NetGetProjectile(((ModProjectile)this).Projectile.owner, ParentIdentity, ModContent.ProjectileType<LaserCloud>(), out var index) != null)
		{
			ParentIndex = index;
		}
		if (ParentIndex > -1 && ParentIndex <= Main.maxProjectiles)
		{
			parent = Main.projectile[ParentIndex];
		}
		if (parent == null)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		parent = Main.projectile[ParentIndex];
		if (!((Entity)parent).active || parent.type != ModContent.ProjectileType<LaserCloud>())
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		ChargeTimer++;
		if ((float)ChargeTimer == 20f)
		{
			((ModProjectile)this).Projectile.hostile = true;
		}
		if ((float)ChargeTimer >= 7220f && multiplier == 1)
		{
			multiplier = -1;
		}
		if (multiplier == -1 && ChargeTimer <= 0)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)parent).Center;
		if (((Entity)((ModProjectile)this).Projectile).velocity == Vector2.Zero)
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.UnitY;
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - (float)Math.PI / 2f;
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity);
		float[] sampleArray = new float[2];
		Collision.LaserScan(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).velocity, 0f, 1000f, sampleArray);
		float sampledLength = 0f;
		for (int i = 0; i < sampleArray.Length; i++)
		{
			sampledLength += sampleArray[i];
		}
		sampledLength /= (float)sampleArray.Length;
		float amount = 0.75f;
		LaserLength = MathHelper.Lerp(LaserLength, sampledLength, amount);
		Vector2 endPoint = ((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity * (LaserLength - 14f);
		Vector2 vector79 = default(Vector2);
		for (int j = 0; j < 2; j++)
		{
			float num809 = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (Utils.NextBool(Main.rand, 2) ? (-1f) : 1f) * ((float)Math.PI / 2f);
			float num810 = (float)Main.rand.NextDouble() * 2f + 2f;
			((Vector2)(ref vector79))._002Ector((float)Math.Cos(num809) * num810, (float)Math.Sin(num809) * num810);
			int num811 = Dust.NewDust(endPoint, 0, 0, 90, vector79.X, vector79.Y, 0, default(Color), 1f);
			Main.dust[num811].noGravity = true;
			Main.dust[num811].scale = 1.7f;
		}
		if (Utils.NextBool(Main.rand, 5))
		{
			Vector2 value29 = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, 1.5707963705062866, default(Vector2)) * ((float)Main.rand.NextDouble() - 0.5f) * (float)((Entity)((ModProjectile)this).Projectile).width;
			int num812 = Dust.NewDust(endPoint + value29 - Vector2.One * 4f, 8, 8, 31, 0f, 0f, 100, default(Color), 1.5f);
			Dust obj = Main.dust[num812];
			obj.velocity *= 0.5f;
			Main.dust[num812].velocity.Y = 0f - Math.Abs(Main.dust[num812].velocity.Y);
		}
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		float collisionPoint = 0f;
		return Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity * LaserLength, (float)projHitbox.Width, ref collisionPoint);
	}

	public override bool? CanCutTiles()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		DelegateMethods.tilecut_0 = (TileCuttingContext)2;
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 val = ((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity * LaserLength;
		float num = (float)((Entity)((ModProjectile)this).Projectile).width * ((ModProjectile)this).Projectile.scale * 2f;
		object obj = _003C_003EO._003C0_003E__CutTiles;
		if (obj == null)
		{
			TileActionAttempt val2 = DelegateMethods.CutTiles;
			_003C_003EO._003C0_003E__CutTiles = val2;
			obj = (object)val2;
		}
		Utils.PlotTileLine(center, val, num, (TileActionAttempt)obj);
		return true;
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		if (Main.expertMode)
		{
			target.AddBuff(ModContent.BuffType<Destabilized>(), 180, false, false);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModProjectile)this).Projectile).velocity == Vector2.Zero)
		{
			return false;
		}
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Texture2D textureBeam = ((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/Boss/VoidLaserPro_Beam", (AssetRequestMode)2).Value;
		Texture2D textureEnd = ((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/Boss/VoidLaserPro_End", (AssetRequestMode)2).Value;
		float length = LaserLength;
		Color color = Color.White * 0.8f;
		Vector2 startPosition = ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY) - Main.screenPosition;
		Main.EntitySpriteDraw(texture, startPosition, (Rectangle?)null, color, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) / 2f, new Vector2(Math.Min(ChargeTimer, 20f) / 20f, 1f), (SpriteEffects)0, 0f);
		length -= (float)(texture.Height / 2 + textureEnd.Height) * ((ModProjectile)this).Projectile.scale;
		Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
		position += ((Entity)((ModProjectile)this).Projectile).velocity * ((ModProjectile)this).Projectile.scale * (float)texture.Height / 2f;
		if (length > 0f)
		{
			float step = 0f;
			Rectangle frame = default(Rectangle);
			((Rectangle)(ref frame))._002Ector(0, 16 * (((ModProjectile)this).Projectile.timeLeft / 3 % 5), textureBeam.Width, 16);
			while (step + 1f < length)
			{
				if (length - step < (float)frame.Height)
				{
					frame.Height = (int)(length - step);
				}
				Main.EntitySpriteDraw(textureBeam, position - Main.screenPosition, (Rectangle?)frame, color, ((ModProjectile)this).Projectile.rotation, new Vector2((float)(frame.Width / 2), 0f), new Vector2(Math.Min(ChargeTimer, 20f) / 20f, 1f), (SpriteEffects)0, 0f);
				step += (float)frame.Height * ((ModProjectile)this).Projectile.scale;
				position += ((Entity)((ModProjectile)this).Projectile).velocity * (float)frame.Height * ((ModProjectile)this).Projectile.scale;
				frame.Y += 16;
				if (frame.Y + frame.Height > textureBeam.Height)
				{
					frame.Y = 0;
				}
			}
		}
		Main.EntitySpriteDraw(textureEnd, position - Main.screenPosition, (Rectangle?)null, color, ((ModProjectile)this).Projectile.rotation, Utils.Top(Utils.Frame(textureEnd, 1, 1, 0, 0, 0, 0)), new Vector2(Math.Min(ChargeTimer, 20f) / 20f, 1f), (SpriteEffects)0, 0f);
		return false;
	}
}

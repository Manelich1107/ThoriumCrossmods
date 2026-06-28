using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class OmegaBlasterPro : ThoriumProjectile
{
	public Vector2 stayHere = Vector2.Zero;

	private const float MOVE_DISTANCE = 40f;

	public override string Texture => "ThoriumMod/Empty";

	public float Charge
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

	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 40;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Main.EntitySpriteDraw(((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/OmegaBlasterPro_Effect", (AssetRequestMode)2).Value, ((Entity)player).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 100) * (0.5f * ((ModProjectile)this).Projectile.Opacity), 0f, new Vector2(40f, 30f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
	}

	public override void AI()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		float effect = 0f;
		int MAX_CHARGE = (int)(60f / player.GetTotalAttackSpeed(DamageClass.Magic));
		if (thoriumPlayer.itemOmegaBlasterActive)
		{
			effect = 1f;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.alpha -= 15;
		if (((ModProjectile)this).Projectile.alpha < 0)
		{
			((ModProjectile)this).Projectile.alpha = 0;
		}
		if (stayHere == Vector2.Zero)
		{
			stayHere = ((Entity)player).Center;
		}
		if (Charge < (float)MAX_CHARGE)
		{
			if (player.TryGetMousePosition(out var mousePosition))
			{
				Vector2 diff = mousePosition - ((Entity)player).Center;
				diff = Utils.SafeNormalize(diff, -Vector2.UnitY);
				((Entity)((ModProjectile)this).Projectile).velocity = diff;
				((Entity)((ModProjectile)this).Projectile).direction = ((diff.X > 0f) ? 1 : (-1));
			}
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + ((Entity)((ModProjectile)this).Projectile).velocity * 40f;
			((ModProjectile)this).Projectile.timeLeft = 300;
			int dir = ((Entity)((ModProjectile)this).Projectile).direction;
			player.ChangeDir(dir);
			player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
			player.itemTime = 2;
			player.itemAnimation = 2;
			player.itemRotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity * (float)dir);
			((Entity)player).velocity.X = 0f;
			((Entity)player).velocity.Y = 0f;
			((Entity)player).velocity.Y -= 0.41f;
			((Entity)player).Center = stayHere;
			if (!player.channel || player.noItems || player.CCed)
			{
				if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					((ModProjectile)this).Projectile.Kill();
				}
				return;
			}
			if (((ModProjectile)this).Projectile.soundDelay <= 0)
			{
				SoundEngine.PlaySound(ref SoundID.Item24, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				((ModProjectile)this).Projectile.soundDelay = 10;
			}
			Vector2 offset = ((Entity)((ModProjectile)this).Projectile).velocity;
			offset *= 20f;
			Vector2 pos = ((Entity)player).Center + offset - new Vector2(10f, 10f);
			if (Charge < (float)MAX_CHARGE)
			{
				Charge++;
			}
			int chargeFact = (int)(Charge / 20f);
			Vector2 dustVelocity = Vector2.UnitX * 18f;
			dustVelocity = Utils.RotatedBy(dustVelocity, (double)(((ModProjectile)this).Projectile.rotation - (float)Math.PI / 2f), default(Vector2));
			Vector2 spawnPos = ((Entity)((ModProjectile)this).Projectile).Center + dustVelocity;
			for (int k = 0; k < chargeFact + 1; k++)
			{
				Vector2 spawn = spawnPos + Utils.ToRotationVector2((float)Main.rand.NextDouble() * 6.28f) * (12f - (float)(chargeFact * 2));
				Dust obj = Main.dust[Dust.NewDust(pos, 20, 20, 15, ((Entity)((ModProjectile)this).Projectile).velocity.X / 2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y / 2f, 200, default(Color), 1.5f)];
				obj.velocity = Vector2.Normalize(spawnPos - spawn) * 1.5f * (10f - (float)chargeFact * 2f) / 10f;
				obj.noGravity = true;
			}
			return;
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			Vector2 vector = Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center;
			float speed = 10f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = vector;
			SoundEngine.PlaySound(ref SoundID.Item92, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			int damage = ((ModProjectile)this).Projectile.damage;
			int type = ModContent.ProjectileType<OmegaBlasterPro2>();
			if (thoriumPlayer.itemOmegaBlasterActive)
			{
				damage = (int)((float)((ModProjectile)this).Projectile.damage * 0.8f);
				type = ModContent.ProjectileType<OmegaBlasterPro3>();
			}
			Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center, vector, type, damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, effect, 0f, 0f);
		}
		((ModProjectile)this).Projectile.Kill();
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 15, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 200, default(Color), 1.5f);
			Main.dust[dust].noGravity = true;
			dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 15, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 255, default(Color), 1.25f);
			Main.dust[dust].noGravity = true;
		}
	}
}

using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class JoyeusePro : ThoriumProjectile
{
	private bool setFrame;

	private readonly int timerMax = 300;

	private readonly float spinOffset = 25.9f;

	private readonly float spinInitial = 0.35f;

	private int spinDecelCounter = 15;

	private bool released;

	private bool stabTile;

	private readonly int attackVectorX = 7;

	private readonly int attackVectorY = 4;

	private float finalAngle;

	public static readonly int[] dusts = new int[7] { 90, 174, 87, 89, 92, 88, 86 };

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 12;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 62;
		((Entity)((ModProjectile)this).Projectile).height = 62;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = timerMax;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 20;
		fadeOutTime = 30;
		fadeOutSpeed = 8;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		if (stabTile)
		{
			behindNPCsAndTiles.Add(index);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer modPlayer = Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer();
		Texture2D texture2D = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		Rectangle frame = Utils.Frame(texture2D, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture2D.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)frame, Color.Lerp(Color.White, new Color(modPlayer.colorRainbowR, modPlayer.colorRainbowG, modPlayer.colorRainbowB, 100) * 0.85f, 0.4f) * 0.15f * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, drawOrigin, 1f, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = ((Entity)((ModProjectile)this).Projectile).width / 3;
		height = ((Entity)((ModProjectile)this).Projectile).height / 3;
		return true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer modPlayer = Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer();
		return Color.Lerp(Color.White, new Color(modPlayer.colorRainbowR, modPlayer.colorRainbowG, modPlayer.colorRainbowB, 100) * 0.85f, 0.4f) * 0.8f * ((ModProjectile)this).Projectile.Opacity;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!released)
		{
			ref StatModifier sourceDamage = ref modifiers.SourceDamage;
			sourceDamage *= 0.4f;
		}
	}

	public override void AI()
	{
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		if (!setFrame)
		{
			int shot = Main.rand.Next(9);
			if (Utils.NextBool(Main.rand, 50))
			{
				shot = 9 + Main.rand.Next(3);
			}
			((ModProjectile)this).Projectile.frame = shot;
			finalAngle = (float)Math.Atan2(attackVectorY, ((ModProjectile)this).Projectile.ai[1] * (float)attackVectorX) + 0.785f;
			((ModProjectile)this).Projectile.rotation = spinOffset * ((ModProjectile)this).Projectile.ai[1] + finalAngle;
			setFrame = true;
		}
		if (!stabTile)
		{
			if (((ModProjectile)this).Projectile.timeLeft < timerMax - 90)
			{
				if (!released)
				{
					SpawnDust();
					SoundEngine.PlaySound(ref SoundID.Item30, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
					if (!stabTile)
					{
						((ModProjectile)this).Projectile.tileCollide = true;
					}
					((ModProjectile)this).Projectile.extraUpdates = 2;
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((ModProjectile)this).Projectile.ai[1] * (float)attackVectorX;
					((Entity)((ModProjectile)this).Projectile).velocity.Y = attackVectorY;
					released = true;
				}
				((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + 0.785f;
			}
			else
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				projectile.alpha -= ((((ModProjectile)this).Projectile.alpha > 0) ? 12 : 0);
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.95f;
				if (((ModProjectile)this).Projectile.timeLeft < timerMax - 80)
				{
					((ModProjectile)this).Projectile.rotation = finalAngle;
				}
				else if (((ModProjectile)this).Projectile.timeLeft < timerMax - 65)
				{
					Projectile projectile3 = ((ModProjectile)this).Projectile;
					projectile3.rotation += spinInitial / 15f * (float)spinDecelCounter * (0f - ((ModProjectile)this).Projectile.ai[1]);
					spinDecelCounter--;
				}
				else
				{
					Projectile projectile4 = ((ModProjectile)this).Projectile;
					projectile4.rotation += spinInitial * (0f - ((ModProjectile)this).Projectile.ai[1]);
				}
			}
		}
		else
		{
			((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
			((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
		}
		if ((float)((ModProjectile)this).Projectile.timeLeft == (float)timerMax - ((ModProjectile)this).Projectile.ai[0])
		{
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			int raisingDust = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, dusts[Main.rand.Next(dusts.Length)], 0f, 0f, 100, default(Color), 1.5f);
			Main.dust[raisingDust].noGravity = true;
			Main.dust[raisingDust].velocity.X = 0f;
			Main.dust[raisingDust].velocity.Y = (float)Main.rand.Next(-8, -2) * 0.33f;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		stabTile = true;
		((ModProjectile)this).Projectile.hide = true;
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		if (((ModProjectile)this).Projectile.timeLeft > 100)
		{
			((ModProjectile)this).Projectile.timeLeft = 100;
		}
		SoundEngine.PlaySound(ref SoundID.Item10, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		SpawnDust(1);
	}

	private void SpawnDust(int amount = 3)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < dusts.Length; i++)
		{
			int dustType = dusts[i];
			for (int k = 0; k < amount; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, dustType, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 0, default(Color), 1.25f);
				Main.dust[dust].noGravity = true;
			}
		}
	}
}

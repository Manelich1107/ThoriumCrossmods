using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Pets;

public class WhisperingShellPro : ModProjectile
{
	private Vector2 randomTeleportPosRelative;

	private Vector2 oldPlayerCenter = Vector2.Zero;

	private int randomTeleportTimer;

	private const int randomTeleportTimerMax = 240;

	private int randomTeleportFadeDuration = -1;

	private const int randomTeleportFadeDurationMax = 60;

	private int instantTeleportCooldown;

	private const int instantTeleportCooldownMax = 20;

	public Vector2 RandomTeleportPosPendingRelative
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			return new Vector2(((ModProjectile)this).Projectile.ai[0], ((ModProjectile)this).Projectile.ai[1]);
		}
		set
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			((ModProjectile)this).Projectile.ai[0] = value.X;
			((ModProjectile)this).Projectile.ai[1] = value.Y;
		}
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.CharacterPreviewAnimations[((ModProjectile)this).Projectile.type] = Sets.SimpleLoop(0, 4, 8, false).WithOffset(-70f, -12f).WithSpriteDirection(-1);
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(380);
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.aiStyle = -1;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value);
	}

	public override void AI()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.petWhisperingShell = false;
		}
		if (modPlayer.petWhisperingShell)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		if (oldPlayerCenter == Vector2.Zero)
		{
			oldPlayerCenter = ((Entity)player).Center;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).Center = ((Entity)projectile).Center + (((Entity)player).Center - oldPlayerCenter);
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		DecideRandomTeleport();
		HandleRandomTeleport();
		HandleInstantTeleport();
		ProjectileExtras.ZephyrfishAI(((ModProjectile)this).Projectile, null, 1f, 1f, random: false, 0, 10f);
		Vector2 toPlayer = ((Entity)player).Center - ((Entity)((ModProjectile)this).Projectile).Center;
		((Entity)((ModProjectile)this).Projectile).direction = (((ModProjectile)this).Projectile.spriteDirection = Utils.ToDirectionInt(toPlayer.X < 0f));
		float desiredRotation = Utils.ToRotation(toPlayer);
		if (((ModProjectile)this).Projectile.spriteDirection == -1)
		{
			((ModProjectile)this).DrawOriginOffsetX = 24f;
			((ModProjectile)this).DrawOffsetX = -24;
		}
		else
		{
			desiredRotation -= (float)Math.PI;
			((ModProjectile)this).DrawOriginOffsetX = -24f;
			((ModProjectile)this).DrawOffsetX = 0;
		}
		((ModProjectile)this).Projectile.rotation = desiredRotation * 0.4f;
		oldPlayerCenter = ((Entity)player).Center;
	}

	private void DecideRandomTeleport()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		if (instantTeleportCooldown > 0)
		{
			randomTeleportTimer = 0;
			return;
		}
		randomTeleportTimer += Main.rand.Next(1, 3);
		if (randomTeleportTimer >= 240)
		{
			randomTeleportTimer = 0;
			Player obj = Main.player[((ModProjectile)this).Projectile.owner];
			float minX = -((Entity)obj).direction * 120;
			float maxX = -((Entity)obj).direction * ((Entity)((ModProjectile)this).Projectile).width;
			if (minX > maxX)
			{
				float num = maxX;
				maxX = minX;
				minX = num;
			}
			float height = 50f;
			float minY;
			float maxY = (minY = -60f - height / 2f) + height;
			RandomTeleportPosPendingRelative = new Vector2(Utils.NextFloat(Main.rand, minX, maxX), Utils.NextFloat(Main.rand, minY, maxY));
			((ModProjectile)this).Projectile.NetSync();
		}
	}

	private void HandleRandomTeleport()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		if (RandomTeleportPosPendingRelative != Vector2.Zero)
		{
			randomTeleportPosRelative = RandomTeleportPosPendingRelative;
			RandomTeleportPosPendingRelative = Vector2.Zero;
			randomTeleportFadeDuration = 0;
		}
		if (randomTeleportFadeDuration < 0)
		{
			return;
		}
		if (randomTeleportFadeDuration > 60)
		{
			randomTeleportFadeDuration = -1;
			return;
		}
		randomTeleportFadeDuration++;
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		int halfTime = 30;
		float startProgression = 1f - Utils.Clamp<float>((float)randomTeleportFadeDuration / (float)halfTime, 0f, 1f);
		float endProgression = 1f - Utils.Clamp<float>((float)(60 - randomTeleportFadeDuration) / (float)halfTime, 0f, 1f);
		if (randomTeleportFadeDuration <= halfTime)
		{
			((ModProjectile)this).Projectile.Opacity = startProgression;
		}
		if (randomTeleportFadeDuration > halfTime)
		{
			((ModProjectile)this).Projectile.Opacity = endProgression;
			if (randomTeleportPosRelative != Vector2.Zero)
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + randomTeleportPosRelative;
				randomTeleportPosRelative = Vector2.Zero;
			}
		}
	}

	private void HandleInstantTeleport()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (instantTeleportCooldown > 0)
		{
			instantTeleportCooldown--;
		}
		if (instantTeleportCooldown == 0 && ((((Entity)player).direction == -1 && ((Entity)((ModProjectile)this).Projectile).Center.X < ((Entity)player).Center.X) || (((Entity)player).direction == 1 && ((Entity)((ModProjectile)this).Projectile).Center.X > ((Entity)player).Center.X)))
		{
			if (randomTeleportFadeDuration >= 0)
			{
				randomTeleportFadeDuration = -1;
				randomTeleportPosRelative = Vector2.Zero;
			}
			instantTeleportCooldown = 20;
			((ModProjectile)this).Projectile.Opacity = 0f;
			float distToPlayer = ((Entity)player).Center.X - ((Entity)((ModProjectile)this).Projectile).Center.X;
			((Entity)((ModProjectile)this).Projectile).position.X += 2f * distToPlayer;
			((ModProjectile)this).Projectile.NetSync();
		}
		if (((ModProjectile)this).Projectile.Opacity < 1f)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.Opacity += 1f / 30f;
		}
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 8)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}

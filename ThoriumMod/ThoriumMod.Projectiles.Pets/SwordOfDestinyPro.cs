using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Pets;

public class SwordOfDestinyPro : ModProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CustomAnimationCode _003C0_003E__PetPreview;
	}

	public const int frameToDisplayOnDeath = 1;

	public const int originalHeight = 38;

	public const int deathHeight = 18;

	public ref float Timer => ref ((ModProjectile)this).Projectile.ai[0];

	public ref float DeathTimer => ref ((ModProjectile)this).Projectile.ai[1];

	private bool IsStuck => DeathTimer < 0f;

	private bool IsDropping => DeathTimer > 0f;

	public override void SetStaticDefaults()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.DontAttachHideToAlpha[((ModProjectile)this).Projectile.type] = true;
		SettingsForCharacterPreview[] characterPreviewAnimations = Sets.CharacterPreviewAnimations;
		int type = ((ModProjectile)this).Projectile.type;
		SettingsForCharacterPreview obj = new SettingsForCharacterPreview().WithOffset(4f, -18f).WithSpriteDirection(1);
		object obj2 = _003C_003EO._003C0_003E__PetPreview;
		if (obj2 == null)
		{
			CustomAnimationCode val = PetPreview;
			_003C_003EO._003C0_003E__PetPreview = val;
			obj2 = (object)val;
		}
		characterPreviewAnimations[type] = obj.WithCode((CustomAnimationCode)obj2);
	}

	public static void PetPreview(Projectile proj, bool walking)
	{
		SwordOfDestinyPro pet = (SwordOfDestinyPro)(object)proj.ModProjectile;
		if (walking)
		{
			CharacterPreview.Float(proj, walking);
			pet.UpdateFrame();
		}
		else
		{
			proj.frame = 1;
		}
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		if (IsDropping)
		{
			behindNPCsAndTiles.Add(index);
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.hide = false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		if (IsStuck)
		{
			Texture2D value = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
			SpriteEffects effects = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == -1);
			float originX = (float)(value.Width - ((Entity)((ModProjectile)this).Projectile).width) * 0.5f + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f;
			float x = ((Entity)((ModProjectile)this).Projectile).position.X - Main.screenPosition.X + originX;
			float y = ((Entity)((ModProjectile)this).Projectile).position.Y - Main.screenPosition.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) + ((ModProjectile)this).Projectile.gfxOffY;
			Rectangle realFrame = Utils.Frame(value, 1, Main.projFrames[((ModProjectile)this).Projectile.type] * 2, 0, ((ModProjectile)this).Projectile.frame * 2, 0, 0);
			realFrame.Height -= 2;
			float rotation = ((ModProjectile)this).Projectile.rotation;
			Vector2 origin = default(Vector2);
			((Vector2)(ref origin))._002Ector(originX, (float)(((Entity)((ModProjectile)this).Projectile).height / 2));
			float scale = ((ModProjectile)this).Projectile.scale;
			Main.EntitySpriteDraw(value, new Vector2(x, y), (Rectangle?)realFrame, lightColor, rotation, origin, scale, effects, 0f);
			return false;
		}
		return ((ModProjectile)this).PreDraw(ref lightColor);
	}

	public override void AI()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		if (player.dead)
		{
			((ModProjectile)this).Projectile.frame = 1;
			if (DeathTimer == 0f)
			{
				((ModProjectile)this).Projectile.rotation = 0f;
				((Entity)((ModProjectile)this).Projectile).velocity.Y = 0.1f;
				((Entity)((ModProjectile)this).Projectile).height = 18;
			}
			if (DeathTimer >= 0f)
			{
				DeathTimer += 1f;
				if (((Entity)((ModProjectile)this).Projectile).Bottom.Y > ((Entity)player).Center.Y)
				{
					((ModProjectile)this).Projectile.hide = true;
					((ModProjectile)this).Projectile.tileCollide = true;
				}
			}
			if (DeathTimer < 0f)
			{
				DeathTimer -= 1f;
				int timeToDie = 180;
				if (DeathTimer <= (float)(-timeToDie))
				{
					modPlayer.petSwordOfDestiny = false;
				}
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y == 0f)
			{
				((ModProjectile)this).Projectile.hide = false;
				if (DeathTimer >= 0f)
				{
					DeathTimer = -1f;
				}
			}
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.2f;
		}
		if (modPlayer.petSwordOfDestiny)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		if (player.dead)
		{
			return;
		}
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.hide = false;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		DeathTimer = 0f;
		if ((double)((Entity)player).velocity.X > 1.5)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += -0.005f;
			if (((ModProjectile)this).Projectile.rotation < -0.2f)
			{
				((ModProjectile)this).Projectile.rotation = -0.2f;
			}
		}
		else if (((Entity)player).velocity.X == 0f && ((ModProjectile)this).Projectile.rotation != 0f)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.rotation += (float)((!(((ModProjectile)this).Projectile.rotation > 0f)) ? 1 : (-1)) * 0.005f;
		}
		if ((double)((Entity)player).velocity.X < -1.5)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.rotation += 0.005f;
			if (((ModProjectile)this).Projectile.rotation > 0.2f)
			{
				((ModProjectile)this).Projectile.rotation = 0.2f;
			}
		}
		float healthRatio = 1f - ((float)player.statLife + 1f) / (float)player.statLifeMax2;
		Timer += 0.05f + healthRatio * 0.15f;
		if (Timer > (float)Math.PI * 2f)
		{
			Timer = 0f;
		}
		int bob = (int)(Math.Sin(Timer) * (double)(3f + healthRatio * 2f));
		((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)player).Center.X - 8f;
		((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)player).Center.Y - 72f + (float)bob;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		((Entity)((ModProjectile)this).Projectile).direction = 1;
		((ModProjectile)this).Projectile.spriteDirection = 1;
		UpdateFrame();
	}

	public void UpdateFrame()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter >= 90 && ((ModProjectile)this).Projectile.frame % 2 == 0)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile2.frame = ++projectile3.frame % Main.projFrames[((ModProjectile)this).Projectile.type];
			return;
		}
		Projectile projectile4 = ((ModProjectile)this).Projectile;
		if (++projectile4.frameCounter >= 45)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
			Projectile projectile5 = ((ModProjectile)this).Projectile;
			Projectile projectile6 = ((ModProjectile)this).Projectile;
			projectile5.frame = ++projectile6.frame % Main.projFrames[((ModProjectile)this).Projectile.type];
		}
	}
}

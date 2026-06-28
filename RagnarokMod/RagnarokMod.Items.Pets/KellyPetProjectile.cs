using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace RagnarokMod.Items.Pets;

public class KellyPetProjectile : ModProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CustomAnimationCode _003C0_003E__SlimePet;
	}

	private int _frame;

	private float _frameTimer;

	private bool _isIdling;

	private bool _isWalking;

	private bool _isFlying;

	private Vector2 _breathingScale;

	private Asset<Texture2D> _outlineTextureAsset;

	private float _landingTimer;

	private Vector2 _landingScale;

	public override void Unload()
	{
		((ModType)this).Unload();
		_outlineTextureAsset = null;
	}

	public override void SetStaticDefaults()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		Main.projFrames[((ModProjectile)this).Type] = 17;
		Main.projPet[((ModProjectile)this).Type] = true;
		SettingsForCharacterPreview[] characterPreviewAnimations = Sets.CharacterPreviewAnimations;
		int type = ((ModProjectile)this).Type;
		SettingsForCharacterPreview obj = Sets.SimpleLoop(0, Main.projFrames[((ModProjectile)this).Type], 6, false).WithOffset(-25f, -20f).WithSpriteDirection(1);
		object obj2 = _003C_003EO._003C0_003E__SlimePet;
		if (obj2 == null)
		{
			CustomAnimationCode val = CharacterPreview.SlimePet;
			_003C_003EO._003C0_003E__SlimePet = val;
			obj2 = (object)val;
		}
		characterPreviewAnimations[type] = obj.WithCode((CustomAnimationCode)obj2);
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(236);
		((ModProjectile)this).AIType = 236;
	}

	public override bool PreAI()
	{
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		player.zephyrfish = false;
		return true;
	}

	public static float Osc(float from, float to, float speed = 1f, float offset = 0f)
	{
		float dif = (to - from) / 2f;
		return from + dif + dif * (float)Math.Sin(Main.GlobalTimeWrappedHourly * speed + offset);
	}

	public override void AI()
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!player.dead && player.HasBuff(ModContent.BuffType<KellyPetBuff>()))
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		bool oldIsFlying = _isFlying;
		_isIdling = ((ModProjectile)this).Projectile.frame == 0;
		_isWalking = ((ModProjectile)this).Projectile.frame >= 1 && ((ModProjectile)this).Projectile.frame <= 8;
		_isFlying = ((ModProjectile)this).Projectile.frame >= 9;
		if (oldIsFlying && !_isFlying)
		{
			_landingTimer = 0f;
		}
		_landingTimer += 1f;
		float time = 15f;
		float ratio = _landingTimer / time;
		float ease = EasingFunction.QuadraticBump(ratio);
		_landingScale = Vector2.Lerp(Vector2.One, new Vector2(1.2f, 0.9f), ease);
		_frameTimer += 1f;
		float frameSpeed = 4f;
		if (_isFlying)
		{
			frameSpeed = 2f;
		}
		if (_frameTimer >= frameSpeed)
		{
			_frame++;
			_frameTimer = 0f;
		}
		if (_isIdling)
		{
			float breathingOsc = Osc(0f, 1f);
			Vector2 targetScale = Vector2.Lerp(Vector2.One, new Vector2(1.05f, 0.92f), breathingOsc);
			_breathingScale = Vector2.Lerp(_breathingScale, targetScale, 0.1f);
			_frame = 0;
		}
		else if (_isWalking)
		{
			_breathingScale = Vector2.Lerp(_breathingScale, Vector2.One, 0.1f);
			if (_frame < 9 || _frame > 16)
			{
				_frame = 9;
			}
		}
		else if (_isFlying)
		{
			_breathingScale = Vector2.Lerp(_breathingScale, Vector2.One, 0.1f);
			if (_frame < 1 || _frame > 8)
			{
				_frame = 1;
			}
		}
		else
		{
			_frame = 0;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		if (_outlineTextureAsset == null)
		{
			_outlineTextureAsset = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Outline", (AssetRequestMode)2);
		}
		SpriteBatch spriteBatch = Main.spriteBatch;
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Type].Value;
		int frameWidth = texture.Width;
		int frameHeight = texture.Height / Main.projFrames[((ModProjectile)this).Type];
		Rectangle srcRect = default(Rectangle);
		((Rectangle)(ref srcRect))._002Ector(0, frameHeight * _frame, frameWidth, frameHeight);
		SpriteEffects spriteEffects = (SpriteEffects)0;
		Vector2 origin = default(Vector2);
		((Vector2)(ref origin))._002Ector(34f, 68f);
		if (((ModProjectile)this).Projectile.spriteDirection == 1)
		{
			origin.X = (float)srcRect.Width - origin.X;
			spriteEffects = (SpriteEffects)1;
		}
		Texture2D outlineTexture = _outlineTextureAsset.Value;
		float rotation = 0f;
		Color drawColor = lightColor;
		drawColor *= 0.33f;
		((Color)(ref drawColor)).A = 0;
		spriteBatch.Draw(outlineTexture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + new Vector2(0f, 16f), (Rectangle?)srcRect, drawColor, rotation, origin, ((ModProjectile)this).Projectile.scale * _breathingScale * _landingScale, spriteEffects, 0f);
		spriteBatch.Draw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + new Vector2(0f, 16f), (Rectangle?)srcRect, lightColor, rotation, origin, ((ModProjectile)this).Projectile.scale * _breathingScale * _landingScale, spriteEffects, 0f);
		if (Main.gameMenu)
		{
			return true;
		}
		return false;
	}
}

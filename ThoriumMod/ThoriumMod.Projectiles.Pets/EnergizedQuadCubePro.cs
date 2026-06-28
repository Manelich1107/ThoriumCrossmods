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
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Pets;

public class EnergizedQuadCubePro : ModProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CustomAnimationCode _003C0_003E__PetPreview;
	}

	public bool pulseShift;

	public float pulseAmount;

	public float pulseFlat;

	public float pulseFlat2;

	protected int bobTimer;

	protected const int bobTimerMax = 80;

	protected const float bobRotOffset = 0.3f;

	public const int EffectFrameCount = 8;

	public const int BlockDuration = 600;

	public const int BlockTransformTime = 540;

	public int BlockTimer
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public int BlockFrame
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

	public float BobFactorPos => (float)bobTimer / 80f;

	public float BobFactorRot => (BobFactorPos + 0.3f) % 1f;

	public float BobPosSin => (float)Math.Sin(BobFactorPos * ((float)Math.PI * 2f));

	public Vector2 BobPosOffset => new Vector2(0f, BobPosSin * 6f);

	public float BobRotationSin => (float)Math.Sin(BobFactorRot * ((float)Math.PI * 2f));

	public override void SetStaticDefaults()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		Main.projFrames[((ModProjectile)this).Projectile.type] = 1;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		SettingsForCharacterPreview[] characterPreviewAnimations = Sets.CharacterPreviewAnimations;
		int type = ((ModProjectile)this).Projectile.type;
		SettingsForCharacterPreview obj = Sets.SimpleLoop(0, 1, 1, false).WithOffset(0f, -14f).WithSpriteDirection(-1);
		object obj2 = _003C_003EO._003C0_003E__PetPreview;
		if (obj2 == null)
		{
			CustomAnimationCode val = PetPreview;
			_003C_003EO._003C0_003E__PetPreview = val;
			obj2 = (object)val;
		}
		characterPreviewAnimations[type] = obj.WithCode((CustomAnimationCode)obj2);
	}

	private static void PetPreview(Projectile proj, bool walking)
	{
		CharacterPreview.Float(proj, walking);
		EnergizedQuadCubePro pet = (EnergizedQuadCubePro)(object)proj.ModProjectile;
		pet.AuraPulsingEffect();
		if (pet.BlockFrame == 0 || (walking && (int)Main.timeForVisualEffects % 70 == 0))
		{
			pet.SetNewBlockFrame();
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (BlockFrame == 0)
		{
			Texture2D value = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
			Rectangle frame = Utils.Frame(value, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
			Main.EntitySpriteDraw(value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + BobPosOffset, (Rectangle?)frame, ((ModProjectile)this).Projectile.GetAlpha(lightColor), ((ModProjectile)this).Projectile.rotation, Utils.Size(frame) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		return false;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		Texture2D value = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect1", (AssetRequestMode)2).Value;
		Rectangle frame = Utils.Frame(value, 1, 8, 0, BlockFrame, 0, 0);
		Main.EntitySpriteDraw(value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + BobPosOffset, (Rectangle?)frame, Lighting.GetColor((int)(((Entity)((ModProjectile)this).Projectile).Center.X / 16f), (int)((((Entity)((ModProjectile)this).Projectile).Center.Y - 38f) / 16f)) * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, Utils.Size(frame) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		if (BlockTimer <= 540)
		{
			Texture2D value2 = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect2", (AssetRequestMode)2).Value;
			frame = Utils.Frame(value2, 1, 8, 0, BlockFrame, 0, 0);
			Main.EntitySpriteDraw(value2, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + BobPosOffset, (Rectangle?)frame, new Color(255, 255, 255, 0) * pulseAmount * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, Utils.Size(frame) / 2f + Vector2.UnitY, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		Texture2D value3 = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect3", (AssetRequestMode)2).Value;
		frame = Utils.Frame(value3, 1, 8, 0, BlockFrame, 0, 0);
		Main.EntitySpriteDraw(value3, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + BobPosOffset, (Rectangle?)frame, Color.White * pulseFlat2 * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, Utils.Size(frame) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 0) * pulseFlat * ((ModProjectile)this).Projectile.Opacity;
	}

	public override void AI()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.petEnergizedQuadCube = false;
		}
		if (modPlayer.petEnergizedQuadCube)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		if (BlockFrame == 0)
		{
			pulseFlat = 0.45f;
		}
		else
		{
			pulseFlat = 0f;
		}
		AuraPulsingEffect();
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > 1000000f)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		}
		if (!((Entity)player).active)
		{
			((Entity)((ModProjectile)this).Projectile).active = false;
			return;
		}
		float num17 = 0.3f;
		int num18 = 100;
		Vector2 vector3 = default(Vector2);
		((Vector2)(ref vector3))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		float num19 = ((Entity)player).position.X + (float)(((Entity)player).width / 2) - vector3.X;
		float num20 = ((Entity)player).position.Y + (float)(((Entity)player).height / 2) - vector3.Y;
		num20 += (float)Main.rand.Next(-10, 21);
		num19 += (float)Main.rand.Next(-10, 21);
		num19 += 60f * (0f - (float)((Entity)player).direction);
		num20 -= 60f;
		float num21 = (float)Math.Sqrt(num19 * num19 + num20 * num20);
		float num22 = 6f;
		if (num21 < (float)num18 && ((Entity)player).velocity.Y == 0f && ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height <= ((Entity)player).position.Y + (float)((Entity)player).height && !Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height) && ((Entity)((ModProjectile)this).Projectile).velocity.Y < -6f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = -6f;
		}
		if (num21 < 50f)
		{
			if (Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) > 2f || Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.Y) > 2f)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.99f;
			}
			num17 = 0.01f;
		}
		else
		{
			if (num21 < 100f)
			{
				num17 = 0.1f;
			}
			if (num21 > 300f)
			{
				num17 = 0.4f;
			}
			num21 = num22 / num21;
			num19 *= num21;
			num20 *= num21;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X < num19)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num17;
			if (num17 > 0.05f && ((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num17;
			}
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X > num19)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num17;
			if (num17 > 0.05f && ((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num17;
			}
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y < num20)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num17;
			if (num17 > 0.05f && ((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num17 * 2f;
			}
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y > num20)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num17;
			if (num17 > 0.05f && ((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num17 * 2f;
			}
		}
		((ModProjectile)this).Projectile.spriteDirection = ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
		BlockTimer++;
		if (BlockTimer > 540)
		{
			pulseFlat2 += 0.01f;
			if (pulseFlat2 > 0.4f)
			{
				pulseFlat2 = 0.4f;
			}
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.rotation += 0.1f + 0.01f * (float)(540 - BlockTimer);
			if (BlockTimer > 600)
			{
				for (int k = 0; k < 10; k++)
				{
					Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 15, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 255, default(Color), 1f).noGravity = true;
				}
				BlockTimer = 0;
				if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					SetNewBlockFrame();
					((ModProjectile)this).Projectile.netUpdate = true;
				}
			}
		}
		else
		{
			bobTimer++;
			if (bobTimer >= 80)
			{
				bobTimer = 0;
			}
			pulseFlat2 = 0f;
			((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.05f;
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.rotation += BobRotationSin * 0.08f;
		}
	}

	public void AuraPulsingEffect()
	{
		if (!pulseShift)
		{
			pulseAmount += 0.025f;
			if (pulseAmount >= 0.75f)
			{
				pulseShift = true;
			}
		}
		else if (pulseShift)
		{
			pulseAmount -= 0.025f;
			if (pulseAmount <= 0f)
			{
				pulseShift = false;
			}
		}
	}

	public void SetNewBlockFrame()
	{
		int oldBlockFrame = BlockFrame;
		while (oldBlockFrame == BlockFrame)
		{
			int count = 8;
			if (count <= 2)
			{
				BlockFrame = 1;
				break;
			}
			BlockFrame = Main.rand.Next(1, count);
		}
	}
}

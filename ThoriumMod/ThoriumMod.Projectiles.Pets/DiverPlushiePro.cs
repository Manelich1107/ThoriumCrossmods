using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Pets;

public class DiverPlushiePro : ModProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CustomAnimationCode _003C0_003E__Float;
	}

	public int bubbleFrameCounter;

	public int bubbleFrame;

	public int boredom;

	public int diverEasterEgg;

	public bool latch;

	public override void SetStaticDefaults()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		Main.projFrames[((ModProjectile)this).Projectile.type] = 6;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		SettingsForCharacterPreview[] characterPreviewAnimations = Sets.CharacterPreviewAnimations;
		int type = ((ModProjectile)this).Projectile.type;
		SettingsForCharacterPreview obj = Sets.SimpleLoop(0, 4, 6, false).WithOffset(0f, -14f).WithSpriteDirection(-1);
		object obj2 = _003C_003EO._003C0_003E__Float;
		if (obj2 == null)
		{
			CustomAnimationCode val = CharacterPreview.Float;
			_003C_003EO._003C0_003E__Float = val;
			obj2 = (object)val;
		}
		characterPreviewAnimations[type] = obj.WithCode((CustomAnimationCode)obj2);
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(380);
		((ModProjectile)this).Projectile.tileCollide = false;
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 32;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		overPlayers.Add(index);
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		if (!((Entity)((ModProjectile)this).Projectile).wet)
		{
			Texture2D value = ((ModType)this).Mod.Assets.Request<Texture2D>("Textures/Bubble2_4Frame", (AssetRequestMode)2).Value;
			Rectangle frame = Utils.Frame(value, 1, 4, 0, bubbleFrame, 0, 0);
			Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY) - Main.screenPosition;
			Vector2 drawOrigin = Utils.Size(frame) / 2f + new Vector2(0f, 2f);
			Main.EntitySpriteDraw(value, drawPos, (Rectangle?)frame, ((ModProjectile)this).Projectile.GetAlpha(lightColor) * 0.25f, ((ModProjectile)this).Projectile.rotation, drawOrigin, 1f, (SpriteEffects)0, 0f);
		}
	}

	public override void AI()
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.petDiverPlushie = false;
		}
		if (modPlayer.petDiverPlushie)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.spriteDirection = 1;
		if (player.afkCounter > 0)
		{
			boredom++;
			if (boredom >= 300)
			{
				boredom = 300;
			}
		}
		else
		{
			boredom = 0;
			diverEasterEgg = 0;
			latch = false;
		}
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > 1000000f)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		}
		if (!((Entity)player).active)
		{
			((Entity)((ModProjectile)this).Projectile).active = false;
			return;
		}
		bool doRegularAI = true;
		Vector2 targetPosition = default(Vector2);
		((Vector2)(ref targetPosition))._002Ector(((Entity)player).Center.X, ((Entity)player).Center.Y - 26f);
		if (boredom >= 300)
		{
			Mount mount = player.mount;
			if ((mount == null || !mount.Active) && !player.sleeping.isSleeping && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(targetPosition) < 250000f)
			{
				doRegularAI = false;
			}
			else
			{
				latch = false;
				boredom = 0;
			}
		}
		if (!doRegularAI)
		{
			float speed = 2f;
			Vector2 toTarget = targetPosition - ((Entity)((ModProjectile)this).Projectile).Center;
			toTarget = Utils.SafeNormalize(toTarget, Vector2.Zero);
			toTarget *= speed;
			((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * 20f + toTarget) / 21f;
			if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(targetPosition) <= 1f)
			{
				latch = true;
				if (((ModProjectile)this).Projectile.frame < 4)
				{
					((ModProjectile)this).Projectile.frame = 4;
				}
			}
			if (!latch)
			{
				return;
			}
			((ModProjectile)this).Projectile.rotation = 0f;
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
			if (player.head == 27 || player.head == EquipLoader.GetEquipSlot(((ModType)this).Mod, "DiverHelmet", (EquipType)0))
			{
				diverEasterEgg++;
				if (diverEasterEgg > 90)
				{
					Gore.NewGoreDirect(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y - 12f), Vector2.Zero, 331, 1f).velocity = new Vector2(Utils.NextFloat(Main.rand, -1.5f, 1.5f), Utils.NextFloat(Main.rand, -2f, -1f));
					diverEasterEgg = 0;
				}
			}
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
			if (num21 > 500f)
			{
				num17 = 0.75f;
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
		((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.05f;
	}

	public override void PostAI()
	{
		int pace = ((!latch) ? 6 : 12);
		bubbleFrameCounter++;
		if (bubbleFrameCounter > pace)
		{
			bubbleFrame++;
			bubbleFrameCounter = 0;
		}
		if (bubbleFrame >= 4)
		{
			bubbleFrame = 0;
		}
		if (latch)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 60)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
			{
				((ModProjectile)this).Projectile.frame = 4;
			}
		}
		else
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 6)
			{
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				projectile4.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame >= 4)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
	}
}

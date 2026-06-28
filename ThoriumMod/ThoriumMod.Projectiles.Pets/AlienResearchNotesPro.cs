using System;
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

public class AlienResearchNotesPro : ModProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CustomAnimationCode _003C0_003E__Float;
	}

	public int boredom;

	public bool beam;

	public const int beamCoolup = 180;

	public const int beamCooldown = 240;

	public const int beamDuration = 720;

	public override void SetStaticDefaults()
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		SettingsForCharacterPreview[] characterPreviewAnimations = Sets.CharacterPreviewAnimations;
		int type = ((ModProjectile)this).Projectile.type;
		SettingsForCharacterPreview obj = Sets.SimpleLoop(0, Main.projFrames[((ModProjectile)this).Projectile.type], 7, false).WithOffset(-16f, -18f);
		int? num = 6;
		SettingsForCharacterPreview obj2 = obj.WhenSelected((int?)null, (int?)null, num, (bool?)null).WithSpriteDirection(1);
		object obj3 = _003C_003EO._003C0_003E__Float;
		if (obj3 == null)
		{
			CustomAnimationCode val = CharacterPreview.Float;
			_003C_003EO._003C0_003E__Float = val;
			obj3 = (object)val;
		}
		characterPreviewAnimations[type] = obj2.WithCode((CustomAnimationCode)obj3);
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(380);
		((Entity)((ModProjectile)this).Projectile).width = 60;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.aiStyle = -1;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, new Color(255, 255, 255, 50) * 0.5f * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect1", (AssetRequestMode)2).Value);
		if (beam)
		{
			Texture2D value = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect2", (AssetRequestMode)2).Value;
			Rectangle val = Utils.Frame(value, 1, 1, 0, 0, 0, 0);
			Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY) - Main.screenPosition;
			Vector2 drawOrigin = Utils.Size(val) / 2f + new Vector2(0f, -40f);
			Main.EntitySpriteDraw(value, drawPos, (Rectangle?)null, Color.Lerp(Color.White, Main.DiscoColor, 0.8f), ((ModProjectile)this).Projectile.rotation, drawOrigin, 1f, (SpriteEffects)0, 0f);
		}
	}

	public override void AI()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.petAlienResearchNotes = false;
		}
		if (modPlayer.petAlienResearchNotes)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		((ModProjectile)this).Projectile.spriteDirection = 1;
		if (player.afkCounter > 0)
		{
			boredom++;
		}
		else
		{
			if (boredom > 0)
			{
				boredom = 0;
			}
			beam = false;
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
		int index = -1;
		if (boredom >= 180)
		{
			float maxDistSQ = 250000f;
			Vector2 targetPosition = default(Vector2);
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (((Entity)npc).active && Main.npcCatchable[npc.type])
				{
					((Vector2)(ref targetPosition))._002Ector(((Entity)npc).Center.X, ((Entity)npc).Center.Y - 50f);
					float distSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(targetPosition);
					if (distSQ < maxDistSQ)
					{
						maxDistSQ = distSQ;
						index = i;
					}
				}
			}
			if (index != -1)
			{
				doRegularAI = false;
			}
		}
		if (!doRegularAI)
		{
			if (index != -1)
			{
				((ModProjectile)this).Projectile.rotation = 0f;
				NPC critter = Main.npc[index];
				float speed = 4f;
				Vector2 targetPosition2 = default(Vector2);
				((Vector2)(ref targetPosition2))._002Ector(((Entity)critter).Center.X, ((Entity)critter).Center.Y - 50f);
				Vector2 toTarget = targetPosition2 - ((Entity)((ModProjectile)this).Projectile).Center;
				toTarget = Utils.SafeNormalize(toTarget, Vector2.Zero);
				toTarget *= speed;
				((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * 20f + toTarget) / 21f;
				if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(targetPosition2) <= 6f)
				{
					beam = true;
				}
				if (beam)
				{
					((ModProjectile)this).Projectile.gfxOffY = critter.gfxOffY;
				}
			}
			if (boredom > 360 && !beam)
			{
				boredom = 0;
				beam = false;
			}
			else if (boredom > 720)
			{
				boredom = -240;
				beam = false;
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
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 6)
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

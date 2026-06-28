using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SpiritBardHealer.Projectiles;

public class AntumbralTip : ModProjectile
{
	public override string Texture => "SpiritBardHealer/Items/AntumbralTip";

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				2,
				((ModProjectile)this).Type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				9,
				((ModProjectile)this).Type
			});
		}
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.penetrate = -1;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 12; i++)
		{
			Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 27, (Vector2?)Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)((float)i * ((float)Math.PI * 2f) / 12f), default(Vector2)), 0, default(Color), ((ModProjectile)this).Projectile.scale);
			obj.noGravity = true;
			obj.scale = Utils.NextFloat(Main.rand, 0.6f, 0.9f) * ((ModProjectile)this).Projectile.scale;
		}
		SoundEngine.PlaySound(ref SoundID.Item45, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
	}

	public override bool PreAI()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
			NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[1] - 1];
			if (!((Entity)npc).active)
			{
				((ModProjectile)this).Projectile.ai[1] = 0f;
			}
			else if (((Entity)npc).position != ((Entity)npc).oldPosition)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				((Entity)projectile).position = ((Entity)projectile).position + (((Entity)npc).position - ((Entity)npc).oldPosition) * 0.5f;
			}
			for (int i = 0; i < 8; i++)
			{
				Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2((float)((ModProjectile)this).Projectile.timeLeft * 0.1f + (float)i * ((float)Math.PI / 4f)) * 64f, 27, (Vector2?)Vector2.Zero, 0, default(Color), ((ModProjectile)this).Projectile.scale);
				obj.noGravity = true;
				obj.scale = Utils.NextFloat(Main.rand, 0.6f, 0.9f) * ((ModProjectile)this).Projectile.scale;
			}
			Vector2 originalPos = ((Entity)((ModProjectile)this).Projectile).Center;
			float oldAI = ((ModProjectile)this).Projectile.ai[1];
			if (((ModProjectile)this).Projectile.timeLeft % 30 == 0)
			{
				Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
				while (enumerator.MoveNext())
				{
					NPC npcs = enumerator.Current;
					if (((Entity)npcs).active && npcs.CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && ((Entity)npcs).Distance(((Entity)((ModProjectile)this).Projectile).Center) < 64f)
					{
						if (((Entity)npc).whoAmI != ((Entity)npcs).whoAmI)
						{
							((Entity)((ModProjectile)this).Projectile).Center = ((Entity)npcs).Center;
							((ModProjectile)this).Projectile.ai[1] = 0f;
							((ModProjectile)this).Projectile.Damage();
							((Entity)((ModProjectile)this).Projectile).Center = originalPos;
							((ModProjectile)this).Projectile.ai[1] = oldAI;
						}
						npcs.AddBuff(153, 60, false);
					}
				}
			}
			return false;
		}
		return true;
	}

	public override void AI()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		if (!Utils.NextBool(Main.rand))
		{
			Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 27, (Vector2?)Utils.NextVector2Circular(Main.rand, 1f, 1f), 0, default(Color), ((ModProjectile)this).Projectile.scale);
			obj.noGravity = true;
			obj.scale = Utils.NextFloat(Main.rand, 0.6f, 0.9f) * ((ModProjectile)this).Projectile.scale;
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
		{
			PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center,
			MovementVector = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity),
			UniqueInfoPiece = (byte)(Main.rgbToHsl(Color.Purple).X * 255f)
		}, (int?)null);
		target.AddBuff(153, 60, false);
		((ModProjectile)this).Projectile.ai[1] = ((Entity)target).whoAmI + 1;
		NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Vector2 origin = default(Vector2);
		((Vector2)(ref origin))._002Ector((float)((((ModProjectile)this).Projectile.spriteDirection == -1) ? 8 : (texture.Width - 8)), 8f);
		for (int i = 1; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, new Color(188, 63, 201, 0) * 0.25f * ((ModProjectile)this).Projectile.Opacity * (float)(((ModProjectile)this).Projectile.oldPos.Length - i) * 0.5f, ((ModProjectile)this).Projectile.oldRot[i] + (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection - (float)Math.PI / 2f * (float)(((ModProjectile)this).Projectile.spriteDirection - 1), origin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == -1), 0f);
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection - (float)Math.PI / 2f * (float)(((ModProjectile)this).Projectile.spriteDirection - 1), origin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == -1), 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection - (float)Math.PI / 2f * (float)(((ModProjectile)this).Projectile.spriteDirection - 1), origin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == -1), 0f);
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return ((ModProjectile)this).Projectile.ai[1] <= 0f;
	}

	public override bool? CanDamage()
	{
		return ((ModProjectile)this).Projectile.ai[1] <= 0f;
	}
}

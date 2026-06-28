using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Boss;

namespace ThoriumRework.Projectiles;

public class EnergizedGranite : ModProjectile
{
	public override string Texture => "Terraria/Images/Item_3086";

	public override string GlowTexture => "Terraria/Images/Extra_46";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().ges;
	}

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				7,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModContent.GetInstance<CompatConfig>().defenseDamage)
		{
			calamity.Call(new object[3]
			{
				"SetDefenseDamageProjectile",
				((ModProjectile)this).Projectile,
				true
			});
		}
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 360;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1];
			if (((ModProjectile)this).Projectile.timeLeft < 300 || !((Entity)npc).active)
			{
				((ModProjectile)this).Projectile.ai[0] = 0f;
				SoundEngine.PlaySound(ref SoundID.Item88, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			}
			if (((ModProjectile)this).Projectile.timeLeft < 310)
			{
				Player player = Main.player[npc.target];
				((Entity)((ModProjectile)this).Projectile).velocity = ((((ModProjectile)this).Projectile.ai[1] == 1f) ? Vector2.Normalize(((Entity)player).Center + ((Entity)player).velocity * (Main.expertMode ? 20f : 6f) - ((Entity)((ModProjectile)this).Projectile).Center) : Vector2.UnitY) * (0f - (float)Math.Sin((float)Math.PI * (float)(((ModProjectile)this).Projectile.timeLeft - 305) / 15f)) * 16f;
			}
			else
			{
				Vector2 shootDir = ((Entity)npc).Center - ((Entity)((ModProjectile)this).Projectile).Center;
				float length = ((Vector2)(ref shootDir)).Length() - 240f;
				Projectile projectile = ((ModProjectile)this).Projectile;
				((Entity)projectile).velocity = ((Entity)projectile).velocity + Vector2.Normalize(shootDir) * length * 0.01f;
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.9f;
				((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X / 16f;
			}
		}
		else
		{
			if (((ModProjectile)this).Projectile.ai[1] == 0f && ((ModProjectile)this).Projectile.timeLeft % 6 == 0 && Main.netMode != 1)
			{
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<GraniteBurst>(), ((ModProjectile)this).Projectile.damage, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			if (((ModProjectile)this).Projectile.localAI[0] < 30f)
			{
				((ModProjectile)this).Projectile.localAI[0] += 1f;
			}
			((ModProjectile)this).Projectile.localAI[1] = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.rotation += (float)((Entity)((ModProjectile)this).Projectile).direction * 0.1f;
			if (((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() < 16f)
			{
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				((Entity)projectile4).velocity = ((Entity)projectile4).velocity * 1.05f;
			}
		}
		if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile5 = ((ModProjectile)this).Projectile;
			projectile5.alpha -= 51;
		}
	}

	public override void ModifyHitPlayer(Player target, ref HurtModifiers modifiers)
	{
		Mod FargoSouls = default(Mod);
		if (ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls))
		{
			object obj = FargoSouls.Call(new object[1] { "EternityMode" });
			ModBuff debuff = default(ModBuff);
			if ((!(obj is bool) || (bool)obj) && FargoSouls.TryFind<ModBuff>("LethargicBuff", ref debuff))
			{
				target.AddBuff(debuff.Type, 240, true, false);
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_0620: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		int num;
		object obj;
		if (((ModProjectile)this).Projectile.localAI[0] < 1f)
		{
			num = ((((ModProjectile)this).Projectile.ai[0] > 0f) ? 1 : 0);
			if (num != 0)
			{
				obj = "ThoriumRework/Projectiles/EnergySurge";
				goto IL_003b;
			}
		}
		else
		{
			num = 0;
		}
		obj = ((ModProjectile)this).GlowTexture;
		goto IL_003b;
		IL_003b:
		Texture2D texture = ModContent.Request<Texture2D>((string)obj, (AssetRequestMode)2).Value;
		if (num != 0)
		{
			Vector2 startPos = ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1]).Center;
			Vector2 endPos = ((Entity)((ModProjectile)this).Projectile).Center;
			float scale = Vector2.Distance(startPos, endPos);
			scale = ((scale < 96f) ? (scale / 8f) : ((scale < 132f) ? (scale / 16f) : ((!(scale < 240f)) ? (scale / 32f) : (scale / 24f))));
			int arcCount = (int)scale;
			scale = ((ModProjectile)this).Projectile.scale * 0.8f * ((ModProjectile)this).Projectile.Opacity;
			if (((ModProjectile)this).Projectile.timeLeft < 310)
			{
				scale *= (float)(((ModProjectile)this).Projectile.timeLeft - 300) * 0.1f;
			}
			List<Vector2> arcPoints = new List<Vector2>();
			for (int i = 1; i < arcCount; i++)
			{
				arcPoints.Add(Vector2.SmoothStep(startPos, endPos, (float)i / (float)arcCount) + ((i > 1) ? (scale * 15f) : 0f) * Utils.NextVector2Circular(Main.rand, (float)texture.Width, (float)texture.Height) / 5f);
			}
			lightColor = Color.White;
			for (int j = 0; j < arcPoints.Count; j++)
			{
				if (j > 0)
				{
					startPos = arcPoints[j - 1];
				}
				Main.EntitySpriteDraw(texture, startPos - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) / 2f, scale, (SpriteEffects)0, 0f);
			}
			Main.EntitySpriteDraw(texture, endPos - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) / 2f, scale, (SpriteEffects)0, 0f);
			startPos = ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1]).Center;
			for (int k = 0; k < arcPoints.Count; k++)
			{
				if (k > 0)
				{
					startPos = arcPoints[k - 1];
				}
				endPos = ((k >= arcPoints.Count - 1) ? ((Entity)((ModProjectile)this).Projectile).Center : arcPoints[k]);
				Main.EntitySpriteDraw(texture, startPos - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 2 - 1, texture.Width, 1), lightColor, Utils.ToRotation(startPos - endPos) + (float)Math.PI / 2f, new Vector2((float)texture.Width / 2f, 0f), new Vector2(scale, Vector2.Distance(startPos, endPos)), (SpriteEffects)0, 0f);
			}
			texture = ModContent.Request<Texture2D>("ThoriumRework/NPCs/GraniteEnergyStormEffect", (AssetRequestMode)2).Value;
			int textureHeight = texture.Height / Main.projFrames[443];
			Projectile projectile = ((ModProjectile)this).Projectile;
			if (++projectile.frame >= Main.projFrames[443])
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, textureHeight * ((ModProjectile)this).Projectile.frame, texture.Width, textureHeight), Color.White * scale, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)textureHeight) * 0.5f, scale * 0.8f + (float)Math.Sin(((ModProjectile)this).Projectile.rotation * 4f) * 0.2f, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, textureHeight * ((ModProjectile)this).Projectile.frame, texture.Width, textureHeight), Color.White * scale, 0f - ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)textureHeight) * 0.5f, scale * 0.6f - (float)Math.Sin(((ModProjectile)this).Projectile.rotation * 4f) * 0.2f, (SpriteEffects)0, 0f);
			texture = ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2).Value;
		}
		if (((ModProjectile)this).Projectile.localAI[0] > 0f)
		{
			for (int l = 0; l < 3; l++)
			{
				Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitY, (double)((float)Math.PI * 2f * (float)l / 3f + Main.GlobalTimeWrappedHourly * (float)(-((Entity)((ModProjectile)this).Projectile).direction) * ((float)Math.PI / 4f)), default(Vector2)) * 3f - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 0) * (((ModProjectile)this).Projectile.localAI[0] / 30f) * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.localAI[1] + (float)Math.PI / 2f, new Vector2((float)texture.Width) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
			}
		}
		texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.Lerp(lightColor, Color.White, ((ModProjectile)this).Projectile.localAI[0] / 30f) * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}
}

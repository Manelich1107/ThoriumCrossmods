using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class ImpendingDread : ModProjectile
{
	public override string Texture => "ThoriumMod/NPCs/BossThePrimordials/ImpendingDread";

	public override string GlowTexture => "ThoriumRework/Projectiles/OmnicidePunchAttack";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().rag;
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 4;
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 20;
		Sets.TrailingMode[((ModProjectile)this).Type] = 0;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				6,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				11,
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
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.timeLeft = 600;
	}

	public override void AI()
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter >= 16)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		((ModProjectile)this).Projectile.frame = (int)((float)((ModProjectile)this).Projectile.frameCounter / 4f);
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.rotation += (float)((Entity)((ModProjectile)this).Projectile).direction / 15f;
		if (!((((ModProjectile)this).Projectile.ai[1] += 1f) > 120f) && ((ModProjectile)this).Projectile.ai[0] != 0f)
		{
			double rotOff = Utils.ToRotation(((Entity)Main.player[(int)((ModProjectile)this).Projectile.ai[0] - 1]).Center - ((Entity)((ModProjectile)this).Projectile).Center) - Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			if (rotOff > 3.1415927410125732)
			{
				rotOff -= 6.2831854820251465;
			}
			if (rotOff < -3.1415927410125732)
			{
				rotOff += 6.2831854820251465;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, rotOff * 0.008999999612569809, default(Vector2));
		}
	}

	public override void ModifyHitPlayer(Player target, ref HurtModifiers modifiers)
	{
		Mod FargoSouls = default(Mod);
		bool b = default(bool);
		int num;
		if (ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls))
		{
			object obj = FargoSouls.Call(new object[1] { "EternityMode" });
			if (obj is bool)
			{
				b = (bool)obj;
				num = 1;
			}
			else
			{
				num = 0;
			}
		}
		else
		{
			num = 0;
		}
		ModBuff debuff = default(ModBuff);
		if (((uint)num & (b ? 1u : 0u)) != 0 && FargoSouls.TryFind<ModBuff>("MarkedforDeathBuff", ref debuff))
		{
			target.AddBuff(debuff.Type, 180, true, false);
			target.AddBuff(39, 180, true, false);
		}
		else if (Main.getGoodWorld)
		{
			target.AddBuff(39, 180, true, false);
		}
	}

	public override void Kill(int timeLeft)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 1)
		{
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, Utils.NextBool(Main.rand, 3) ? ModContent.ProjectileType<OmniBurst>() : ModContent.ProjectileType<OmniBoom>(), ((ModProjectile)this).Projectile.damage, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		float fade = MathHelper.Min((float)((ModProjectile)this).Projectile.timeLeft, 15f) / 15f;
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Color glowColor = Color.Lerp(new Color(230, 246, 155, 0), new Color(143, 230, 73, 175), (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length) * fade * 0.4f;
			if (k > 0)
			{
				for (int i = 0; i < 2; i++)
				{
					Main.EntitySpriteDraw(texture, Vector2.Lerp(((ModProjectile)this).Projectile.oldPos[k], ((ModProjectile)this).Projectile.oldPos[k - 1], (float)(1 + i) / 3f) + new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) * 0.5f - Main.screenPosition, (Rectangle?)null, glowColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.SmoothStep(1.25f, 0.25f, MathHelper.Lerp((float)k, (float)(k - 1), (float)(1 + i) / 3f) / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
				}
			}
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[k] + new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) * 0.5f - Main.screenPosition, (Rectangle?)null, glowColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.SmoothStep(1.25f, 0.25f, (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
		}
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), Color.White * fade, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type])) / 2f, ((ModProjectile)this).Projectile.scale * fade, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), new Color(100, 100, 100, 0) * fade, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type])) / 2f, ((ModProjectile)this).Projectile.scale * fade, (SpriteEffects)0, 0f);
		return false;
	}
}

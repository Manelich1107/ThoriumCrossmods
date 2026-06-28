using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SOTS;
using SOTSBardHealer.DamageTypes;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace SOTSBardHealer.Projectiles;

public class WaveBlast : ModProjectile
{
	public override string Texture => "SOTS/Projectiles/Celestial/WaveBlast";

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
		}
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 18;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		bool highFidelity = !ModContent.GetInstance<SOTSConfig>().lowFidelityMode;
		if (highFidelity)
		{
			for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
			{
				Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
				float trailMult = (float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length;
				Draw(trailMult, drawPos, ((ModProjectile)this).Projectile.oldRot[k], highFidelity);
			}
		}
		Draw(1f, ((Entity)((ModProjectile)this).Projectile).Center, ((ModProjectile)this).Projectile.rotation);
		if (highFidelity)
		{
			for (int i = 1; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
			{
				Vector2 drawPos2 = Vector2.Lerp(((ModProjectile)this).Projectile.oldPos[i], ((ModProjectile)this).Projectile.oldPos[i - 1], 0.5f) + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
				float trailMult2 = ((float)((ModProjectile)this).Projectile.oldPos.Length - ((float)i + 0.5f)) / (float)((ModProjectile)this).Projectile.oldPos.Length;
				Draw(trailMult2, drawPos2, (((ModProjectile)this).Projectile.oldRot[i] + ((ModProjectile)this).Projectile.oldRot[i - 1]) * 0.5f, !highFidelity);
			}
		}
		return false;
	}

	public void Draw(float alphaMult, Vector2 pos, float rotation, bool outLine = true)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Vector2 origin = default(Vector2);
		((Vector2)(ref origin))._002Ector((float)(texture.Width / 2), (float)(texture.Height / 2));
		Color color = default(Color);
		((Color)(ref color))._002Ector(100, 255, 100, 0);
		if ((int)((ModProjectile)this).Projectile.ai[0] == 1)
		{
			color = new Color(185, 39, 23, 0) * 1.5f;
		}
		int amt = 60;
		if (ModContent.GetInstance<SOTSConfig>().lowFidelityMode)
		{
			amt = 90;
		}
		if (outLine)
		{
			for (int i = 0; i < 360; i += amt)
			{
				Vector2 circular = Utils.RotatedBy(new Vector2(Utils.NextFloat(Main.rand, 3.5f, 5f), 0f), (double)MathHelper.ToRadians((float)i), default(Vector2));
				Main.spriteBatch.Draw(texture, pos + circular - Main.screenPosition, (Rectangle?)null, color * ((255f - (float)((ModProjectile)this).Projectile.alpha) / 255f) * alphaMult, rotation, origin, ((ModProjectile)this).Projectile.scale * alphaMult, (SpriteEffects)0, 0f);
			}
		}
		((Color)(ref color))._002Ector(50, 122, 50);
		if ((int)((ModProjectile)this).Projectile.ai[0] == 1)
		{
			((Color)(ref color))._002Ector(122, 50, 50);
		}
		Main.spriteBatch.Draw(texture, pos - Main.screenPosition, (Rectangle?)null, color * ((255f - (float)((ModProjectile)this).Projectile.alpha) / 255f) * alphaMult, rotation, origin, ((ModProjectile)this).Projectile.scale * alphaMult, (SpriteEffects)0, 0f);
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.timeLeft = 240;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 40;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.alpha = 0;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ModContent.GetInstance<VoidRadiant>();
	}

	public override void AI()
	{
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		float maxRange = 600f;
		int who = -1;
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			Enumerator<Player> enumerator = Main.ActivePlayers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Player player = enumerator.Current;
				if (((Entity)player).whoAmI != ((ModProjectile)this).Projectile.owner && player.team == Main.player[((ModProjectile)this).Projectile.owner].team && ((Entity)player).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
				{
					maxRange = ((Entity)player).Distance(((Entity)((ModProjectile)this).Projectile).Center);
					who = ((Entity)player).whoAmI;
				}
			}
			if (who >= 0)
			{
				Rectangle hitbox = ((Entity)Main.player[who]).Hitbox;
				if (((Rectangle)(ref hitbox)).Intersects(((Entity)((ModProjectile)this).Projectile).Hitbox) && HealerHelper.HealPlayer(Main.player[((ModProjectile)this).Projectile.owner], Main.player[who], 4, 180, healEffects: false))
				{
					((ModProjectile)this).Projectile.Kill();
					return;
				}
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), Vector2.Normalize(((Entity)Main.player[who]).Center - ((Entity)((ModProjectile)this).Projectile).Center), 0.2f)) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			}
			Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, (float)(255 - ((ModProjectile)this).Projectile.alpha) * 0.9f / 255f, (float)(255 - ((ModProjectile)this).Projectile.alpha) * 0.2f / 255f, (float)(255 - ((ModProjectile)this).Projectile.alpha) * 0.1f / 255f);
		}
		else
		{
			Enumerator<NPC> enumerator2 = Main.ActiveNPCs.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				NPC npc = enumerator2.Current;
				if (npc.CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && ((Entity)npc).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
				{
					maxRange = ((Entity)npc).Distance(((Entity)((ModProjectile)this).Projectile).Center);
					who = ((Entity)npc).whoAmI;
				}
			}
			if (who >= 0)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), Vector2.Normalize(((Entity)Main.npc[who]).Center - ((Entity)((ModProjectile)this).Projectile).Center), 0.2f)) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			}
			Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, (float)(255 - ((ModProjectile)this).Projectile.alpha) * 0.1f / 255f, (float)(255 - ((ModProjectile)this).Projectile.alpha) * 0.9f / 255f, (float)(255 - ((ModProjectile)this).Projectile.alpha) * 0.3f / 255f);
		}
		((ModProjectile)this).Projectile.rotation = (float)Math.Atan2(((Entity)((ModProjectile)this).Projectile).velocity.Y, ((Entity)((ModProjectile)this).Projectile).velocity.X);
	}
}

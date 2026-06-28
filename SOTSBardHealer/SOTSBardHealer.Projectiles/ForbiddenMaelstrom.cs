using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SOTS;
using SOTS.Dusts;
using SOTS.NPCs.Boss.Curse;
using SOTSBardHealer.DamageTypes;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SOTSBardHealer.Projectiles;

public class ForbiddenMaelstrom : ModProjectile
{
	public override string Texture => "SOTSBardHealer/Items/ForbiddenMaelstrom";

	public override string GlowTexture => "Terraria/Images/Projectile_657";

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				9,
				((ModProjectile)this).Type
			});
		}
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 48;
		((Entity)((ModProjectile)this).Projectile).height = 48;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ModContent.GetInstance<VoidThrowing>();
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 60;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected O, but got Unknown
		for (int i = 0; i < Main.rand.Next(3, 7); i++)
		{
			Dust obj = Main.dust[Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position - new Vector2(5f), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ModContent.DustType<CopyDust4>(), 0f, 0f, 0, default(Color), 1f)];
			obj.velocity += 0.15f * ((Entity)((ModProjectile)this).Projectile).velocity;
			obj.noGravity = true;
			obj.color = new Color(150, 100, 200, 0);
			obj.fadeIn = 0.1f;
			obj.scale *= 2.5f;
			obj.alpha = 40;
		}
		if (Main.netMode != 2 && ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).active)
		{
			for (int j = 0; j < 24; j++)
			{
				SOTSPlayer.ModPlayer(Main.player[((ModProjectile)this).Projectile.owner]).foamParticleList1.Add(new CurseFoam(((Entity)((ModProjectile)this).Projectile).Center, Utils.RotatedBy(new Vector2(0f, 0f - Utils.NextFloat(Main.rand, 0.75f, 2f)), (double)MathHelper.ToRadians(Utils.NextFloat(Main.rand, 360f)), default(Vector2)) + ((Entity)((ModProjectile)this).Projectile).velocity * 0.5f, 0.85f, true));
			}
		}
		SoundEngine.PlaySound(ref SoundID.NPCDeath39, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
	}

	public override void AI()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Expected O, but got Unknown
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Expected O, but got Unknown
		if (!((ModProjectile)this).Projectile.tileCollide)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			int tileCollide;
			if (Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height))
			{
				Rectangle hitbox = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Hitbox;
				tileCollide = ((!((Rectangle)(ref hitbox)).Intersects(((Entity)((ModProjectile)this).Projectile).Hitbox)) ? 1 : 0);
			}
			else
			{
				tileCollide = 1;
			}
			projectile.tileCollide = (byte)tileCollide != 0;
		}
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.rotation += (float)((Entity)((ModProjectile)this).Projectile).direction * 0.2f;
		if (((ModProjectile)this).Projectile.timeLeft < 5)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.alpha += 51;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.alpha -= 51;
		}
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[1] - 1];
			if (!((Entity)npc).active)
			{
				((ModProjectile)this).Projectile.ai[1] = 0f;
			}
			else if (((Entity)npc).position != ((Entity)npc).oldPosition)
			{
				Projectile projectile5 = ((ModProjectile)this).Projectile;
				((Entity)projectile5).position = ((Entity)projectile5).position + (((Entity)npc).position - ((Entity)npc).oldPosition) * 0.5f;
			}
			((ModProjectile)this).Projectile.ai[0] -= 1f;
		}
		else if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			((ModProjectile)this).Projectile.ai[1] = 0f;
		}
		if (Main.netMode != 2 && ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).active)
		{
			for (int j = 0; j < ((((ModProjectile)this).Projectile.ai[0] > 0f) ? 15 : 5); j++)
			{
				if (((ModProjectile)this).Projectile.ai[0] > 0f)
				{
					Vector2 toCenter = Utils.RotatedBy(new Vector2(0f, 0f - Utils.NextFloat(Main.rand, 32f, 108f)), (double)MathHelper.ToRadians(Utils.NextFloat(Main.rand, 360f)), default(Vector2)) * (float)Math.Sin((float)Math.PI * ((ModProjectile)this).Projectile.ai[0] / 60f);
					SOTSPlayer.ModPlayer(Main.player[((ModProjectile)this).Projectile.owner]).foamParticleList1.Add(new CurseFoam(((Entity)((ModProjectile)this).Projectile).Center - toCenter, toCenter * 0.1f, 0.65f, true));
				}
				else
				{
					SOTSPlayer.ModPlayer(Main.player[((ModProjectile)this).Projectile.owner]).foamParticleList1.Add(new CurseFoam(((Entity)((ModProjectile)this).Projectile).Center, Utils.RotatedBy(new Vector2(0f, 0f - Utils.NextFloat(Main.rand, 0.75f, 2f)), (double)MathHelper.ToRadians(Utils.NextFloat(Main.rand, 360f)), default(Vector2)) + ((((ModProjectile)this).Projectile.ai[0] <= 0f) ? (((Entity)((ModProjectile)this).Projectile).velocity * 0.5f) : Vector2.Zero), 0.85f, true));
				}
			}
		}
		if (!Utils.NextBool(Main.rand))
		{
			Dust obj = Main.dust[Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position - new Vector2(5f), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ModContent.DustType<CopyDust4>(), 0f, 0f, 0, default(Color), 1f)];
			obj.velocity *= 0.7f;
			obj.noGravity = true;
			obj.color = new Color(150, 100, 200, 0);
			obj.fadeIn = 0.1f;
			obj.scale = 1.5f;
			obj.alpha = 40;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int i = 1; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, new Color(150, 100, 200, 55) * ((ModProjectile)this).Projectile.Opacity * (float)(((ModProjectile)this).Projectile.oldPos.Length - i) * 0.2f, ((ModProjectile)this).Projectile.oldRot[i], Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == -1), 0f);
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == -1), 0f);
		if (((ModProjectile)this).Projectile.ai[0] <= 0f)
		{
			return false;
		}
		float fade = (float)Math.Sin((float)Math.PI * ((ModProjectile)this).Projectile.ai[0] / 60f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		for (int j = 1; j <= 3; j++)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(150, 100, 200, 255) * (((ModProjectile)this).Projectile.Opacity / (float)j) * fade, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * (fade + 1.5f) * (float)j * 0.5f, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == 1), 0f);
		}
		return false;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.ai[1] = ((Entity)target).whoAmI + 1;
		}
		((ModProjectile)this).Projectile.ai[0] = 60f;
		NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			behindProjectiles.Add(index);
		}
		else
		{
			overPlayers.Add(index);
		}
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (!(((ModProjectile)this).Projectile.ai[0] <= 0f))
		{
			float size = 160f * (float)Math.Sin((float)Math.PI * ((ModProjectile)this).Projectile.ai[0] / 60f);
			hitbox = new Rectangle((int)(((Entity)((ModProjectile)this).Projectile).Center.X - size), (int)(((Entity)((ModProjectile)this).Projectile).Center.Y - size), (int)(size * 2f), (int)(size * 2f));
		}
	}

	public override bool? CanHitNPC(NPC target)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (!(((ModProjectile)this).Projectile.ai[0] <= 0f) && !(((Entity)target).Distance(((Entity)((ModProjectile)this).Projectile).Center) < 160f * (float)Math.Sin((float)Math.PI * ((ModProjectile)this).Projectile.ai[0] / 60f)))
		{
			return false;
		}
		return null;
	}

	public override bool ShouldUpdatePosition()
	{
		return ((ModProjectile)this).Projectile.ai[0] <= 0f;
	}
}

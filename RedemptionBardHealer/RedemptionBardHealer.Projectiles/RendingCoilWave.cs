using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals.Players;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace RedemptionBardHealer.Projectiles;

public class RendingCoilWave : ModProjectile
{
	public override string Texture => "Redemption/Textures/SlashTexture";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 230;
		((Entity)((ModProjectile)this).Projectile).height = 250;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = ModLoader.GetMod("ThoriumMod").Find<DamageClass>("HealerDamage");
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 60;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		Color val = new Color(0, 160, 170);
		Lighting.AddLight(center, ((Color)(ref val)).ToVector3());
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			((ModProjectile)this).Projectile.scale = ((ModProjectile)this).Projectile.ai[0];
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).Size = ((Entity)projectile).Size * ((ModProjectile)this).Projectile.ai[0];
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			((Entity)projectile2).position = ((Entity)projectile2).position - (((Entity)((ModProjectile)this).Projectile).Size - new Vector2(230f, 250f)) * 0.5f;
			((ModProjectile)this).Projectile.ai[0] = 0f;
			SoundEngine.PlaySound(ref SoundID.Item60, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		}
		if (((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() > 1f)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			((Entity)projectile3).velocity = ((Entity)projectile3).velocity - Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 0.4f;
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner || player.GetModPlayer<EnergyPlayer>().statEnergy <= player.GetModPlayer<EnergyPlayer>().energyMax / 2 || target.type == 488)
		{
			return;
		}
		int who = -1;
		float maxRange = 640f;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			if (Main.npc[i].CanBeChasedBy((object)this, false) && ((Entity)Main.npc[i]).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange && Main.npc[i].aiStyle != 37 && Main.npc[i].type != 488)
			{
				maxRange = ((Entity)Main.npc[i]).Distance(((Entity)((ModProjectile)this).Projectile).Center);
				who = i;
			}
		}
		if (who < 0)
		{
			return;
		}
		int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<RendingJolt>(), ((ModProjectile)this).Projectile.damage, 0f, ((Entity)player).whoAmI, (float)(((Entity)target).whoAmI + 1), (float)(who + 1), 0f);
		NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		int who2 = -1;
		maxRange = 640f;
		for (int j = 0; j < Main.maxNPCs; j++)
		{
			if (j != who && Main.npc[j].CanBeChasedBy((object)this, false) && ((Entity)Main.npc[j]).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange && Main.npc[j].aiStyle != 37 && Main.npc[j].type != 488)
			{
				maxRange = ((Entity)Main.npc[j]).Distance(((Entity)((ModProjectile)this).Projectile).Center);
				who2 = j;
			}
		}
		if (who2 < 0)
		{
			return;
		}
		p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<RendingJolt>(), ((ModProjectile)this).Projectile.damage, 0f, ((Entity)player).whoAmI, (float)(((Entity)target).whoAmI + 1), (float)(who2 + 1), 0f);
		NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		int who3 = -1;
		maxRange = 640f;
		for (int k = 0; k < Main.maxNPCs; k++)
		{
			if (k != who2 && k != who && Main.npc[k].CanBeChasedBy((object)this, false) && ((Entity)Main.npc[k]).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange && Main.npc[k].aiStyle != 37 && Main.npc[k].type != 488)
			{
				maxRange = ((Entity)Main.npc[k]).Distance(((Entity)((ModProjectile)this).Projectile).Center);
				who3 = k;
			}
		}
		if (who3 >= 0)
		{
			p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<RendingJolt>(), ((ModProjectile)this).Projectile.damage, 0f, ((Entity)player).whoAmI, (float)(((Entity)target).whoAmI + 1), (float)(who3 + 1), 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		Vector2 actualSize = ((Entity)((ModProjectile)this).Projectile).Size * 0.4f;
		return Vector2.Distance(Utils.Center(targetHitbox), Utils.Center(projHitbox) - Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * actualSize.X * 0.5f) <= actualSize.X && Vector2.Distance(Utils.Center(targetHitbox), Utils.Center(projHitbox) - Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * (actualSize.Y * 0.5f + 34f * ((ModProjectile)this).Projectile.scale)) > actualSize.Y;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		((Color)(ref lightColor)).R = 0;
		if ((float)(int)((Color)(ref lightColor)).G > MathHelper.Lerp(242f, 160f, (float)((ModProjectile)this).Projectile.timeLeft / 60f))
		{
			((Color)(ref lightColor)).G = (byte)(int)MathHelper.Lerp(242f, 160f, (float)((ModProjectile)this).Projectile.timeLeft / 60f);
		}
		if (((Color)(ref lightColor)).B > 170)
		{
			((Color)(ref lightColor)).B = 170;
		}
		((Color)(ref lightColor)).A = 0;
		lightColor *= 0.7f;
		for (int i = 0; i < 2; i++)
		{
			lightColor *= (float)((ModProjectile)this).Projectile.timeLeft / 60f;
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * 0.8f, Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f, new Vector2((float)texture.Width, 0f) * 0.5f, ((ModProjectile)this).Projectile.scale * new Vector2(1f, ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() * 0.05f + 1f) * ((i > 0) ? 0.7f : 0.8f), (SpriteEffects)1, 0f);
		}
		lightColor = Color.Lerp(new Color(0, 242, 170, 0), new Color(0, 160, 170, 0), (float)((ModProjectile)this).Projectile.timeLeft / 60f) * 0.7f;
		for (int j = 0; j < 2; j++)
		{
			lightColor *= (float)((ModProjectile)this).Projectile.timeLeft / 60f;
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * 0.8f, Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f, new Vector2((float)texture.Width, 0f) * 0.5f, ((ModProjectile)this).Projectile.scale * new Vector2(1f, ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() * 0.05f + 1f) * ((j > 0) ? 0.7f : 0.8f), (SpriteEffects)1, 0f);
		}
		return false;
	}
}

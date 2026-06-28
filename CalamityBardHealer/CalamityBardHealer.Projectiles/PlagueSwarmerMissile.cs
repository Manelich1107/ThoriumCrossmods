using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace CalamityBardHealer.Projectiles;

public class PlagueSwarmerMissile : BardProjectile
{
	public override string GlowTexture => "Terraria/Images/Extra_98";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)5;

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				11,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 40;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.extraUpdates = 2;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.ArmorPenetration = 20;
	}

	public override void AI()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		if (((ModProjectile)this).Projectile.ai[2] <= 0f)
		{
			if (((ModProjectile)this).Projectile.ai[0] > 0f && ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1]).Center) > 16f && ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1]).active)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), Vector2.Normalize(((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1]).Center - ((Entity)((ModProjectile)this).Projectile).Center), MathHelper.Min((((ModProjectile)this).Projectile.ai[1] += 1f) / 120f, 1f))) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			}
			else
			{
				((ModProjectile)this).Projectile.ai[1] = 0f;
			}
			((ModProjectile)this).Projectile.tileCollide = ((ModProjectile)this).Projectile.ai[1] == 0f;
			return;
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && ((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			float maxRange = 160f;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				if (Main.npc[i].CanBeChasedBy((object)this, false) && Collision.CanHitLine(Main.MouseWorld, 0, 0, ((Entity)Main.npc[i]).Center, 0, 0) && ((Entity)Main.npc[i]).Distance(Main.MouseWorld) < maxRange)
				{
					maxRange = ((Entity)Main.npc[i]).Distance(Main.MouseWorld);
					((ModProjectile)this).Projectile.ai[0] = i + 1;
				}
			}
			if (((ModProjectile)this).Projectile.ai[0] > 0f && ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1]).active)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				return;
			}
			if (((Entity)((ModProjectile)this).Projectile).Distance(Main.MouseWorld) < 16f)
			{
				((ModProjectile)this).Projectile.ai[0] = 0f;
				((ModProjectile)this).Projectile.ai[1] = 0f;
				((ModProjectile)this).Projectile.ai[2] = 0f;
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				return;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center), Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (((ModProjectile)this).Projectile.ai[2] -= 1f) / 60f)) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
		else if (((ModProjectile)this).Projectile.ai[0] > 0f && ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1]).active)
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1]).Center - ((Entity)((ModProjectile)this).Projectile).Center), Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (((ModProjectile)this).Projectile.ai[2] -= 1f) / 60f)) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
		}
		if (((ModProjectile)this).Projectile.ai[2] <= 0f)
		{
			((ModProjectile)this).Projectile.ai[0] = 0f;
		}
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)((float)Main.rand.Next(-10, 11) * 0.0157f), default(Vector2));
		((ModProjectile)this).Projectile.ai[0] = ((Entity)target).whoAmI + 1;
		((ModProjectile)this).Projectile.ai[1] = 0f;
		((ModProjectile)this).Projectile.ai[2] = 0f;
		NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			target.AddBuff(calamity.Find<ModBuff>("Plague").Type, 120, false);
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		for (int j = 0; j < 15; j++)
		{
			int d = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 89, 0f, 0f, 100, default(Color), 1.7f);
			Main.dust[d].noGravity = true;
			Dust obj = Main.dust[d];
			obj.velocity *= 5f;
			d = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 89, 0f, 0f, 100, default(Color), 1f);
			Dust obj2 = Main.dust[d];
			obj2.velocity *= 2f;
		}
		SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Texture2D glowTexture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(glowTexture, ((Entity)((ModProjectile)this).Projectile).Center - Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * (float)texture.Width * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, glowTexture.Height / 2, glowTexture.Width, glowTexture.Height / 2), new Color(231, 220, 90, 0), ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f, new Vector2((float)(glowTexture.Width / 2), 0f), new Vector2(0.8f, 1.2f - Utils.RotatedBy(Vector2.UnitY, (double)(((float)((Entity)((ModProjectile)this).Projectile).whoAmI + Main.GlobalTimeWrappedHourly) * ((float)Math.PI * 2f)), default(Vector2)).X * 0.1f) * ((ModProjectile)this).Projectile.scale * 0.6f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(glowTexture, ((Entity)((ModProjectile)this).Projectile).Center - Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * (float)texture.Width * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, glowTexture.Height / 2, glowTexture.Width, glowTexture.Height / 2), new Color(79, 100, 95, 0), ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f, new Vector2((float)(glowTexture.Width / 2), 0f), new Vector2(0.8f, 1.2f + Utils.RotatedBy(Vector2.UnitY, (double)(((float)((Entity)((ModProjectile)this).Projectile).whoAmI + Main.GlobalTimeWrappedHourly) * ((float)Math.PI * 2f)), default(Vector2)).Y * 0.1f) * ((ModProjectile)this).Projectile.scale * 0.4f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}
}

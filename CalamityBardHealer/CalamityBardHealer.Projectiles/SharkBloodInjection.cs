using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Projectiles;

public class SharkBloodInjection : ModProjectile
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("InfernumMode");
	}

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				3,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				5,
				((ModProjectile)this).Projectile.type
			});
		}
		Main.projFrames[((ModProjectile)this).Type] = 6;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 38;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 10;
		((ModProjectile)this).Projectile.ArmorPenetration = 30;
	}

	public override void AI()
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[1] >= 30f)
		{
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && ((ModProjectile)this).Projectile.ai[2] != 0f)
			{
				((ModProjectile)this).Projectile.ai[2] = 0f;
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 12f;
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			((ModProjectile)this).Projectile.frame = 5;
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += ((Entity)((ModProjectile)this).Projectile).velocity.X / 15f;
		}
		else
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		}
		if (((ModProjectile)this).Projectile.ai[2] == 0f)
		{
			if (!((((ModProjectile)this).Projectile.ai[0] += 1f) > 30f))
			{
				return;
			}
			for (int i = 0; i < 255; i++)
			{
				Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
				if (((Rectangle)(ref hitbox)).Intersects(((Entity)Main.player[i]).Hitbox) && ((Entity)Main.player[i]).active && !Main.player[i].dead && Main.player[i].statLife < Main.player[i].statLifeMax2 && Main.player[i].team == Main.player[((ModProjectile)this).Projectile.owner].team && HealerHelper.HealPlayer(Main.player[((ModProjectile)this).Projectile.owner], Main.player[i], 16, 420) && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					((ModProjectile)this).Projectile.ai[2] = -i - 1;
					((Entity)((ModProjectile)this).Projectile).Center = ((Entity)Main.player[i]).Center;
					((Entity)((ModProjectile)this).Projectile).velocity = ((Entity)((ModProjectile)this).Projectile).Center - ((Entity)Main.player[i]).Center;
					NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
			}
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.22f;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.98f;
		}
		else
		{
			((ModProjectile)this).Projectile.extraUpdates = 0;
			Vector2 attachTo = ((((ModProjectile)this).Projectile.ai[2] > 0f) ? ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[2] - 1]).Center : ((Entity)Main.player[(int)(0f - (((ModProjectile)this).Projectile.ai[2] - 1f))]).Center);
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(attachTo - ((Entity)((ModProjectile)this).Projectile).Center);
			((Entity)((ModProjectile)this).Projectile).Center = attachTo;
			((ModProjectile)this).Projectile.timeLeft = 300;
			if (((ModProjectile)this).Projectile.ai[1] == 0f)
			{
				SoundEngine.PlaySound(ref SoundID.Item17, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			}
			((ModProjectile)this).Projectile.frame = (int)((((ModProjectile)this).Projectile.ai[1] += 1f) / 5f);
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			target.AddBuff(calamity.Find<ModBuff>(Utils.NextBool(Main.rand) ? "CrushDepth" : "ArmorCrunch").Type, 300, false);
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && ((ModProjectile)this).Projectile.ai[2] == 0f && !(((ModProjectile)this).Projectile.ai[1] >= 30f))
		{
			((ModProjectile)this).Projectile.ai[2] = ((Entity)target).whoAmI + 1;
			((Entity)((ModProjectile)this).Projectile).velocity = ((Entity)((ModProjectile)this).Projectile).Center - ((Entity)target).Center;
			if (Utils.HasNaNs(((Entity)((ModProjectile)this).Projectile).velocity))
			{
				((Entity)((ModProjectile)this).Projectile).velocity = ((Entity)((ModProjectile)this).Projectile).oldVelocity;
			}
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)target).Center;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Main.rand.Next(7, 11); i++)
		{
			Dust dust = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 278, (Vector2?)Utils.NextVector2Circular(Main.rand, 8f, 8f), 0, Color.Aquamarine, ((ModProjectile)this).Projectile.scale);
			dust.position += Vector2.Normalize(dust.velocity) * Utils.NextVector2Circular(Main.rand, (float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) * 0.5f;
			dust.noGravity = true;
			dust.scale = Utils.NextFloat(Main.rand, 0.6f, 0.9f) * ((ModProjectile)this).Projectile.scale;
		}
		SoundEngine.PlaySound(ref SoundID.Shatter, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Type]), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Type])) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection < 0) ? 2 : 0), 0f);
		if (((ModProjectile)this).Projectile.frame >= 5)
		{
			return false;
		}
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Type]), new Color(250, 250, 250, 0), ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Type])) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection < 0) ? 2 : 0), 0f);
		return false;
	}

	public override bool? CanDamage()
	{
		if (!(((ModProjectile)this).Projectile.ai[1] >= 30f))
		{
			return null;
		}
		return false;
	}
}

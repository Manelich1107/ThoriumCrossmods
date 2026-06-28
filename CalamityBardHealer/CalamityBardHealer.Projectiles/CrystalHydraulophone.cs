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

public class CrystalHydraulophone : BardProjectile
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				1,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				3,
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
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		Main.dust[Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 187, 0f, 0f, 0, Color.White, 1f)].noGravity = true;
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && ((ModProjectile)this).Projectile.ai[0] == 0f)
			{
				float maxRange = 64f;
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
					return;
				}
				if (((Entity)((ModProjectile)this).Projectile).Distance(Main.MouseWorld) < 16f)
				{
					((ModProjectile)this).Projectile.ai[0] = 0f;
					((ModProjectile)this).Projectile.ai[1] = 0f;
					return;
				}
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center), Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (((ModProjectile)this).Projectile.ai[1] -= 1f) / 120f + 0.75f)) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			else if (((ModProjectile)this).Projectile.ai[0] > 0f && ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1]).active)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1]).Center - ((Entity)((ModProjectile)this).Projectile).Center), Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (((ModProjectile)this).Projectile.ai[1] -= 1f) / 120f + 0.75f)) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			}
		}
		if (((ModProjectile)this).Projectile.ai[1] <= 0f)
		{
			((ModProjectile)this).Projectile.ai[0] = 0f;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		for (int j = 0; j < 15; j++)
		{
			int d = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 187, ((Entity)((ModProjectile)this).Projectile).oldVelocity.X, ((Entity)((ModProjectile)this).Projectile).oldVelocity.Y, 0, Color.White, 1.7f);
			Main.dust[d].noGravity = true;
			Dust obj = Main.dust[d];
			obj.velocity *= 5f;
			d = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 187, ((Entity)((ModProjectile)this).Projectile).oldVelocity.X, ((Entity)((ModProjectile)this).Projectile).oldVelocity.Y, 0, Color.White, 1f);
			Dust obj2 = Main.dust[d];
			obj2.velocity *= 2f;
		}
		SoundEngine.PlaySound(ref SoundID.Item20, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		if ((((ModProjectile)this).Projectile.ai[2] += 1f) < (float)(1 + Main.player[((ModProjectile)this).Projectile.owner].GetModPlayer<ThoriumPlayer>().bardBounceBonus))
		{
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				((ModProjectile)this).Projectile.ai[1] = 30f;
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X != oldVelocity.X)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = 0f - oldVelocity.X;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y != oldVelocity.Y)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f - oldVelocity.Y;
			}
			return false;
		}
		return true;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}
}

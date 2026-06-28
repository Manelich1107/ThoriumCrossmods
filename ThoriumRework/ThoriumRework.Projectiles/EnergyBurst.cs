using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class EnergyBurst : ModProjectile
{
	public override string Texture => "ThoriumMod/Projectiles/EnergyExplosion";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().ges;
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 8;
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
		((Entity)((ModProjectile)this).Projectile).width = 64;
		((Entity)((ModProjectile)this).Projectile).height = 64;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 30;
	}

	public override void AI()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter > 1)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			if (++projectile2.frame >= 8)
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if ((((ModProjectile)this).Projectile.localAI[0] += 1f) == 1f)
		{
			SoundEngine.PlaySound(ref SoundID.NPCDeath37, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
	}

	public override void ModifyHitPlayer(Player target, ref HurtModifiers modifiers)
	{
		Mod FargoSouls = default(Mod);
		if (ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls))
		{
			object obj = FargoSouls.Call(new object[1] { "EternityMode" });
			ModBuff debuff = default(ModBuff);
			if ((!(obj is bool) || (bool)obj) && FargoSouls.TryFind<ModBuff>("SmiteBuff", ref debuff))
			{
				target.AddBuff(debuff.Type, 120, true, false);
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Type]), Color.White * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Type])) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}

	public override bool CanHitPlayer(Player target)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return ((Entity)((ModProjectile)this).Projectile).Distance(target.MountedCenter) <= (float)(((Entity)((ModProjectile)this).Projectile).width + ((Entity)((ModProjectile)this).Projectile).height) * 0.25f;
	}
}

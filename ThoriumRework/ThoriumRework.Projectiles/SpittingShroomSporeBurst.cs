using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumRework.Projectiles;

public class SpittingShroomSporeBurst : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetStaticDefaults()
	{
		Sets.MinionShot[((ModProjectile)this).Type] = true;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				11,
				((ModProjectile)this).Type
			});
		}
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(590);
		((ModProjectile)this).Projectile.timeLeft = 0;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hide = true;
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 128);
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item62, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		for (int num251 = 0; num251 < 30; num251++)
		{
			int num252 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 165, 0f, 0f, 50, default(Color), 1.5f);
			Dust obj = Main.dust[num252];
			obj.velocity = (obj.position - ((Entity)((ModProjectile)this).Projectile).Center) * 0.01f;
			Main.dust[num252].noGravity = true;
		}
		for (int i = 0; i < 10; i++)
		{
			int num253 = Gore.NewGore(((Entity)((ModProjectile)this).Projectile).GetSource_Death((string)null), ((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 32f, 32f), Vector2.Zero, 375 + Main.rand.Next(2), 0.6f + Utils.NextFloat(Main.rand) * 0.4f);
			Main.gore[num253].velocity = (Main.gore[num253].position + new Vector2(Main.gore[num253].Width, Main.gore[num253].Height) / 2f - ((Entity)((ModProjectile)this).Projectile).Center) * 0.05f;
		}
		((ModProjectile)this).Projectile.Damage();
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<FungalGrowth>(), 180, false);
	}
}

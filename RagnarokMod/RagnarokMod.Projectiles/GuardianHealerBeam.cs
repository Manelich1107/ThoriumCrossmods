using CalamityMod.Dusts;
using Microsoft.Xna.Framework;
using RagnarokMod.Buffs;
using RagnarokMod.Utils;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace RagnarokMod.Projectiles;

public class GuardianHealerBeam : ModProjectile
{
	public override string Texture => "RagnarokMod/Projectiles/NoProj";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 6;
		((Entity)((ModProjectile)this).Projectile).height = 6;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.extraUpdates = 100;
	}

	public override void AI()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 1f;
			SoundEngine.PlaySound(ref SoundID.Item24, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		for (int num452 = 0; num452 < 4; num452++)
		{
			Vector2 vector36 = ((Entity)((ModProjectile)this).Projectile).position;
			vector36 -= ((Entity)((ModProjectile)this).Projectile).velocity * ((float)num452 * 0.25f);
			int num453 = Dust.NewDust(vector36, 1, 1, 74, 0f, 0f, 0, default(Color), 1f);
			Main.dust[num453].position = vector36;
			Main.dust[num453].noGravity = true;
			Dust obj = Main.dust[num453];
			obj.velocity *= 0.4f;
		}
		for (int i = 0; i < 4; i++)
		{
			Vector2 vector37 = ((Entity)((ModProjectile)this).Projectile).position;
			vector37 -= ((Entity)((ModProjectile)this).Projectile).velocity * ((float)i * 0.25f);
			int num456 = Dust.NewDust(vector37, 1, 1, ModContent.DustType<HolyFireDust>(), 0f, 0f, 0, default(Color), 0.5f);
			Main.dust[num456].position = vector37;
			Main.dust[num456].noGravity = true;
			Dust obj2 = Main.dust[num456];
			obj2.velocity *= 0.4f;
		}
		((ModProjectile)this).Projectile.ThoriumHeal(5, 30f, onHealEffects: true, bonusHealing: true, delegate
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		});
		for (int i2 = 0; i2 < 255; i2++)
		{
			Player bufftarget = Main.player[i2];
			int buff = ModContent.BuffType<GuardianHealerBeamBuff>();
			if (((Entity)bufftarget).active && !bufftarget.dead && bufftarget != player && !bufftarget.HasBuff(buff) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)bufftarget).Center) < 1600f)
			{
				bufftarget.AddBuff(buff, 1200, true, false);
			}
		}
	}
}

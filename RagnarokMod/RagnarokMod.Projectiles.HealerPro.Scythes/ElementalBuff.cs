using Microsoft.Xna.Framework;
using RagnarokMod.Buffs;
using RagnarokMod.Utils;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class ElementalBuff : ModProjectile, ILocalizedModType, IModType
{
	public override string Texture => "RagnarokMod/Projectiles/NoProj";

	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 4;
		((Entity)((ModProjectile)this).Projectile).height = 4;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 40;
	}

	public override void AI()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		float radius = 3200f;
		Player myPlayer = Main.player[((ModProjectile)this).Projectile.owner];
		RagnarokModPlayer ragnarokPlayer = myPlayer.GetRagnarokModPlayer();
		int elementIndex = ragnarokPlayer.elementalReaperIndex;
		for (int i = 0; i < 255; i++)
		{
			Player player = Main.player[i];
			if (((Entity)player).active && !player.dead && (player.team == Main.player[((ModProjectile)this).Projectile.owner].team || Main.player[((ModProjectile)this).Projectile.owner].team == 0) && Vector2.Distance(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)player).Center) <= radius)
			{
				switch (elementIndex)
				{
				case 0:
					ApplyBuffWithParticles(player, ModContent.BuffType<ScytheSandBuff>(), 900, 32, Color.White);
					ragnarokPlayer.elementalReaperIndex++;
					break;
				case 1:
					ApplyBuffWithParticles(player, ModContent.BuffType<ScytheWaterBuff>(), 900, 33, Color.White);
					ragnarokPlayer.elementalReaperIndex++;
					break;
				case 2:
					ApplyBuffWithParticles(player, ModContent.BuffType<ScytheAirBuff>(), 900, 16, Color.White);
					ragnarokPlayer.elementalReaperIndex++;
					break;
				case 3:
					ApplyBuffWithParticles(player, ModContent.BuffType<ScytheEarthBuff>(), 900, 0, Color.White);
					ragnarokPlayer.elementalReaperIndex++;
					break;
				case 4:
					ApplyBuffWithParticles(player, ModContent.BuffType<ScytheBrimstoneBuff>(), 900, 60, Color.White);
					ragnarokPlayer.elementalReaperIndex++;
					break;
				case 5:
					ApplyBuffWithParticles(player, ModContent.BuffType<ScytheOasisBuff>(), 900, 2, Color.LimeGreen);
					ragnarokPlayer.elementalReaperIndex = 0;
					break;
				}
			}
		}
		((ModProjectile)this).Projectile.Kill();
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item4, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
	}

	private void ApplyBuffWithParticles(Player player, int buffID, int buffDuration, int dustType, Color color)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		player.AddBuff(buffID, buffDuration, true, false);
		for (int j = 0; j < 20; j++)
		{
			Dust dust = Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, dustType, 0f, 0f, 100, color, 1.5f);
			dust.velocity = Utils.NextVector2Circular(Main.rand, 3f, 3f);
			dust.noGravity = true;
		}
	}
}

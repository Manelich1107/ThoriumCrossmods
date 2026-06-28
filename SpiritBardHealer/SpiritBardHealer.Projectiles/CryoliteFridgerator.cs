using Microsoft.Xna.Framework;
using SpiritMod.Dusts;
using SpiritMod.Particles;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SpiritBardHealer.Projectiles;

public class CryoliteFridgerator : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 40;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 40;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Expected O, but got Unknown
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Expected O, but got Unknown
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Expected O, but got Unknown
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Expected O, but got Unknown
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Expected O, but got Unknown
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			((ModProjectile)this).Projectile.ai[0] -= 1f;
		}
		else
		{
			Enumerator<Player> enumerator = Main.ActivePlayers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Player player = enumerator.Current;
				if (((Entity)player).whoAmI != ((ModProjectile)this).Projectile.owner && player.statLife < player.statLifeMax2 && player.team == Main.player[((ModProjectile)this).Projectile.owner].team)
				{
					Rectangle hitbox = ((Entity)player).Hitbox;
					if (((Rectangle)(ref hitbox)).Intersects(((Entity)((ModProjectile)this).Projectile).Hitbox) && HealerHelper.HealPlayer(Main.player[((ModProjectile)this).Projectile.owner], player, 2, 120) && ((ModProjectile)this).Projectile.owner == Main.myPlayer)
					{
						((ModProjectile)this).Projectile.ai[0] = 10f;
						NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
					}
				}
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft < 26)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.98f;
		}
		if (((ModProjectile)this).Projectile.timeLeft < 39)
		{
			return;
		}
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		((Entity)projectile2).position = ((Entity)projectile2).position - ((Entity)((ModProjectile)this).Projectile).velocity;
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		Vector2 dirFactor = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity);
		Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitY * (float)Main.rand.Next(-10, 10), (double)((ModProjectile)this).Projectile.rotation, default(Vector2));
		float scale = Utils.NextFloat(Main.rand, 1.125f, 1.775f);
		Dust.NewDustPerfect(position - Vector2.UnitY * 18f * scale, ModContent.DustType<BlizzardDust>(), (Vector2?)(dirFactor * Utils.NextFloat(Main.rand, 13f, 16f)), 100, default(Color), Utils.NextFloat(Main.rand, 1.125f, 1.775f));
		if (Utils.NextBool(Main.rand, 3))
		{
			ParticleHandler.SpawnParticle((Particle)new SmokeParticle(position, new Vector2(Utils.NextFloat(Main.rand, -1.5f, 1.5f)), Color.Lerp(Color.LightBlue * 0.8f, Color.White * 0.8f, (float)((ModProjectile)this).Projectile.timeLeft / 120f), Utils.NextFloat(Main.rand, 0.55f, 0.75f), 30, (UpdateAction)delegate(Particle p)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				p.Velocity *= 0.93f;
				p.Velocity = dirFactor * Utils.NextFloat(Main.rand, 11f, 14f);
			}));
		}
		if (Utils.NextBool(Main.rand, 5))
		{
			ParticleHandler.SpawnParticle((Particle)new SnowflakeParticle(position, new Vector2(Utils.NextFloat(Main.rand, -1.5f, 1.5f), Utils.NextFloat(Main.rand, -4.5f, -2.5f)), new Color(0, 114, 201), Color.White, Utils.NextFloat(Main.rand, 0.45f, 0.95f), 45, 0.5f, Main.rand.Next(3), (UpdateAction)delegate(Particle p)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				p.Velocity *= 0.93f;
				p.Velocity = dirFactor * Utils.NextFloat(Main.rand, 12f, 15f);
			}));
		}
		ParticleHandler.SpawnParticle((Particle)new FireParticle(position, new Vector2(Utils.NextFloat(Main.rand, -1.5f, 1.5f), Utils.NextFloat(Main.rand, -4.5f, -2.5f)), new Color(0, 114, 201), Color.White, Utils.NextFloat(Main.rand, 0.15f, 0.45f), 30, (UpdateAction)delegate(Particle p)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			p.Velocity *= 0.93f;
			p.Velocity = dirFactor * Utils.NextFloat(Main.rand, 13f, 16f);
		}));
	}
}

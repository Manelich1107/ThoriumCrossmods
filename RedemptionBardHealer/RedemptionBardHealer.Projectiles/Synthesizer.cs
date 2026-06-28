using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RedemptionBardHealer.Projectiles;

public class Synthesizer : BardProjectile
{
	public override string Texture => "Redemption/Empty";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)5;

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
		}
	}

	public override void SetBardDefaults()
	{
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.timeLeft = 40;
	}

	public override void AI()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		if ((((ModProjectile)this).Projectile.localAI[0] += 1f) % 3f != 0f || Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		for (int i = -1; i <= 1; i += 2)
		{
			Vector2 origin = ((Entity)((ModProjectile)this).Projectile).Center;
			origin.X += ((ModProjectile)this).Projectile.localAI[0] * (14f + ((ModProjectile)this).Projectile.ai[0] * 4f) * (float)i;
			int numtries = 0;
			int x = (int)(origin.X / 16f);
			int y = (int)(origin.Y / 16f);
			while (y < Main.maxTilesY - 10 && ((Tilemap)(ref Main.tile))[x, y] != (ArgumentException)null && !WorldGen.SolidTile2(x, y) && ((Tilemap)(ref Main.tile))[x - 1, y] != (ArgumentException)null && !WorldGen.SolidTile2(x - 1, y) && ((Tilemap)(ref Main.tile))[x + 1, y] != (ArgumentException)null && !WorldGen.SolidTile2(x + 1, y))
			{
				y++;
				origin.Y = y * 16;
			}
			while ((WorldGen.SolidOrSlopedTile(x, y) || WorldGen.SolidTile2(x, y)) && numtries < 20)
			{
				numtries++;
				y--;
				origin.Y = y * 16;
			}
			if (numtries < 20)
			{
				int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), origin + new Vector2(0f, 18f), new Vector2(0f, -14f), ModContent.ProjectileType<SynthNote>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, Main.myPlayer, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
				continue;
			}
			break;
		}
	}
}

using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Bard;

namespace ThoriumRework.Projectiles;

public class FlyingFlute2 : BardProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				8,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ThoriumProjectile)this).fadeOutTime = 30;
		((ThoriumProjectile)this).fadeOutSpeed = 4;
	}

	public override void AI()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		((BardProjectile)this).WindHomingCommon((NPC)null, 384f, (float?)null, (float?)null, false);
		if (((ModProjectile)this).Projectile.timeLeft <= 0)
		{
			return;
		}
		for (int i = -1; i <= 1; i += 2)
		{
			ParticleOrchestraSettings val = new ParticleOrchestraSettings
			{
				PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitY, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2)) * (float)i * (float)Math.Sin((float)Math.PI * (float)((ModProjectile)this).Projectile.timeLeft / 6f) * 6f,
				MovementVector = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)((float)i * (float)Math.Cos((float)Math.PI * (float)((ModProjectile)this).Projectile.timeLeft / 6f) * ((float)Math.PI / 4f) * -0.2f), default(Vector2)) * 0.01f
			};
			Color val2;
			if (((ModProjectile)this).Projectile.ai[2] != 0f)
			{
				Color gold = Color.Gold;
				((Color)(ref gold)).A = 0;
				val2 = gold;
			}
			else
			{
				val2 = NPC.AI_121_QueenSlime_GetDustColor();
			}
			val.UniqueInfoPiece = (byte)(Main.rgbToHsl(val2).X * 255f);
			ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, val, (int?)null);
		}
	}
}

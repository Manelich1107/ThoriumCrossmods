using System;
using Microsoft.Xna.Framework;
using SpiritMod.Projectiles.Clubs;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace SpiritBardHealer.Projectiles;

public class TitanSlammer : ClubProj
{
	public TitanSlammer()
		: base(new Vector2(86f, 86f))
	{
	}//IL_000b: Unknown result type (might be due to invalid IL or missing references)


	public override void SafeSetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				5,
				((ModProjectile)this).Type
			});
		}
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void Smash(Vector2 position)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		int d = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).direction;
		if (((ModProjectile)this).Projectile.owner != Main.myPlayer)
		{
			return;
		}
		for (int i = -5; i <= 5; i++)
		{
			Vector2 spawnPos = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center + Utils.RotatedBy(Vector2.UnitX, (double)((float)i * 0.2f * ((float)Math.PI / 2f)), default(Vector2)) * (float)d * 86f;
			if (!Collision.SolidCollision(spawnPos, 0, 0))
			{
				int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI("ClubSmash"), spawnPos, Vector2.UnitX * (float)d * 16f, ModContent.ProjectileType<TitanPulse>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
		}
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier critDamage = ref modifiers.CritDamage;
		critDamage *= 2f;
	}
}

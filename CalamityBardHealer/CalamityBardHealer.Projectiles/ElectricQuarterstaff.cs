using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Scythe;

namespace CalamityBardHealer.Projectiles;

public class ElectricQuarterstaff : ScythePro
{
	public override void SafeSetStaticDefaults()
	{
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

	public override void SafeSetDefaults()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(152f);
		base.dustCount = 1;
		base.dustType = 226;
		base.dustOffset = new Vector2(-9f, 9f);
	}

	public override void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		dust.scale = Utils.NextFloat(Main.rand, 0.6f, 0.9f);
		dust.velocity += Utils.NextVector2Circular(Main.rand, 5f, 5f);
		dust.noGravity = !Utils.NextBool(Main.rand, 5);
	}

	public override void OnFirstHit(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		float maxRange = 640f;
		Vector2 shootDir = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity);
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			if (i != ((Entity)target).whoAmI && Main.npc[i].CanBeChasedBy((object)this, false) && Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, ((Entity)Main.npc[i]).Center, 0, 0) && ((Entity)Main.npc[i]).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
			{
				maxRange = ((Entity)Main.npc[i]).Distance(((Entity)((ModProjectile)this).Projectile).Center);
				shootDir = Vector2.Normalize(((Entity)Main.npc[i]).Center - ((Entity)target).Center);
			}
		}
		int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, shootDir * 14f, ModContent.ProjectileType<ElectricChain>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, Utils.ToRotation(shootDir), 0f, 0f);
		NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
	}
}

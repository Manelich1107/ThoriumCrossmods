using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles.Scythe;

public class TerrariumHolyScytheOrb : ThoriumProjectile
{
	public int flyOut;

	public Vector2 rotVec = new Vector2(0f, 90f);

	public float rot;

	public static readonly int[] dusts = new int[7] { 90, 174, 87, 89, 92, 88, 86 };

	public override string Texture => "ThoriumMod/Empty";

	public int Index => (int)((ModProjectile)this).Projectile.ai[0];

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 60;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 60;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<TerrariumBacklash>(), 60, false);
	}

	public override void AI()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((Entity)((ModProjectile)this).Projectile).velocity.X = ((((Entity)((ModProjectile)this).Projectile).position.X > ((Entity)player).position.X) ? 1f : (-1f));
		rot += ((((Entity)player).direction > 0) ? 0.2f : (-0.2f));
		flyOut++;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + Utils.RotatedBy(new Vector2(0f, (float)(68 + flyOut)), (double)(rot + (float)Index * 0.8975979f), default(Vector2));
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		int index = Index;
		if (index >= 0 && index < dusts.Length)
		{
			int type = dusts[index];
			for (int i = 0; i < 3; i++)
			{
				float num364 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)i;
				float num365 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)i;
				int d = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, type, 0f, 0f, 0, default(Color), 1.5f);
				Dust obj = Main.dust[d];
				obj.position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num364;
				obj.position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num365;
				obj.velocity *= 0f;
				obj.noGravity = true;
			}
		}
	}
}

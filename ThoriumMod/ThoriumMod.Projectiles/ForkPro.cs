using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Consumable;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class ForkPro : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.aiStyle = 19;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).AIType = 49;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!((Entity)target).active && target.value > 0f && target.HasOnDeathEffects())
		{
			int meat = Item.NewItem(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Hitbox, ModContent.ItemType<MeatSlab>(), 1, false, 0, false, false);
			if (Main.netMode == 1)
			{
				NetMessage.SendData(21, -1, -1, (NetworkText)null, meat, 1f, 0f, 0f, 0, 0, 0);
			}
		}
	}
}

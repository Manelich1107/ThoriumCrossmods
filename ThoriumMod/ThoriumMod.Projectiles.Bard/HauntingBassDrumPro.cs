using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class HauntingBassDrumPro : BardProjectile
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override void SetBardDefaults()
	{
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((Entity)((ModProjectile)this).Projectile).width = 850;
		((Entity)((ModProjectile)this).Projectile).height = 850;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 10;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Vector2 vec = ((Entity)player).Center - Main.screenPosition;
		vec.Y += player.gfxOffY;
		Texture2D value = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Vector2 origin = Utils.Size(value) / 2f;
		Main.EntitySpriteDraw(value, vec, (Rectangle?)null, new Color(255, 255, 255, 0) * (0.02f * (float)((ModProjectile)this).Projectile.timeLeft), ((ModProjectile)this).Projectile.rotation, origin, 2f, (SpriteEffects)0, 0f);
		return false;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (hit.Crit)
		{
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
			for (int k = 0; k < 3; k++)
			{
				Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y - 4f, Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -8f, -4f), ModContent.ProjectileType<HauntingBassDrumPro2>(), (int)((float)((HitInfo)(ref hit)).SourceDamage * 0.5f), 1f, ((ModProjectile)this).Projectile.owner, (float)Main.rand.Next(2), 0f, 0f);
			}
		}
	}

	public override void BardModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		((HitModifiers)(ref modifiers)).HitDirectionOverride = ((!(((Entity)target).Center.X < ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center.X)) ? 1 : (-1));
	}

	public override bool? CanCutTiles()
	{
		return false;
	}
}

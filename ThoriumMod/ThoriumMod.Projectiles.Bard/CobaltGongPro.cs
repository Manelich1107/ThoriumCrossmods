using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles.Bard;

public class CobaltGongPro : BardProjectile
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override void SetBardDefaults()
	{
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((Entity)((ModProjectile)this).Projectile).width = 700;
		((Entity)((ModProjectile)this).Projectile).height = 700;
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
		Main.EntitySpriteDraw(value, vec, (Rectangle?)null, new Color(255, 255, 255, 0) * (0.02f * (float)((ModProjectile)this).Projectile.timeLeft), ((ModProjectile)this).Projectile.rotation, origin, 1.7f, (SpriteEffects)0, 0f);
		return false;
	}

	public override void BardModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		((HitModifiers)(ref modifiers)).HitDirectionOverride = ((!(((Entity)target).Center.X < ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center.X)) ? 1 : (-1));
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		target.AddBuff(ModContent.BuffType<Stunned>(), 60, false);
		for (int i = 0; i < 15; i++)
		{
			int num6 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 56, 0f, 0f, 175, default(Color), 1f);
			Main.dust[num6].noGravity = true;
			Dust obj = Main.dust[num6];
			obj.velocity *= 0.75f;
			int num7 = Main.rand.Next(-50, 51);
			int num8 = Main.rand.Next(-50, 51);
			Main.dust[num6].position.X += num7;
			Main.dust[num6].position.Y += num8;
			Main.dust[num6].velocity.X = (0f - (float)num7) * 0.08f;
			Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.08f;
		}
	}

	public override bool? CanCutTiles()
	{
		return false;
	}
}

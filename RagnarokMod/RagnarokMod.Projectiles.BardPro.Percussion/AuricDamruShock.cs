using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Percussion;

public class AuricDamruShock : BardProjectile
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override void SetBardDefaults()
	{
		((ModProjectile)this).Projectile.ownerHitCheck = false;
		((Entity)((ModProjectile)this).Projectile).width = 700;
		((Entity)((ModProjectile)this).Projectile).height = 700;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 10;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.scale = 1.9f;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Vector2 vector = ((Entity)player).Center - Main.screenPosition;
		vector.Y += player.gfxOffY;
		Texture2D value = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Vector2 vector2 = Utils.Size(value) / 2f;
		Main.EntitySpriteDraw(value, vector, (Rectangle?)null, new Color(255, 255, 255, 0) * (0.02f * (float)((ModProjectile)this).Projectile.timeLeft), ((ModProjectile)this).Projectile.rotation, vector2, 3.4f, (SpriteEffects)0, 0f);
		return false;
	}

	public override void BardModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		((HitModifiers)(ref modifiers)).HitDirectionOverride = ((!(((Entity)target).Center.X < ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center.X)) ? 1 : (-1));
	}

	public override bool? CanCutTiles()
	{
		return false;
	}
}

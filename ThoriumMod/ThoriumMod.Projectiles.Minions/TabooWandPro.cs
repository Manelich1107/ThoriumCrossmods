using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class TabooWandPro : ModProjectile
{
	public const int stuckTimerMax = 180;

	public int stuckTimer;

	public bool justSummoned = true;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 15;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionSacrificable[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionTargettingFeature[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(394);
		((Entity)((ModProjectile)this).Projectile).width = 46;
		((Entity)((ModProjectile)this).Projectile).height = 46;
		((ModProjectile)this).Projectile.aiStyle = 67;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.minionSlots = 2f;
		((ModProjectile)this).AIType = 394;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 15;
		((ModProjectile)this).DrawOriginOffsetY = -6;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * 0.35f * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Glowmask", (AssetRequestMode)2).Value);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (target.life <= 0 && Utils.NextBool(Main.rand, 2))
		{
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center.X, ((Entity)target).Center.Y - 14f, 0f, 0.2f, ModContent.ProjectileType<TabooWandProGravestone>(), (int)((float)((ModProjectile)this).Projectile.damage * 0.5f), 2f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).position, 0.25f, 0.1f, 0.4f);
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (((ModProjectile)this).Projectile.localAI[0] >= 800f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 0f;
		}
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > 1440000f)
		{
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)player).position.X;
			((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)player).position.Y;
		}
		if (player.dead)
		{
			modPlayer.minionTabooWand = false;
		}
		if (modPlayer.minionTabooWand)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		else if (!justSummoned && ((ModProjectile)this).Projectile.timeLeft <= 2)
		{
			((ModProjectile)this).AIType = -1;
		}
		justSummoned = false;
		Vector2 idleLocation = ((Entity)player).Center;
		idleLocation.X -= (30 + ((Entity)player).width / 2) * ((Entity)player).direction;
		idleLocation.X -= ((ModProjectile)this).Projectile.minionPos * 40 * ((Entity)player).direction;
		if (((ModProjectile)this).Projectile.HandleStuck(idleLocation.X, ref stuckTimer, 180))
		{
			((ModProjectile)this).Projectile.ai[0] = 1f;
			((ModProjectile)this).Projectile.tileCollide = false;
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override bool MinionContactDamage()
	{
		return true;
	}
}

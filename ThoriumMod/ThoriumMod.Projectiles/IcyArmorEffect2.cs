using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class IcyArmorEffect2 : ModProjectile
{
	public virtual float RotationSpeed => 0.1f;

	public int ParentIdentity
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value + 1;
		}
	}

	public int ParentIndex
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[1] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = value + 1;
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 110;
		((Entity)((ModProjectile)this).Projectile).height = 110;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 7200;
		((ModProjectile)this).AIType = 14;
		((ModProjectile)this).Projectile.friendly = false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		Texture2D value = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Blur", (AssetRequestMode)2).Value;
		Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY) - Main.screenPosition;
		Rectangle sourceRectangle = Utils.Frame(value, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Main.EntitySpriteDraw(value, position, (Rectangle?)sourceRectangle, Color.White * 0.25f, ((ModProjectile)this).Projectile.rotation, Utils.Size(sourceRectangle) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return true;
	}

	public override void OnSpawn(IEntitySource source)
	{
		EntitySource_Parent parentSource = (EntitySource_Parent)(object)((source is EntitySource_Parent) ? source : null);
		if (parentSource != null)
		{
			Entity entity = parentSource.Entity;
			Projectile parent = (Projectile)(object)((entity is Projectile) ? entity : null);
			if (parent != null)
			{
				ParentIdentity = parent.identity;
			}
		}
	}

	public override void AI()
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (ParentIdentity <= -1 || ParentIdentity > Main.maxProjectiles)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Projectile parent = null;
		if (ParentIndex <= -1 && ProjectileHelper.NetGetProjectile(((ModProjectile)this).Projectile.owner, ParentIdentity, ModContent.ProjectileType<IcyArmorEffect1>(), out var index) != null)
		{
			ParentIndex = index;
		}
		if (ParentIndex > -1 && ParentIndex <= Main.maxProjectiles)
		{
			parent = Main.projectile[ParentIndex];
		}
		if (parent == null)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		parent = Main.projectile[ParentIndex];
		if (!((Entity)parent).active || parent.type != ModContent.ProjectileType<IcyArmorEffect1>())
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		((ModProjectile)this).Projectile.timeLeft = 5;
		float rotSpeed = RotationSpeed;
		if (parent.ModProjectile is IcyArmorEffect1 mainEffect)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += rotSpeed * mainEffect.visualMultiplier;
			((ModProjectile)this).Projectile.Opacity = mainEffect.visualMultiplier;
		}
		else
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.rotation += rotSpeed;
		}
	}
}

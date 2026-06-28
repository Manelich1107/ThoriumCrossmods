using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.LightPets;

public class TentacleBallPro : ModProjectile
{
	public int StartCollectingTimer
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public bool IsCollecting => StartCollectingTimer > 120;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Sets.LightPet[((ModProjectile)this).Projectile.type] = true;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(380);
		((Entity)((ModProjectile)this).Projectile).width = 38;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		((ModProjectile)this).Projectile.aiStyle = -1;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, new Color(255, 255, 255, 100) * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value);
	}

	public override void AI()
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.lightPetTentacleBall = false;
		}
		if (modPlayer.lightPetTentacleBall)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		if (CollectItems())
		{
			((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.06f;
			((Entity)((ModProjectile)this).Projectile).direction = (((ModProjectile)this).Projectile.spriteDirection = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X <= 0f));
			return;
		}
		ProjectileExtras.ZephyrfishAI(((ModProjectile)this).Projectile, null, 1f, 1f, random: true, (sbyte)(-((Entity)player).direction));
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > 1000000f)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		}
	}

	private bool CollectItems()
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Item nearestItem = null;
		float nearestItemDistSQ = float.MaxValue;
		for (int i = 0; i < Main.maxItems; i++)
		{
			Item item = Main.item[i];
			if (!((Entity)item).active || ItemLoader.GrabStyle(item, player) || !ItemLoader.CanPickup(item, player))
			{
				continue;
			}
			ItemSpaceStatus status = player.ItemSpace(item);
			if (player.CanPullItem(item, status))
			{
				float distSQ = ((Entity)item).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center);
				if (distSQ < 360000f && distSQ < nearestItemDistSQ)
				{
					nearestItemDistSQ = distSQ;
					nearestItem = item;
				}
			}
		}
		if (nearestItem == null)
		{
			StartCollectingTimer = 0;
			return false;
		}
		if (((Entity)nearestItem).DistanceSQ(((Entity)player).Center) >= 360000f)
		{
			return false;
		}
		StartCollectingTimer++;
		if (!IsCollecting)
		{
			return false;
		}
		float inertia = 20f;
		Vector2 directionTo = ((Entity)nearestItem).Center - ((Entity)((ModProjectile)this).Projectile).Center;
		((Vector2)(ref directionTo)).Normalize();
		directionTo *= 6f;
		((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * (inertia - 1f) + directionTo) / inertia;
		if (nearestItemDistSQ < 400f)
		{
			((Entity)nearestItem).Bottom = ((Entity)player).Bottom;
		}
		return true;
	}

	public override void PostAI()
	{
		((ModProjectile)this).Projectile.spriteDirection = 1;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter >= 8)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}

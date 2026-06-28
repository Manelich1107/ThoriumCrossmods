using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class LifeSpirit : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Sets.LightPet[((ModProjectile)this).Projectile.type] = true;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(380);
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.alpha = 50;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).DrawOffsetX = -((Entity)((ModProjectile)this).Projectile).width / 2;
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
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * 0.5f * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value);
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.45f, 0.4f, 0.08f);
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.lightPetLifeSpirit = false;
		}
		if (modPlayer.lightPetLifeSpirit)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		ProjectileExtras.ZephyrfishAI(((ModProjectile)this).Projectile, null, 1f, 1f, random: true, 0);
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > 640000f)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		}
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner || player.statLife >= player.statLifeMax2)
		{
			return;
		}
		((ModProjectile)this).Projectile.ai[1] += 1f;
		int interval = (int)(150f / player.GetTotalAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance));
		if (!(((ModProjectile)this).Projectile.ai[1] >= (float)interval))
		{
			return;
		}
		Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center;
		if (!Collision.SolidCollision(position, 1, 1))
		{
			((ModProjectile)this).Projectile.ai[1] = 0f;
			if (TryGetItem(player, out var item) && player.CheckMana(item, player.GetCustomManaCost(item, Twinkle.ManaCost), true, false))
			{
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), position, Vector2.Zero, ModContent.ProjectileType<LifeTwinkle>(), 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
	}

	private static bool TryGetItem(Player player, out Item item)
	{
		item = player.miscEquips[1];
		int itemType = ModContent.ItemType<Twinkle>();
		if (item.type == itemType)
		{
			return true;
		}
		bool voidBag = default(bool);
		int index = player.FindItemInInventoryOrOpenVoidBag(itemType, ref voidBag);
		if (index <= -1)
		{
			return false;
		}
		item = ((!voidBag) ? player.inventory[index] : player.bank4.item[index]);
		return true;
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 5)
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

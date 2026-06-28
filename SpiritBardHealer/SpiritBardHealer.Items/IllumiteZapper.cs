using Microsoft.Xna.Framework;
using SpiritBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SpiritBardHealer.Items;

public class IllumiteZapper : ModItem
{
	public override void SetDefaults()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 36;
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((Entity)((ModItem)this).Item).width = 36;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.useTime = 6;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.reuseDelay = 4;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 16, 0);
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.UseSound = SoundID.Item12;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SpiritBardHealer.Projectiles.IllumiteZapper>();
		((ModItem)this).Item.shootSpeed = 12f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Vector2 muzzleOffset = Vector2.Normalize(velocity) * 38f;
		if (Collision.CanHit(position, 0, 0, position + muzzleOffset, 0, 0))
		{
			position += muzzleOffset;
		}
		velocity = Utils.RotatedByRandom(velocity, (double)MathHelper.ToRadians(5f));
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, ((ModItem)this).Item.damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("IllumiteIngot").Type, 9).AddTile((int)((ModBlockType)thorium.Find<ModTile>("SoulForgeNew")).Type)
				.Register();
		}
	}

	public override void UseItemFrame(Player player)
	{
		((ModItem)this).HoldItemFrame(player);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation -= Utils.ToRotationVector2(player.itemRotation) * 8f * (float)((Entity)player).direction;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}
}

using Microsoft.Xna.Framework;
using Spooky.Content.Items.Slingshots;
using Spooky.Content.Items.Slingshots.Ammo;
using SpookyBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SpookyBardHealer.Items;

public class OmenoftheDamned : BaseSlingshot
{
	public override void SetDefaults()
	{
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		Mod thorium = default(Mod);
		((ModItem)this).Item.damage = ((ModLoader.TryGetMod("ThoriumRework", ref thorium) && (bool)thorium.Call(new object[1] { "ArePrimordialsRetiered" })) ? 420 : 279);
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = false;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.channel = true;
		((Entity)((ModItem)this).Item).width = 46;
		((Entity)((ModItem)this).Item).height = 62;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 20, 0, 0);
		((ModItem)this).Item.rare = ModLoader.GetMod("ThoriumMod").Find<ModRarity>("BloodOrangeRarity").Type;
		((ModItem)this).Item.UseSound = SpiritSlingshot.UseSound;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SpookyBardHealer.Projectiles.OmenoftheDamned>();
		((ModItem)this).Item.useAmmo = ModContent.ItemType<MossyPebble>();
		((ModItem)this).Item.shootSpeed = 12f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Zero, ((ModItem)this).Item.shoot, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("DeathEssence").Type, 3).AddTile(412)
				.Register();
		}
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}
}

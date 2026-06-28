using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace CalamityBardHealer.Items;

public class SlagFurysIntent : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 28;
		if (ModContent.GetInstance<BalanceConfig>().radiant != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().radiant * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.mana = 10;
		base.radiantLifeCost = 5;
		base.isHealer = true;
		((Entity)((ModItem)this).Item).width = 70;
		((Entity)((ModItem)this).Item).height = 70;
		((ModItem)this).Item.useTime = 7;
		((ModItem)this).Item.useAnimation = 7;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 4, 80, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.UseSound = SoundID.Item20;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.SlagFurysIntent>();
		((ModItem)this).Item.shootSpeed = 5f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			for (int i = 0; i < Main.rand.Next(2, 4); i++)
			{
				float rotOff = (float)Main.rand.Next(-99, 100) * 0.005f;
				Vector2 val = Vector2.Normalize(velocity);
				Vector2 val2 = ((Entity)((ModItem)this).Item).Size;
				Vector2 val3 = position + val * (((Vector2)(ref val2)).Length() - 12f);
				double num = rotOff * -0.75f;
				val2 = default(Vector2);
				int p = Projectile.NewProjectile((IEntitySource)(object)source, val3, Utils.RotatedBy(velocity, num, val2), type, damage, knockback, ((Entity)player).whoAmI, rotOff, (float)(-Main.rand.Next(20)) - 1f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(calamity.Find<ModItem>("UnholyCore").Type, 7).AddIngredient(thorium.Find<ModItem>("SoulofPlight").Type, 7)
				.AddTile(134)
				.Register();
		}
	}
}

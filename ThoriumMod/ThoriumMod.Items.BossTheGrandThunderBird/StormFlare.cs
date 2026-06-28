using System.Runtime.CompilerServices;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.BossTheGrandThunderBird;

public class StormFlare : ModItem
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static hook_IsAmmoFreeThisShot _003C0_003E__Player_IsAmmoFreeThisShot;
	}

	public override void Load()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		object obj = _003C_003EO._003C0_003E__Player_IsAmmoFreeThisShot;
		if (obj == null)
		{
			hook_IsAmmoFreeThisShot val = Player_IsAmmoFreeThisShot;
			_003C_003EO._003C0_003E__Player_IsAmmoFreeThisShot = val;
			obj = (object)val;
		}
		On_Player.IsAmmoFreeThisShot += (hook_IsAmmoFreeThisShot)obj;
	}

	private static bool Player_IsAmmoFreeThisShot(orig_IsAmmoFreeThisShot orig, Player self, Item weapon, Item ammo, int projToShoot)
	{
		bool ret = orig.Invoke(self, weapon, ammo, projToShoot);
		if (ammo.type == ModContent.ItemType<StormFlare>())
		{
			return false;
		}
		return ret;
	}

	public override void SetStaticDefaults()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		Sets.AnimatesAsSoul[((ModItem)this).Item.type] = true;
		Main.RegisterItemAnimation(((ModItem)this).Item.type, (DrawAnimation)new DrawAnimationVertical(4, 4, false));
		((ModItem)this).Item.ResearchUnlockCount = 3;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 14;
		((Entity)((ModItem)this).Item).height = 14;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 20);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumMod.Projectiles.StormFlare>();
		((ModItem)this).Item.shootSpeed = 1f;
		((ModItem)this).Item.ammo = ((ModItem)this).Item.type;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddRecipeGroup(RecipeGroupID.IronBar, 1);
		obj.AddIngredient(ModContent.ItemType<Talon>(), 1);
		obj.AddIngredient(75, 1);
		obj.AddTile(16);
		obj.Register();
	}
}

using SpookyBardHealer.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace SpookyBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class FiestaMaskara : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.DrawHatHair[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.defense = 11;
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.value = Item.buyPrice(0, 5, 0, 0);
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		player.setBonus = Language.GetTextValue("Mods.SpookyBardHealer.Items.FiestaMaskara.SetBonus");
		if (Main.myPlayer == ((Entity)player).whoAmI && player.GetModPlayer<SpookiumPlayer>().FiestaMeter >= 1000 && player.ownedProjectileCounts[ModContent.ProjectileType<FiestaMeter>()] == 0)
		{
			int p = Projectile.NewProjectile(((Entity)player).GetSource_Misc("Fiesta Set"), ((Entity)player).Center, ((Entity)player).velocity * 0f, ModContent.ProjectileType<FiestaMeter>(), 0, 0f, ((Entity)player).whoAmI, 1000f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		player.GetModPlayer<SpookiumPlayer>().FiestaSet = true;
	}

	public override void UpdateEquip(Player player)
	{
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance) += 0.1f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 0.1f;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.inspirationRegenBonus += 0.05f;
		player.aggro -= 15;
	}

	public override void AddRecipes()
	{
		Mod spooky = default(Mod);
		if (ModLoader.TryGetMod("Spooky", ref spooky))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(spooky.Find<ModItem>("PlantChunk").Type, 12).AddIngredient(154, 10)
				.AddIngredient(150, 3)
				.AddTile(134)
				.Register();
		}
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.ModItem is FiestaGarments)
		{
			return legs.ModItem is FiestaPantaloons;
		}
		return false;
	}
}

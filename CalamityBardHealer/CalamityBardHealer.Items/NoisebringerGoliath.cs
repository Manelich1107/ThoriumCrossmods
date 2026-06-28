using CalamityBardHealer.Projectiles;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Items;

public class NoisebringerGoliath : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 36;
		((Entity)((ModItem)this).Item).height = 44;
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.value = Item.sellPrice(0, 12, 0, 0);
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		player.GetModPlayer<ThorlamityPlayer>().noisebringerGoliath = true;
		int p = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.NoisebringerGoliath>();
		int z = player.ownedProjectileCounts[p];
		if (z < 2 && Main.myPlayer == ((Entity)player).whoAmI)
		{
			z = Projectile.NewProjectile(((Entity)player).GetSource_Misc("Noisebringer Goliath"), player.MountedCenter, ((Entity)player).velocity, p, (int)((StatModifier)(ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance))).ApplyTo(150f), 0f, ((Entity)player).whoAmI, (float)z, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("Subwoofer").Type, 4).AddIngredient(calamity.Find<ModItem>("PlagueCellCanister").Type, 16)
				.AddIngredient(thorium.Find<ModItem>("BioMatter").Type, 8)
				.AddTile((int)((ModBlockType)thorium.Find<ModTile>("SoulForgeNew")).Type)
				.Register();
			((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<ScreamingClam>(), 1).AddIngredient(calamity.Find<ModItem>("PlagueCellCanister").Type, 16)
				.AddIngredient(thorium.Find<ModItem>("BioMatter").Type, 8)
				.AddTile((int)((ModBlockType)thorium.Find<ModTile>("SoulForgeNew")).Type)
				.Register();
		}
	}
}

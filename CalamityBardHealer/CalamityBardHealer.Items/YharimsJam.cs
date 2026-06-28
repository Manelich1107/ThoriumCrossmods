using CalamityBardHealer.Projectiles;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Items;

public class YharimsJam : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 38;
		((Entity)((ModItem)this).Item).height = 44;
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).Item.rare = calamity.Find<ModRarity>("BurnishedAuric").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 10;
		}
		((ModItem)this).Item.value = Item.sellPrice(0, 30, 0, 0);
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		player.GetModPlayer<ThorlamityPlayer>().yharimsJam = true;
		int p = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.YharimsJam>();
		int z = player.ownedProjectileCounts[p];
		if (z <= 0 && Main.myPlayer == ((Entity)player).whoAmI)
		{
			z = Projectile.NewProjectile(((Entity)player).GetSource_Misc("YharimsJam"), player.MountedCenter, ((Entity)player).velocity, p, (int)((StatModifier)(ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance))).ApplyTo(930f), 0f, ((Entity)player).whoAmI, (float)z, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<NoisebringerGoliath>(), 1).AddIngredient(calamity.Find<ModItem>("AuricBar").Type, 12)
				.AddTile((int)((ModBlockType)calamity.Find<ModTile>("CosmicAnvil")).Type)
				.Register();
		}
	}
}

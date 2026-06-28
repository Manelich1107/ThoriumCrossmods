using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Terrarium;

public class TerrariumCanyonSplitter : ThoriumItem
{
	public static readonly int[] dusts = new int[7] { 90, 174, 87, 89, 92, 88, 86 };

	public override void SetDefaults()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 60;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 6;
		((ModItem)this).Item.useAnimation = 12;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((ModItem)this).Item.tileBoost = 3;
		((ModItem)this).Item.pick = 210;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 5.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 4, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<TerrariumRarity>();
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.attackSpeedOnlyAffectsWeaponAnimation = true;
	}

	public override void MeleeEffects(Player player, Rectangle hitbox)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < dusts.Length; i++)
		{
			int type = dusts[i];
			int dust = Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, type, 0f, 0f, 0, default(Color), 1f);
			Main.dust[dust].noGravity = true;
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<TerrariumCore>(), 8);
		obj.AddTile(412);
		obj.Register();
	}
}

using MacroBardHealer.Dusts;
using Macrocosm.Content.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MacroBardHealer.Items;

public class AsclepiteHammer : ModItem
{
	public override void SetDefaults()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 65;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 46;
		((Entity)((ModItem)this).Item).height = 46;
		((ModItem)this).Item.useTime = 7;
		((ModItem)this).Item.useAnimation = 27;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 7.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 6, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<MoonRarity1>();
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.hammer = 115;
		((ModItem)this).Item.tileBoost = 5;
	}

	public override void MeleeEffects(Player player, Rectangle hitbox)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 4))
		{
			Dust obj = Main.dust[Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, ModContent.DustType<AsclepiteDust>(), (float)(-35 * ((Entity)player).direction), 0f, 0, default(Color), Utils.NextFloat(Main.rand, 1.25f, 1.35f))];
			obj.velocity *= 0.05f;
		}
		Lighting.AddLight(((Entity)player).position, 0.09470589f, 0.26764706f, 0.2937255f);
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<AsclepiteBar>(12).AddTile(412)
			.Register();
	}
}

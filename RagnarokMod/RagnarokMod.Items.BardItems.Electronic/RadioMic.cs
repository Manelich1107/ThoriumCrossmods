using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.BardPro.Electronic;
using RagnarokMod.Sounds;
using RagnarokMod.Utils;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Items.Donate;

namespace RagnarokMod.Items.BardItems.Electronic;

public class RadioMic : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)5;

	public override void SetStaticDefaults()
	{
		base.Empowerments.AddInfo<EmpowermentProlongation>((byte)4, 0);
		base.Empowerments.AddInfo<Damage>((byte)3, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 485;
		((BardItem)this).InspirationCost = 4;
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 32;
		((ModItem)this).Item.scale = 0.6f;
		((ModItem)this).Item.useTime = 48;
		((ModItem)this).Item.useAnimation = 48;
		((ModItem)this).Item.useStyle = 14;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 20f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityPureGreenBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<PureGreen>();
		((ModItem)this).Item.UseSound = RagnarokModSounds.RadioDemon;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TendrilStrike>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override void ModifyInspirationCost(Player player, ref int cost)
	{
		if (player.GetRagnarokModPlayer().redglassMonocle)
		{
			cost = 2;
		}
		else
		{
			cost = 4;
		}
	}

	public override void ModifyEmpowerment(ThoriumPlayer player, ThoriumPlayer target, byte type, ref byte level, ref short duration)
	{
		if (((ModPlayer)player).Player.GetRagnarokModPlayer().redglassMonocle && type == EmpowermentLoader.EmpowermentType<Damage>())
		{
			level++;
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		int numberProjectiles = 5;
		float rotation = MathHelper.ToRadians(12f);
		for (int i = 0; i < numberProjectiles; i++)
		{
			Vector2 perturbedSpeed = Utils.RotatedBy(velocity, (double)MathHelper.Lerp(0f - rotation, rotation, (float)i / ((float)numberProjectiles - 1f)), default(Vector2));
			int proj = Projectile.NewProjectile((IEntitySource)(object)source, position, perturbedSpeed, ModContent.ProjectileType<RadioMicPro>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			if (i == 2)
			{
				Main.projectile[proj].ai[0] = 1f;
			}
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe recipe = Recipe.Create(((ModItem)this).Item.type, 1);
		recipe.AddIngredient(ModContent.ItemType<IdolsMicrophone>(), 1);
		recipe.AddIngredient(ModContent.ItemType<RuinousSoul>(), 2);
		recipe.AddIngredient(ModContent.ItemType<DarkPlasma>(), 1);
		recipe.AddTile(412);
		recipe.Register();
	}
}

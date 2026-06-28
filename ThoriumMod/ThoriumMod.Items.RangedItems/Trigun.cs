using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.RangedItems;

public class Trigun : ModItem
{
	public static readonly int SaveAmmoChance = 25;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { SaveAmmoChance });

	public override void SetStaticDefaults()
	{
		Sets.SkipsInitialUseSound[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 44;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 4;
		((ModItem)this).Item.useAnimation = 12;
		((ModItem)this).Item.reuseDelay = 24;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 4, 60, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.shoot = 14;
		((ModItem)this).Item.UseSound = SoundID.Item11;
		((ModItem)this).Item.shootSpeed = 15f;
		((ModItem)this).Item.useAmmo = AmmoID.Bullet;
	}

	public override bool? UseItem(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref ((ModItem)this).Item.UseSound, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		return ((ModItem)this).UseItem(player);
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Vector2.Zero;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		float spread = 0.15f;
		float baseSpeed = ((Vector2)(ref velocity)).Length();
		double randomAngle = Math.Atan2(velocity.X, velocity.Y) + (double)((Utils.NextFloat(Main.rand) - 0.5f) * spread);
		float randomSpeed = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
		velocity.X = baseSpeed * randomSpeed * (float)Math.Sin(randomAngle);
		velocity.Y = baseSpeed * randomSpeed * (float)Math.Cos(randomAngle);
	}

	public override bool CanConsumeAmmo(Item ammo, Player player)
	{
		return Main.rand.Next(100) >= SaveAmmoChance;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(1225, 12);
		obj.AddTile(134);
		obj.Register();
	}
}

using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Rarities;
using ThoriumMod.Sounds;

namespace ThoriumMod.Items.Donate;

public class TurtleDrum : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<AquaticAbility>(1);
		Empowerments.AddInfo<MovementSpeed>(2);
		Empowerments.AddInfo<JumpHeight>(3);
	}

	public override void SetBardDefaults()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 108;
		base.InspirationCost = 2;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 26;
		((ModItem)this).Item.useAnimation = 26;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(7);
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.UseSound = ThoriumSounds.Bongo;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TurtleDrumPro>();
	}

	public override void OnPlayInstrument(Player player)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		int numDusts = 50;
		for (int i = 0; i < numDusts; i++)
		{
			Vector2 offset = Utils.RotatedBy(-Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f) / (float)numDusts), default(Vector2)), (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
			Dust obj = Dust.NewDustPerfect(((Entity)player).Center + offset * 10f, 157, (Vector2?)(offset * 5f), 0, default(Color), 1f);
			obj.scale = 1.5f;
			obj.noGravity = true;
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y - 2f, 15f, 0f, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y - 2f, -15f, 0f, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-4f, 11f);
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleTurtleDrums, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<Cloth>(), 10);
		donatorRecipe.AddIngredient(1328, 1);
		donatorRecipe.AddIngredient(1006, 10);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}

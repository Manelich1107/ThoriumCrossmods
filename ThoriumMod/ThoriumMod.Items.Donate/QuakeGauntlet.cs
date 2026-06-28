using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class QuakeGauntlet : ThoriumItem
{
	private int handsOnSlot = -1;

	private int handsOffSlot = -1;

	public override void Load()
	{
		if (!Main.dedServ)
		{
			handsOnSlot = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "_HandsOn", (EquipType)3, (ModItem)null, ((ModType)this).Name + "_HandsOn", (EquipTexture)null);
			handsOffSlot = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "_HandsOff", (EquipType)4, (ModItem)null, ((ModType)this).Name + "_HandsOff", (EquipTexture)null);
		}
	}

	public override void SetDefaults()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 124;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 4;
		((ModItem)this).Item.useAnimation = 4;
		((ModItem)this).Item.useStyle = 13;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 12, 50, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(10);
		((ModItem)this).Item.UseSound = SoundID.Item19;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<QuakeGauntletPro>();
		((ModItem)this).Item.shootSpeed = 15f;
	}

	public override bool AltFunctionUse(Player player)
	{
		if (player.GetThoriumPlayer().itemQuakeGauntletCharge >= 100)
		{
			return true;
		}
		return false;
	}

	public override void HoldItem(Player player)
	{
		player.handon = handsOnSlot;
		player.handoff = handsOffSlot;
	}

	public override void UseAnimation(Player player)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.UseSound = ((player.altFunctionUse == 2) ? SoundID.Item89 : SoundID.Item19);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		float baseSpeed = ((Vector2)(ref velocity)).Length() * 2f;
		double baseAngle = Math.Atan2(velocity.X * 2f, velocity.Y * 2f);
		if (player.altFunctionUse == 2 && thoriumPlayer.itemQuakeGauntletCharge >= 100)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, Main.MouseWorld.X, Main.MouseWorld.Y, 0f, 0f, ModContent.ProjectileType<QuakeGauntletPro3>(), damage * 5, 10f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			thoriumPlayer.itemQuakeGauntletCharge = 0;
		}
		else
		{
			float spread = 1f;
			float spreadAngle = (Utils.NextFloat(Main.rand) - 0.5f) * spread;
			bool spreadDirection = spreadAngle >= 0f;
			double randomAngle = baseAngle + (double)spreadAngle;
			float randomSpeed = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
			Vector2 finalAngle = default(Vector2);
			((Vector2)(ref finalAngle))._002Ector((float)Math.Sin(randomAngle), (float)Math.Cos(randomAngle));
			Vector2 finalVelocity = default(Vector2);
			((Vector2)(ref finalVelocity))._002Ector(baseSpeed * randomSpeed * finalAngle.X, baseSpeed * randomSpeed * finalAngle.Y);
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, finalVelocity.X, finalVelocity.Y, type, damage, knockback, ((Entity)player).whoAmI, (float)Utils.ToDirectionInt(spreadDirection), spreadAngle * 2f, 0f);
			float spreadAngleEcho = (Utils.NextFloat(Main.rand) - 0.5f) * (spread * 1.25f);
			bool spreadDirectionEcho = spreadAngleEcho >= 0f;
			double randomAngleEcho = baseAngle + (double)spreadAngleEcho;
			float randomSpeedEcho = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
			Vector2 finalAngleEcho = default(Vector2);
			((Vector2)(ref finalAngleEcho))._002Ector((float)Math.Sin(randomAngleEcho), (float)Math.Cos(randomAngleEcho));
			Vector2 finalVelocityEcho = default(Vector2);
			((Vector2)(ref finalVelocityEcho))._002Ector(baseSpeed * randomSpeedEcho * finalAngleEcho.X, baseSpeed * randomSpeedEcho * finalAngleEcho.Y);
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, finalVelocityEcho.X, finalVelocityEcho.Y, ModContent.ProjectileType<QuakeGauntletPro2>(), 0, 0f, ((Entity)player).whoAmI, (float)Utils.ToDirectionInt(spreadDirectionEcho), spreadAngleEcho * 2f, 0f);
			player.SetCompositeArmFront(true, (CompositeArmStretchAmount)0, Utils.ToRotation(finalAngle) - (float)Math.PI / 2f);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleQuakeGauntlet, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(3467, 20);
		donatorRecipe.AddIngredient(182, 10);
		donatorRecipe.AddTile(412);
		donatorRecipe.Register();
	}
}

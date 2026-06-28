using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Mechs;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "BlazingGold" })]
public class GoldenLocks : ThoriumItem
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

	public override void SetStaticDefaults()
	{
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 40;
		((ModItem)this).Item.DamageType = DamageClass.MeleeNoSpeed;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 5;
		((ModItem)this).Item.useAnimation = 5;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.useStyle = 13;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 6, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(6);
		((ModItem)this).Item.UseSound = SoundID.Item19;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GoldenLocksPro>();
		((ModItem)this).Item.shootSpeed = 15f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void HoldItem(Player player)
	{
		player.handon = handsOnSlot;
		player.handoff = handsOffSlot;
	}

	public override float UseSpeedMultiplier(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			int shotgunCharge = player.GetThoriumPlayer().goldenLocksShotgunBoost / 5;
			float shotgunUseMultiplier = 0.18f * (float)Math.Pow(shotgunCharge, 2.0) - 2.9f * (float)shotgunCharge + 12f;
			return 1f / shotgunUseMultiplier;
		}
		return 1f;
	}

	public override void UseAnimation(Player player)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.UseSound = ((player.altFunctionUse == 2) ? SoundID.Item14 : SoundID.Item19);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		float baseSpeed = ((Vector2)(ref velocity)).Length();
		double baseAngle = Math.Atan2(velocity.X, velocity.Y);
		if (player.altFunctionUse == 2)
		{
			SoundEngine.PlaySound(ref SoundID.Item36, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			int shotgunCharge = thoriumPlayer.goldenLocksShotgunBoost / 5;
			int numProjectiles = 6;
			float spreadCharge = -0.0021f * (float)Math.Pow(shotgunCharge, 3.0) + 0.0359f * (float)Math.Pow(shotgunCharge, 2.0) - 0.213f * (float)shotgunCharge + 0.45f;
			float spread = 2f * spreadCharge;
			for (int i = 0; i < numProjectiles; i++)
			{
				float spreadAngle = (Utils.NextFloat(Main.rand) - 0.5f) * spread;
				double randomAngle = baseAngle + (double)spreadAngle;
				float randomSpeed = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
				velocity.X = baseSpeed * randomSpeed * (float)Math.Sin(randomAngle);
				velocity.Y = baseSpeed * randomSpeed * (float)Math.Cos(randomAngle);
				Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle), ModContent.ProjectileType<GoldenLocksPro4>(), (int)((float)damage * 1.5f), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			thoriumPlayer.goldenLocksShotgunBoost -= 5;
			if (thoriumPlayer.goldenLocksShotgunBoost < 0)
			{
				thoriumPlayer.goldenLocksShotgunBoost = 0;
			}
		}
		else
		{
			float spread2 = 1f;
			float spreadAngle2 = (Utils.NextFloat(Main.rand) - 0.5f) * spread2;
			bool spreadDirection = spreadAngle2 >= 0f;
			double randomAngle2 = baseAngle + (double)spreadAngle2;
			float randomSpeed2 = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
			Vector2 finalAngle = default(Vector2);
			((Vector2)(ref finalAngle))._002Ector((float)Math.Sin(randomAngle2), (float)Math.Cos(randomAngle2));
			Vector2 finalVelocity = default(Vector2);
			((Vector2)(ref finalVelocity))._002Ector(baseSpeed * randomSpeed2 * finalAngle.X, baseSpeed * randomSpeed2 * finalAngle.Y);
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, finalVelocity.X, finalVelocity.Y, type, damage, knockback, ((Entity)player).whoAmI, (float)Utils.ToDirectionInt(spreadDirection), spreadAngle2 * 2f, 0f);
			float spreadAngleEcho = (Utils.NextFloat(Main.rand) - 0.5f) * (spread2 * 1.25f);
			bool spreadDirectionEcho = spreadAngleEcho >= 0f;
			double randomAngleEcho = baseAngle + (double)spreadAngleEcho;
			float randomSpeedEcho = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
			Vector2 finalAngleEcho = default(Vector2);
			((Vector2)(ref finalAngleEcho))._002Ector((float)Math.Sin(randomAngleEcho), (float)Math.Cos(randomAngleEcho));
			Vector2 finalVelocityEcho = default(Vector2);
			((Vector2)(ref finalVelocityEcho))._002Ector(baseSpeed * randomSpeedEcho * finalAngleEcho.X, baseSpeed * randomSpeedEcho * finalAngleEcho.Y);
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, finalVelocityEcho.X, finalVelocityEcho.Y, ModContent.ProjectileType<GoldenLocksPro2>(), 0, 0f, ((Entity)player).whoAmI, (float)Utils.ToDirectionInt(spreadDirectionEcho), spreadAngleEcho * 2f, 0f);
			player.SetCompositeArmFront(true, (CompositeArmStretchAmount)0, Utils.ToRotation(finalAngle) - (float)Math.PI / 2f);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleBlazingGold, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<StrangePlating>(), 12);
		donatorRecipe.AddIngredient(ModContent.ItemType<SteamBattery>(), 10);
		donatorRecipe.AddIngredient(391, 8);
		donatorRecipe.AddIngredient(1347, 8);
		donatorRecipe.AddTile(ModContent.TileType<SoulForgeNew>());
		donatorRecipe.Register();
		Recipe donatorRecipe2 = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleBlazingGold, ((ModItem)this).Type);
		donatorRecipe2.AddIngredient(ModContent.ItemType<StrangePlating>(), 12);
		donatorRecipe2.AddIngredient(ModContent.ItemType<SteamBattery>(), 10);
		donatorRecipe2.AddIngredient(1198, 8);
		donatorRecipe2.AddIngredient(1347, 8);
		donatorRecipe2.AddTile(ModContent.TileType<SoulForgeNew>());
		donatorRecipe2.Register();
	}
}

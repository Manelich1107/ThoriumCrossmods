using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.BossLich;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Projectiles.Scythe;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class ScytheofUndoing : ScytheItem
{
	public static readonly int HealthThreshold = 35;

	private static HashSet<int> ProjsToProcMessageWith;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { HealthThreshold });

	public static int Head { get; private set; } = -1;

	public static int Body { get; private set; } = -1;

	public static int Legs { get; private set; } = -1;

	public static void RegisterProjForMessage(int type)
	{
		if (ProjsToProcMessageWith == null)
		{
			ProjsToProcMessageWith = new HashSet<int>();
		}
		ProjsToProcMessageWith.Add(type);
	}

	public static bool IsProjForMessage(int type)
	{
		return ProjsToProcMessageWith.Contains(type);
	}

	public override void Load()
	{
		if (ProjsToProcMessageWith == null)
		{
			ProjsToProcMessageWith = new HashSet<int>();
		}
		if (!Main.dedServ)
		{
			Head = EquipLoader.AddEquipTexture(((ModType)this).Mod, $"{((ModItem)this).Texture}_{(EquipType)0}", (EquipType)0, (ModItem)(object)this, (string)null, (EquipTexture)null);
			Body = EquipLoader.AddEquipTexture(((ModType)this).Mod, $"{((ModItem)this).Texture}_{(EquipType)1}", (EquipType)1, (ModItem)(object)this, (string)null, (EquipTexture)null);
			Legs = EquipLoader.AddEquipTexture(((ModType)this).Mod, $"{((ModItem)this).Texture}_{(EquipType)2}", (EquipType)2, (ModItem)(object)this, (string)null, (EquipTexture)null);
		}
	}

	public override void Unload()
	{
		ProjsToProcMessageWith.Clear();
	}

	public override void SetStaticDefaults()
	{
		SetStaticDefaultsToScythe();
		if (!Main.dedServ)
		{
			Sets.DrawHead[Head] = false;
			Sets.HidesTopSkin[Body] = true;
			Sets.HidesArms[Body] = true;
			Sets.HidesBottomSkin[Legs] = true;
		}
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		SetDefaultsToScythe();
		((ModItem)this).Item.damage = 60;
		scytheSoulCharge = 2;
		((Entity)((ModItem)this).Item).width = 36;
		((Entity)((ModItem)this).Item).height = 44;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(7);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ScytheofUndoingPro>();
	}

	public override void HoldItem(Player player)
	{
		if (player.GetThoriumPlayer().OutOfCombat)
		{
			ScytheofUndoingSystem.TryCreate(player, ScytheofUndoingMessageSource.Idle);
		}
	}

	public override bool AltFunctionUse(Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		bool fullyTransformed = thoriumPlayer.buffScytheofUndoingTransformationActive;
		return thoriumPlayer.itemScytheofUndoingCharge >= 100 || fullyTransformed;
	}

	public override bool? CanAutoReuseItem(Player player)
	{
		bool fullyTransformed = player.GetThoriumPlayer().buffScytheofUndoingTransformationActive;
		if (player.altFunctionUse != 2 && fullyTransformed)
		{
			return false;
		}
		return ((ModItem)this).CanAutoReuseItem(player);
	}

	public override void UseAnimation(Player player)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		bool fullyTransformed = player.GetThoriumPlayer().buffScytheofUndoingTransformationActive;
		if (player.altFunctionUse != 2 && fullyTransformed)
		{
			player.channel = (((ModItem)this).Item.channel = true);
			((ModItem)this).Item.UseSound = SoundID.Item71;
		}
		else if (player.altFunctionUse == 2 && fullyTransformed)
		{
			player.channel = (((ModItem)this).Item.channel = false);
			((ModItem)this).Item.UseSound = SoundID.Item73;
		}
		else
		{
			player.channel = (((ModItem)this).Item.channel = false);
			((ModItem)this).Item.UseSound = SoundID.Item1;
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		bool fullyTransformed = thoriumPlayer.buffScytheofUndoingTransformationActive;
		bool currentlyTransforming = thoriumPlayer.ItemScytheofUndoingTransformationOngoing;
		if (player.altFunctionUse != 2)
		{
			if (fullyTransformed)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center, Vector2.Zero, ModContent.ProjectileType<ScytheofUndoingPro2>(), damage, knockback * 1.5f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				return false;
			}
			return true;
		}
		if (!fullyTransformed && !currentlyTransforming && thoriumPlayer.itemScytheofUndoingCharge >= 100)
		{
			thoriumPlayer.ScytheofUndoingTransformStart(((Entity)player).direction, broadcast: true);
		}
		else if (fullyTransformed)
		{
			int offSet = ((((Entity)player).direction > 0) ? 30 : (-30));
			float dirSpeed = ((((Entity)player).direction > 0) ? 3f : (-3f));
			Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center.X + (float)offSet, ((Entity)player).Bottom.Y - 20f, dirSpeed, 0f, ModContent.ProjectileType<ScytheofUndoingPro3>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center, Vector2.Zero, type, damage / 2, knockback / 2f, ((Entity)player).whoAmI, 1f, 0f, 0f);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleScytheofUndoing, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(1786, 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<Blood>(), 30);
		donatorRecipe.AddIngredient(ModContent.ItemType<CursedCloth>(), 8);
		donatorRecipe.AddIngredient(547, 16);
		donatorRecipe.AddTile(26);
		donatorRecipe.Register();
	}
}

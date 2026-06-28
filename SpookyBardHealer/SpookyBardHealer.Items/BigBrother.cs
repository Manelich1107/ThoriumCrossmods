using System.IO;
using Microsoft.Xna.Framework;
using Spooky.Core;
using SpookyBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace SpookyBardHealer.Items;

public class BigBrother : ModItem, ICauldronOutput
{
	internal int damageMultiplier;

	internal Vector2? oldVelocity;

	private int comboCounter;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 98;
		((Entity)((ModItem)this).Item).height = 94;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.useTime = 36;
		((ModItem)this).Item.useAnimation = 36;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.value = Item.buyPrice(0, 20, 0, 0);
		((ModItem)this).Item.rare = ModLoader.GetMod("Spooky").Find<ModRarity>("SentientRarity").Type;
		((ModItem)this).Item.damage = 160;
		((ModItem)this).Item.knockBack = 6.5f;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.crit = 16;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SpookyBardHealer.Projectiles.BigBrother>();
		((ModItem)this).Item.shootSpeed = 1f;
		((ModItem)this).Item.scale = 1.25f;
	}

	public override void UpdateInventory(Player player)
	{
		if (Main.myPlayer == ((Entity)player).whoAmI && player.HeldItem.type != ((ModItem)this).Type)
		{
			comboCounter = 0;
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int z = Projectile.NewProjectile((IEntitySource)(object)source, position, oldVelocity ?? velocity, type, damage * (int)MathHelper.Max(1f, (float)damageMultiplier), knockback, ((Entity)player).whoAmI, (float)comboCounter, (float)((player.itemAnimationMax <= 0) ? ((ModItem)this).Item.useAnimation : ((player.itemAnimationMax > player.itemTimeMax) ? player.itemTimeMax : player.itemAnimationMax)), 0f);
			Main.projectile[z].originalDamage = damage;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
		if (comboCounter < 3 && damageMultiplier < 6)
		{
			damageMultiplier++;
		}
		if (++comboCounter > 3)
		{
			comboCounter = 0;
		}
		oldVelocity = null;
		return false;
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		Mod spooky = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && ModLoader.TryGetMod("Spooky", ref spooky))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("LightBringerWarhammer").Type, 1).AddIngredient(spooky.Find<ModItem>("SentientHeart").Type, 1)
				.AddTile((int)((ModBlockType)spooky.Find<ModTile>("Cauldron")).Type)
				.Register();
		}
	}

	public override float UseSpeedMultiplier(Player player)
	{
		if (comboCounter != 3)
		{
			if (comboCounter != 2)
			{
				return 1f;
			}
			return 0.5f;
		}
		return 3f;
	}

	public override bool MeleePrefix()
	{
		return true;
	}

	public override void NetSend(BinaryWriter writer)
	{
		writer.Write(comboCounter);
	}

	public override void NetReceive(BinaryReader reader)
	{
		comboCounter = reader.ReadInt32();
	}
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.Depths;
using ThoriumMod.Items.SummonItems;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "Ocarina" })]
public class ChronoOcarina : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Wind;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<ResourceMaximum>(2);
		Empowerments.AddInfo<ResourceRegen>(1);
	}

	public override void SetBardDefaults()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 32;
		base.InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.scale = 0.8f;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.UseSound = SoundID.Item42;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 50, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ChronoOcarinaPro2>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void ModifyInspirationCost(Player player, ref int cost)
	{
		if (player.altFunctionUse == 2)
		{
			cost = 5;
		}
	}

	public override void BardUseAnimation(Player player)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.UseSound = ((player.altFunctionUse == 2) ? SoundID.Item117 : SoundID.Item42);
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			velocity.X = (velocity.Y = 0f);
			position = Main.MouseWorld;
			type = ModContent.ProjectileType<ChronoOcarinaPro>();
			return;
		}
		Vector2 muzzleOffset = Vector2.Normalize(velocity) * 25f;
		if (MiscHelper.CanHitLine(position, position + muzzleOffset))
		{
			position += muzzleOffset;
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		int sigilProj = ModContent.ProjectileType<ChronoOcarinaPro>();
		if (player.altFunctionUse == 2)
		{
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile proj = Main.projectile[i];
				if (((Entity)proj).active && proj.owner == ((Entity)player).whoAmI && (proj.type == sigilProj || proj.type == ModContent.ProjectileType<ForestOcarinaPro>()))
				{
					proj.Kill();
					proj.netUpdate = true;
				}
			}
		}
		else
		{
			for (int j = 0; j < Main.maxProjectiles; j++)
			{
				Projectile proj2 = Main.projectile[j];
				if (((Entity)proj2).active && proj2.owner == ((Entity)player).whoAmI && proj2.type == sigilProj)
				{
					Vector2 speed = Utils.SafeNormalize(Main.MouseWorld - ((Entity)proj2).Center, -Vector2.UnitY) * ((ModItem)this).Item.shootSpeed;
					Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)proj2).Center, speed * 0.75f, type, (int)((float)damage * 0.5f), knockback * 0.75f, ((Entity)player).whoAmI, 0f, 0f, 0f);
					Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)proj2).Center, speed, type, (int)((float)damage * 0.5f), knockback * 0.75f, ((Entity)player).whoAmI, 0f, 0f, 0f);
					Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)proj2).Center, speed * 1.25f, type, (int)((float)damage * 0.5f), knockback * 0.75f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				}
			}
		}
		return true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<LivingLeaf>(), 1);
		obj.AddIngredient(175, 1);
		obj.AddIngredient(ModContent.ItemType<AquaiteBar>(), 1);
		obj.AddIngredient(521, 1);
		obj.AddIngredient(3783, 1);
		obj.AddIngredient(520, 1);
		obj.AddTile(134);
		obj.Register();
	}
}

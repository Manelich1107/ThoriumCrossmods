using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Summon;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.SummonItems;

[LegacyName(new string[] { "LivingWoodSprout" })]
public class LivingWoodAcorn : ModItem
{
	public override void SetStaticDefaults()
	{
		ThoriumCacheHandler.FamiliarItemIDCache.Add(((ModItem)this).Item.type);
		Sets.StaffMinionSlotsRequired[((ModItem)this).Item.type] = 0f;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.damage = 10;
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.useTime = 8;
		((ModItem)this).Item.useAnimation = 8;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 10, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<LivingWoodAcornPro>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override bool AltFunctionUse(Player player)
	{
		if (!player.GetThoriumPlayer().TryGetFamiliar(out var _))
		{
			return false;
		}
		return true;
	}

	public override float UseSpeedMultiplier(Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (player.altFunctionUse == 2)
		{
			return 1f;
		}
		return thoriumPlayer.itemFamiliarStage switch
		{
			FamiliarStage.Rally => 1f, 
			FamiliarStage.Target => 1f, 
			FamiliarStage.Attack => 0.25f, 
			FamiliarStage.Ability => 0.15f, 
			_ => 1f, 
		};
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (player.altFunctionUse == 2)
		{
			SoundEngine.PlaySound(ref SoundID.MenuTick, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			thoriumPlayer.itemFamiliarFade = 1.8f;
			MiscHelper.CycleEnum(ref thoriumPlayer.itemFamiliarStage);
		}
		else
		{
			if (!thoriumPlayer.TryGetFamiliar(out var familiar) || familiar.type != type)
			{
				SoundEngine.PlaySound(ref SoundID.Item44, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
				player.GetThoriumPlayer().DespawnAllFamiliars();
				player.AddBuff(ModContent.BuffType<LivingWoodAcornBuff>(), 3600, true, false);
				thoriumPlayer.itemFamiliarFade = 1.8f;
				Projectile.NewProjectileDirect((IEntitySource)(object)source, position, velocity, type, damage, knockback, Main.myPlayer, 0f, 0f, 0f).originalDamage = ((ModItem)this).Item.damage;
				return false;
			}
			if (!(familiar.ModProjectile is LivingWoodAcornPro sapling))
			{
				return false;
			}
			if (thoriumPlayer.itemFamiliarStage == FamiliarStage.Rally)
			{
				if (thoriumPlayer.GetFamiliarRally(out var _))
				{
					thoriumPlayer.SetFamiliarRally(Vector2.Zero, broadcast: true);
					SoundEngine.PlaySound(ref SoundID.Item44, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
				}
				else
				{
					player.ThoriumFindSentryRestingSpot(type, out position);
					thoriumPlayer.SetFamiliarRally(position, broadcast: true);
					SoundEngine.PlaySound(ref SoundID.Camera, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
				}
			}
			else if (thoriumPlayer.itemFamiliarStage == FamiliarStage.Target)
			{
				SoundEngine.PlaySound(ref SoundID.Item24, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
				player.MinionNPCTargetAim(false);
			}
			else if (thoriumPlayer.itemFamiliarStage == FamiliarStage.Attack)
			{
				familiar.spriteDirection = Utils.ToDirectionInt(Main.MouseWorld.X < ((Entity)familiar).Center.X);
				sapling.doSpecialAttack = true;
				familiar.NetSync();
			}
			else if (thoriumPlayer.itemFamiliarStage == FamiliarStage.Ability)
			{
				familiar.spriteDirection = Utils.ToDirectionInt(Main.MouseWorld.X < ((Entity)familiar).Center.X);
				sapling.doSpecialAbility = true;
				familiar.NetSync();
			}
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(75, 3);
		obj.AddIngredient(ModContent.ItemType<LivingLeaf>(), 10);
		obj.AddIngredient(9, 10);
		obj.AddTile(18);
		obj.Register();
	}
}

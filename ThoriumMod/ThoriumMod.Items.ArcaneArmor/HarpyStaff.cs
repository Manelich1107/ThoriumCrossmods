using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Summon;
using ThoriumMod.Items.SummonItems;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.ArcaneArmor;

public class HarpyStaff : ModItem
{
	public override void SetStaticDefaults()
	{
		ThoriumCacheHandler.FamiliarItemIDCache.Add(((ModItem)this).Item.type);
		Sets.StaffMinionSlotsRequired[((ModItem)this).Item.type] = 0f;
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.damage = 20;
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.useTime = 8;
		((ModItem)this).Item.useAnimation = 8;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 10, 0);
		((ModItem)this).Item.rare = -1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<HarpyStaffPro>();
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
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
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
				player.AddBuff(ModContent.BuffType<HarpyStaffBuff>(), 3600, true, false);
				thoriumPlayer.itemFamiliarFade = 1.8f;
				Projectile.NewProjectileDirect((IEntitySource)(object)source, position, velocity, type, damage, knockback, Main.myPlayer, 0f, 0f, 0f).originalDamage = ((ModItem)this).Item.damage;
				return false;
			}
			if (!(familiar.ModProjectile is HarpyStaffPro harpy))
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
					thoriumPlayer.SetFamiliarRally(Main.MouseWorld, broadcast: true);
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
				SoundEngine.PlaySound(ref SoundID.Item17, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
				familiar.spriteDirection = Utils.ToDirectionInt(Main.MouseWorld.X < ((Entity)familiar).Center.X);
				thoriumPlayer.SetFamiliarRally(Main.MouseWorld, broadcast: true);
				harpy.doSpecialAttack = true;
				familiar.NetSync();
			}
			else if (thoriumPlayer.itemFamiliarStage == FamiliarStage.Ability)
			{
				familiar.spriteDirection = Utils.ToDirectionInt(Main.MouseWorld.X < ((Entity)familiar).Center.X);
				harpy.doSpecialAbility = true;
				familiar.NetSync();
			}
		}
		return false;
	}
}

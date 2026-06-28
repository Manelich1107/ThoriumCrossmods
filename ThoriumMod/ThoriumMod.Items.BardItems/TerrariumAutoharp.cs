using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.Terrarium;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Rarities;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

public class TerrariumAutoharp : BardItem
{
	public static LocalizedText VarietyText { get; private set; }

	public override BardInstrumentType InstrumentType => BardInstrumentType.Electronic;

	public override bool EmpowerOnUse => false;

	public override void SetStaticDefaults()
	{
		VarietyText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Variety", (Func<string>)null);
	}

	public override void SetBardDefaults()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 72;
		base.InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 7;
		((ModItem)this).Item.useAnimation = 7;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 13, 50, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<TerrariumRarity>();
		((ModItem)this).Item.UseSound = ThoriumSounds.Autoharp_Sound;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TerrariumAutoharpPro>();
		((ModItem)this).Item.shootSpeed = 8f;
		((ModItem)this).Item.scale = 0.85f;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		int choice = Main.rand.Next(6);
		Vector2 muzzleOffset = Vector2.Normalize(velocity);
		muzzleOffset = muzzleOffset * 6f + Utils.RotatedBy(muzzleOffset, (double)((float)Math.PI / 2f * (float)((Entity)player).direction), default(Vector2)) * -12f + Utils.RotatedBy(muzzleOffset, (double)(0.25f * (float)choice * (float)((Entity)player).direction), default(Vector2)) * 26f;
		muzzleOffset *= ((ModItem)this).Item.scale;
		if (MiscHelper.CanHitLine(position, position + muzzleOffset))
		{
			position += muzzleOffset;
		}
		float spread = 0.5f;
		float randomAngle = (Utils.NextFloat(Main.rand) - 0.5f) * spread;
		float randomSpeed = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
		Projectile.NewProjectile((IEntitySource)(object)source, position, Utils.RotatedBy(velocity, (double)randomAngle, default(Vector2)) * randomSpeed, type, damage, knockback, ((Entity)player).whoAmI, (float)choice, 0f, 0f);
		NetApplyEmpowerments(player, BitsByte.op_Implicit((byte)choice));
		return false;
	}

	public override void ModifyEmpowermentPool(Player player, Player target, EmpowermentPool empPool)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		byte[] empList = new byte[6]
		{
			EmpowermentLoader.EmpowermentType<Damage>(),
			EmpowermentLoader.EmpowermentType<AttackSpeed>(),
			EmpowermentLoader.EmpowermentType<CriticalStrikeChance>(),
			EmpowermentLoader.EmpowermentType<MovementSpeed>(),
			EmpowermentLoader.EmpowermentType<DamageReduction>(),
			EmpowermentLoader.EmpowermentType<Defense>()
		};
		empPool.Add(empList[BitsByte.op_Implicit(NetInfo)], 1);
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-12f, 0f);
	}

	public override void BardModifyTooltips(List<TooltipLine> list)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		int index3 = -1;
		for (int m = 0; m < list.Count; m++)
		{
			if (list[m].Name.Equals("Tooltip0"))
			{
				index3 = m;
				break;
			}
		}
		if (index3 != -1)
		{
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "Empowerment_0", ((object)VarietyText).ToString() + " " + MiscHelper.TenToRoman(1)));
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "ItemTopTooltipText", ((object)EmpowermentLoader.ItemTopTooltipText).ToString())
			{
				OverrideColor = new Color(140, 250, 180)
			});
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<TerrariumCore>(), 9);
		obj.AddTile(412);
		obj.Register();
	}
}

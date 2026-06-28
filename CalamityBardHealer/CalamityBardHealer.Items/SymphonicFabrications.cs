using System;
using System.Collections.Generic;
using System.IO;
using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace CalamityBardHealer.Items;

public class SymphonicFabrications : BardItem
{
	private int comboCounter = -1;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)5;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetBardDefaults()
	{
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 108;
		((Entity)((ModItem)this).Item).height = 66;
		((ModItem)this).Item.holdStyle = 5;
		((ModItem)this).Item.useStyle = 12;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.damage = 211;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 3.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 30, 0, 0);
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).Item.rare = calamity.Find<ModRarity>("BurnishedAuric").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 11;
		}
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 6f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SymphonicExoMissile>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		Item item = ((ModItem)this).Item;
		SoundStyle value = default(SoundStyle);
		((SoundStyle)(ref value))._002Ector("CalamityBardHealer/Sounds/FlightoftheGoliath", (SoundType)0);
		((SoundStyle)(ref value)).SoundLimitBehavior = (SoundLimitBehavior)1;
		((SoundStyle)(ref value)).MaxInstances = 5;
		item.UseSound = value;
		((BardItem)this).InspirationCost = 2;
	}

	public override void BardHoldItem(Player player)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		int p = ModContent.ProjectileType<ExoSurroundSound>();
		int z = player.ownedProjectileCounts[p];
		if (z < 2 && Main.myPlayer == ((Entity)player).whoAmI)
		{
			z = Projectile.NewProjectile(player.GetSource_ItemUse(((ModItem)this).Item, (string)null), player.MountedCenter, ((Entity)player).velocity, p, player.GetWeaponDamage(((ModItem)this).Item, false), ((ModItem)this).Item.knockBack, ((Entity)player).whoAmI, (float)z, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		if (++comboCounter > 10)
		{
			comboCounter = 0;
		}
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			for (int i = -1; i <= 1; i++)
			{
				int c = comboCounter - i;
				if (c < 0)
				{
					c += 10;
				}
				if (c > 10)
				{
					c -= 10;
				}
				position += new Vector2((float)(Main.rand.Next(8, 36) * ((Entity)player).direction), (float)Main.rand.Next(-2, 13));
				int p = Projectile.NewProjectile((IEntitySource)(object)source, position, Utils.RotatedBy(Vector2.UnitX, (double)(player.fullRotation + MathHelper.ToRadians((float)i * 15f) - Utils.NextFloat(Main.rand, (float)Math.PI / 4f) * 0.2f), default(Vector2)) * (float)((Entity)player).direction * ((Vector2)(ref velocity)).Length(), type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, (float)c);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		for (int j = 0; j < 255; j++)
		{
			if (((Entity)Main.player[j]).active && ((Entity)Main.player[j]).Distance(((Entity)player).Center) < (float)(player.GetModPlayer<ThoriumPlayer>().bardRangeBoost + 500))
			{
				((BardItem)this).NetApplyEmpowerments(Main.player[j], BitsByte.op_Implicit((byte)comboCounter));
			}
		}
		return false;
	}

	public override void ModifyEmpowermentPool(Player player, Player target, EmpowermentPool empPool)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		byte[] empList = new byte[11]
		{
			EmpowermentLoader.EmpowermentType<Damage>(),
			EmpowermentLoader.EmpowermentType<AttackSpeed>(),
			EmpowermentLoader.EmpowermentType<CriticalStrikeChance>(),
			EmpowermentLoader.EmpowermentType<JumpHeight>(),
			EmpowermentLoader.EmpowermentType<MovementSpeed>(),
			EmpowermentLoader.EmpowermentType<InvincibilityFrames>(),
			EmpowermentLoader.EmpowermentType<DamageReduction>(),
			EmpowermentLoader.EmpowermentType<Defense>(),
			EmpowermentLoader.EmpowermentType<ResourceRegen>(),
			EmpowermentLoader.EmpowermentType<ResourceConsumptionChance>(),
			EmpowermentLoader.EmpowermentType<ResourceMaximum>()
		};
		empPool.Add(empList[BitsByte.op_Implicit(base.NetInfo)], (byte)4);
	}

	public override void BardModifyTooltips(List<TooltipLine> list)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		int index = -1;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].Name.Contains("Tooltip"))
			{
				index = i;
			}
		}
		if (index != -1)
		{
			list.Insert(index + 1, new TooltipLine(((ModType)this).Mod, "transformationText", "Variety IV"));
			list.Insert(index + 1, new TooltipLine(((ModType)this).Mod, "transformationText", "Playing empowers players with bonus:")
			{
				OverrideColor = new Color(140, 250, 180)
			});
		}
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<WulfrumMegaphone>(), 1).AddIngredient(thorium.Find<ModItem>("TerrariumAutoharp").Type, 1)
				.AddIngredient(thorium.Find<ModItem>("BlackMIDI").Type, 1)
				.AddIngredient(ModContent.ItemType<FeralKeytar>(), 1)
				.AddIngredient(ModContent.ItemType<FlightoftheGoliath>(), 1)
				.AddIngredient(ModContent.ItemType<NoisebringerGoliath>(), 1)
				.AddIngredient(calamity.Find<ModItem>("MiracleMatter").Type, 1)
				.AddTile((int)((ModBlockType)calamity.Find<ModTile>("DraedonsForge")).Type)
				.Register();
		}
	}

	public override void UseItemFrame(Player player)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		float attackTime = (float)player.itemAnimation / (float)player.itemAnimationMax;
		if (attackTime < 0.3f && attackTime > 0.1f)
		{
			player.compositeBackArm.stretch = (CompositeArmStretchAmount)2;
		}
		else if (attackTime < 0.8f && attackTime > 0.5f)
		{
			player.compositeBackArm.stretch = (CompositeArmStretchAmount)0;
		}
		else
		{
			player.compositeBackArm.stretch = (CompositeArmStretchAmount)3;
		}
		player.compositeBackArm.rotation -= Utils.RotatedBy(Vector2.UnitY, (double)(attackTime * (float)Math.PI), default(Vector2)).X * ((float)Math.PI / 4f) / 3f * (float)((Entity)player).direction;
		((ModItem)this).HoldItemFrame(player);
	}

	public override void NetSend(BinaryWriter writer)
	{
		writer.Write(comboCounter);
	}

	public override void NetReceive(BinaryReader reader)
	{
		comboCounter = reader.ReadInt32();
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += new Vector2(-24f, 32f) * player.Directions;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}
}

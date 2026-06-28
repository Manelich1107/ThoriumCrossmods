using System;
using Microsoft.Xna.Framework;
using SOTSBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Sounds;

namespace SOTSBardHealer.Items;

public class ChoirofOne : BigInstrumentItemBase, VoidHybrid
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public int VoidCost => 3 * (4 - (int)MathHelper.Clamp((float)(int)BitsByte.op_Implicit(((BardItem)this).NetInfo), 1f, 3f));

	public override int InspirationCostOnFail => 0;

	public override void SafeSetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		((BardItem)this).Empowerments.AddInfo<FlightTime>((byte)4, 0);
		((BardItem)this).Empowerments.AddInfo<AttackSpeed>((byte)4, 0);
		((BardItem)this).Empowerments.AddInfo<InvincibilityFrames>((byte)4, 0);
		((BardItem)this).Empowerments.AddInfo<ResourceMaximum>((byte)4, 0);
		((BardItem)this).Empowerments.AddInfo<ResourceRegen>((byte)4, 0);
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Item.type] = true;
	}

	public override void SafeSetBardDefaults()
	{
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 84;
		((Entity)((ModItem)this).Item).height = 38;
		if (!ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 3;
		}
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.useTime = 16;
		((ModItem)this).Item.useAnimation = 16;
		Mod thorium = default(Mod);
		((ModItem)this).Item.damage = ((ModLoader.TryGetMod("ThoriumRework", ref thorium) && (bool)thorium.Call(new object[1] { "ArePrimordialsRetiered" })) ? 198 : 96);
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 7.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 20, 0, 0);
		((ModItem)this).Item.rare = ModLoader.GetMod("ThoriumMod").Find<ModRarity>("BloodOrangeRarity").Type;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 12f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SOTSBardHealer.Projectiles.ChoirofOne>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.Flute_Sound;
	}

	public override void SafeBardShoot(int success, int level, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			position += Vector2.Normalize(velocity) * 64f;
			if (player.altFunctionUse == 2)
			{
				position += Utils.RotatedBy(Vector2.Normalize(velocity), (double)((float)Main.rand.Next(4) * ((float)Math.PI / 2f)), default(Vector2)) * 12f - Utils.RotatedBy(Vector2.UnitY, (double)Utils.ToRotation(velocity), default(Vector2)) * 6f * (float)((Entity)player).direction;
			}
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity * ((player.altFunctionUse == 2) ? 1.25f : 1f), type, damage, knockback, ((Entity)player).whoAmI, (float)level, (player.altFunctionUse == 2) ? 0f : 1f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			if (player.altFunctionUse != 2)
			{
				p = Projectile.NewProjectile((IEntitySource)(object)source, position - Utils.RotatedBy(Vector2.UnitY, (double)Utils.ToRotation(velocity), default(Vector2)) * 6f * (float)((Entity)player).direction, velocity, type, damage, knockback, ((Entity)player).whoAmI, (float)level, -1f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
		}
	}

	public override void ModifyEmpowerment(ThoriumPlayer player, ThoriumPlayer target, byte type, ref byte level, ref short duration)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		duration += 120;
		level = BitsByte.op_Implicit(((BardItem)this).NetInfo);
		level++;
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("InfernoEssence").Type, 1).AddIngredient(thorium.Find<ModItem>("DeathEssence").Type, 1)
				.AddIngredient(thorium.Find<ModItem>("OceanEssence").Type, 1)
				.AddTile(412)
				.Register();
		}
	}

	public override bool? BardUseItem(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.useTime = 4;
			((ModItem)this).Item.useAnimation = 4;
		}
		else
		{
			((ModItem)this).Item.useTime = 16;
			((ModItem)this).Item.useAnimation = 16;
		}
		return ((BardItem)this).BardUseItem(player);
	}

	public override void UseItemFrame(Player player)
	{
		((ModItem)this).HoldItemFrame(player);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation -= Utils.RotatedBy(new Vector2((float)(ModLoader.HasMod("Look") ? 4 : 6), (float)(ModLoader.HasMod("Look") ? 2 : 4)) * player.Directions, (double)player.itemRotation, default(Vector2));
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}
}

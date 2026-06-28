using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;

namespace RagnarokMod.Items.TestingOnly;

public class MaxEmpowermentTester : BardItem
{
	public override string Texture => "ThoriumMod/Items/ZRemoved/TesterEmpowerment";

	public override void SetStaticDefaults()
	{
		base.Empowerments.AddInfo<FlatDamage>((byte)10, 0);
		base.Empowerments.AddInfo<Damage>((byte)10, 0);
		base.Empowerments.AddInfo<AttackSpeed>((byte)10, 0);
		base.Empowerments.AddInfo<CriticalStrikeChance>((byte)10, 0);
		base.Empowerments.AddInfo<JumpHeight>((byte)10, 0);
		base.Empowerments.AddInfo<MovementSpeed>((byte)10, 0);
		base.Empowerments.AddInfo<FlightTime>((byte)10, 0);
		base.Empowerments.AddInfo<AquaticAbility>((byte)10, 0);
		base.Empowerments.AddInfo<InvincibilityFrames>((byte)10, 0);
		base.Empowerments.AddInfo<Defense>((byte)10, 0);
		base.Empowerments.AddInfo<DamageReduction>((byte)10, 0);
		base.Empowerments.AddInfo<ResourceRegen>((byte)10, 0);
		base.Empowerments.AddInfo<ResourceMaximum>((byte)10, 0);
		base.Empowerments.AddInfo<ResourceConsumptionChance>((byte)10, 0);
		base.Empowerments.AddInfo<ResourceGrabRange>((byte)10, 0);
		base.Empowerments.AddInfo<LifeRegeneration>((byte)10, 0);
		base.Empowerments.AddInfo<EmpowermentProlongation>((byte)10, 0);
		((ModItem)this).Item.ResearchUnlockCount = 0;
	}

	public override void SetBardDefaults()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = -1;
		((ModItem)this).Item.UseSound = ThoriumSounds.String_Sound;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<AcousticWave>();
		((ModItem)this).Item.shootSpeed = 5f;
	}
}

using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;

namespace ThoriumMod.Items.ZRemoved;

public class TesterEmpowerment : BardItem
{
	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<FlatDamage>(3);
		Empowerments.AddInfo<Damage>(3);
		Empowerments.AddInfo<AttackSpeed>(3);
		Empowerments.AddInfo<CriticalStrikeChance>(3);
		Empowerments.AddInfo<JumpHeight>(3);
		Empowerments.AddInfo<MovementSpeed>(3);
		Empowerments.AddInfo<FlightTime>(3);
		Empowerments.AddInfo<AquaticAbility>(3);
		Empowerments.AddInfo<InvincibilityFrames>(3);
		Empowerments.AddInfo<Defense>(3);
		Empowerments.AddInfo<DamageReduction>(3);
		Empowerments.AddInfo<ResourceRegen>(3);
		Empowerments.AddInfo<ResourceMaximum>(3);
		Empowerments.AddInfo<ResourceConsumptionChance>(3);
		Empowerments.AddInfo<ResourceGrabRange>(3);
		Empowerments.AddInfo<LifeRegeneration>(3);
		Empowerments.AddInfo<EmpowermentProlongation>(3);
		((ModItem)this).Item.ResearchUnlockCount = 0;
	}

	public override void SetBardDefaults()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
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

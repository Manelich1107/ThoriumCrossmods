using CalamityMod.Items;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles;
using RagnarokMod.Projectiles.BardPro.Percussion;
using RagnarokMod.Riffs;
using RagnarokMod.Riffs.RiffTypes;
using RagnarokMod.Sounds;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace RagnarokMod.Items.BardItems.Percussion;

public class FungalCastanets : RiffInstrumentBase
{
	private static readonly bool[] StepFires = new bool[17]
	{
		true, true, true, true, false, true, true, true, true, false,
		true, true, true, true, false, true, true
	};

	private static readonly bool[] StepIsHeavy = new bool[17]
	{
		false, false, false, false, false, false, false, false, false, false,
		false, false, false, false, false, true, true
	};

	public int RhythmStep = 0;

	public int FireCount = 0;

	public bool CurrentStepFires => StepFires[RhythmStep];

	public bool IsHeavyStep => StepIsHeavy[RhythmStep];

	public int CurrentSide => FireCount % 2;

	public override bool PlayDuringRiff => true;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override SoundStyle RiffSound => RagnarokModSounds.InfestationRiff;

	public override SoundStyle NormalSound => (RhythmStep % 5 == 0 && !IsHeavyStep) ? RagnarokModSounds.none : RagnarokModSounds.castanetClick;

	public override byte RiffType => RiffLoader.RiffType<InfestationRiff>();

	public override void SetStaticDefaults()
	{
		((BardItem)this).Empowerments.AddInfo<MovementSpeed>((byte)2, 0);
		((BardItem)this).Empowerments.AddInfo<JumpHeight>((byte)1, 0);
		((BardItem)this).Empowerments.AddInfo<Defense>((byte)1, 0);
	}

	public override void SetBardDefaults()
	{
		((ModItem)this).Item.damage = 20;
		((BardItem)this).InspirationCost = 0;
		((Entity)((ModItem)this).Item).width = 44;
		((Entity)((ModItem)this).Item).height = 42;
		((ModItem)this).Item.useTime = 8;
		((ModItem)this).Item.useAnimation = 8;
		((ModItem)this).Item.useStyle = 11;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityLimeBuyPrice;
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<NoProj>();
		((ModItem)this).Item.shootSpeed = 8f;
	}

	public override void SafeBardHoldItem(Player player)
	{
		if (player.itemAnimation == 0)
		{
			RhythmStep = 0;
			FireCount = 0;
		}
		((BardItem)this).InspirationCost = ((RhythmStep % 5 == 0 || IsHeavyStep) ? 1 : 0);
	}

	public override float PlayingSpeedMultiplier(Player player)
	{
		if (IsHeavyStep)
		{
			return 0.33f;
		}
		if (RhythmStep == 14)
		{
			return 0.3f;
		}
		if (!CurrentStepFires)
		{
			return 0.5f;
		}
		return 1f;
	}

	public override bool SafeRiffBardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		int sporeType = ModContent.ProjectileType<FungalSpore>();
		int clickType = ModContent.ProjectileType<FungalCastanetClick>();
		FireCount++;
		if (CurrentStepFires)
		{
			if (IsHeavyStep)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Zero, clickType, (int)((float)damage * 1.5f), knockback * 1.5f, ((Entity)player).whoAmI, 0f, 1f, 0f);
				Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Zero, clickType, (int)((float)damage * 1.5f), knockback * 1.5f, ((Entity)player).whoAmI, 1f, 1f, 0f);
				for (int side = -1; side <= 1; side += 2)
				{
					for (int i = -2; i <= 2; i++)
					{
						float angle = MathHelper.ToRadians((float)i * 15f);
						Vector2 dir = Utils.SafeNormalize(Utils.RotatedBy(new Vector2((float)(((Entity)player).direction * side), -0.3f), (double)angle, default(Vector2)), Vector2.UnitX) * 14f;
						Projectile.NewProjectile((IEntitySource)(object)source, position, dir, sporeType, (int)((float)damage * 0.7f), 1f, ((Entity)player).whoAmI, 0f, 0f, 0f);
					}
				}
			}
			else
			{
				Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Zero, clickType, damage, knockback, ((Entity)player).whoAmI, (float)CurrentSide, 0f, 0f);
			}
		}
		if (RhythmStep > 15)
		{
			RhythmStep = 0;
		}
		else
		{
			RhythmStep++;
		}
		return false;
	}
}

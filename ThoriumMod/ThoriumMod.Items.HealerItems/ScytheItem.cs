using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Items;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.HealerItems;

public abstract class ScytheItem : ThoriumItem
{
	/// <summary>
	/// The amount of soul charges generated on first hit. Programmatically matched to the projectile this scythe shoots
	/// </summary>
	public int scytheSoulCharge;

	/// <summary>
	/// Matches a projectile type to a non-zero scythe charge from the item it spawns from
	/// </summary>
	public static Dictionary<int, int> ProToScytheCharge { get; internal set; }

	public static void PostSetupContent()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		ProToScytheCharge = new Dictionary<int, int>();
		for (int i = ItemID.Count; i < ItemLoader.ItemCount; i++)
		{
			try
			{
				Item val = new Item();
				val.SetDefaults(i, true, (ItemVariant)null);
				ModItem mItem = val.ModItem;
				int shoot = val.shoot;
				if (shoot > 0 && mItem is ScytheItem { scytheSoulCharge: var charge } && charge > 0)
				{
					ProToScytheCharge.Add(shoot, charge);
				}
			}
			catch
			{
			}
		}
	}

	public static int GetScytheChargeFromPro(int proType)
	{
		if (ProToScytheCharge == null)
		{
			return 0;
		}
		if (ProToScytheCharge.TryGetValue(proType, out var charge))
		{
			return charge;
		}
		return 0;
	}

	public override void Unload()
	{
		ProToScytheCharge = null;
	}

	/// <summary>
	/// Call to set all common static arrays a scythe belongs to
	/// </summary>
	public void SetStaticDefaultsToScythe()
	{
	}

	/// <summary>
	/// Call to set all common stats of a scythe. Does not set damage, rarity, width, height, shoot, and scytheSoulCharge
	/// </summary>
	public void SetDefaultsToScythe()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		scytheSoulCharge = 0;
		isHealer = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.knockBack = 6.5f;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shootSpeed = 0.1f;
	}
}

using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items;

public abstract class NeedleItemBase : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		SafeSetStaticDefaults();
	}

	/// <summary>
	/// Use this instead of SetStaticDefaults
	/// </summary>
	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		isThrower = true;
		isThrowerNeedle = true;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		SafeSetDefaults();
	}

	/// <summary>
	/// Use this instead of SetDefaults
	/// </summary>
	public virtual void SafeSetDefaults()
	{
	}

	public override float UseSpeedMultiplier(Player player)
	{
		if (player.GetThoriumPlayer().statThrowingNeedlesCurrent > 0 && player.altFunctionUse != 2)
		{
			return 3f;
		}
		if (player.altFunctionUse != 2)
		{
			return 0.75f;
		}
		return 1.5f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void UseAnimation(Player player)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.useStyle = 12;
			((ModItem)this).Item.UseSound = SoundID.Item19;
		}
		else
		{
			((ModItem)this).Item.useStyle = 1;
			((ModItem)this).Item.UseSound = SoundID.Item1;
		}
	}

	public override bool CanUseItem(Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (player.altFunctionUse == 2)
		{
			return thoriumPlayer.statThrowingNeedlesCurrent < thoriumPlayer.statThrowingNeedlesMax;
		}
		return base.CanUseItem(player);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (player.altFunctionUse == 2)
		{
			if (thoriumPlayer.statThrowingNeedlesCurrent < thoriumPlayer.statThrowingNeedlesMax)
			{
				thoriumPlayer.statThrowingNeedlesCurrent++;
				if (thoriumPlayer.statThrowingNeedlesCurrent == thoriumPlayer.statThrowingNeedlesMax)
				{
					SoundEngine.PlaySound(ref SoundID.MaxMana, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
					for (int i = 0; i < 10; i++)
					{
						int num = Dust.NewDust(((Entity)player).Center + new Vector2((float)(((Entity)player).direction * 6 + ((((Entity)player).direction == -1) ? (-10) : 0)), -14f), 10, 16, 45, 0f, 0f, 255, new Color(255, 100, 0, 127), (float)Main.rand.Next(10, 16) * 0.1f);
						Main.dust[num].noLight = true;
						Main.dust[num].noGravity = true;
						Dust obj = Main.dust[num];
						obj.velocity *= 0.5f;
					}
				}
			}
			return false;
		}
		if (thoriumPlayer.statThrowingNeedlesCurrent > 0)
		{
			thoriumPlayer.statThrowingNeedlesCurrent--;
		}
		else
		{
			knockback *= 2f;
		}
		return true;
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		if (!isThrower || !isThrowerNeedle)
		{
			return;
		}
		ThoriumPlayer modPlayer = Main.LocalPlayer.GetThoriumPlayer();
		int index3 = -1;
		for (int m = 0; m < tooltips.Count; m++)
		{
			if (tooltips[m].Name.Equals("Tooltip0"))
			{
				index3 = m;
				break;
			}
		}
		tooltips.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "ThrowerAmount", "Hold right click to store up to [c/faa505:" + modPlayer.statThrowingNeedlesMax + "] needles"));
	}
}

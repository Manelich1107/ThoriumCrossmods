using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items;

public abstract class TorchItemBase : ModItem
{
	public abstract Vector3 TorchColor { get; }

	public virtual bool IsWaterTorch => false;

	public virtual int HeldDustType => 199;

	public sealed override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = 5353;
		Sets.SingleUseInGamepad[((ModItem)this).Type] = true;
		Sets.Torches[((ModItem)this).Type] = true;
		if (IsWaterTorch)
		{
			Sets.WaterTorches[((ModItem)this).Type] = true;
		}
		((ModItem)this).Item.ResearchUnlockCount = 100;
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 10;
		((Entity)((ModItem)this).Item).height = 12;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.holdStyle = 1;
		((ModItem)this).Item.noWet = !IsWaterTorch;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useAnimation = 15;
		((ModItem)this).Item.useTime = 10;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.flame = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 40);
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public override void HoldItem(Player player)
	{
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		if (!IsWaterTorch && ((Entity)player).wet)
		{
			return;
		}
		if (Utils.NextBool(Main.rand, (player.itemAnimation > 0) ? 7 : 30))
		{
			Dust dust = Dust.NewDustDirect(new Vector2(player.itemLocation.X + ((((Entity)player).direction == -1) ? (-16f) : 6f), player.itemLocation.Y - 14f * player.gravDir), 4, 4, HeldDustType, 0f, 0f, 100, default(Color), 1f);
			if (!Utils.NextBool(Main.rand, 3))
			{
				dust.noGravity = true;
			}
			dust.velocity *= 0.3f;
			dust.velocity.Y -= 1.5f;
			dust.position = player.RotatedRelativePoint(dust.position, false, true);
		}
		Lighting.AddLight(player.RotatedRelativePoint(new Vector2(player.itemLocation.X + 12f * (float)((Entity)player).direction + ((Entity)player).velocity.X, player.itemLocation.Y - 14f + ((Entity)player).velocity.Y), true, true), TorchColor);
	}

	public override void PostUpdate()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (IsWaterTorch || !((Entity)((ModItem)this).Item).wet)
		{
			Lighting.AddLight(((Entity)((ModItem)this).Item).Center, TorchColor);
		}
	}
}

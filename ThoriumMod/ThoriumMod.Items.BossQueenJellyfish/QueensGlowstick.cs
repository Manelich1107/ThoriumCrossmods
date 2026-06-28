using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.BossQueenJellyfish;

public class QueensGlowstick : ModItem
{
	public static Color GlowColor
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			float r = default(float);
			float g = default(float);
			float b = default(float);
			TorchID.TorchColor(15, ref r, ref g, ref b);
			return Color.Lerp(new Color(r, g, b), Color.White, 0.245f);
		}
	}

	public override void SetStaticDefaults()
	{
		Sets.Glowsticks[((ModItem)this).Type] = true;
	}

	public override void SetDefaults()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.mana = 10;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.useTime = 15;
		((ModItem)this).Item.useAnimation = 15;
		((ModItem)this).Item.holdStyle = 1;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noWet = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<QueensGlowstickPro>();
		((ModItem)this).Item.shootSpeed = 6f;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 50) * 1f;
	}

	public override void HoldStyle(Player player, Rectangle heldItemFrame)
	{
		player.itemLocation.X += -((Entity)player).direction * 10;
		player.itemLocation.Y += 4f;
	}

	public override void HoldItem(Player player)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = player.RotatedRelativePoint(new Vector2(player.itemLocation.X + 12f * (float)((Entity)player).direction + ((Entity)player).velocity.X, player.itemLocation.Y - 14f + ((Entity)player).velocity.Y), true, true);
		Color glowColor = GlowColor;
		Lighting.AddLight(val, ((Color)(ref glowColor)).ToVector3());
	}

	public override void PostUpdate()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Vector2 center = ((Entity)((ModItem)this).Item).Center;
		Color glowColor = GlowColor;
		Lighting.AddLight(center, ((Color)(ref glowColor)).ToVector3());
	}
}

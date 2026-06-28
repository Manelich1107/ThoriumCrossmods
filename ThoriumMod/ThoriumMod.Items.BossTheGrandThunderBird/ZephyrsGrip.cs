using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossTheGrandThunderBird;

[LegacyName(new string[] { "Zephyr, ZephyrFeather" })]
public class ZephyrsGrip : ModItem
{
	public override void SetDefaults()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 40, 0);
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.shootSpeed = 10f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ZephyrsGripPro>();
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.expert = true;
		((ModItem)this).Item.useStyle = 0;
		((ModItem)this).Item.useAnimation = 0;
		((ModItem)this).Item.useTime = 0;
	}

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.BasicInWorldDraw(spriteBatch, ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/ZephyrsGrip_Glow", (AssetRequestMode)2).Value, Color.White, rotation, scale);
	}
}

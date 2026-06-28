using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;
using ThoriumMod.Projectiles.Pets;

namespace ThoriumMod.UI;

internal class GlassShardFakeItemMouseoverUI : UIState
{
	internal static string drawString = string.Empty;

	internal static int itemRarity = 0;

	private void GetItemValues()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		Rectangle mouse = default(Rectangle);
		((Rectangle)(ref mouse))._002Ector((int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, 1, 1);
		for (int k = 0; k < Main.maxProjectiles; k++)
		{
			Projectile proj = Main.projectile[k];
			if (!((Entity)proj).active || proj.owner >= 255 || !((Entity)Main.player[proj.owner]).active || proj.type != ModContent.ProjectileType<GlassShardPro>() || !(proj.ModProjectile is GlassShardPro { FakeOngoing: not false } glassShard))
			{
				continue;
			}
			Rectangle bounds = glassShard.GetFakeItemBounds();
			if (((Rectangle)(ref mouse)).Intersects(bounds))
			{
				Item obj = ContentSamples.ItemsByType[glassShard.FakeItemType];
				drawString = Lang.GetItemNameValue(obj.type);
				int rare = obj.rare;
				if (obj.expert)
				{
					rare = -12;
				}
				if (obj.master)
				{
					rare = -13;
				}
				itemRarity = rare;
				break;
			}
		}
	}

	public override void Update(GameTime gameTime)
	{
		if (Main.hoverItemName != string.Empty || Main.LocalPlayer.mouseInterface)
		{
			drawString = string.Empty;
			return;
		}
		((UIElement)this).Update(gameTime);
		int lastMouseX = Main.lastMouseX;
		int lastMouseYbak = Main.lastMouseY;
		int mouseXbak = Main.mouseX;
		int mouseYbak = Main.mouseY;
		int screenWidthbak = Main.screenWidth;
		int screenHeightbak = Main.screenHeight;
		PlayerInput.SetZoom_Unscaled();
		PlayerInput.SetZoom_MouseInWorld();
		GetItemValues();
		Main.lastMouseX = lastMouseX;
		Main.lastMouseY = lastMouseYbak;
		Main.mouseX = mouseXbak;
		Main.mouseY = mouseYbak;
		Main.screenWidth = screenWidthbak;
		Main.screenHeight = screenHeightbak;
	}

	protected override void DrawSelf(SpriteBatch spriteBatch)
	{
		if (drawString != string.Empty)
		{
			Main.mouseText = true;
			Main.LocalPlayer.cursorItemIconEnabled = false;
			Main.instance.MouseTextHackZoom(drawString, itemRarity, (byte)0, (string)null);
			drawString = string.Empty;
		}
	}
}

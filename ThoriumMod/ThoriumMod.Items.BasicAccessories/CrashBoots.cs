using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BasicAccessories;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class CrashBoots : ThoriumItem
{
	public static readonly int MovementSpeed = 8;

	public static readonly int AccelerationSpeed = 5;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { MovementSpeed });

	public override void SetDefaults()
	{
		accDamage = "20 basic damage";
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 10, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		float movementIncrease = (float)MovementSpeed / 100f;
		float accelerationIncrease = (float)AccelerationSpeed / 100f;
		player.moveSpeed += movementIncrease + 0.003f * (float)thoriumPlayer.momentum;
		player.runAcceleration += accelerationIncrease + 0.00025f * (float)thoriumPlayer.momentum;
		if (!(((Entity)player).velocity.X > 0f) && !(((Entity)player).velocity.X < 0f))
		{
			return;
		}
		if (thoriumPlayer.momentum < 180)
		{
			if (thoriumPlayer.momentum > 30 && ((Entity)(object)player).IsOnStandableGround())
			{
				int num37 = Dust.NewDust(new Vector2(((Entity)player).position.X - 2f, ((Entity)player).position.Y + (float)((Entity)player).height - 2f), ((Entity)player).width + 4, 4, 6, 0f, 0f, 100, default(Color), 0.625f + 0.0125f * (float)thoriumPlayer.momentum);
				Main.dust[num37].noGravity = true;
				Main.dust[num37].noLight = true;
				Dust obj = Main.dust[num37];
				obj.velocity *= 0f;
			}
			thoriumPlayer.momentum++;
		}
		else if (((Entity)(object)player).IsOnStandableGround())
		{
			int num38 = Dust.NewDust(new Vector2(((Entity)player).position.X - 2f, ((Entity)player).position.Y + (float)((Entity)player).height - 2f), ((Entity)player).width + 4, 4, 174, 0f, 0f, 100, default(Color), 0.625f + 0.0075f * (float)thoriumPlayer.momentum);
			Main.dust[num38].noGravity = true;
			Main.dust[num38].noLight = true;
			Dust obj2 = Main.dust[num38];
			obj2.velocity *= 0f;
		}
	}
}

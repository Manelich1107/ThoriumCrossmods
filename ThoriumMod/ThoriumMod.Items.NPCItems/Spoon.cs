using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Consumable;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.NPCItems;

public class Spoon : ModItem
{
	public override void SetDefaults()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 15;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 46;
		((Entity)((ModItem)this).Item).height = 46;
		((ModItem)this).Item.useTime = 26;
		((ModItem)this).Item.useAnimation = 26;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 8f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = SoundID.Item1;
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (!((Entity)target).active && target.value > 0f && target.HasOnDeathEffects())
		{
			int meat = Item.NewItem(((Entity)player).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Hitbox, ModContent.ItemType<MeatSlab>(), 1, false, 0, false, false);
			if (Main.netMode == 1)
			{
				NetMessage.SendData(21, -1, -1, (NetworkText)null, meat, 1f, 0f, 0f, 0, 0, 0);
			}
		}
	}
}

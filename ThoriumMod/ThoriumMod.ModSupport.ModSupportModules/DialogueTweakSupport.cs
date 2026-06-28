using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.BasicAccessories;
using ThoriumMod.Items.Consumable;
using ThoriumMod.Items.DD;
using ThoriumMod.Items.SummonItems;
using ThoriumMod.Items.Tracker;
using ThoriumMod.ModSupport.Helpers;
using ThoriumMod.NPCs;

namespace ThoriumMod.ModSupport.ModSupportModules;

[Autoload(/*Could not decode attribute arguments.*/)]
public class DialogueTweakSupport : ModSupportModule
{
	public const string IconPath = "ThoriumMod/ModSupport/ModSupportModules/DialogueTweakIcons/";

	private static string[] RepellentTextures;

	private static string[] CookTextures;

	private static int[] CookItems;

	private static int WidestCookItemWidth;

	public override void Unload()
	{
		RepellentTextures = null;
		CookTextures = null;
		CookItems = null;
	}

	public DialogueTweakSupport()
		: base("DialogueTweak")
	{
	}

	private static void LoadRepellentTextures()
	{
		RepellentTextures = (from m in ModContent.GetContent<ModItem>()
			where m is RepellentItem
			select m.Texture).ToArray();
	}

	private static void LoadCookTextures()
	{
		int[] obj = new int[17]
		{
			1111, 1107, 1113, 68, 1330, 1108, 1112, 1110, 1109, 1114,
			183, 1291, 0, 0, 0, 0, 967
		};
		obj[12] = ModContent.ItemType<ManaBerry>();
		obj[13] = ModContent.ItemType<TheAlmightyRecipe>();
		obj[14] = ModContent.ItemType<BrewBlueprint>();
		obj[15] = ModContent.ItemType<LivingLeaf>();
		CookItems = obj;
		CookTextures = new string[CookItems.Length];
		WidestCookItemWidth = 0;
		for (int i = 0; i < CookItems.Length; i++)
		{
			int item = CookItems[i];
			string texture;
			int width;
			if (item < ItemID.Count)
			{
				Main.instance.LoadItem(item);
				texture = "Terraria/Images/Item_" + item;
				width = ((Entity)ContentSamples.ItemsByType[item]).width;
			}
			else
			{
				ModItem item2 = ItemLoader.GetItem(item);
				texture = item2.Texture;
				width = ((Entity)item2.Item).width;
			}
			if (width > WidestCookItemWidth)
			{
				WidestCookItemWidth = width;
			}
			CookTextures[i] = texture;
		}
	}

	private static string GetRepellentTexture()
	{
		int count = RepellentTextures.Length;
		int index = (int)Main.GameUpdateCount / 60 % count;
		return RepellentTextures[index];
	}

	private static string GetCookTexture()
	{
		int count = CookTextures.Length;
		int index = (int)Main.GameUpdateCount / 60 % count;
		return CookTextures[index];
	}

	private static Rectangle GetCookTextureFrame()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		int count = CookItems.Length;
		int index = (int)Main.GameUpdateCount / 60 % count;
		Texture2D val = default(Texture2D);
		Rectangle itemFrame = default(Rectangle);
		Main.GetItemDrawFrame(CookItems[index], ref val, ref itemFrame);
		return itemFrame;
	}

	public override void PostSetupContent()
	{
		LoadRepellentTextures();
		LoadCookTextures();
		DialogueTweakHelper.ReplaceButtonIcon(DialogueTweakHelper.ReplacementType.Shop, ModContent.NPCType<Tracker>(), () => "ThoriumMod/ModSupport/ModSupportModules/DialogueTweakIcons/TrackerShopButton");
		DialogueTweakHelper.ReplaceButtonIcon(DialogueTweakHelper.ReplacementType.Extra, ModContent.NPCType<Tracker>(), () => ((ModItem)ModContent.GetInstance<TrackerBoard>()).Texture);
		DialogueTweakHelper.ReplaceButtonIcon(DialogueTweakHelper.ReplacementType.Extra, ModContent.NPCType<ConfusedZombie>(), GetRepellentTexture);
		DialogueTweakHelper.ReplaceButtonIcon(DialogueTweakHelper.ReplacementType.Extra, ModContent.NPCType<Diverman>(), () => "ThoriumMod/ModSupport/ModSupportModules/DialogueTweakIcons/DivermanExtraButton");
		DialogueTweakHelper.ReplaceButtonIcon(DialogueTweakHelper.ReplacementType.Extra, ModContent.NPCType<DesertAcolyte>(), () => "ThoriumMod/ModSupport/ModSupportModules/DialogueTweakIcons/DesertAcolyteExtraButton");
		DialogueTweakHelper.ReplaceButtonIcon(DialogueTweakHelper.ReplacementType.Extra, ModContent.NPCType<Cobbler>(), () => ((ModItem)ModContent.GetInstance<TravelersBoots>()).Texture);
		DialogueTweakHelper.ReplaceButtonIcon(DialogueTweakHelper.ReplacementType.Extra, ModContent.NPCType<Cook>(), GetCookTexture, null, GetCookTextureFrame, () => 11 + WidestCookItemWidth);
		DialogueTweakHelper.ReplaceButtonIcon(DialogueTweakHelper.ReplacementType.Extra, ModContent.NPCType<Spiritualist>(), () => "ThoriumMod/ModSupport/ModSupportModules/DialogueTweakIcons/SpiritualistExtraButton");
	}
}

using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.ID;
using Terraria.UI;

namespace ThoriumMod.UI.Core;

internal abstract class ToggableUI : UIState
{
	public bool Visible;

	public virtual void ToggleUI(UserInterface theInterface, UIState uiStateInstance = null)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (uiStateInstance == null)
		{
			uiStateInstance = (UIState)(object)this;
		}
		if (theInterface.CurrentState is ToggableUI && theInterface.CurrentState != uiStateInstance)
		{
			((ToggableUI)(object)theInterface.CurrentState).ToggleUI(theInterface, theInterface.CurrentState);
		}
		Visible = !Visible;
		theInterface.SetState(Visible ? uiStateInstance : null);
		theInterface.ResetLasts();
		SoundEngine.PlaySound(ref SoundID.MenuOpen, (Vector2?)null, (SoundUpdateCallback)null);
	}
}

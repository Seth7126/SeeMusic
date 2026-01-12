using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020003A0 RID: 928
	public static class IBindingExtensions
	{
		// Token: 0x060030F5 RID: 12533 RVA: 0x000E4BFC File Offset: 0x000E2DFC
		public static bool IsBound(IBindable control)
		{
			return ((control != null) ? control.binding : null) != null;
		}
	}
}

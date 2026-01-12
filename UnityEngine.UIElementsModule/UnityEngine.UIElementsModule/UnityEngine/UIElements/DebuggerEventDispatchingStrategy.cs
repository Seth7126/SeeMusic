using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020003A5 RID: 933
	public class DebuggerEventDispatchingStrategy
	{
		// Token: 0x060030F6 RID: 12534 RVA: 0x000E4C20 File Offset: 0x000E2E20
		public bool CanDispatchEvent(EventBase evt)
		{
			return false;
		}

		// Token: 0x060030F7 RID: 12535 RVA: 0x00013F77 File Offset: 0x00012177
		public void DispatchEvent(EventBase evt, IPanel panel)
		{
		}

		// Token: 0x060030F8 RID: 12536 RVA: 0x00013F77 File Offset: 0x00012177
		public void PostDispatch(EventBase evt, IPanel panel)
		{
		}
	}
}

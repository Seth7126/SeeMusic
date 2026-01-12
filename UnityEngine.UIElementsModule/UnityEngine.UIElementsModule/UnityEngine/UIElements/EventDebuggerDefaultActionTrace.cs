using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020003B0 RID: 944
	public class EventDebuggerDefaultActionTrace : EventDebuggerTrace
	{
		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x0600313F RID: 12607 RVA: 0x00003789 File Offset: 0x00001989
		public PropagationPhase phase
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x06003140 RID: 12608 RVA: 0x000E63A4 File Offset: 0x000E45A4
		public string targetName
		{
			get
			{
				return base.eventBase.target.GetType().FullName;
			}
		}
	}
}

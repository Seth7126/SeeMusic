using System;
using Il2CppSystem;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000CAF RID: 3247
	public abstract class ScriptableRuntimeReflectionSystem
	{
		// Token: 0x06003D31 RID: 15665 RVA: 0x000B5B14 File Offset: 0x000B3D14
		public virtual bool TickRealtimeProbes()
		{
			return false;
		}

		// Token: 0x06003D32 RID: 15666 RVA: 0x0000854F File Offset: 0x0000674F
		public virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06003D33 RID: 15667 RVA: 0x000B5B27 File Offset: 0x000B3D27
		public void System.IDisposable.Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}
	}
}

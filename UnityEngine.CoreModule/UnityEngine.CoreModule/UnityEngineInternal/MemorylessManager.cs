using System;
using Il2CppInterop.Runtime;

namespace UnityEngineInternal
{
	// Token: 0x020009F2 RID: 2546
	public class MemorylessManager
	{
		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x060035AE RID: 13742 RVA: 0x000AE888 File Offset: 0x000ACA88
		// (set) Token: 0x060035AF RID: 13743 RVA: 0x000AE89F File Offset: 0x000ACA9F
		public static MemorylessMode depthMemorylessMode
		{
			get
			{
				return MemorylessManager.GetFramebufferDepthMemorylessMode();
			}
			set
			{
				MemorylessManager.SetFramebufferDepthMemorylessMode(value);
			}
		}

		// Token: 0x060035B0 RID: 13744 RVA: 0x000AE8A9 File Offset: 0x000ACAA9
		public static MemorylessMode GetFramebufferDepthMemorylessMode()
		{
			return MemorylessManager.GetFramebufferDepthMemorylessModeDelegateField();
		}

		// Token: 0x060035B2 RID: 13746 RVA: 0x000AE8D5 File Offset: 0x000ACAD5
		public static void SetFramebufferDepthMemorylessMode(MemorylessMode mode)
		{
			MemorylessManager.SetFramebufferDepthMemorylessModeDelegateField(mode);
		}

		// Token: 0x04002344 RID: 9028
		private static readonly MemorylessManager.GetFramebufferDepthMemorylessModeDelegate GetFramebufferDepthMemorylessModeDelegateField = IL2CPP.ResolveICall<MemorylessManager.GetFramebufferDepthMemorylessModeDelegate>("UnityEngineInternal.MemorylessManager::GetFramebufferDepthMemorylessMode");

		// Token: 0x04002345 RID: 9029
		private static readonly MemorylessManager.SetFramebufferDepthMemorylessModeDelegate SetFramebufferDepthMemorylessModeDelegateField = IL2CPP.ResolveICall<MemorylessManager.SetFramebufferDepthMemorylessModeDelegate>("UnityEngineInternal.MemorylessManager::SetFramebufferDepthMemorylessMode");

		// Token: 0x020009F3 RID: 2547
		// (Invoke) Token: 0x060035B4 RID: 13748
		private delegate MemorylessMode GetFramebufferDepthMemorylessModeDelegate();

		// Token: 0x020009F4 RID: 2548
		// (Invoke) Token: 0x060035B6 RID: 13750
		private delegate void SetFramebufferDepthMemorylessModeDelegate(MemorylessMode mode);
	}
}

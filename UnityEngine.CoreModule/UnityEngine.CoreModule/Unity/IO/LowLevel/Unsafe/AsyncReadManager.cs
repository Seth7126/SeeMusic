using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Unity.Jobs;

namespace Unity.IO.LowLevel.Unsafe
{
	// Token: 0x02000A46 RID: 2630
	public static class AsyncReadManager
	{
		// Token: 0x06003631 RID: 13873 RVA: 0x000AEE5C File Offset: 0x000AD05C
		public static Unity.Jobs.JobHandle CloseCachedFileAsync(string fileName, [Optional] Unity.Jobs.JobHandle dependency)
		{
			Unity.Jobs.JobHandle jobHandle;
			AsyncReadManager.CloseCachedFileAsync_Injected(fileName, ref dependency, out jobHandle);
			return jobHandle;
		}

		// Token: 0x06003632 RID: 13874 RVA: 0x000AEE74 File Offset: 0x000AD074
		public static void CloseCachedFileAsync_Injected(string fileName, [Optional] ref Unity.Jobs.JobHandle dependency, out Unity.Jobs.JobHandle ret)
		{
			AsyncReadManager.CloseCachedFileAsync_InjectedDelegateField(IL2CPP.ManagedStringToIl2Cpp(fileName), ref dependency, out ret);
		}

		// Token: 0x0400240D RID: 9229
		private static readonly AsyncReadManager.CloseCachedFileAsync_InjectedDelegate CloseCachedFileAsync_InjectedDelegateField = IL2CPP.ResolveICall<AsyncReadManager.CloseCachedFileAsync_InjectedDelegate>("Unity.IO.LowLevel.Unsafe.AsyncReadManager::CloseCachedFileAsync_Injected");

		// Token: 0x02000A47 RID: 2631
		// (Invoke) Token: 0x06003635 RID: 13877
		private delegate void CloseCachedFileAsync_InjectedDelegate(IntPtr fileName, IntPtr dependency, [Out] IntPtr ret);
	}
}

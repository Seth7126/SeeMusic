using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200001F RID: 31
	public class DisposeHelper : Object
	{
		// Token: 0x06000169 RID: 361 RVA: 0x00008B04 File Offset: 0x00006D04
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 621751, RefRangeEnd = 621757, XrefRangeStart = 621740, XrefRangeEnd = 621751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void NotifyDisposedUsed(IDisposable disposable)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(disposable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisposeHelper.NativeMethodInfoPtr_NotifyDisposedUsed_Public_Static_Void_IDisposable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00008B4E File Offset: 0x00006D4E
		// Note: this type is marked as 'beforefieldinit'.
		static DisposeHelper()
		{
			Il2CppClassPointerStore<DisposeHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "DisposeHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DisposeHelper>.NativeClassPtr);
			DisposeHelper.NativeMethodInfoPtr_NotifyDisposedUsed_Public_Static_Void_IDisposable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisposeHelper>.NativeClassPtr, 100663464);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000022B4 File Offset: 0x000004B4
		public DisposeHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00008B88 File Offset: 0x00006D88
		public static void NotifyMissingDispose(IDisposable disposable)
		{
			bool flag = disposable == null;
			if (!flag)
			{
				Debug.LogError("An IDisposable instance of type '" + disposable.GetType().FullName + "' has not been disposed.");
			}
		}

		// Token: 0x040000F6 RID: 246
		private static readonly IntPtr NativeMethodInfoPtr_NotifyDisposedUsed_Public_Static_Void_IDisposable_0;
	}
}

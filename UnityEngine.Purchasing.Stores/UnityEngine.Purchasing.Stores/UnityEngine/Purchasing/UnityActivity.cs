using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200000C RID: 12
	public class UnityActivity : Object
	{
		// Token: 0x0600002C RID: 44 RVA: 0x00002AB8 File Offset: 0x00000CB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061782, XrefRangeEnd = 1061788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AndroidJavaClass GetUnityPlayerClass()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityActivity.NativeMethodInfoPtr_GetUnityPlayerClass_Private_Static_AndroidJavaClass_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaClass>(intPtr3) : null;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002B00 File Offset: 0x00000D00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1061800, RefRangeEnd = 1061802, XrefRangeStart = 1061788, XrefRangeEnd = 1061800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AndroidJavaObject GetCurrentActivity()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityActivity.NativeMethodInfoPtr_GetCurrentActivity_Internal_Static_AndroidJavaObject_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaObject>(intPtr3) : null;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002B48 File Offset: 0x00000D48
		// Note: this type is marked as 'beforefieldinit'.
		static UnityActivity()
		{
			Il2CppClassPointerStore<UnityActivity>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "UnityActivity");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityActivity>.NativeClassPtr);
			UnityActivity.NativeMethodInfoPtr_GetUnityPlayerClass_Private_Static_AndroidJavaClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityActivity>.NativeClassPtr, 100663312);
			UnityActivity.NativeMethodInfoPtr_GetCurrentActivity_Internal_Static_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityActivity>.NativeClassPtr, 100663313);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002510 File Offset: 0x00000710
		public UnityActivity(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_GetUnityPlayerClass_Private_Static_AndroidJavaClass_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentActivity_Internal_Static_AndroidJavaObject_0;
	}
}

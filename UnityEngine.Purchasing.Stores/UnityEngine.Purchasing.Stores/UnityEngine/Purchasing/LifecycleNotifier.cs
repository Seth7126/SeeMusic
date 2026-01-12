using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000095 RID: 149
	public class LifecycleNotifier : MonoBehaviour
	{
		// Token: 0x06000599 RID: 1433 RVA: 0x0001AF7C File Offset: 0x0001917C
		[CallerCount(0)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LifecycleNotifier.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0001AFC0 File Offset: 0x000191C0
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LifecycleNotifier()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LifecycleNotifier>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LifecycleNotifier.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0001B00C File Offset: 0x0001920C
		// Note: this type is marked as 'beforefieldinit'.
		static LifecycleNotifier()
		{
			Il2CppClassPointerStore<LifecycleNotifier>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "LifecycleNotifier");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LifecycleNotifier>.NativeClassPtr);
			LifecycleNotifier.NativeFieldInfoPtr_OnDestroyCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LifecycleNotifier>.NativeClassPtr, "OnDestroyCallback");
			LifecycleNotifier.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LifecycleNotifier>.NativeClassPtr, 100663819);
			LifecycleNotifier.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LifecycleNotifier>.NativeClassPtr, 100663820);
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0001B078 File Offset: 0x00019278
		public LifecycleNotifier(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x0001B084 File Offset: 0x00019284
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x0001B0B8 File Offset: 0x000192B8
		public unsafe Action OnDestroyCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LifecycleNotifier.NativeFieldInfoPtr_OnDestroyCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LifecycleNotifier.NativeFieldInfoPtr_OnDestroyCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000360 RID: 864
		private static readonly IntPtr NativeFieldInfoPtr_OnDestroyCallback;

		// Token: 0x04000361 RID: 865
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04000362 RID: 866
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}

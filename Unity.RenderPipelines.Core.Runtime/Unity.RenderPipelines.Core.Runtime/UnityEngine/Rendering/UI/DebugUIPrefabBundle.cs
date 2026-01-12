using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.UI
{
	// Token: 0x020001A7 RID: 423
	[Serializable]
	public class DebugUIPrefabBundle : Object
	{
		// Token: 0x06001369 RID: 4969 RVA: 0x0005F2B0 File Offset: 0x0005D4B0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugUIPrefabBundle()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUIPrefabBundle>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIPrefabBundle.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600136A RID: 4970 RVA: 0x0005F2FC File Offset: 0x0005D4FC
		// Note: this type is marked as 'beforefieldinit'.
		static DebugUIPrefabBundle()
		{
			Il2CppClassPointerStore<DebugUIPrefabBundle>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering.UI", "DebugUIPrefabBundle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUIPrefabBundle>.NativeClassPtr);
			DebugUIPrefabBundle.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIPrefabBundle>.NativeClassPtr, "type");
			DebugUIPrefabBundle.NativeFieldInfoPtr_prefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIPrefabBundle>.NativeClassPtr, "prefab");
			DebugUIPrefabBundle.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIPrefabBundle>.NativeClassPtr, 100665402);
		}

		// Token: 0x0600136B RID: 4971 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public DebugUIPrefabBundle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x0600136C RID: 4972 RVA: 0x0005F368 File Offset: 0x0005D568
		// (set) Token: 0x0600136D RID: 4973 RVA: 0x0005F391 File Offset: 0x0005D591
		public unsafe string type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIPrefabBundle.NativeFieldInfoPtr_type);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIPrefabBundle.NativeFieldInfoPtr_type), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x0600136E RID: 4974 RVA: 0x0005F3B8 File Offset: 0x0005D5B8
		// (set) Token: 0x0600136F RID: 4975 RVA: 0x0005F3EC File Offset: 0x0005D5EC
		public unsafe RectTransform prefab
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIPrefabBundle.NativeFieldInfoPtr_prefab);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIPrefabBundle.NativeFieldInfoPtr_prefab), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000E1C RID: 3612
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x04000E1D RID: 3613
		private static readonly IntPtr NativeFieldInfoPtr_prefab;

		// Token: 0x04000E1E RID: 3614
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}

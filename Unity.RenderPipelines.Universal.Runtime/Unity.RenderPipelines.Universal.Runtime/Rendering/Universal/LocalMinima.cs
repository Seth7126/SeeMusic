using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200001E RID: 30
	public class LocalMinima : Object
	{
		// Token: 0x06000111 RID: 273 RVA: 0x00006BDC File Offset: 0x00004DDC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalMinima()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LocalMinima>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalMinima.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00006C28 File Offset: 0x00004E28
		// Note: this type is marked as 'beforefieldinit'.
		static LocalMinima()
		{
			Il2CppClassPointerStore<LocalMinima>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "LocalMinima");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LocalMinima>.NativeClassPtr);
			LocalMinima.NativeFieldInfoPtr_Y = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalMinima>.NativeClassPtr, "Y");
			LocalMinima.NativeFieldInfoPtr_LeftBound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalMinima>.NativeClassPtr, "LeftBound");
			LocalMinima.NativeFieldInfoPtr_RightBound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalMinima>.NativeClassPtr, "RightBound");
			LocalMinima.NativeFieldInfoPtr_Next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalMinima>.NativeClassPtr, "Next");
			LocalMinima.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalMinima>.NativeClassPtr, 100663402);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public LocalMinima(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00006CBC File Offset: 0x00004EBC
		// (set) Token: 0x06000115 RID: 277 RVA: 0x00006CE4 File Offset: 0x00004EE4
		public unsafe long Y
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalMinima.NativeFieldInfoPtr_Y);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalMinima.NativeFieldInfoPtr_Y)) = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00006D08 File Offset: 0x00004F08
		// (set) Token: 0x06000117 RID: 279 RVA: 0x00006D3C File Offset: 0x00004F3C
		public unsafe TEdge LeftBound
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalMinima.NativeFieldInfoPtr_LeftBound);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TEdge>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalMinima.NativeFieldInfoPtr_LeftBound), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00006D64 File Offset: 0x00004F64
		// (set) Token: 0x06000119 RID: 281 RVA: 0x00006D98 File Offset: 0x00004F98
		public unsafe TEdge RightBound
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalMinima.NativeFieldInfoPtr_RightBound);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TEdge>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalMinima.NativeFieldInfoPtr_RightBound), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00006DC0 File Offset: 0x00004FC0
		// (set) Token: 0x0600011B RID: 283 RVA: 0x00006DF4 File Offset: 0x00004FF4
		public unsafe LocalMinima Next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalMinima.NativeFieldInfoPtr_Next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalMinima>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalMinima.NativeFieldInfoPtr_Next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000F0 RID: 240
		private static readonly IntPtr NativeFieldInfoPtr_Y;

		// Token: 0x040000F1 RID: 241
		private static readonly IntPtr NativeFieldInfoPtr_LeftBound;

		// Token: 0x040000F2 RID: 242
		private static readonly IntPtr NativeFieldInfoPtr_RightBound;

		// Token: 0x040000F3 RID: 243
		private static readonly IntPtr NativeFieldInfoPtr_Next;

		// Token: 0x040000F4 RID: 244
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}

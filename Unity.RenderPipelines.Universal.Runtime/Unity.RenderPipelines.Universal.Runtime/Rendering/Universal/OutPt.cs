using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000022 RID: 34
	public class OutPt : Object
	{
		// Token: 0x0600013D RID: 317 RVA: 0x000074BC File Offset: 0x000056BC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OutPt()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OutPt>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OutPt.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00007508 File Offset: 0x00005708
		// Note: this type is marked as 'beforefieldinit'.
		static OutPt()
		{
			Il2CppClassPointerStore<OutPt>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "OutPt");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OutPt>.NativeClassPtr);
			OutPt.NativeFieldInfoPtr_Idx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OutPt>.NativeClassPtr, "Idx");
			OutPt.NativeFieldInfoPtr_Pt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OutPt>.NativeClassPtr, "Pt");
			OutPt.NativeFieldInfoPtr_Next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OutPt>.NativeClassPtr, "Next");
			OutPt.NativeFieldInfoPtr_Prev = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OutPt>.NativeClassPtr, "Prev");
			OutPt.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OutPt>.NativeClassPtr, 100663406);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public OutPt(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000140 RID: 320 RVA: 0x0000759C File Offset: 0x0000579C
		// (set) Token: 0x06000141 RID: 321 RVA: 0x000075C4 File Offset: 0x000057C4
		public unsafe int Idx
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutPt.NativeFieldInfoPtr_Idx);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutPt.NativeFieldInfoPtr_Idx)) = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000142 RID: 322 RVA: 0x000075E8 File Offset: 0x000057E8
		// (set) Token: 0x06000143 RID: 323 RVA: 0x00007610 File Offset: 0x00005810
		public unsafe IntPoint Pt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutPt.NativeFieldInfoPtr_Pt);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutPt.NativeFieldInfoPtr_Pt)) = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00007634 File Offset: 0x00005834
		// (set) Token: 0x06000145 RID: 325 RVA: 0x00007668 File Offset: 0x00005868
		public unsafe OutPt Next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutPt.NativeFieldInfoPtr_Next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OutPt>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutPt.NativeFieldInfoPtr_Next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00007690 File Offset: 0x00005890
		// (set) Token: 0x06000147 RID: 327 RVA: 0x000076C4 File Offset: 0x000058C4
		public unsafe OutPt Prev
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutPt.NativeFieldInfoPtr_Prev);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OutPt>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutPt.NativeFieldInfoPtr_Prev), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000104 RID: 260
		private static readonly IntPtr NativeFieldInfoPtr_Idx;

		// Token: 0x04000105 RID: 261
		private static readonly IntPtr NativeFieldInfoPtr_Pt;

		// Token: 0x04000106 RID: 262
		private static readonly IntPtr NativeFieldInfoPtr_Next;

		// Token: 0x04000107 RID: 263
		private static readonly IntPtr NativeFieldInfoPtr_Prev;

		// Token: 0x04000108 RID: 264
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}

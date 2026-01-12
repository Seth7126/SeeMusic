using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000021 RID: 33
	public class OutRec : Object
	{
		// Token: 0x0600012C RID: 300 RVA: 0x0000714C File Offset: 0x0000534C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OutRec()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OutRec>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OutRec.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00007198 File Offset: 0x00005398
		// Note: this type is marked as 'beforefieldinit'.
		static OutRec()
		{
			Il2CppClassPointerStore<OutRec>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "OutRec");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OutRec>.NativeClassPtr);
			OutRec.NativeFieldInfoPtr_Idx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OutRec>.NativeClassPtr, "Idx");
			OutRec.NativeFieldInfoPtr_IsHole = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OutRec>.NativeClassPtr, "IsHole");
			OutRec.NativeFieldInfoPtr_IsOpen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OutRec>.NativeClassPtr, "IsOpen");
			OutRec.NativeFieldInfoPtr_FirstLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OutRec>.NativeClassPtr, "FirstLeft");
			OutRec.NativeFieldInfoPtr_Pts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OutRec>.NativeClassPtr, "Pts");
			OutRec.NativeFieldInfoPtr_BottomPt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OutRec>.NativeClassPtr, "BottomPt");
			OutRec.NativeFieldInfoPtr_PolyNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OutRec>.NativeClassPtr, "PolyNode");
			OutRec.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OutRec>.NativeClassPtr, 100663405);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public OutRec(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00007268 File Offset: 0x00005468
		// (set) Token: 0x06000130 RID: 304 RVA: 0x00007290 File Offset: 0x00005490
		public unsafe int Idx
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutRec.NativeFieldInfoPtr_Idx);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutRec.NativeFieldInfoPtr_Idx)) = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000131 RID: 305 RVA: 0x000072B4 File Offset: 0x000054B4
		// (set) Token: 0x06000132 RID: 306 RVA: 0x000072DC File Offset: 0x000054DC
		public unsafe bool IsHole
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutRec.NativeFieldInfoPtr_IsHole);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutRec.NativeFieldInfoPtr_IsHole)) = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00007300 File Offset: 0x00005500
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00007328 File Offset: 0x00005528
		public unsafe bool IsOpen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutRec.NativeFieldInfoPtr_IsOpen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutRec.NativeFieldInfoPtr_IsOpen)) = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000135 RID: 309 RVA: 0x0000734C File Offset: 0x0000554C
		// (set) Token: 0x06000136 RID: 310 RVA: 0x00007380 File Offset: 0x00005580
		public unsafe OutRec FirstLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutRec.NativeFieldInfoPtr_FirstLeft);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OutRec>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutRec.NativeFieldInfoPtr_FirstLeft), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000137 RID: 311 RVA: 0x000073A8 File Offset: 0x000055A8
		// (set) Token: 0x06000138 RID: 312 RVA: 0x000073DC File Offset: 0x000055DC
		public unsafe OutPt Pts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutRec.NativeFieldInfoPtr_Pts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OutPt>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutRec.NativeFieldInfoPtr_Pts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00007404 File Offset: 0x00005604
		// (set) Token: 0x0600013A RID: 314 RVA: 0x00007438 File Offset: 0x00005638
		public unsafe OutPt BottomPt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutRec.NativeFieldInfoPtr_BottomPt);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OutPt>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutRec.NativeFieldInfoPtr_BottomPt), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00007460 File Offset: 0x00005660
		// (set) Token: 0x0600013C RID: 316 RVA: 0x00007494 File Offset: 0x00005694
		public unsafe PolyNode PolyNode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutRec.NativeFieldInfoPtr_PolyNode);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PolyNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OutRec.NativeFieldInfoPtr_PolyNode), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000FC RID: 252
		private static readonly IntPtr NativeFieldInfoPtr_Idx;

		// Token: 0x040000FD RID: 253
		private static readonly IntPtr NativeFieldInfoPtr_IsHole;

		// Token: 0x040000FE RID: 254
		private static readonly IntPtr NativeFieldInfoPtr_IsOpen;

		// Token: 0x040000FF RID: 255
		private static readonly IntPtr NativeFieldInfoPtr_FirstLeft;

		// Token: 0x04000100 RID: 256
		private static readonly IntPtr NativeFieldInfoPtr_Pts;

		// Token: 0x04000101 RID: 257
		private static readonly IntPtr NativeFieldInfoPtr_BottomPt;

		// Token: 0x04000102 RID: 258
		private static readonly IntPtr NativeFieldInfoPtr_PolyNode;

		// Token: 0x04000103 RID: 259
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}

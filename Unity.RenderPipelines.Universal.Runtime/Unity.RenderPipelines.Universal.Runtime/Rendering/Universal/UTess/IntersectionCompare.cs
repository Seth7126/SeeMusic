using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	// Token: 0x020001E6 RID: 486
	public sealed class IntersectionCompare : ValueType
	{
		// Token: 0x0600201D RID: 8221 RVA: 0x0008B404 File Offset: 0x00089604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748089, XrefRangeEnd = 748097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Compare(int2 a, int2 b)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntersectionCompare.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_int2_int2_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600201E RID: 8222 RVA: 0x0008B480 File Offset: 0x00089680
		// Note: this type is marked as 'beforefieldinit'.
		static IntersectionCompare()
		{
			Il2CppClassPointerStore<IntersectionCompare>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.UTess", "IntersectionCompare");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IntersectionCompare>.NativeClassPtr);
			IntersectionCompare.NativeFieldInfoPtr_points = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntersectionCompare>.NativeClassPtr, "points");
			IntersectionCompare.NativeFieldInfoPtr_edges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntersectionCompare>.NativeClassPtr, "edges");
			IntersectionCompare.NativeFieldInfoPtr_xvasort = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntersectionCompare>.NativeClassPtr, "xvasort");
			IntersectionCompare.NativeFieldInfoPtr_xvbsort = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntersectionCompare>.NativeClassPtr, "xvbsort");
			IntersectionCompare.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_int2_int2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntersectionCompare>.NativeClassPtr, 100666022);
		}

		// Token: 0x0600201F RID: 8223 RVA: 0x0001105C File Offset: 0x0000F25C
		public IntersectionCompare(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002020 RID: 8224 RVA: 0x0008B514 File Offset: 0x00089714
		public IntersectionCompare()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IntersectionCompare>.NativeClassPtr))
		{
		}

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x06002021 RID: 8225 RVA: 0x0008B528 File Offset: 0x00089728
		// (set) Token: 0x06002022 RID: 8226 RVA: 0x0008B55A File Offset: 0x0008975A
		public NativeArray<double2> points
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntersectionCompare.NativeFieldInfoPtr_points);
				return new NativeArray<double2>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<double2>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntersectionCompare.NativeFieldInfoPtr_points), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<double2>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x06002023 RID: 8227 RVA: 0x0008B590 File Offset: 0x00089790
		// (set) Token: 0x06002024 RID: 8228 RVA: 0x0008B5C2 File Offset: 0x000897C2
		public NativeArray<int2> edges
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntersectionCompare.NativeFieldInfoPtr_edges);
				return new NativeArray<int2>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<int2>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntersectionCompare.NativeFieldInfoPtr_edges), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<int2>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x06002025 RID: 8229 RVA: 0x0008B5F8 File Offset: 0x000897F8
		// (set) Token: 0x06002026 RID: 8230 RVA: 0x0008B620 File Offset: 0x00089820
		public unsafe IntersectionCompare._xvasort_e__FixedBuffer xvasort
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntersectionCompare.NativeFieldInfoPtr_xvasort);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntersectionCompare.NativeFieldInfoPtr_xvasort)) = value;
			}
		}

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06002027 RID: 8231 RVA: 0x0008B644 File Offset: 0x00089844
		// (set) Token: 0x06002028 RID: 8232 RVA: 0x0008B66C File Offset: 0x0008986C
		public unsafe IntersectionCompare._xvbsort_e__FixedBuffer xvbsort
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntersectionCompare.NativeFieldInfoPtr_xvbsort);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntersectionCompare.NativeFieldInfoPtr_xvbsort)) = value;
			}
		}

		// Token: 0x0400166D RID: 5741
		private static readonly IntPtr NativeFieldInfoPtr_points;

		// Token: 0x0400166E RID: 5742
		private static readonly IntPtr NativeFieldInfoPtr_edges;

		// Token: 0x0400166F RID: 5743
		private static readonly IntPtr NativeFieldInfoPtr_xvasort;

		// Token: 0x04001670 RID: 5744
		private static readonly IntPtr NativeFieldInfoPtr_xvbsort;

		// Token: 0x04001671 RID: 5745
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_int2_int2_0;

		// Token: 0x020001E7 RID: 487
		[ObfuscatedName("UnityEngine.Rendering.Universal.UTess.IntersectionCompare/<xvasort>e__FixedBuffer")]
		[StructLayout(2)]
		public struct _xvasort_e__FixedBuffer
		{
			// Token: 0x06002029 RID: 8233 RVA: 0x0008B68D File Offset: 0x0008988D
			// Note: this type is marked as 'beforefieldinit'.
			static _xvasort_e__FixedBuffer()
			{
				Il2CppClassPointerStore<IntersectionCompare._xvasort_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IntersectionCompare>.NativeClassPtr, "<xvasort>e__FixedBuffer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IntersectionCompare._xvasort_e__FixedBuffer>.NativeClassPtr);
				IntersectionCompare._xvasort_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntersectionCompare._xvasort_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
			}

			// Token: 0x0600202A RID: 8234 RVA: 0x0008B6C1 File Offset: 0x000898C1
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<IntersectionCompare._xvasort_e__FixedBuffer>.NativeClassPtr, ref this));
			}

			// Token: 0x04001672 RID: 5746
			private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

			// Token: 0x04001673 RID: 5747
			[FieldOffset(0)]
			public double FixedElementField;
		}

		// Token: 0x020001E8 RID: 488
		[ObfuscatedName("UnityEngine.Rendering.Universal.UTess.IntersectionCompare/<xvbsort>e__FixedBuffer")]
		[StructLayout(2)]
		public struct _xvbsort_e__FixedBuffer
		{
			// Token: 0x0600202B RID: 8235 RVA: 0x0008B6D3 File Offset: 0x000898D3
			// Note: this type is marked as 'beforefieldinit'.
			static _xvbsort_e__FixedBuffer()
			{
				Il2CppClassPointerStore<IntersectionCompare._xvbsort_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IntersectionCompare>.NativeClassPtr, "<xvbsort>e__FixedBuffer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IntersectionCompare._xvbsort_e__FixedBuffer>.NativeClassPtr);
				IntersectionCompare._xvbsort_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntersectionCompare._xvbsort_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
			}

			// Token: 0x0600202C RID: 8236 RVA: 0x0008B707 File Offset: 0x00089907
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<IntersectionCompare._xvbsort_e__FixedBuffer>.NativeClassPtr, ref this));
			}

			// Token: 0x04001674 RID: 5748
			private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

			// Token: 0x04001675 RID: 5749
			[FieldOffset(0)]
			public double FixedElementField;
		}
	}
}

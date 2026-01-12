using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.TextCore.LowLevel;

namespace TMPro
{
	// Token: 0x02000050 RID: 80
	[Serializable]
	[StructLayout(2)]
	public struct TMP_GlyphValueRecord
	{
		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x0001EA90 File Offset: 0x0001CC90
		// (set) Token: 0x06000687 RID: 1671 RVA: 0x0001EAD4 File Offset: 0x0001CCD4
		public unsafe float xPlacement
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphValueRecord.NativeMethodInfoPtr_get_xPlacement_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(51)]
			[CachedScanResults(RefRangeStart = 749899, RefRangeEnd = 749950, XrefRangeStart = 749899, XrefRangeEnd = 749950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphValueRecord.NativeMethodInfoPtr_set_xPlacement_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x0001EB1C File Offset: 0x0001CD1C
		// (set) Token: 0x06000689 RID: 1673 RVA: 0x0001EB60 File Offset: 0x0001CD60
		public unsafe float yPlacement
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphValueRecord.NativeMethodInfoPtr_get_yPlacement_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(79)]
			[CachedScanResults(RefRangeStart = 759471, RefRangeEnd = 759550, XrefRangeStart = 759471, XrefRangeEnd = 759550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphValueRecord.NativeMethodInfoPtr_set_yPlacement_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x0001EBA8 File Offset: 0x0001CDA8
		// (set) Token: 0x0600068B RID: 1675 RVA: 0x0001EBEC File Offset: 0x0001CDEC
		public unsafe float xAdvance
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphValueRecord.NativeMethodInfoPtr_get_xAdvance_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(57)]
			[CachedScanResults(RefRangeStart = 759728, RefRangeEnd = 759785, XrefRangeStart = 759728, XrefRangeEnd = 759785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphValueRecord.NativeMethodInfoPtr_set_xAdvance_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x0001EC34 File Offset: 0x0001CE34
		// (set) Token: 0x0600068D RID: 1677 RVA: 0x0001EC78 File Offset: 0x0001CE78
		public unsafe float yAdvance
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphValueRecord.NativeMethodInfoPtr_get_yAdvance_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(59)]
			[CachedScanResults(RefRangeStart = 759266, RefRangeEnd = 759325, XrefRangeStart = 759266, XrefRangeEnd = 759325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphValueRecord.NativeMethodInfoPtr_set_yAdvance_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x0001ECC0 File Offset: 0x0001CEC0
		[CallerCount(461)]
		[CachedScanResults(RefRangeStart = 625163, RefRangeEnd = 625624, XrefRangeStart = 625163, XrefRangeEnd = 625624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_GlyphValueRecord(float xPlacement, float yPlacement, float xAdvance, float yAdvance)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref xPlacement;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref yPlacement;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xAdvance;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref yAdvance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphValueRecord.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x0001ED40 File Offset: 0x0001CF40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 759432, RefRangeEnd = 759434, XrefRangeStart = 759432, XrefRangeEnd = 759434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_GlyphValueRecord(GlyphValueRecord_Legacy valueRecord)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref valueRecord;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphValueRecord.NativeMethodInfoPtr__ctor_Internal_Void_GlyphValueRecord_Legacy_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x0001ED88 File Offset: 0x0001CF88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_GlyphValueRecord(GlyphValueRecord valueRecord)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref valueRecord;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphValueRecord.NativeMethodInfoPtr__ctor_Internal_Void_GlyphValueRecord_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x0001EDD0 File Offset: 0x0001CFD0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 910830, RefRangeEnd = 910833, XrefRangeStart = 910830, XrefRangeEnd = 910830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_GlyphValueRecord operator +(TMP_GlyphValueRecord a, TMP_GlyphValueRecord b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphValueRecord.NativeMethodInfoPtr_op_Addition_Public_Static_TMP_GlyphValueRecord_TMP_GlyphValueRecord_TMP_GlyphValueRecord_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x0001EE38 File Offset: 0x0001D038
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_GlyphValueRecord()
		{
			Il2CppClassPointerStore<TMP_GlyphValueRecord>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_GlyphValueRecord");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_GlyphValueRecord>.NativeClassPtr);
			TMP_GlyphValueRecord.NativeFieldInfoPtr_m_XPlacement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_GlyphValueRecord>.NativeClassPtr, "m_XPlacement");
			TMP_GlyphValueRecord.NativeFieldInfoPtr_m_YPlacement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_GlyphValueRecord>.NativeClassPtr, "m_YPlacement");
			TMP_GlyphValueRecord.NativeFieldInfoPtr_m_XAdvance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_GlyphValueRecord>.NativeClassPtr, "m_XAdvance");
			TMP_GlyphValueRecord.NativeFieldInfoPtr_m_YAdvance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_GlyphValueRecord>.NativeClassPtr, "m_YAdvance");
			TMP_GlyphValueRecord.NativeMethodInfoPtr_get_xPlacement_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphValueRecord>.NativeClassPtr, 100663910);
			TMP_GlyphValueRecord.NativeMethodInfoPtr_set_xPlacement_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphValueRecord>.NativeClassPtr, 100663911);
			TMP_GlyphValueRecord.NativeMethodInfoPtr_get_yPlacement_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphValueRecord>.NativeClassPtr, 100663912);
			TMP_GlyphValueRecord.NativeMethodInfoPtr_set_yPlacement_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphValueRecord>.NativeClassPtr, 100663913);
			TMP_GlyphValueRecord.NativeMethodInfoPtr_get_xAdvance_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphValueRecord>.NativeClassPtr, 100663914);
			TMP_GlyphValueRecord.NativeMethodInfoPtr_set_xAdvance_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphValueRecord>.NativeClassPtr, 100663915);
			TMP_GlyphValueRecord.NativeMethodInfoPtr_get_yAdvance_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphValueRecord>.NativeClassPtr, 100663916);
			TMP_GlyphValueRecord.NativeMethodInfoPtr_set_yAdvance_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphValueRecord>.NativeClassPtr, 100663917);
			TMP_GlyphValueRecord.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphValueRecord>.NativeClassPtr, 100663918);
			TMP_GlyphValueRecord.NativeMethodInfoPtr__ctor_Internal_Void_GlyphValueRecord_Legacy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphValueRecord>.NativeClassPtr, 100663919);
			TMP_GlyphValueRecord.NativeMethodInfoPtr__ctor_Internal_Void_GlyphValueRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphValueRecord>.NativeClassPtr, 100663920);
			TMP_GlyphValueRecord.NativeMethodInfoPtr_op_Addition_Public_Static_TMP_GlyphValueRecord_TMP_GlyphValueRecord_TMP_GlyphValueRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphValueRecord>.NativeClassPtr, 100663921);
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0001EFA8 File Offset: 0x0001D1A8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_GlyphValueRecord>.NativeClassPtr, ref this));
		}

		// Token: 0x040004AF RID: 1199
		private static readonly IntPtr NativeFieldInfoPtr_m_XPlacement;

		// Token: 0x040004B0 RID: 1200
		private static readonly IntPtr NativeFieldInfoPtr_m_YPlacement;

		// Token: 0x040004B1 RID: 1201
		private static readonly IntPtr NativeFieldInfoPtr_m_XAdvance;

		// Token: 0x040004B2 RID: 1202
		private static readonly IntPtr NativeFieldInfoPtr_m_YAdvance;

		// Token: 0x040004B3 RID: 1203
		private static readonly IntPtr NativeMethodInfoPtr_get_xPlacement_Public_get_Single_0;

		// Token: 0x040004B4 RID: 1204
		private static readonly IntPtr NativeMethodInfoPtr_set_xPlacement_Public_set_Void_Single_0;

		// Token: 0x040004B5 RID: 1205
		private static readonly IntPtr NativeMethodInfoPtr_get_yPlacement_Public_get_Single_0;

		// Token: 0x040004B6 RID: 1206
		private static readonly IntPtr NativeMethodInfoPtr_set_yPlacement_Public_set_Void_Single_0;

		// Token: 0x040004B7 RID: 1207
		private static readonly IntPtr NativeMethodInfoPtr_get_xAdvance_Public_get_Single_0;

		// Token: 0x040004B8 RID: 1208
		private static readonly IntPtr NativeMethodInfoPtr_set_xAdvance_Public_set_Void_Single_0;

		// Token: 0x040004B9 RID: 1209
		private static readonly IntPtr NativeMethodInfoPtr_get_yAdvance_Public_get_Single_0;

		// Token: 0x040004BA RID: 1210
		private static readonly IntPtr NativeMethodInfoPtr_set_yAdvance_Public_set_Void_Single_0;

		// Token: 0x040004BB RID: 1211
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0;

		// Token: 0x040004BC RID: 1212
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_GlyphValueRecord_Legacy_0;

		// Token: 0x040004BD RID: 1213
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_GlyphValueRecord_0;

		// Token: 0x040004BE RID: 1214
		private static readonly IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_TMP_GlyphValueRecord_TMP_GlyphValueRecord_TMP_GlyphValueRecord_0;

		// Token: 0x040004BF RID: 1215
		[FieldOffset(0)]
		public float m_XPlacement;

		// Token: 0x040004C0 RID: 1216
		[FieldOffset(4)]
		public float m_YPlacement;

		// Token: 0x040004C1 RID: 1217
		[FieldOffset(8)]
		public float m_XAdvance;

		// Token: 0x040004C2 RID: 1218
		[FieldOffset(12)]
		public float m_YAdvance;
	}
}

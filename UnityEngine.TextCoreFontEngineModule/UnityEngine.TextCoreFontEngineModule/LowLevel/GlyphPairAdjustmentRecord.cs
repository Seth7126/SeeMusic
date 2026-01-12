using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x02000053 RID: 83
	[Serializable]
	[StructLayout(2)]
	public struct GlyphPairAdjustmentRecord
	{
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00007D2C File Offset: 0x00005F2C
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x00007F86 File Offset: 0x00006186
		public unsafe GlyphAdjustmentRecord firstAdjustmentRecord
		{
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 1168258, RefRangeEnd = 1168271, XrefRangeStart = 1168258, XrefRangeEnd = 1168258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphPairAdjustmentRecord.NativeMethodInfoPtr_get_firstAdjustmentRecord_Public_get_GlyphAdjustmentRecord_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_FirstAdjustmentRecord = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001EC RID: 492 RVA: 0x00007D70 File Offset: 0x00005F70
		// (set) Token: 0x060001F3 RID: 499 RVA: 0x00007F90 File Offset: 0x00006190
		public unsafe GlyphAdjustmentRecord secondAdjustmentRecord
		{
			[CallerCount(49)]
			[CachedScanResults(RefRangeStart = 1167752, RefRangeEnd = 1167801, XrefRangeStart = 1167752, XrefRangeEnd = 1167801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphPairAdjustmentRecord.NativeMethodInfoPtr_get_secondAdjustmentRecord_Public_get_GlyphAdjustmentRecord_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_SecondAdjustmentRecord = value;
			}
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00007DB4 File Offset: 0x00005FB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168271, XrefRangeEnd = 1168275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphPairAdjustmentRecord.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00007DF8 File Offset: 0x00005FF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168275, XrefRangeEnd = 1168279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphPairAdjustmentRecord.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00007E50 File Offset: 0x00006050
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1168285, RefRangeEnd = 1168287, XrefRangeStart = 1168279, XrefRangeEnd = 1168285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(GlyphPairAdjustmentRecord other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphPairAdjustmentRecord.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_GlyphPairAdjustmentRecord_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00007EA4 File Offset: 0x000060A4
		// Note: this type is marked as 'beforefieldinit'.
		static GlyphPairAdjustmentRecord()
		{
			Il2CppClassPointerStore<GlyphPairAdjustmentRecord>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreFontEngineModule.dll", "UnityEngine.TextCore.LowLevel", "GlyphPairAdjustmentRecord");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GlyphPairAdjustmentRecord>.NativeClassPtr);
			GlyphPairAdjustmentRecord.NativeFieldInfoPtr_m_FirstAdjustmentRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlyphPairAdjustmentRecord>.NativeClassPtr, "m_FirstAdjustmentRecord");
			GlyphPairAdjustmentRecord.NativeFieldInfoPtr_m_SecondAdjustmentRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlyphPairAdjustmentRecord>.NativeClassPtr, "m_SecondAdjustmentRecord");
			GlyphPairAdjustmentRecord.NativeFieldInfoPtr_m_FeatureLookupFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlyphPairAdjustmentRecord>.NativeClassPtr, "m_FeatureLookupFlags");
			GlyphPairAdjustmentRecord.NativeMethodInfoPtr_get_firstAdjustmentRecord_Public_get_GlyphAdjustmentRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphPairAdjustmentRecord>.NativeClassPtr, 100663413);
			GlyphPairAdjustmentRecord.NativeMethodInfoPtr_get_secondAdjustmentRecord_Public_get_GlyphAdjustmentRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphPairAdjustmentRecord>.NativeClassPtr, 100663414);
			GlyphPairAdjustmentRecord.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphPairAdjustmentRecord>.NativeClassPtr, 100663415);
			GlyphPairAdjustmentRecord.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphPairAdjustmentRecord>.NativeClassPtr, 100663416);
			GlyphPairAdjustmentRecord.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_GlyphPairAdjustmentRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphPairAdjustmentRecord>.NativeClassPtr, 100663417);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00007F74 File Offset: 0x00006174
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<GlyphPairAdjustmentRecord>.NativeClassPtr, ref this));
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x00007F9C File Offset: 0x0000619C
		// (set) Token: 0x060001F5 RID: 501 RVA: 0x00007FB4 File Offset: 0x000061B4
		public FontFeatureLookupFlags featureLookupFlags
		{
			get
			{
				return this.m_FeatureLookupFlags;
			}
			set
			{
				this.m_FeatureLookupFlags = value;
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00007FC0 File Offset: 0x000061C0
		public static bool operator ==(GlyphPairAdjustmentRecord lhs, GlyphPairAdjustmentRecord rhs)
		{
			return lhs.m_FirstAdjustmentRecord == rhs.m_FirstAdjustmentRecord && lhs.m_SecondAdjustmentRecord == rhs.m_SecondAdjustmentRecord;
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00007FFC File Offset: 0x000061FC
		public static bool operator !=(GlyphPairAdjustmentRecord lhs, GlyphPairAdjustmentRecord rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x0400013F RID: 319
		private static readonly IntPtr NativeFieldInfoPtr_m_FirstAdjustmentRecord;

		// Token: 0x04000140 RID: 320
		private static readonly IntPtr NativeFieldInfoPtr_m_SecondAdjustmentRecord;

		// Token: 0x04000141 RID: 321
		private static readonly IntPtr NativeFieldInfoPtr_m_FeatureLookupFlags;

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeMethodInfoPtr_get_firstAdjustmentRecord_Public_get_GlyphAdjustmentRecord_0;

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeMethodInfoPtr_get_secondAdjustmentRecord_Public_get_GlyphAdjustmentRecord_0;

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_GlyphPairAdjustmentRecord_0;

		// Token: 0x04000147 RID: 327
		[FieldOffset(0)]
		public GlyphAdjustmentRecord m_FirstAdjustmentRecord;

		// Token: 0x04000148 RID: 328
		[FieldOffset(20)]
		public GlyphAdjustmentRecord m_SecondAdjustmentRecord;

		// Token: 0x04000149 RID: 329
		[FieldOffset(40)]
		public FontFeatureLookupFlags m_FeatureLookupFlags;
	}
}

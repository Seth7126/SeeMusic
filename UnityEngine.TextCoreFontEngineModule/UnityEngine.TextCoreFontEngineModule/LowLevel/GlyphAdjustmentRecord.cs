using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x02000052 RID: 82
	[Serializable]
	[StructLayout(2)]
	public struct GlyphAdjustmentRecord
	{
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x00007A80 File Offset: 0x00005C80
		// (set) Token: 0x060001E7 RID: 487 RVA: 0x00007CC6 File Offset: 0x00005EC6
		public unsafe uint glyphIndex
		{
			[CallerCount(217)]
			[CachedScanResults(RefRangeStart = 631296, RefRangeEnd = 631513, XrefRangeStart = 631296, XrefRangeEnd = 631513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphAdjustmentRecord.NativeMethodInfoPtr_get_glyphIndex_Public_get_UInt32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_GlyphIndex = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x00007AC4 File Offset: 0x00005CC4
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x00007CD0 File Offset: 0x00005ED0
		public unsafe GlyphValueRecord glyphValueRecord
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 845082, RefRangeEnd = 845090, XrefRangeStart = 845082, XrefRangeEnd = 845090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphAdjustmentRecord.NativeMethodInfoPtr_get_glyphValueRecord_Public_get_GlyphValueRecord_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_GlyphValueRecord = value;
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00007B08 File Offset: 0x00005D08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168244, XrefRangeEnd = 1168248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphAdjustmentRecord.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00007B4C File Offset: 0x00005D4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168248, XrefRangeEnd = 1168252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphAdjustmentRecord.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00007BA4 File Offset: 0x00005DA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168252, XrefRangeEnd = 1168258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(GlyphAdjustmentRecord other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphAdjustmentRecord.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_GlyphAdjustmentRecord_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00007BF8 File Offset: 0x00005DF8
		// Note: this type is marked as 'beforefieldinit'.
		static GlyphAdjustmentRecord()
		{
			Il2CppClassPointerStore<GlyphAdjustmentRecord>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreFontEngineModule.dll", "UnityEngine.TextCore.LowLevel", "GlyphAdjustmentRecord");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GlyphAdjustmentRecord>.NativeClassPtr);
			GlyphAdjustmentRecord.NativeFieldInfoPtr_m_GlyphIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlyphAdjustmentRecord>.NativeClassPtr, "m_GlyphIndex");
			GlyphAdjustmentRecord.NativeFieldInfoPtr_m_GlyphValueRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlyphAdjustmentRecord>.NativeClassPtr, "m_GlyphValueRecord");
			GlyphAdjustmentRecord.NativeMethodInfoPtr_get_glyphIndex_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphAdjustmentRecord>.NativeClassPtr, 100663408);
			GlyphAdjustmentRecord.NativeMethodInfoPtr_get_glyphValueRecord_Public_get_GlyphValueRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphAdjustmentRecord>.NativeClassPtr, 100663409);
			GlyphAdjustmentRecord.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphAdjustmentRecord>.NativeClassPtr, 100663410);
			GlyphAdjustmentRecord.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphAdjustmentRecord>.NativeClassPtr, 100663411);
			GlyphAdjustmentRecord.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_GlyphAdjustmentRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphAdjustmentRecord>.NativeClassPtr, 100663412);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00007CB4 File Offset: 0x00005EB4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<GlyphAdjustmentRecord>.NativeClassPtr, ref this));
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00007CDC File Offset: 0x00005EDC
		public static bool operator ==(GlyphAdjustmentRecord lhs, GlyphAdjustmentRecord rhs)
		{
			return lhs.m_GlyphIndex == rhs.m_GlyphIndex && lhs.m_GlyphValueRecord == rhs.m_GlyphValueRecord;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00007D10 File Offset: 0x00005F10
		public static bool operator !=(GlyphAdjustmentRecord lhs, GlyphAdjustmentRecord rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x04000136 RID: 310
		private static readonly IntPtr NativeFieldInfoPtr_m_GlyphIndex;

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeFieldInfoPtr_m_GlyphValueRecord;

		// Token: 0x04000138 RID: 312
		private static readonly IntPtr NativeMethodInfoPtr_get_glyphIndex_Public_get_UInt32_0;

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeMethodInfoPtr_get_glyphValueRecord_Public_get_GlyphValueRecord_0;

		// Token: 0x0400013A RID: 314
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400013B RID: 315
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400013C RID: 316
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_GlyphAdjustmentRecord_0;

		// Token: 0x0400013D RID: 317
		[FieldOffset(0)]
		public uint m_GlyphIndex;

		// Token: 0x0400013E RID: 318
		[FieldOffset(4)]
		public GlyphValueRecord m_GlyphValueRecord;
	}
}

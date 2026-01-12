using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x02000051 RID: 81
	[Serializable]
	[StructLayout(2)]
	public struct GlyphValueRecord
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001CF RID: 463 RVA: 0x000075FC File Offset: 0x000057FC
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x00007996 File Offset: 0x00005B96
		public unsafe float xPlacement
		{
			[CallerCount(423)]
			[CachedScanResults(RefRangeStart = 749476, RefRangeEnd = 749899, XrefRangeStart = 749476, XrefRangeEnd = 749899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphValueRecord.NativeMethodInfoPtr_get_xPlacement_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_XPlacement = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00007640 File Offset: 0x00005840
		// (set) Token: 0x060001DA RID: 474 RVA: 0x000079A0 File Offset: 0x00005BA0
		public unsafe float yPlacement
		{
			[CallerCount(451)]
			[CachedScanResults(RefRangeStart = 749950, RefRangeEnd = 750401, XrefRangeStart = 749950, XrefRangeEnd = 750401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphValueRecord.NativeMethodInfoPtr_get_yPlacement_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_YPlacement = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x00007684 File Offset: 0x00005884
		// (set) Token: 0x060001DB RID: 475 RVA: 0x000079AA File Offset: 0x00005BAA
		public unsafe float xAdvance
		{
			[CallerCount(1004)]
			[CachedScanResults(RefRangeStart = 750401, RefRangeEnd = 751405, XrefRangeStart = 750401, XrefRangeEnd = 751405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphValueRecord.NativeMethodInfoPtr_get_xAdvance_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_XAdvance = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x000076C8 File Offset: 0x000058C8
		// (set) Token: 0x060001DC RID: 476 RVA: 0x000079B4 File Offset: 0x00005BB4
		public unsafe float yAdvance
		{
			[CallerCount(976)]
			[CachedScanResults(RefRangeStart = 751405, RefRangeEnd = 752381, XrefRangeStart = 751405, XrefRangeEnd = 752381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphValueRecord.NativeMethodInfoPtr_get_yAdvance_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_YAdvance = value;
			}
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000770C File Offset: 0x0000590C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 773034, RefRangeEnd = 773036, XrefRangeStart = 773034, XrefRangeEnd = 773036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GlyphValueRecord operator +(GlyphValueRecord a, GlyphValueRecord b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphValueRecord.NativeMethodInfoPtr_op_Addition_Public_Static_GlyphValueRecord_GlyphValueRecord_GlyphValueRecord_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00007774 File Offset: 0x00005974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168230, XrefRangeEnd = 1168234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphValueRecord.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x000077B8 File Offset: 0x000059B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168234, XrefRangeEnd = 1168238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphValueRecord.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00007810 File Offset: 0x00005A10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168238, XrefRangeEnd = 1168244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(GlyphValueRecord other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphValueRecord.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_GlyphValueRecord_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00007864 File Offset: 0x00005A64
		// Note: this type is marked as 'beforefieldinit'.
		static GlyphValueRecord()
		{
			Il2CppClassPointerStore<GlyphValueRecord>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreFontEngineModule.dll", "UnityEngine.TextCore.LowLevel", "GlyphValueRecord");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GlyphValueRecord>.NativeClassPtr);
			GlyphValueRecord.NativeFieldInfoPtr_m_XPlacement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlyphValueRecord>.NativeClassPtr, "m_XPlacement");
			GlyphValueRecord.NativeFieldInfoPtr_m_YPlacement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlyphValueRecord>.NativeClassPtr, "m_YPlacement");
			GlyphValueRecord.NativeFieldInfoPtr_m_XAdvance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlyphValueRecord>.NativeClassPtr, "m_XAdvance");
			GlyphValueRecord.NativeFieldInfoPtr_m_YAdvance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlyphValueRecord>.NativeClassPtr, "m_YAdvance");
			GlyphValueRecord.NativeMethodInfoPtr_get_xPlacement_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphValueRecord>.NativeClassPtr, 100663400);
			GlyphValueRecord.NativeMethodInfoPtr_get_yPlacement_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphValueRecord>.NativeClassPtr, 100663401);
			GlyphValueRecord.NativeMethodInfoPtr_get_xAdvance_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphValueRecord>.NativeClassPtr, 100663402);
			GlyphValueRecord.NativeMethodInfoPtr_get_yAdvance_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphValueRecord>.NativeClassPtr, 100663403);
			GlyphValueRecord.NativeMethodInfoPtr_op_Addition_Public_Static_GlyphValueRecord_GlyphValueRecord_GlyphValueRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphValueRecord>.NativeClassPtr, 100663404);
			GlyphValueRecord.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphValueRecord>.NativeClassPtr, 100663405);
			GlyphValueRecord.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphValueRecord>.NativeClassPtr, 100663406);
			GlyphValueRecord.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_GlyphValueRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphValueRecord>.NativeClassPtr, 100663407);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00007984 File Offset: 0x00005B84
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<GlyphValueRecord>.NativeClassPtr, ref this));
		}

		// Token: 0x060001DD RID: 477 RVA: 0x000079C0 File Offset: 0x00005BC0
		public static GlyphValueRecord operator *(GlyphValueRecord a, float emScale)
		{
			a.m_XPlacement = a.xPlacement * emScale;
			a.m_YPlacement = a.yPlacement * emScale;
			a.m_XAdvance = a.xAdvance * emScale;
			a.m_YAdvance = a.yAdvance * emScale;
			return a;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00007A14 File Offset: 0x00005C14
		public static bool operator ==(GlyphValueRecord lhs, GlyphValueRecord rhs)
		{
			return lhs.m_XPlacement == rhs.m_XPlacement && lhs.m_YPlacement == rhs.m_YPlacement && lhs.m_XAdvance == rhs.m_XAdvance && lhs.m_YAdvance == rhs.m_YAdvance;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00007A64 File Offset: 0x00005C64
		public static bool operator !=(GlyphValueRecord lhs, GlyphValueRecord rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x04000126 RID: 294
		private static readonly IntPtr NativeFieldInfoPtr_m_XPlacement;

		// Token: 0x04000127 RID: 295
		private static readonly IntPtr NativeFieldInfoPtr_m_YPlacement;

		// Token: 0x04000128 RID: 296
		private static readonly IntPtr NativeFieldInfoPtr_m_XAdvance;

		// Token: 0x04000129 RID: 297
		private static readonly IntPtr NativeFieldInfoPtr_m_YAdvance;

		// Token: 0x0400012A RID: 298
		private static readonly IntPtr NativeMethodInfoPtr_get_xPlacement_Public_get_Single_0;

		// Token: 0x0400012B RID: 299
		private static readonly IntPtr NativeMethodInfoPtr_get_yPlacement_Public_get_Single_0;

		// Token: 0x0400012C RID: 300
		private static readonly IntPtr NativeMethodInfoPtr_get_xAdvance_Public_get_Single_0;

		// Token: 0x0400012D RID: 301
		private static readonly IntPtr NativeMethodInfoPtr_get_yAdvance_Public_get_Single_0;

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_GlyphValueRecord_GlyphValueRecord_GlyphValueRecord_0;

		// Token: 0x0400012F RID: 303
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000130 RID: 304
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000131 RID: 305
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_GlyphValueRecord_0;

		// Token: 0x04000132 RID: 306
		[FieldOffset(0)]
		public float m_XPlacement;

		// Token: 0x04000133 RID: 307
		[FieldOffset(4)]
		public float m_YPlacement;

		// Token: 0x04000134 RID: 308
		[FieldOffset(8)]
		public float m_XAdvance;

		// Token: 0x04000135 RID: 309
		[FieldOffset(12)]
		public float m_YAdvance;
	}
}

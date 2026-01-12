using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200027E RID: 638
	[StructLayout(2)]
	public struct StyleFloat
	{
		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x0600226B RID: 8811 RVA: 0x000A2658 File Offset: 0x000A0858
		// (set) Token: 0x06002279 RID: 8825 RVA: 0x000A2B5E File Offset: 0x000A0D5E
		public unsafe float value
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 660929, RefRangeEnd = 660941, XrefRangeStart = 660929, XrefRangeEnd = 660929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleFloat.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Value = value;
				this.m_Keyword = StyleKeyword.Undefined;
			}
		}

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x0600226C RID: 8812 RVA: 0x000A269C File Offset: 0x000A089C
		// (set) Token: 0x0600227A RID: 8826 RVA: 0x000A2B6F File Offset: 0x000A0D6F
		public unsafe StyleKeyword keyword
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 660796, RefRangeEnd = 660851, XrefRangeStart = 660796, XrefRangeEnd = 660851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleFloat.NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Keyword = value;
			}
		}

		// Token: 0x0600226D RID: 8813 RVA: 0x000A26E0 File Offset: 0x000A08E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 368428, RefRangeEnd = 368430, XrefRangeStart = 368428, XrefRangeEnd = 368430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleFloat(float v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleFloat.NativeMethodInfoPtr__ctor_Public_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600226E RID: 8814 RVA: 0x000A2728 File Offset: 0x000A0928
		[CallerCount(0)]
		public unsafe StyleFloat(StyleKeyword keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleFloat.NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600226F RID: 8815 RVA: 0x000A2770 File Offset: 0x000A0970
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 636189, RefRangeEnd = 636208, XrefRangeStart = 636189, XrefRangeEnd = 636208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleFloat(float v, StyleKeyword keyword)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyword;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleFloat.NativeMethodInfoPtr__ctor_Internal_Void_Single_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002270 RID: 8816 RVA: 0x000A27C8 File Offset: 0x000A09C8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 660941, RefRangeEnd = 660945, XrefRangeStart = 660941, XrefRangeEnd = 660941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(StyleFloat lhs, StyleFloat rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleFloat.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleFloat_StyleFloat_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002271 RID: 8817 RVA: 0x000A2830 File Offset: 0x000A0A30
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 660945, RefRangeEnd = 660954, XrefRangeStart = 660945, XrefRangeEnd = 660945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator StyleFloat(StyleKeyword keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleFloat.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleFloat_StyleKeyword_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002272 RID: 8818 RVA: 0x000A2884 File Offset: 0x000A0A84
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 654820, RefRangeEnd = 654842, XrefRangeStart = 654820, XrefRangeEnd = 654842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator StyleFloat(float v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleFloat.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleFloat_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002273 RID: 8819 RVA: 0x000A28D8 File Offset: 0x000A0AD8
		[CallerCount(0)]
		public unsafe bool Equals(StyleFloat other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleFloat.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleFloat_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002274 RID: 8820 RVA: 0x000A292C File Offset: 0x000A0B2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 660954, XrefRangeEnd = 660957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleFloat.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002275 RID: 8821 RVA: 0x000A2984 File Offset: 0x000A0B84
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 654851, RefRangeEnd = 654857, XrefRangeStart = 654851, XrefRangeEnd = 654857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleFloat.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002276 RID: 8822 RVA: 0x000A29C8 File Offset: 0x000A0BC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 660957, XrefRangeEnd = 660963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleFloat.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002277 RID: 8823 RVA: 0x000A2A04 File Offset: 0x000A0C04
		// Note: this type is marked as 'beforefieldinit'.
		static StyleFloat()
		{
			Il2CppClassPointerStore<StyleFloat>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleFloat");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleFloat>.NativeClassPtr);
			StyleFloat.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleFloat>.NativeClassPtr, "m_Value");
			StyleFloat.NativeFieldInfoPtr_m_Keyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleFloat>.NativeClassPtr, "m_Keyword");
			StyleFloat.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleFloat>.NativeClassPtr, 100667308);
			StyleFloat.NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleFloat>.NativeClassPtr, 100667309);
			StyleFloat.NativeMethodInfoPtr__ctor_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleFloat>.NativeClassPtr, 100667310);
			StyleFloat.NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleFloat>.NativeClassPtr, 100667311);
			StyleFloat.NativeMethodInfoPtr__ctor_Internal_Void_Single_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleFloat>.NativeClassPtr, 100667312);
			StyleFloat.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleFloat_StyleFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleFloat>.NativeClassPtr, 100667313);
			StyleFloat.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleFloat_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleFloat>.NativeClassPtr, 100667314);
			StyleFloat.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleFloat_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleFloat>.NativeClassPtr, 100667315);
			StyleFloat.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleFloat>.NativeClassPtr, 100667316);
			StyleFloat.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleFloat>.NativeClassPtr, 100667317);
			StyleFloat.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleFloat>.NativeClassPtr, 100667318);
			StyleFloat.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleFloat>.NativeClassPtr, 100667319);
		}

		// Token: 0x06002278 RID: 8824 RVA: 0x000A2B4C File Offset: 0x000A0D4C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StyleFloat>.NativeClassPtr, ref this));
		}

		// Token: 0x0600227B RID: 8827 RVA: 0x000A2B7C File Offset: 0x000A0D7C
		public static bool operator !=(StyleFloat lhs, StyleFloat rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x040017AE RID: 6062
		private static readonly IntPtr NativeFieldInfoPtr_m_Value;

		// Token: 0x040017AF RID: 6063
		private static readonly IntPtr NativeFieldInfoPtr_m_Keyword;

		// Token: 0x040017B0 RID: 6064
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Single_0;

		// Token: 0x040017B1 RID: 6065
		private static readonly IntPtr NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0;

		// Token: 0x040017B2 RID: 6066
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_0;

		// Token: 0x040017B3 RID: 6067
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0;

		// Token: 0x040017B4 RID: 6068
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Single_StyleKeyword_0;

		// Token: 0x040017B5 RID: 6069
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleFloat_StyleFloat_0;

		// Token: 0x040017B6 RID: 6070
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_StyleFloat_StyleKeyword_0;

		// Token: 0x040017B7 RID: 6071
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_StyleFloat_Single_0;

		// Token: 0x040017B8 RID: 6072
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleFloat_0;

		// Token: 0x040017B9 RID: 6073
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040017BA RID: 6074
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040017BB RID: 6075
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040017BC RID: 6076
		[FieldOffset(0)]
		public float m_Value;

		// Token: 0x040017BD RID: 6077
		[FieldOffset(4)]
		public StyleKeyword m_Keyword;
	}
}

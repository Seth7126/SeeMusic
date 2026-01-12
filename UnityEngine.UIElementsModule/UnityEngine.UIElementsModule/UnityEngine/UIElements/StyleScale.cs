using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000282 RID: 642
	[StructLayout(2)]
	public struct StyleScale
	{
		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x060022AE RID: 8878 RVA: 0x000A3A18 File Offset: 0x000A1C18
		// (set) Token: 0x060022BA RID: 8890 RVA: 0x000A3E5A File Offset: 0x000A205A
		public unsafe Scale value
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 659992, RefRangeEnd = 659993, XrefRangeStart = 659992, XrefRangeEnd = 659993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleScale.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Scale_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Value = value;
				this.m_Keyword = StyleKeyword.Undefined;
			}
		}

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x060022AF RID: 8879 RVA: 0x000A3A5C File Offset: 0x000A1C5C
		// (set) Token: 0x060022BB RID: 8891 RVA: 0x000A3E6B File Offset: 0x000A206B
		public unsafe StyleKeyword keyword
		{
			[CallerCount(37)]
			[CachedScanResults(RefRangeStart = 659993, RefRangeEnd = 660030, XrefRangeStart = 659993, XrefRangeEnd = 660030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleScale.NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Keyword = value;
			}
		}

		// Token: 0x060022B0 RID: 8880 RVA: 0x000A3AA0 File Offset: 0x000A1CA0
		[CallerCount(0)]
		public unsafe StyleScale(StyleKeyword keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleScale.NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060022B1 RID: 8881 RVA: 0x000A3AE8 File Offset: 0x000A1CE8
		[CallerCount(0)]
		public unsafe StyleScale(Scale v, StyleKeyword keyword)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyword;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleScale.NativeMethodInfoPtr__ctor_Internal_Void_Scale_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060022B2 RID: 8882 RVA: 0x000A3B40 File Offset: 0x000A1D40
		[CallerCount(0)]
		public unsafe static bool operator ==(StyleScale lhs, StyleScale rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleScale.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleScale_StyleScale_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060022B3 RID: 8883 RVA: 0x000A3BA8 File Offset: 0x000A1DA8
		[CallerCount(0)]
		public unsafe static implicit operator StyleScale(StyleKeyword keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleScale.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleScale_StyleKeyword_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022B4 RID: 8884 RVA: 0x000A3BFC File Offset: 0x000A1DFC
		[CallerCount(0)]
		public unsafe bool Equals(StyleScale other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleScale.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleScale_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022B5 RID: 8885 RVA: 0x000A3C50 File Offset: 0x000A1E50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661192, XrefRangeEnd = 661195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleScale.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022B6 RID: 8886 RVA: 0x000A3CA8 File Offset: 0x000A1EA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661195, XrefRangeEnd = 661198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleScale.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060022B7 RID: 8887 RVA: 0x000A3CEC File Offset: 0x000A1EEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661198, XrefRangeEnd = 661204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleScale.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060022B8 RID: 8888 RVA: 0x000A3D28 File Offset: 0x000A1F28
		// Note: this type is marked as 'beforefieldinit'.
		static StyleScale()
		{
			Il2CppClassPointerStore<StyleScale>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleScale");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleScale>.NativeClassPtr);
			StyleScale.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleScale>.NativeClassPtr, "m_Value");
			StyleScale.NativeFieldInfoPtr_m_Keyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleScale>.NativeClassPtr, "m_Keyword");
			StyleScale.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Scale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleScale>.NativeClassPtr, 100667352);
			StyleScale.NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleScale>.NativeClassPtr, 100667353);
			StyleScale.NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleScale>.NativeClassPtr, 100667354);
			StyleScale.NativeMethodInfoPtr__ctor_Internal_Void_Scale_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleScale>.NativeClassPtr, 100667355);
			StyleScale.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleScale_StyleScale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleScale>.NativeClassPtr, 100667356);
			StyleScale.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleScale_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleScale>.NativeClassPtr, 100667357);
			StyleScale.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleScale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleScale>.NativeClassPtr, 100667358);
			StyleScale.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleScale>.NativeClassPtr, 100667359);
			StyleScale.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleScale>.NativeClassPtr, 100667360);
			StyleScale.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleScale>.NativeClassPtr, 100667361);
		}

		// Token: 0x060022B9 RID: 8889 RVA: 0x000A3E48 File Offset: 0x000A2048
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StyleScale>.NativeClassPtr, ref this));
		}

		// Token: 0x060022BC RID: 8892 RVA: 0x000A3E78 File Offset: 0x000A2078
		public static bool operator !=(StyleScale lhs, StyleScale rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x060022BD RID: 8893 RVA: 0x000A3E94 File Offset: 0x000A2094
		public static implicit operator StyleScale(Scale v)
		{
			return new StyleScale(v);
		}

		// Token: 0x040017EA RID: 6122
		private static readonly IntPtr NativeFieldInfoPtr_m_Value;

		// Token: 0x040017EB RID: 6123
		private static readonly IntPtr NativeFieldInfoPtr_m_Keyword;

		// Token: 0x040017EC RID: 6124
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Scale_0;

		// Token: 0x040017ED RID: 6125
		private static readonly IntPtr NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0;

		// Token: 0x040017EE RID: 6126
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0;

		// Token: 0x040017EF RID: 6127
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Scale_StyleKeyword_0;

		// Token: 0x040017F0 RID: 6128
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleScale_StyleScale_0;

		// Token: 0x040017F1 RID: 6129
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_StyleScale_StyleKeyword_0;

		// Token: 0x040017F2 RID: 6130
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleScale_0;

		// Token: 0x040017F3 RID: 6131
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040017F4 RID: 6132
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040017F5 RID: 6133
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040017F6 RID: 6134
		[FieldOffset(0)]
		public Scale m_Value;

		// Token: 0x040017F7 RID: 6135
		[FieldOffset(16)]
		public StyleKeyword m_Keyword;
	}
}

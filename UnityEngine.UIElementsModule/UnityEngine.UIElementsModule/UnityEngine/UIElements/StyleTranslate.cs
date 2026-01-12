using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000283 RID: 643
	[StructLayout(2)]
	public struct StyleTranslate
	{
		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x060022BE RID: 8894 RVA: 0x000A3EAC File Offset: 0x000A20AC
		// (set) Token: 0x060022CC RID: 8908 RVA: 0x000A43B2 File Offset: 0x000A25B2
		public unsafe Translate value
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 660047, RefRangeEnd = 660055, XrefRangeStart = 660047, XrefRangeEnd = 660055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTranslate.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Translate_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Value = value;
				this.m_Keyword = StyleKeyword.Undefined;
			}
		}

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x060022BF RID: 8895 RVA: 0x000A3EF0 File Offset: 0x000A20F0
		// (set) Token: 0x060022CD RID: 8909 RVA: 0x000A43C3 File Offset: 0x000A25C3
		public unsafe StyleKeyword keyword
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 623728, RefRangeEnd = 623783, XrefRangeStart = 623728, XrefRangeEnd = 623783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTranslate.NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Keyword = value;
			}
		}

		// Token: 0x060022C0 RID: 8896 RVA: 0x000A3F34 File Offset: 0x000A2134
		[CallerCount(0)]
		public unsafe StyleTranslate(Translate v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTranslate.NativeMethodInfoPtr__ctor_Public_Void_Translate_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060022C1 RID: 8897 RVA: 0x000A3F7C File Offset: 0x000A217C
		[CallerCount(0)]
		public unsafe StyleTranslate(StyleKeyword keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTranslate.NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060022C2 RID: 8898 RVA: 0x000A3FC4 File Offset: 0x000A21C4
		[CallerCount(0)]
		public unsafe StyleTranslate(Translate v, StyleKeyword keyword)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyword;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTranslate.NativeMethodInfoPtr__ctor_Internal_Void_Translate_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060022C3 RID: 8899 RVA: 0x000A401C File Offset: 0x000A221C
		[CallerCount(0)]
		public unsafe static bool operator ==(StyleTranslate lhs, StyleTranslate rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTranslate.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleTranslate_StyleTranslate_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060022C4 RID: 8900 RVA: 0x000A4084 File Offset: 0x000A2284
		[CallerCount(0)]
		public unsafe static implicit operator StyleTranslate(StyleKeyword keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTranslate.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleTranslate_StyleKeyword_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022C5 RID: 8901 RVA: 0x000A40D8 File Offset: 0x000A22D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 661204, RefRangeEnd = 661205, XrefRangeStart = 661204, XrefRangeEnd = 661204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator StyleTranslate(Translate v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTranslate.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleTranslate_Translate_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022C6 RID: 8902 RVA: 0x000A412C File Offset: 0x000A232C
		[CallerCount(0)]
		public unsafe bool Equals(StyleTranslate other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTranslate.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleTranslate_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022C7 RID: 8903 RVA: 0x000A4180 File Offset: 0x000A2380
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661205, XrefRangeEnd = 661209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTranslate.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022C8 RID: 8904 RVA: 0x000A41D8 File Offset: 0x000A23D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661209, XrefRangeEnd = 661210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTranslate.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060022C9 RID: 8905 RVA: 0x000A421C File Offset: 0x000A241C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661210, XrefRangeEnd = 661216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTranslate.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060022CA RID: 8906 RVA: 0x000A4258 File Offset: 0x000A2458
		// Note: this type is marked as 'beforefieldinit'.
		static StyleTranslate()
		{
			Il2CppClassPointerStore<StyleTranslate>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleTranslate");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleTranslate>.NativeClassPtr);
			StyleTranslate.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleTranslate>.NativeClassPtr, "m_Value");
			StyleTranslate.NativeFieldInfoPtr_m_Keyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleTranslate>.NativeClassPtr, "m_Keyword");
			StyleTranslate.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Translate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTranslate>.NativeClassPtr, 100667362);
			StyleTranslate.NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTranslate>.NativeClassPtr, 100667363);
			StyleTranslate.NativeMethodInfoPtr__ctor_Public_Void_Translate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTranslate>.NativeClassPtr, 100667364);
			StyleTranslate.NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTranslate>.NativeClassPtr, 100667365);
			StyleTranslate.NativeMethodInfoPtr__ctor_Internal_Void_Translate_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTranslate>.NativeClassPtr, 100667366);
			StyleTranslate.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleTranslate_StyleTranslate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTranslate>.NativeClassPtr, 100667367);
			StyleTranslate.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleTranslate_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTranslate>.NativeClassPtr, 100667368);
			StyleTranslate.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleTranslate_Translate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTranslate>.NativeClassPtr, 100667369);
			StyleTranslate.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleTranslate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTranslate>.NativeClassPtr, 100667370);
			StyleTranslate.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTranslate>.NativeClassPtr, 100667371);
			StyleTranslate.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTranslate>.NativeClassPtr, 100667372);
			StyleTranslate.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTranslate>.NativeClassPtr, 100667373);
		}

		// Token: 0x060022CB RID: 8907 RVA: 0x000A43A0 File Offset: 0x000A25A0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StyleTranslate>.NativeClassPtr, ref this));
		}

		// Token: 0x060022CE RID: 8910 RVA: 0x000A43D0 File Offset: 0x000A25D0
		public static bool operator !=(StyleTranslate lhs, StyleTranslate rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x040017F8 RID: 6136
		private static readonly IntPtr NativeFieldInfoPtr_m_Value;

		// Token: 0x040017F9 RID: 6137
		private static readonly IntPtr NativeFieldInfoPtr_m_Keyword;

		// Token: 0x040017FA RID: 6138
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Translate_0;

		// Token: 0x040017FB RID: 6139
		private static readonly IntPtr NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0;

		// Token: 0x040017FC RID: 6140
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Translate_0;

		// Token: 0x040017FD RID: 6141
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0;

		// Token: 0x040017FE RID: 6142
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Translate_StyleKeyword_0;

		// Token: 0x040017FF RID: 6143
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleTranslate_StyleTranslate_0;

		// Token: 0x04001800 RID: 6144
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_StyleTranslate_StyleKeyword_0;

		// Token: 0x04001801 RID: 6145
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_StyleTranslate_Translate_0;

		// Token: 0x04001802 RID: 6146
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleTranslate_0;

		// Token: 0x04001803 RID: 6147
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001804 RID: 6148
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001805 RID: 6149
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04001806 RID: 6150
		[FieldOffset(0)]
		public Translate m_Value;

		// Token: 0x04001807 RID: 6151
		[FieldOffset(24)]
		public StyleKeyword m_Keyword;
	}
}

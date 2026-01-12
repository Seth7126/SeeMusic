using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000284 RID: 644
	[StructLayout(2)]
	public struct StyleTextShadow
	{
		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x060022CF RID: 8911 RVA: 0x000A43EC File Offset: 0x000A25EC
		// (set) Token: 0x060022DB RID: 8923 RVA: 0x000A482E File Offset: 0x000A2A2E
		public unsafe TextShadow value
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 661216, RefRangeEnd = 661217, XrefRangeStart = 661216, XrefRangeEnd = 661216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTextShadow.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_TextShadow_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Value = value;
				this.m_Keyword = StyleKeyword.Undefined;
			}
		}

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x060022D0 RID: 8912 RVA: 0x000A4430 File Offset: 0x000A2630
		// (set) Token: 0x060022DC RID: 8924 RVA: 0x000A483F File Offset: 0x000A2A3F
		public unsafe StyleKeyword keyword
		{
			[CallerCount(217)]
			[CachedScanResults(RefRangeStart = 631296, RefRangeEnd = 631513, XrefRangeStart = 631296, XrefRangeEnd = 631513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTextShadow.NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Keyword = value;
			}
		}

		// Token: 0x060022D1 RID: 8913 RVA: 0x000A4474 File Offset: 0x000A2674
		[CallerCount(0)]
		public unsafe StyleTextShadow(StyleKeyword keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTextShadow.NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060022D2 RID: 8914 RVA: 0x000A44BC File Offset: 0x000A26BC
		[CallerCount(0)]
		public unsafe StyleTextShadow(TextShadow v, StyleKeyword keyword)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyword;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTextShadow.NativeMethodInfoPtr__ctor_Internal_Void_TextShadow_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060022D3 RID: 8915 RVA: 0x000A4514 File Offset: 0x000A2714
		[CallerCount(0)]
		public unsafe static bool operator ==(StyleTextShadow lhs, StyleTextShadow rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTextShadow.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleTextShadow_StyleTextShadow_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060022D4 RID: 8916 RVA: 0x000A457C File Offset: 0x000A277C
		[CallerCount(0)]
		public unsafe static implicit operator StyleTextShadow(StyleKeyword keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTextShadow.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleTextShadow_StyleKeyword_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022D5 RID: 8917 RVA: 0x000A45D0 File Offset: 0x000A27D0
		[CallerCount(0)]
		public unsafe bool Equals(StyleTextShadow other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTextShadow.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleTextShadow_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022D6 RID: 8918 RVA: 0x000A4624 File Offset: 0x000A2824
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661217, XrefRangeEnd = 661221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTextShadow.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022D7 RID: 8919 RVA: 0x000A467C File Offset: 0x000A287C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661221, XrefRangeEnd = 661223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTextShadow.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060022D8 RID: 8920 RVA: 0x000A46C0 File Offset: 0x000A28C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661223, XrefRangeEnd = 661229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTextShadow.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060022D9 RID: 8921 RVA: 0x000A46FC File Offset: 0x000A28FC
		// Note: this type is marked as 'beforefieldinit'.
		static StyleTextShadow()
		{
			Il2CppClassPointerStore<StyleTextShadow>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleTextShadow");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleTextShadow>.NativeClassPtr);
			StyleTextShadow.NativeFieldInfoPtr_m_Keyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleTextShadow>.NativeClassPtr, "m_Keyword");
			StyleTextShadow.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleTextShadow>.NativeClassPtr, "m_Value");
			StyleTextShadow.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_TextShadow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTextShadow>.NativeClassPtr, 100667374);
			StyleTextShadow.NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTextShadow>.NativeClassPtr, 100667375);
			StyleTextShadow.NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTextShadow>.NativeClassPtr, 100667376);
			StyleTextShadow.NativeMethodInfoPtr__ctor_Internal_Void_TextShadow_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTextShadow>.NativeClassPtr, 100667377);
			StyleTextShadow.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleTextShadow_StyleTextShadow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTextShadow>.NativeClassPtr, 100667378);
			StyleTextShadow.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleTextShadow_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTextShadow>.NativeClassPtr, 100667379);
			StyleTextShadow.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleTextShadow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTextShadow>.NativeClassPtr, 100667380);
			StyleTextShadow.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTextShadow>.NativeClassPtr, 100667381);
			StyleTextShadow.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTextShadow>.NativeClassPtr, 100667382);
			StyleTextShadow.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTextShadow>.NativeClassPtr, 100667383);
		}

		// Token: 0x060022DA RID: 8922 RVA: 0x000A481C File Offset: 0x000A2A1C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StyleTextShadow>.NativeClassPtr, ref this));
		}

		// Token: 0x060022DD RID: 8925 RVA: 0x000A484C File Offset: 0x000A2A4C
		public static bool operator !=(StyleTextShadow lhs, StyleTextShadow rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x060022DE RID: 8926 RVA: 0x000A4868 File Offset: 0x000A2A68
		public static implicit operator StyleTextShadow(TextShadow v)
		{
			return new StyleTextShadow(v);
		}

		// Token: 0x04001808 RID: 6152
		private static readonly IntPtr NativeFieldInfoPtr_m_Keyword;

		// Token: 0x04001809 RID: 6153
		private static readonly IntPtr NativeFieldInfoPtr_m_Value;

		// Token: 0x0400180A RID: 6154
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_TextShadow_0;

		// Token: 0x0400180B RID: 6155
		private static readonly IntPtr NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0;

		// Token: 0x0400180C RID: 6156
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0;

		// Token: 0x0400180D RID: 6157
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_TextShadow_StyleKeyword_0;

		// Token: 0x0400180E RID: 6158
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleTextShadow_StyleTextShadow_0;

		// Token: 0x0400180F RID: 6159
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_StyleTextShadow_StyleKeyword_0;

		// Token: 0x04001810 RID: 6160
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleTextShadow_0;

		// Token: 0x04001811 RID: 6161
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001812 RID: 6162
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001813 RID: 6163
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04001814 RID: 6164
		[FieldOffset(0)]
		public StyleKeyword m_Keyword;

		// Token: 0x04001815 RID: 6165
		[FieldOffset(4)]
		public TextShadow m_Value;
	}
}

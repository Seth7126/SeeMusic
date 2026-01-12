using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000279 RID: 633
	[StructLayout(2)]
	public struct StyleColor
	{
		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x0600220F RID: 8719 RVA: 0x000A0918 File Offset: 0x0009EB18
		// (set) Token: 0x0600221B RID: 8731 RVA: 0x000A0D5A File Offset: 0x0009EF5A
		public unsafe Color value
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 659992, RefRangeEnd = 659993, XrefRangeStart = 659992, XrefRangeEnd = 659992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleColor.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Color_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Value = value;
				this.m_Keyword = StyleKeyword.Undefined;
			}
		}

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x06002210 RID: 8720 RVA: 0x000A095C File Offset: 0x0009EB5C
		// (set) Token: 0x0600221C RID: 8732 RVA: 0x000A0D6B File Offset: 0x0009EF6B
		public unsafe StyleKeyword keyword
		{
			[CallerCount(37)]
			[CachedScanResults(RefRangeStart = 659993, RefRangeEnd = 660030, XrefRangeStart = 659993, XrefRangeEnd = 659993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleColor.NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Keyword = value;
			}
		}

		// Token: 0x06002211 RID: 8721 RVA: 0x000A09A0 File Offset: 0x0009EBA0
		[CallerCount(0)]
		public unsafe StyleColor(Color v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleColor.NativeMethodInfoPtr__ctor_Public_Void_Color_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002212 RID: 8722 RVA: 0x000A09E8 File Offset: 0x0009EBE8
		[CallerCount(0)]
		public unsafe StyleColor(Color v, StyleKeyword keyword)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyword;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleColor.NativeMethodInfoPtr__ctor_Internal_Void_Color_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002213 RID: 8723 RVA: 0x000A0A40 File Offset: 0x0009EC40
		[CallerCount(0)]
		public unsafe static bool operator ==(StyleColor lhs, StyleColor rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleColor.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleColor_StyleColor_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002214 RID: 8724 RVA: 0x000A0AA8 File Offset: 0x0009ECA8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 660030, RefRangeEnd = 660037, XrefRangeStart = 660030, XrefRangeEnd = 660030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator StyleColor(Color v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleColor.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleColor_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002215 RID: 8725 RVA: 0x000A0AFC File Offset: 0x0009ECFC
		[CallerCount(0)]
		public unsafe bool Equals(StyleColor other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleColor.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleColor_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002216 RID: 8726 RVA: 0x000A0B50 File Offset: 0x0009ED50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 660037, XrefRangeEnd = 660040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleColor.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002217 RID: 8727 RVA: 0x000A0BA8 File Offset: 0x0009EDA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 660040, XrefRangeEnd = 660041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleColor.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002218 RID: 8728 RVA: 0x000A0BEC File Offset: 0x0009EDEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 660041, XrefRangeEnd = 660047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleColor.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002219 RID: 8729 RVA: 0x000A0C28 File Offset: 0x0009EE28
		// Note: this type is marked as 'beforefieldinit'.
		static StyleColor()
		{
			Il2CppClassPointerStore<StyleColor>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleColor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleColor>.NativeClassPtr);
			StyleColor.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleColor>.NativeClassPtr, "m_Value");
			StyleColor.NativeFieldInfoPtr_m_Keyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleColor>.NativeClassPtr, "m_Keyword");
			StyleColor.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleColor>.NativeClassPtr, 100667259);
			StyleColor.NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleColor>.NativeClassPtr, 100667260);
			StyleColor.NativeMethodInfoPtr__ctor_Public_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleColor>.NativeClassPtr, 100667261);
			StyleColor.NativeMethodInfoPtr__ctor_Internal_Void_Color_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleColor>.NativeClassPtr, 100667262);
			StyleColor.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleColor_StyleColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleColor>.NativeClassPtr, 100667263);
			StyleColor.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleColor_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleColor>.NativeClassPtr, 100667264);
			StyleColor.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleColor>.NativeClassPtr, 100667265);
			StyleColor.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleColor>.NativeClassPtr, 100667266);
			StyleColor.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleColor>.NativeClassPtr, 100667267);
			StyleColor.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleColor>.NativeClassPtr, 100667268);
		}

		// Token: 0x0600221A RID: 8730 RVA: 0x000A0D48 File Offset: 0x0009EF48
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StyleColor>.NativeClassPtr, ref this));
		}

		// Token: 0x0600221D RID: 8733 RVA: 0x000A0D78 File Offset: 0x0009EF78
		public static bool operator !=(StyleColor lhs, StyleColor rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x0600221E RID: 8734 RVA: 0x000A0D94 File Offset: 0x0009EF94
		public static bool operator ==(StyleColor lhs, Color rhs)
		{
			StyleColor styleColor = new StyleColor(rhs);
			return lhs == styleColor;
		}

		// Token: 0x0600221F RID: 8735 RVA: 0x000A0DB8 File Offset: 0x0009EFB8
		public static bool operator !=(StyleColor lhs, Color rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x06002220 RID: 8736 RVA: 0x000A0DD4 File Offset: 0x0009EFD4
		public static implicit operator StyleColor(StyleKeyword keyword)
		{
			return new StyleColor(keyword);
		}

		// Token: 0x04001771 RID: 6001
		private static readonly IntPtr NativeFieldInfoPtr_m_Value;

		// Token: 0x04001772 RID: 6002
		private static readonly IntPtr NativeFieldInfoPtr_m_Keyword;

		// Token: 0x04001773 RID: 6003
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Color_0;

		// Token: 0x04001774 RID: 6004
		private static readonly IntPtr NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0;

		// Token: 0x04001775 RID: 6005
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Color_0;

		// Token: 0x04001776 RID: 6006
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Color_StyleKeyword_0;

		// Token: 0x04001777 RID: 6007
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleColor_StyleColor_0;

		// Token: 0x04001778 RID: 6008
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_StyleColor_Color_0;

		// Token: 0x04001779 RID: 6009
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleColor_0;

		// Token: 0x0400177A RID: 6010
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400177B RID: 6011
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400177C RID: 6012
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400177D RID: 6013
		[FieldOffset(0)]
		public Color m_Value;

		// Token: 0x0400177E RID: 6014
		[FieldOffset(16)]
		public StyleKeyword m_Keyword;
	}
}

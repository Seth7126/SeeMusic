using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200027A RID: 634
	public sealed class StyleCursor : ValueType
	{
		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06002221 RID: 8737 RVA: 0x000A0DEC File Offset: 0x0009EFEC
		// (set) Token: 0x06002232 RID: 8754 RVA: 0x000A13B1 File Offset: 0x0009F5B1
		public unsafe Cursor value
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 660047, RefRangeEnd = 660055, XrefRangeStart = 660047, XrefRangeEnd = 660047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleCursor.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Cursor_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Cursor(intPtr);
			}
			set
			{
				this.m_Value = value;
				this.m_Keyword = StyleKeyword.Undefined;
			}
		}

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06002222 RID: 8738 RVA: 0x000A0E3C File Offset: 0x0009F03C
		// (set) Token: 0x06002233 RID: 8755 RVA: 0x000A13C2 File Offset: 0x0009F5C2
		public unsafe StyleKeyword keyword
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 623728, RefRangeEnd = 623783, XrefRangeStart = 623728, XrefRangeEnd = 623783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleCursor.NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Keyword = value;
			}
		}

		// Token: 0x06002223 RID: 8739 RVA: 0x000A0E94 File Offset: 0x0009F094
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 660055, XrefRangeEnd = 660056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleCursor(StyleKeyword keyword)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleCursor>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleCursor.NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002224 RID: 8740 RVA: 0x000A0EF8 File Offset: 0x0009F0F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 660056, XrefRangeEnd = 660057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleCursor(Cursor v, StyleKeyword keyword)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleCursor>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyword;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleCursor.NativeMethodInfoPtr__ctor_Internal_Void_Cursor_StyleKeyword_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002225 RID: 8741 RVA: 0x000A0F78 File Offset: 0x0009F178
		[CallerCount(0)]
		public unsafe static bool operator ==(StyleCursor lhs, StyleCursor rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(lhs));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rhs));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleCursor.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleCursor_StyleCursor_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002226 RID: 8742 RVA: 0x000A0FF4 File Offset: 0x0009F1F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 660057, XrefRangeEnd = 660058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator StyleCursor(StyleKeyword keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleCursor.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleCursor_StyleKeyword_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new StyleCursor(intPtr);
			}
		}

		// Token: 0x06002227 RID: 8743 RVA: 0x000A1044 File Offset: 0x0009F244
		[CallerCount(0)]
		public unsafe bool Equals(StyleCursor other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleCursor.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleCursor_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002228 RID: 8744 RVA: 0x000A10B8 File Offset: 0x0009F2B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 660058, XrefRangeEnd = 660062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleCursor.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002229 RID: 8745 RVA: 0x000A1124 File Offset: 0x0009F324
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 660062, XrefRangeEnd = 660063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleCursor.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600222A RID: 8746 RVA: 0x000A117C File Offset: 0x0009F37C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 660063, XrefRangeEnd = 660069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleCursor.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600222B RID: 8747 RVA: 0x000A11CC File Offset: 0x0009F3CC
		// Note: this type is marked as 'beforefieldinit'.
		static StyleCursor()
		{
			Il2CppClassPointerStore<StyleCursor>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleCursor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleCursor>.NativeClassPtr);
			StyleCursor.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleCursor>.NativeClassPtr, "m_Value");
			StyleCursor.NativeFieldInfoPtr_m_Keyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleCursor>.NativeClassPtr, "m_Keyword");
			StyleCursor.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Cursor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleCursor>.NativeClassPtr, 100667269);
			StyleCursor.NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleCursor>.NativeClassPtr, 100667270);
			StyleCursor.NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleCursor>.NativeClassPtr, 100667271);
			StyleCursor.NativeMethodInfoPtr__ctor_Internal_Void_Cursor_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleCursor>.NativeClassPtr, 100667272);
			StyleCursor.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleCursor_StyleCursor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleCursor>.NativeClassPtr, 100667273);
			StyleCursor.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleCursor_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleCursor>.NativeClassPtr, 100667274);
			StyleCursor.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleCursor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleCursor>.NativeClassPtr, 100667275);
			StyleCursor.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleCursor>.NativeClassPtr, 100667276);
			StyleCursor.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleCursor>.NativeClassPtr, 100667277);
			StyleCursor.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleCursor>.NativeClassPtr, 100667278);
		}

		// Token: 0x0600222C RID: 8748 RVA: 0x0000679C File Offset: 0x0000499C
		public StyleCursor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600222D RID: 8749 RVA: 0x000A12EC File Offset: 0x0009F4EC
		public StyleCursor()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleCursor>.NativeClassPtr))
		{
		}

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x0600222E RID: 8750 RVA: 0x000A1300 File Offset: 0x0009F500
		// (set) Token: 0x0600222F RID: 8751 RVA: 0x000A1332 File Offset: 0x0009F532
		public Cursor m_Value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleCursor.NativeFieldInfoPtr_m_Value);
				return new Cursor(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Cursor>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleCursor.NativeFieldInfoPtr_m_Value), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Cursor>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06002230 RID: 8752 RVA: 0x000A1368 File Offset: 0x0009F568
		// (set) Token: 0x06002231 RID: 8753 RVA: 0x000A1390 File Offset: 0x0009F590
		public unsafe StyleKeyword m_Keyword
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleCursor.NativeFieldInfoPtr_m_Keyword);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleCursor.NativeFieldInfoPtr_m_Keyword)) = value;
			}
		}

		// Token: 0x06002234 RID: 8756 RVA: 0x000A13CC File Offset: 0x0009F5CC
		public static bool operator !=(StyleCursor lhs, StyleCursor rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x06002235 RID: 8757 RVA: 0x000A13E8 File Offset: 0x0009F5E8
		public static implicit operator StyleCursor(Cursor v)
		{
			return new StyleCursor(v);
		}

		// Token: 0x0400177F RID: 6015
		private static readonly IntPtr NativeFieldInfoPtr_m_Value;

		// Token: 0x04001780 RID: 6016
		private static readonly IntPtr NativeFieldInfoPtr_m_Keyword;

		// Token: 0x04001781 RID: 6017
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Cursor_0;

		// Token: 0x04001782 RID: 6018
		private static readonly IntPtr NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0;

		// Token: 0x04001783 RID: 6019
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0;

		// Token: 0x04001784 RID: 6020
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Cursor_StyleKeyword_0;

		// Token: 0x04001785 RID: 6021
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleCursor_StyleCursor_0;

		// Token: 0x04001786 RID: 6022
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_StyleCursor_StyleKeyword_0;

		// Token: 0x04001787 RID: 6023
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleCursor_0;

		// Token: 0x04001788 RID: 6024
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001789 RID: 6025
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400178A RID: 6026
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}

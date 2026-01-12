using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000280 RID: 640
	[StructLayout(2)]
	public struct StyleLength
	{
		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x0600228C RID: 8844 RVA: 0x000A302C File Offset: 0x000A122C
		// (set) Token: 0x0600229A RID: 8858 RVA: 0x000A3532 File Offset: 0x000A1732
		public unsafe Length value
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 660974, RefRangeEnd = 660975, XrefRangeStart = 660974, XrefRangeEnd = 660974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleLength.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Length_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Value = value;
				this.m_Keyword = StyleKeyword.Undefined;
			}
		}

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x0600228D RID: 8845 RVA: 0x000A3070 File Offset: 0x000A1270
		// (set) Token: 0x0600229B RID: 8859 RVA: 0x000A3543 File Offset: 0x000A1743
		public unsafe StyleKeyword keyword
		{
			[CallerCount(67)]
			[CachedScanResults(RefRangeStart = 660975, RefRangeEnd = 661042, XrefRangeStart = 660975, XrefRangeEnd = 660975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleLength.NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Keyword = value;
			}
		}

		// Token: 0x0600228E RID: 8846 RVA: 0x000A30B4 File Offset: 0x000A12B4
		[CallerCount(0)]
		public unsafe StyleLength(float v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleLength.NativeMethodInfoPtr__ctor_Public_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600228F RID: 8847 RVA: 0x000A30FC File Offset: 0x000A12FC
		[CallerCount(0)]
		public unsafe StyleLength(StyleKeyword keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleLength.NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002290 RID: 8848 RVA: 0x000A3144 File Offset: 0x000A1344
		[CallerCount(0)]
		public unsafe StyleLength(Length v, StyleKeyword keyword)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyword;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleLength.NativeMethodInfoPtr__ctor_Internal_Void_Length_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002291 RID: 8849 RVA: 0x000A319C File Offset: 0x000A139C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 661042, RefRangeEnd = 661043, XrefRangeStart = 661042, XrefRangeEnd = 661042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(StyleLength lhs, StyleLength rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleLength.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleLength_StyleLength_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002292 RID: 8850 RVA: 0x000A3204 File Offset: 0x000A1404
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 661043, RefRangeEnd = 661066, XrefRangeStart = 661043, XrefRangeEnd = 661043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator StyleLength(StyleKeyword keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleLength.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleLength_StyleKeyword_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002293 RID: 8851 RVA: 0x000A3258 File Offset: 0x000A1458
		[CallerCount(105)]
		[CachedScanResults(RefRangeStart = 661066, RefRangeEnd = 661171, XrefRangeStart = 661066, XrefRangeEnd = 661066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator StyleLength(float v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleLength.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleLength_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002294 RID: 8852 RVA: 0x000A32AC File Offset: 0x000A14AC
		[CallerCount(0)]
		public unsafe bool Equals(StyleLength other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleLength.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleLength_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002295 RID: 8853 RVA: 0x000A3300 File Offset: 0x000A1500
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661171, XrefRangeEnd = 661174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleLength.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002296 RID: 8854 RVA: 0x000A3358 File Offset: 0x000A1558
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661174, XrefRangeEnd = 661175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleLength.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002297 RID: 8855 RVA: 0x000A339C File Offset: 0x000A159C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661175, XrefRangeEnd = 661181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleLength.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002298 RID: 8856 RVA: 0x000A33D8 File Offset: 0x000A15D8
		// Note: this type is marked as 'beforefieldinit'.
		static StyleLength()
		{
			Il2CppClassPointerStore<StyleLength>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleLength");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleLength>.NativeClassPtr);
			StyleLength.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleLength>.NativeClassPtr, "m_Value");
			StyleLength.NativeFieldInfoPtr_m_Keyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleLength>.NativeClassPtr, "m_Keyword");
			StyleLength.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleLength>.NativeClassPtr, 100667330);
			StyleLength.NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleLength>.NativeClassPtr, 100667331);
			StyleLength.NativeMethodInfoPtr__ctor_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleLength>.NativeClassPtr, 100667332);
			StyleLength.NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleLength>.NativeClassPtr, 100667333);
			StyleLength.NativeMethodInfoPtr__ctor_Internal_Void_Length_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleLength>.NativeClassPtr, 100667334);
			StyleLength.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleLength_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleLength>.NativeClassPtr, 100667335);
			StyleLength.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleLength_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleLength>.NativeClassPtr, 100667336);
			StyleLength.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleLength_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleLength>.NativeClassPtr, 100667337);
			StyleLength.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleLength>.NativeClassPtr, 100667338);
			StyleLength.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleLength>.NativeClassPtr, 100667339);
			StyleLength.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleLength>.NativeClassPtr, 100667340);
			StyleLength.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleLength>.NativeClassPtr, 100667341);
		}

		// Token: 0x06002299 RID: 8857 RVA: 0x000A3520 File Offset: 0x000A1720
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StyleLength>.NativeClassPtr, ref this));
		}

		// Token: 0x0600229C RID: 8860 RVA: 0x000A3550 File Offset: 0x000A1750
		public static bool operator !=(StyleLength lhs, StyleLength rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x0600229D RID: 8861 RVA: 0x000A356C File Offset: 0x000A176C
		public static implicit operator StyleLength(Length v)
		{
			return new StyleLength(v);
		}

		// Token: 0x040017CC RID: 6092
		private static readonly IntPtr NativeFieldInfoPtr_m_Value;

		// Token: 0x040017CD RID: 6093
		private static readonly IntPtr NativeFieldInfoPtr_m_Keyword;

		// Token: 0x040017CE RID: 6094
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Length_0;

		// Token: 0x040017CF RID: 6095
		private static readonly IntPtr NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0;

		// Token: 0x040017D0 RID: 6096
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_0;

		// Token: 0x040017D1 RID: 6097
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0;

		// Token: 0x040017D2 RID: 6098
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Length_StyleKeyword_0;

		// Token: 0x040017D3 RID: 6099
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleLength_StyleLength_0;

		// Token: 0x040017D4 RID: 6100
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_StyleLength_StyleKeyword_0;

		// Token: 0x040017D5 RID: 6101
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_StyleLength_Single_0;

		// Token: 0x040017D6 RID: 6102
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleLength_0;

		// Token: 0x040017D7 RID: 6103
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040017D8 RID: 6104
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040017D9 RID: 6105
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040017DA RID: 6106
		[FieldOffset(0)]
		public Length m_Value;

		// Token: 0x040017DB RID: 6107
		[FieldOffset(8)]
		public StyleKeyword m_Keyword;
	}
}

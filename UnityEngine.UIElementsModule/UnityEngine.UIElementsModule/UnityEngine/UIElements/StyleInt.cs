using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200027F RID: 639
	[StructLayout(2)]
	public struct StyleInt
	{
		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x0600227C RID: 8828 RVA: 0x000A2B98 File Offset: 0x000A0D98
		// (set) Token: 0x06002288 RID: 8840 RVA: 0x000A2FDA File Offset: 0x000A11DA
		public unsafe int value
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 660794, RefRangeEnd = 660796, XrefRangeStart = 660794, XrefRangeEnd = 660796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleInt.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Value = value;
				this.m_Keyword = StyleKeyword.Undefined;
			}
		}

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x0600227D RID: 8829 RVA: 0x000A2BDC File Offset: 0x000A0DDC
		// (set) Token: 0x06002289 RID: 8841 RVA: 0x000A2FEB File Offset: 0x000A11EB
		public unsafe StyleKeyword keyword
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 660796, RefRangeEnd = 660851, XrefRangeStart = 660796, XrefRangeEnd = 660851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleInt.NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Keyword = value;
			}
		}

		// Token: 0x0600227E RID: 8830 RVA: 0x000A2C20 File Offset: 0x000A0E20
		[CallerCount(0)]
		public unsafe StyleInt(StyleKeyword keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleInt.NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600227F RID: 8831 RVA: 0x000A2C68 File Offset: 0x000A0E68
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 660853, RefRangeEnd = 660856, XrefRangeStart = 660853, XrefRangeEnd = 660856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleInt(int v, StyleKeyword keyword)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyword;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleInt.NativeMethodInfoPtr__ctor_Internal_Void_Int32_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002280 RID: 8832 RVA: 0x000A2CC0 File Offset: 0x000A0EC0
		[CallerCount(0)]
		public unsafe static bool operator ==(StyleInt lhs, StyleInt rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleInt.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleInt_StyleInt_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002281 RID: 8833 RVA: 0x000A2D28 File Offset: 0x000A0F28
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 660963, RefRangeEnd = 660965, XrefRangeStart = 660963, XrefRangeEnd = 660963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator StyleInt(StyleKeyword keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleInt.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleInt_StyleKeyword_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002282 RID: 8834 RVA: 0x000A2D7C File Offset: 0x000A0F7C
		[CallerCount(0)]
		public unsafe bool Equals(StyleInt other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleInt.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleInt_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002283 RID: 8835 RVA: 0x000A2DD0 File Offset: 0x000A0FD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 660965, XrefRangeEnd = 660968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleInt.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002284 RID: 8836 RVA: 0x000A2E28 File Offset: 0x000A1028
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleInt.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002285 RID: 8837 RVA: 0x000A2E6C File Offset: 0x000A106C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 660968, XrefRangeEnd = 660974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleInt.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002286 RID: 8838 RVA: 0x000A2EA8 File Offset: 0x000A10A8
		// Note: this type is marked as 'beforefieldinit'.
		static StyleInt()
		{
			Il2CppClassPointerStore<StyleInt>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleInt");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleInt>.NativeClassPtr);
			StyleInt.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleInt>.NativeClassPtr, "m_Value");
			StyleInt.NativeFieldInfoPtr_m_Keyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleInt>.NativeClassPtr, "m_Keyword");
			StyleInt.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleInt>.NativeClassPtr, 100667320);
			StyleInt.NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleInt>.NativeClassPtr, 100667321);
			StyleInt.NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleInt>.NativeClassPtr, 100667322);
			StyleInt.NativeMethodInfoPtr__ctor_Internal_Void_Int32_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleInt>.NativeClassPtr, 100667323);
			StyleInt.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleInt_StyleInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleInt>.NativeClassPtr, 100667324);
			StyleInt.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleInt_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleInt>.NativeClassPtr, 100667325);
			StyleInt.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleInt>.NativeClassPtr, 100667326);
			StyleInt.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleInt>.NativeClassPtr, 100667327);
			StyleInt.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleInt>.NativeClassPtr, 100667328);
			StyleInt.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleInt>.NativeClassPtr, 100667329);
		}

		// Token: 0x06002287 RID: 8839 RVA: 0x000A2FC8 File Offset: 0x000A11C8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StyleInt>.NativeClassPtr, ref this));
		}

		// Token: 0x0600228A RID: 8842 RVA: 0x000A2FF8 File Offset: 0x000A11F8
		public static bool operator !=(StyleInt lhs, StyleInt rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x0600228B RID: 8843 RVA: 0x000A3014 File Offset: 0x000A1214
		public static implicit operator StyleInt(int v)
		{
			return new StyleInt(v);
		}

		// Token: 0x040017BE RID: 6078
		private static readonly IntPtr NativeFieldInfoPtr_m_Value;

		// Token: 0x040017BF RID: 6079
		private static readonly IntPtr NativeFieldInfoPtr_m_Keyword;

		// Token: 0x040017C0 RID: 6080
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x040017C1 RID: 6081
		private static readonly IntPtr NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0;

		// Token: 0x040017C2 RID: 6082
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0;

		// Token: 0x040017C3 RID: 6083
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_StyleKeyword_0;

		// Token: 0x040017C4 RID: 6084
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleInt_StyleInt_0;

		// Token: 0x040017C5 RID: 6085
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_StyleInt_StyleKeyword_0;

		// Token: 0x040017C6 RID: 6086
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleInt_0;

		// Token: 0x040017C7 RID: 6087
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040017C8 RID: 6088
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040017C9 RID: 6089
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040017CA RID: 6090
		[FieldOffset(0)]
		public int m_Value;

		// Token: 0x040017CB RID: 6091
		[FieldOffset(4)]
		public StyleKeyword m_Keyword;
	}
}

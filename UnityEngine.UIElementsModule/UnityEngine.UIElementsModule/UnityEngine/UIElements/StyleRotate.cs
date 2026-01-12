using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000281 RID: 641
	[StructLayout(2)]
	public struct StyleRotate
	{
		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x0600229E RID: 8862 RVA: 0x000A3584 File Offset: 0x000A1784
		// (set) Token: 0x060022AA RID: 8874 RVA: 0x000A39C6 File Offset: 0x000A1BC6
		public unsafe Rotate value
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 660047, RefRangeEnd = 660055, XrefRangeStart = 660047, XrefRangeEnd = 660055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleRotate.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Rotate_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Value = value;
				this.m_Keyword = StyleKeyword.Undefined;
			}
		}

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x0600229F RID: 8863 RVA: 0x000A35C8 File Offset: 0x000A17C8
		// (set) Token: 0x060022AB RID: 8875 RVA: 0x000A39D7 File Offset: 0x000A1BD7
		public unsafe StyleKeyword keyword
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 623728, RefRangeEnd = 623783, XrefRangeStart = 623728, XrefRangeEnd = 623783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleRotate.NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Keyword = value;
			}
		}

		// Token: 0x060022A0 RID: 8864 RVA: 0x000A360C File Offset: 0x000A180C
		[CallerCount(0)]
		public unsafe StyleRotate(StyleKeyword keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleRotate.NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060022A1 RID: 8865 RVA: 0x000A3654 File Offset: 0x000A1854
		[CallerCount(0)]
		public unsafe StyleRotate(Rotate v, StyleKeyword keyword)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyword;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleRotate.NativeMethodInfoPtr__ctor_Internal_Void_Rotate_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060022A2 RID: 8866 RVA: 0x000A36AC File Offset: 0x000A18AC
		[CallerCount(0)]
		public unsafe static bool operator ==(StyleRotate lhs, StyleRotate rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleRotate.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleRotate_StyleRotate_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060022A3 RID: 8867 RVA: 0x000A3714 File Offset: 0x000A1914
		[CallerCount(0)]
		public unsafe static implicit operator StyleRotate(StyleKeyword keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleRotate.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleRotate_StyleKeyword_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022A4 RID: 8868 RVA: 0x000A3768 File Offset: 0x000A1968
		[CallerCount(0)]
		public unsafe bool Equals(StyleRotate other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleRotate.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleRotate_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022A5 RID: 8869 RVA: 0x000A37BC File Offset: 0x000A19BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661181, XrefRangeEnd = 661185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleRotate.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022A6 RID: 8870 RVA: 0x000A3814 File Offset: 0x000A1A14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661185, XrefRangeEnd = 661186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleRotate.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060022A7 RID: 8871 RVA: 0x000A3858 File Offset: 0x000A1A58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661186, XrefRangeEnd = 661192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleRotate.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060022A8 RID: 8872 RVA: 0x000A3894 File Offset: 0x000A1A94
		// Note: this type is marked as 'beforefieldinit'.
		static StyleRotate()
		{
			Il2CppClassPointerStore<StyleRotate>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleRotate");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleRotate>.NativeClassPtr);
			StyleRotate.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleRotate>.NativeClassPtr, "m_Value");
			StyleRotate.NativeFieldInfoPtr_m_Keyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleRotate>.NativeClassPtr, "m_Keyword");
			StyleRotate.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Rotate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleRotate>.NativeClassPtr, 100667342);
			StyleRotate.NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleRotate>.NativeClassPtr, 100667343);
			StyleRotate.NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleRotate>.NativeClassPtr, 100667344);
			StyleRotate.NativeMethodInfoPtr__ctor_Internal_Void_Rotate_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleRotate>.NativeClassPtr, 100667345);
			StyleRotate.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleRotate_StyleRotate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleRotate>.NativeClassPtr, 100667346);
			StyleRotate.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleRotate_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleRotate>.NativeClassPtr, 100667347);
			StyleRotate.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleRotate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleRotate>.NativeClassPtr, 100667348);
			StyleRotate.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleRotate>.NativeClassPtr, 100667349);
			StyleRotate.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleRotate>.NativeClassPtr, 100667350);
			StyleRotate.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleRotate>.NativeClassPtr, 100667351);
		}

		// Token: 0x060022A9 RID: 8873 RVA: 0x000A39B4 File Offset: 0x000A1BB4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StyleRotate>.NativeClassPtr, ref this));
		}

		// Token: 0x060022AC RID: 8876 RVA: 0x000A39E4 File Offset: 0x000A1BE4
		public static bool operator !=(StyleRotate lhs, StyleRotate rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x060022AD RID: 8877 RVA: 0x000A3A00 File Offset: 0x000A1C00
		public static implicit operator StyleRotate(Rotate v)
		{
			return new StyleRotate(v);
		}

		// Token: 0x040017DC RID: 6108
		private static readonly IntPtr NativeFieldInfoPtr_m_Value;

		// Token: 0x040017DD RID: 6109
		private static readonly IntPtr NativeFieldInfoPtr_m_Keyword;

		// Token: 0x040017DE RID: 6110
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Rotate_0;

		// Token: 0x040017DF RID: 6111
		private static readonly IntPtr NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0;

		// Token: 0x040017E0 RID: 6112
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0;

		// Token: 0x040017E1 RID: 6113
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Rotate_StyleKeyword_0;

		// Token: 0x040017E2 RID: 6114
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleRotate_StyleRotate_0;

		// Token: 0x040017E3 RID: 6115
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_StyleRotate_StyleKeyword_0;

		// Token: 0x040017E4 RID: 6116
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleRotate_0;

		// Token: 0x040017E5 RID: 6117
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040017E6 RID: 6118
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040017E7 RID: 6119
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040017E8 RID: 6120
		[FieldOffset(0)]
		public Rotate m_Value;

		// Token: 0x040017E9 RID: 6121
		[FieldOffset(24)]
		public StyleKeyword m_Keyword;
	}
}

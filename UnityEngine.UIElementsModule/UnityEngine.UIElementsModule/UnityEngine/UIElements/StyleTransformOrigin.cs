using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000285 RID: 645
	[StructLayout(2)]
	public struct StyleTransformOrigin
	{
		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x060022DF RID: 8927 RVA: 0x000A4880 File Offset: 0x000A2A80
		// (set) Token: 0x060022EB RID: 8939 RVA: 0x000A4CC2 File Offset: 0x000A2EC2
		public unsafe TransformOrigin value
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 661229, RefRangeEnd = 661230, XrefRangeStart = 661229, XrefRangeEnd = 661229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTransformOrigin.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_TransformOrigin_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Value = value;
				this.m_Keyword = StyleKeyword.Undefined;
			}
		}

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x060022E0 RID: 8928 RVA: 0x000A48C4 File Offset: 0x000A2AC4
		// (set) Token: 0x060022EC RID: 8940 RVA: 0x000A4CD3 File Offset: 0x000A2ED3
		public unsafe StyleKeyword keyword
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 661230, RefRangeEnd = 661237, XrefRangeStart = 661230, XrefRangeEnd = 661230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTransformOrigin.NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Keyword = value;
			}
		}

		// Token: 0x060022E1 RID: 8929 RVA: 0x000A4908 File Offset: 0x000A2B08
		[CallerCount(0)]
		public unsafe StyleTransformOrigin(StyleKeyword keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTransformOrigin.NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060022E2 RID: 8930 RVA: 0x000A4950 File Offset: 0x000A2B50
		[CallerCount(0)]
		public unsafe StyleTransformOrigin(TransformOrigin v, StyleKeyword keyword)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyword;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTransformOrigin.NativeMethodInfoPtr__ctor_Internal_Void_TransformOrigin_StyleKeyword_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060022E3 RID: 8931 RVA: 0x000A49A8 File Offset: 0x000A2BA8
		[CallerCount(0)]
		public unsafe static bool operator ==(StyleTransformOrigin lhs, StyleTransformOrigin rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTransformOrigin.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleTransformOrigin_StyleTransformOrigin_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060022E4 RID: 8932 RVA: 0x000A4A10 File Offset: 0x000A2C10
		[CallerCount(0)]
		public unsafe static implicit operator StyleTransformOrigin(StyleKeyword keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTransformOrigin.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleTransformOrigin_StyleKeyword_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022E5 RID: 8933 RVA: 0x000A4A64 File Offset: 0x000A2C64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 661237, RefRangeEnd = 661238, XrefRangeStart = 661237, XrefRangeEnd = 661237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(StyleTransformOrigin other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTransformOrigin.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleTransformOrigin_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022E6 RID: 8934 RVA: 0x000A4AB8 File Offset: 0x000A2CB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661238, XrefRangeEnd = 661242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTransformOrigin.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022E7 RID: 8935 RVA: 0x000A4B10 File Offset: 0x000A2D10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661242, XrefRangeEnd = 661243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTransformOrigin.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060022E8 RID: 8936 RVA: 0x000A4B54 File Offset: 0x000A2D54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661243, XrefRangeEnd = 661249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleTransformOrigin.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060022E9 RID: 8937 RVA: 0x000A4B90 File Offset: 0x000A2D90
		// Note: this type is marked as 'beforefieldinit'.
		static StyleTransformOrigin()
		{
			Il2CppClassPointerStore<StyleTransformOrigin>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleTransformOrigin");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleTransformOrigin>.NativeClassPtr);
			StyleTransformOrigin.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleTransformOrigin>.NativeClassPtr, "m_Value");
			StyleTransformOrigin.NativeFieldInfoPtr_m_Keyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleTransformOrigin>.NativeClassPtr, "m_Keyword");
			StyleTransformOrigin.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_TransformOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTransformOrigin>.NativeClassPtr, 100667384);
			StyleTransformOrigin.NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTransformOrigin>.NativeClassPtr, 100667385);
			StyleTransformOrigin.NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTransformOrigin>.NativeClassPtr, 100667386);
			StyleTransformOrigin.NativeMethodInfoPtr__ctor_Internal_Void_TransformOrigin_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTransformOrigin>.NativeClassPtr, 100667387);
			StyleTransformOrigin.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleTransformOrigin_StyleTransformOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTransformOrigin>.NativeClassPtr, 100667388);
			StyleTransformOrigin.NativeMethodInfoPtr_op_Implicit_Public_Static_StyleTransformOrigin_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTransformOrigin>.NativeClassPtr, 100667389);
			StyleTransformOrigin.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleTransformOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTransformOrigin>.NativeClassPtr, 100667390);
			StyleTransformOrigin.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTransformOrigin>.NativeClassPtr, 100667391);
			StyleTransformOrigin.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTransformOrigin>.NativeClassPtr, 100667392);
			StyleTransformOrigin.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleTransformOrigin>.NativeClassPtr, 100667393);
		}

		// Token: 0x060022EA RID: 8938 RVA: 0x000A4CB0 File Offset: 0x000A2EB0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StyleTransformOrigin>.NativeClassPtr, ref this));
		}

		// Token: 0x060022ED RID: 8941 RVA: 0x000A4CE0 File Offset: 0x000A2EE0
		public static bool operator !=(StyleTransformOrigin lhs, StyleTransformOrigin rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x060022EE RID: 8942 RVA: 0x000A4CFC File Offset: 0x000A2EFC
		public static implicit operator StyleTransformOrigin(TransformOrigin v)
		{
			return new StyleTransformOrigin(v);
		}

		// Token: 0x04001816 RID: 6166
		private static readonly IntPtr NativeFieldInfoPtr_m_Value;

		// Token: 0x04001817 RID: 6167
		private static readonly IntPtr NativeFieldInfoPtr_m_Keyword;

		// Token: 0x04001818 RID: 6168
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_TransformOrigin_0;

		// Token: 0x04001819 RID: 6169
		private static readonly IntPtr NativeMethodInfoPtr_get_keyword_Public_Virtual_Final_New_get_StyleKeyword_0;

		// Token: 0x0400181A RID: 6170
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StyleKeyword_0;

		// Token: 0x0400181B RID: 6171
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_TransformOrigin_StyleKeyword_0;

		// Token: 0x0400181C RID: 6172
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StyleTransformOrigin_StyleTransformOrigin_0;

		// Token: 0x0400181D RID: 6173
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_StyleTransformOrigin_StyleKeyword_0;

		// Token: 0x0400181E RID: 6174
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StyleTransformOrigin_0;

		// Token: 0x0400181F RID: 6175
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001820 RID: 6176
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001821 RID: 6177
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04001822 RID: 6178
		[FieldOffset(0)]
		public TransformOrigin m_Value;

		// Token: 0x04001823 RID: 6179
		[FieldOffset(20)]
		public StyleKeyword m_Keyword;
	}
}

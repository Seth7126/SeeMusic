using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Reflection;

namespace Il2CppSystem
{
	// Token: 0x020001ED RID: 493
	[StructLayout(2)]
	public struct TypedReference
	{
		// Token: 0x06001821 RID: 6177 RVA: 0x00094DB8 File Offset: 0x00092FB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1280737, RefRangeEnd = 1280738, XrefRangeStart = 1280714, XrefRangeEnd = 1280737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypedReference MakeTypedReference(Object target, Il2CppReferenceArray<FieldInfo> flds)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(flds);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedReference.NativeMethodInfoPtr_MakeTypedReference_Public_Static_TypedReference_Object_Il2CppReferenceArray_1_FieldInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x00094E28 File Offset: 0x00093028
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1280738, XrefRangeEnd = 1280739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InternalMakeTypedReference(void* result, Object target, Il2CppStructArray<IntPtr> flds, RuntimeType lastFieldType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(flds);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lastFieldType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedReference.NativeMethodInfoPtr_InternalMakeTypedReference_Private_Static_Void_ptr_Void_Object_Il2CppStructArray_1_IntPtr_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001823 RID: 6179 RVA: 0x00094EBC File Offset: 0x000930BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1280739, XrefRangeEnd = 1280745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedReference.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001824 RID: 6180 RVA: 0x00094F00 File Offset: 0x00093100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1280745, XrefRangeEnd = 1280753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object o)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedReference.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06001825 RID: 6181 RVA: 0x00094F58 File Offset: 0x00093158
		public unsafe bool IsNull
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1280755, RefRangeEnd = 1280756, XrefRangeStart = 1280753, XrefRangeEnd = 1280755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedReference.NativeMethodInfoPtr_get_IsNull_Internal_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x00094F9C File Offset: 0x0009319C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1280763, RefRangeEnd = 1280764, XrefRangeStart = 1280756, XrefRangeEnd = 1280763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetTypedReference(TypedReference target, Object value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref target;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedReference.NativeMethodInfoPtr_SetTypedReference_Public_Static_Void_TypedReference_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x00094FFC File Offset: 0x000931FC
		// Note: this type is marked as 'beforefieldinit'.
		static TypedReference()
		{
			Il2CppClassPointerStore<TypedReference>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "TypedReference");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypedReference>.NativeClassPtr);
			TypedReference.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypedReference>.NativeClassPtr, "type");
			TypedReference.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypedReference>.NativeClassPtr, "Value");
			TypedReference.NativeFieldInfoPtr_Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypedReference>.NativeClassPtr, "Type");
			TypedReference.NativeMethodInfoPtr_MakeTypedReference_Public_Static_TypedReference_Object_Il2CppReferenceArray_1_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedReference>.NativeClassPtr, 100667135);
			TypedReference.NativeMethodInfoPtr_InternalMakeTypedReference_Private_Static_Void_ptr_Void_Object_Il2CppStructArray_1_IntPtr_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedReference>.NativeClassPtr, 100667136);
			TypedReference.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedReference>.NativeClassPtr, 100667137);
			TypedReference.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedReference>.NativeClassPtr, 100667138);
			TypedReference.NativeMethodInfoPtr_get_IsNull_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedReference>.NativeClassPtr, 100667139);
			TypedReference.NativeMethodInfoPtr_SetTypedReference_Public_Static_Void_TypedReference_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedReference>.NativeClassPtr, 100667140);
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x000950E0 File Offset: 0x000932E0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TypedReference>.NativeClassPtr, ref this));
		}

		// Token: 0x04001683 RID: 5763
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x04001684 RID: 5764
		private static readonly IntPtr NativeFieldInfoPtr_Value;

		// Token: 0x04001685 RID: 5765
		private static readonly IntPtr NativeFieldInfoPtr_Type;

		// Token: 0x04001686 RID: 5766
		private static readonly IntPtr NativeMethodInfoPtr_MakeTypedReference_Public_Static_TypedReference_Object_Il2CppReferenceArray_1_FieldInfo_0;

		// Token: 0x04001687 RID: 5767
		private static readonly IntPtr NativeMethodInfoPtr_InternalMakeTypedReference_Private_Static_Void_ptr_Void_Object_Il2CppStructArray_1_IntPtr_RuntimeType_0;

		// Token: 0x04001688 RID: 5768
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001689 RID: 5769
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400168A RID: 5770
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNull_Internal_get_Boolean_0;

		// Token: 0x0400168B RID: 5771
		private static readonly IntPtr NativeMethodInfoPtr_SetTypedReference_Public_Static_Void_TypedReference_Object_0;

		// Token: 0x0400168C RID: 5772
		[FieldOffset(0)]
		public RuntimeTypeHandle type;

		// Token: 0x0400168D RID: 5773
		[FieldOffset(8)]
		public IntPtr Value;

		// Token: 0x0400168E RID: 5774
		[FieldOffset(16)]
		public IntPtr Type;
	}
}

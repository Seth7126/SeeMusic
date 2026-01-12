using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace NJsonSchema
{
	// Token: 0x0200000D RID: 13
	public static class EnumExtensions : Object
	{
		// Token: 0x06000034 RID: 52 RVA: 0x00002F7C File Offset: 0x0000117C
		[CallerCount(0)]
		public unsafe static bool IsNull(this JsonObjectType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumExtensions.NativeMethodInfoPtr_IsNull_Public_Static_Boolean_JsonObjectType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002FD0 File Offset: 0x000011D0
		[CallerCount(0)]
		public unsafe static bool IsObject(this JsonObjectType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumExtensions.NativeMethodInfoPtr_IsObject_Public_Static_Boolean_JsonObjectType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003024 File Offset: 0x00001224
		[CallerCount(0)]
		public unsafe static bool IsArray(this JsonObjectType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumExtensions.NativeMethodInfoPtr_IsArray_Public_Static_Boolean_JsonObjectType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00003078 File Offset: 0x00001278
		[CallerCount(0)]
		public unsafe static bool IsInteger(this JsonObjectType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumExtensions.NativeMethodInfoPtr_IsInteger_Public_Static_Boolean_JsonObjectType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000030CC File Offset: 0x000012CC
		[CallerCount(0)]
		public unsafe static bool IsString(this JsonObjectType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumExtensions.NativeMethodInfoPtr_IsString_Public_Static_Boolean_JsonObjectType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003120 File Offset: 0x00001320
		// Note: this type is marked as 'beforefieldinit'.
		static EnumExtensions()
		{
			Il2CppClassPointerStore<EnumExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema", "EnumExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumExtensions>.NativeClassPtr);
			EnumExtensions.NativeMethodInfoPtr_IsNull_Public_Static_Boolean_JsonObjectType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumExtensions>.NativeClassPtr, 100663320);
			EnumExtensions.NativeMethodInfoPtr_IsObject_Public_Static_Boolean_JsonObjectType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumExtensions>.NativeClassPtr, 100663321);
			EnumExtensions.NativeMethodInfoPtr_IsArray_Public_Static_Boolean_JsonObjectType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumExtensions>.NativeClassPtr, 100663322);
			EnumExtensions.NativeMethodInfoPtr_IsInteger_Public_Static_Boolean_JsonObjectType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumExtensions>.NativeClassPtr, 100663323);
			EnumExtensions.NativeMethodInfoPtr_IsString_Public_Static_Boolean_JsonObjectType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumExtensions>.NativeClassPtr, 100663324);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002344 File Offset: 0x00000544
		public EnumExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_IsNull_Public_Static_Boolean_JsonObjectType_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_IsObject_Public_Static_Boolean_JsonObjectType_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_IsArray_Public_Static_Boolean_JsonObjectType_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_IsInteger_Public_Static_Boolean_JsonObjectType_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_IsString_Public_Static_Boolean_JsonObjectType_0;
	}
}

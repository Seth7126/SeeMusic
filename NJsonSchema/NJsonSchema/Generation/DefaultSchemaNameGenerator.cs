using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Namotion.Reflection;

namespace NJsonSchema.Generation
{
	// Token: 0x02000049 RID: 73
	public class DefaultSchemaNameGenerator : Object
	{
		// Token: 0x06000366 RID: 870 RVA: 0x00010C24 File Offset: 0x0000EE24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1074877, XrefRangeEnd = 1074898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string Generate(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultSchemaNameGenerator.NativeMethodInfoPtr_Generate_Public_Virtual_New_String_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00010C94 File Offset: 0x0000EE94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1074927, RefRangeEnd = 1074928, XrefRangeStart = 1074898, XrefRangeEnd = 1074927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetName(CachedType cType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultSchemaNameGenerator.NativeMethodInfoPtr_GetName_Private_Static_String_CachedType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00010CE8 File Offset: 0x0000EEE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1074928, XrefRangeEnd = 1074935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetNullableDisplayName(CachedType type, string actual)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultSchemaNameGenerator.NativeMethodInfoPtr_GetNullableDisplayName_Private_Static_String_CachedType_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00010D54 File Offset: 0x0000EF54
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DefaultSchemaNameGenerator()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultSchemaNameGenerator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultSchemaNameGenerator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00010DA0 File Offset: 0x0000EFA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1074935, XrefRangeEnd = 1074936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string _Generate_b__0_0(CachedType a)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultSchemaNameGenerator.NativeMethodInfoPtr__Generate_b__0_0_Private_String_CachedType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00010E04 File Offset: 0x0000F004
		// Note: this type is marked as 'beforefieldinit'.
		static DefaultSchemaNameGenerator()
		{
			Il2CppClassPointerStore<DefaultSchemaNameGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Generation", "DefaultSchemaNameGenerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultSchemaNameGenerator>.NativeClassPtr);
			DefaultSchemaNameGenerator.NativeMethodInfoPtr_Generate_Public_Virtual_New_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultSchemaNameGenerator>.NativeClassPtr, 100663613);
			DefaultSchemaNameGenerator.NativeMethodInfoPtr_GetName_Private_Static_String_CachedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultSchemaNameGenerator>.NativeClassPtr, 100663614);
			DefaultSchemaNameGenerator.NativeMethodInfoPtr_GetNullableDisplayName_Private_Static_String_CachedType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultSchemaNameGenerator>.NativeClassPtr, 100663615);
			DefaultSchemaNameGenerator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultSchemaNameGenerator>.NativeClassPtr, 100663616);
			DefaultSchemaNameGenerator.NativeMethodInfoPtr__Generate_b__0_0_Private_String_CachedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultSchemaNameGenerator>.NativeClassPtr, 100663617);
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00002344 File Offset: 0x00000544
		public DefaultSchemaNameGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000225 RID: 549
		private static readonly IntPtr NativeMethodInfoPtr_Generate_Public_Virtual_New_String_Type_0;

		// Token: 0x04000226 RID: 550
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Private_Static_String_CachedType_0;

		// Token: 0x04000227 RID: 551
		private static readonly IntPtr NativeMethodInfoPtr_GetNullableDisplayName_Private_Static_String_CachedType_String_0;

		// Token: 0x04000228 RID: 552
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000229 RID: 553
		private static readonly IntPtr NativeMethodInfoPtr__Generate_b__0_0_Private_String_CachedType_0;
	}
}

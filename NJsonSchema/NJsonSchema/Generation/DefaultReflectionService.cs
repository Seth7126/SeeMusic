using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Namotion.Reflection;
using Newtonsoft.Json;

namespace NJsonSchema.Generation
{
	// Token: 0x02000046 RID: 70
	public class DefaultReflectionService : Object
	{
		// Token: 0x0600033F RID: 831 RVA: 0x0001017C File Offset: 0x0000E37C
		[CallerCount(0)]
		public unsafe virtual JsonTypeDescription GetDescription(ContextualType contextualType, JsonSchemaGeneratorSettings settings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contextualType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultReflectionService.NativeMethodInfoPtr_GetDescription_Public_Virtual_Final_New_JsonTypeDescription_ContextualType_JsonSchemaGeneratorSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonTypeDescription>(intPtr3) : null;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00010204 File Offset: 0x0000E404
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1074343, XrefRangeEnd = 1074582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual JsonTypeDescription GetDescription(ContextualType contextualType, ReferenceTypeNullHandling defaultReferenceTypeNullHandling, JsonSchemaGeneratorSettings settings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contextualType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultReferenceTypeNullHandling;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultReflectionService.NativeMethodInfoPtr_GetDescription_Public_Virtual_New_JsonTypeDescription_ContextualType_ReferenceTypeNullHandling_JsonSchemaGeneratorSettings_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonTypeDescription>(intPtr3) : null;
		}

		// Token: 0x06000341 RID: 833 RVA: 0x000102A8 File Offset: 0x0000E4A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1074582, XrefRangeEnd = 1074606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsNullable(ContextualType contextualType, ReferenceTypeNullHandling defaultReferenceTypeNullHandling)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contextualType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultReferenceTypeNullHandling;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultReflectionService.NativeMethodInfoPtr_IsNullable_Public_Virtual_New_Boolean_ContextualType_ReferenceTypeNullHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00010330 File Offset: 0x0000E530
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1074606, XrefRangeEnd = 1074613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsStringEnum(ContextualType contextualType, JsonSerializerSettings serializerSettings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contextualType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serializerSettings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultReflectionService.NativeMethodInfoPtr_IsStringEnum_Public_Virtual_New_Boolean_ContextualType_JsonSerializerSettings_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000343 RID: 835 RVA: 0x000103BC File Offset: 0x0000E5BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1074613, XrefRangeEnd = 1074642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsBinary(ContextualType contextualType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contextualType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultReflectionService.NativeMethodInfoPtr_IsBinary_Protected_Virtual_New_Boolean_ContextualType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00010430 File Offset: 0x0000E630
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1074642, XrefRangeEnd = 1074647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsIAsyncEnumerableType(ContextualType contextualType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contextualType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultReflectionService.NativeMethodInfoPtr_IsIAsyncEnumerableType_Private_Boolean_ContextualType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00010498 File Offset: 0x0000E698
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1074647, XrefRangeEnd = 1074675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsArrayType(ContextualType contextualType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contextualType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultReflectionService.NativeMethodInfoPtr_IsArrayType_Protected_Virtual_New_Boolean_ContextualType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0001050C File Offset: 0x0000E70C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1074675, XrefRangeEnd = 1074693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsDictionaryType(ContextualType contextualType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contextualType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultReflectionService.NativeMethodInfoPtr_IsDictionaryType_Protected_Virtual_New_Boolean_ContextualType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00010580 File Offset: 0x0000E780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1074693, XrefRangeEnd = 1074877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasStringEnumConverter(ContextualType contextualType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contextualType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultReflectionService.NativeMethodInfoPtr_HasStringEnumConverter_Private_Boolean_ContextualType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000348 RID: 840 RVA: 0x000105E8 File Offset: 0x0000E7E8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DefaultReflectionService()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultReflectionService>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultReflectionService.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00010634 File Offset: 0x0000E834
		// Note: this type is marked as 'beforefieldinit'.
		static DefaultReflectionService()
		{
			Il2CppClassPointerStore<DefaultReflectionService>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Generation", "DefaultReflectionService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultReflectionService>.NativeClassPtr);
			DefaultReflectionService.NativeMethodInfoPtr_GetDescription_Public_Virtual_Final_New_JsonTypeDescription_ContextualType_JsonSchemaGeneratorSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultReflectionService>.NativeClassPtr, 100663599);
			DefaultReflectionService.NativeMethodInfoPtr_GetDescription_Public_Virtual_New_JsonTypeDescription_ContextualType_ReferenceTypeNullHandling_JsonSchemaGeneratorSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultReflectionService>.NativeClassPtr, 100663600);
			DefaultReflectionService.NativeMethodInfoPtr_IsNullable_Public_Virtual_New_Boolean_ContextualType_ReferenceTypeNullHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultReflectionService>.NativeClassPtr, 100663601);
			DefaultReflectionService.NativeMethodInfoPtr_IsStringEnum_Public_Virtual_New_Boolean_ContextualType_JsonSerializerSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultReflectionService>.NativeClassPtr, 100663602);
			DefaultReflectionService.NativeMethodInfoPtr_IsBinary_Protected_Virtual_New_Boolean_ContextualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultReflectionService>.NativeClassPtr, 100663603);
			DefaultReflectionService.NativeMethodInfoPtr_IsIAsyncEnumerableType_Private_Boolean_ContextualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultReflectionService>.NativeClassPtr, 100663604);
			DefaultReflectionService.NativeMethodInfoPtr_IsArrayType_Protected_Virtual_New_Boolean_ContextualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultReflectionService>.NativeClassPtr, 100663605);
			DefaultReflectionService.NativeMethodInfoPtr_IsDictionaryType_Protected_Virtual_New_Boolean_ContextualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultReflectionService>.NativeClassPtr, 100663606);
			DefaultReflectionService.NativeMethodInfoPtr_HasStringEnumConverter_Private_Boolean_ContextualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultReflectionService>.NativeClassPtr, 100663607);
			DefaultReflectionService.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultReflectionService>.NativeClassPtr, 100663608);
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00002344 File Offset: 0x00000544
		public DefaultReflectionService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400020E RID: 526
		private static readonly IntPtr NativeMethodInfoPtr_GetDescription_Public_Virtual_Final_New_JsonTypeDescription_ContextualType_JsonSchemaGeneratorSettings_0;

		// Token: 0x0400020F RID: 527
		private static readonly IntPtr NativeMethodInfoPtr_GetDescription_Public_Virtual_New_JsonTypeDescription_ContextualType_ReferenceTypeNullHandling_JsonSchemaGeneratorSettings_0;

		// Token: 0x04000210 RID: 528
		private static readonly IntPtr NativeMethodInfoPtr_IsNullable_Public_Virtual_New_Boolean_ContextualType_ReferenceTypeNullHandling_0;

		// Token: 0x04000211 RID: 529
		private static readonly IntPtr NativeMethodInfoPtr_IsStringEnum_Public_Virtual_New_Boolean_ContextualType_JsonSerializerSettings_0;

		// Token: 0x04000212 RID: 530
		private static readonly IntPtr NativeMethodInfoPtr_IsBinary_Protected_Virtual_New_Boolean_ContextualType_0;

		// Token: 0x04000213 RID: 531
		private static readonly IntPtr NativeMethodInfoPtr_IsIAsyncEnumerableType_Private_Boolean_ContextualType_0;

		// Token: 0x04000214 RID: 532
		private static readonly IntPtr NativeMethodInfoPtr_IsArrayType_Protected_Virtual_New_Boolean_ContextualType_0;

		// Token: 0x04000215 RID: 533
		private static readonly IntPtr NativeMethodInfoPtr_IsDictionaryType_Protected_Virtual_New_Boolean_ContextualType_0;

		// Token: 0x04000216 RID: 534
		private static readonly IntPtr NativeMethodInfoPtr_HasStringEnumConverter_Private_Boolean_ContextualType_0;

		// Token: 0x04000217 RID: 535
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000047 RID: 71
		[ObfuscatedName("NJsonSchema.Generation.DefaultReflectionService/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique : Object
		{
			// Token: 0x0600034B RID: 843 RVA: 0x0001072C File Offset: 0x0000E92C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600034C RID: 844 RVA: 0x00010778 File Offset: 0x0000E978
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1074334, XrefRangeEnd = 1074338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _IsBinary_b__4_0(Type i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique.NativeMethodInfoPtr__IsBinary_b__4_0_Internal_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600034D RID: 845 RVA: 0x000107E0 File Offset: 0x0000E9E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1074338, XrefRangeEnd = 1074343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _HasStringEnumConverter_b__8_0(Attribute a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique.NativeMethodInfoPtr__HasStringEnumConverter_b__8_0_Internal_Boolean_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600034E RID: 846 RVA: 0x00010848 File Offset: 0x0000EA48
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique()
			{
				Il2CppClassPointerStore<DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultReflectionService>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique>.NativeClassPtr);
				DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique>.NativeClassPtr, "<>9");
				DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique>.NativeClassPtr, "<>9__4_0");
				DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique>.NativeClassPtr, "<>9__8_0");
				DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique>.NativeClassPtr, 100663610);
				DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique.NativeMethodInfoPtr__IsBinary_b__4_0_Internal_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique>.NativeClassPtr, 100663611);
				DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique.NativeMethodInfoPtr__HasStringEnumConverter_b__8_0_Internal_Boolean_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique>.NativeClassPtr, 100663612);
			}

			// Token: 0x0600034F RID: 847 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700012D RID: 301
			// (get) Token: 0x06000350 RID: 848 RVA: 0x000108EC File Offset: 0x0000EAEC
			// (set) Token: 0x06000351 RID: 849 RVA: 0x00010917 File Offset: 0x0000EB17
			public unsafe static DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700012E RID: 302
			// (get) Token: 0x06000352 RID: 850 RVA: 0x0001092C File Offset: 0x0000EB2C
			// (set) Token: 0x06000353 RID: 851 RVA: 0x00010957 File Offset: 0x0000EB57
			public unsafe static Func<Type, bool> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Type, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700012F RID: 303
			// (get) Token: 0x06000354 RID: 852 RVA: 0x0001096C File Offset: 0x0000EB6C
			// (set) Token: 0x06000355 RID: 853 RVA: 0x00010997 File Offset: 0x0000EB97
			public unsafe static Func<Attribute, bool> __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Attribute, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultReflectionService.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoAtFu2BoUnique.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000218 RID: 536
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000219 RID: 537
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x0400021A RID: 538
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x0400021B RID: 539
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400021C RID: 540
			private static readonly IntPtr NativeMethodInfoPtr__IsBinary_b__4_0_Internal_Boolean_Type_0;

			// Token: 0x0400021D RID: 541
			private static readonly IntPtr NativeMethodInfoPtr__HasStringEnumConverter_b__8_0_Internal_Boolean_Attribute_0;
		}

		// Token: 0x02000048 RID: 72
		[ObfuscatedName("NJsonSchema.Generation.DefaultReflectionService/<>o__8")]
		public static class __o__8 : Object
		{
			// Token: 0x06000356 RID: 854 RVA: 0x000109AC File Offset: 0x0000EBAC
			// Note: this type is marked as 'beforefieldinit'.
			static __o__8()
			{
				Il2CppClassPointerStore<DefaultReflectionService.__o__8>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultReflectionService>.NativeClassPtr, "<>o__8");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultReflectionService.__o__8>.NativeClassPtr);
				DefaultReflectionService.__o__8.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultReflectionService.__o__8>.NativeClassPtr, "<>p__0");
				DefaultReflectionService.__o__8.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultReflectionService.__o__8>.NativeClassPtr, "<>p__1");
				DefaultReflectionService.__o__8.NativeFieldInfoPtr___p__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultReflectionService.__o__8>.NativeClassPtr, "<>p__2");
				DefaultReflectionService.__o__8.NativeFieldInfoPtr___p__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultReflectionService.__o__8>.NativeClassPtr, "<>p__3");
				DefaultReflectionService.__o__8.NativeFieldInfoPtr___p__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultReflectionService.__o__8>.NativeClassPtr, "<>p__4");
				DefaultReflectionService.__o__8.NativeFieldInfoPtr___p__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultReflectionService.__o__8>.NativeClassPtr, "<>p__5");
				DefaultReflectionService.__o__8.NativeFieldInfoPtr___p__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultReflectionService.__o__8>.NativeClassPtr, "<>p__6");
			}

			// Token: 0x06000357 RID: 855 RVA: 0x00002344 File Offset: 0x00000544
			public __o__8(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000130 RID: 304
			// (get) Token: 0x06000358 RID: 856 RVA: 0x00010A64 File Offset: 0x0000EC64
			// (set) Token: 0x06000359 RID: 857 RVA: 0x00010A8F File Offset: 0x0000EC8F
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultReflectionService.__o__8.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultReflectionService.__o__8.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000131 RID: 305
			// (get) Token: 0x0600035A RID: 858 RVA: 0x00010AA4 File Offset: 0x0000ECA4
			// (set) Token: 0x0600035B RID: 859 RVA: 0x00010ACF File Offset: 0x0000ECCF
			public unsafe static CallSite<Func<CallSite, Type, Object, string, Object>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultReflectionService.__o__8.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, string, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultReflectionService.__o__8.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000132 RID: 306
			// (get) Token: 0x0600035C RID: 860 RVA: 0x00010AE4 File Offset: 0x0000ECE4
			// (set) Token: 0x0600035D RID: 861 RVA: 0x00010B0F File Offset: 0x0000ED0F
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultReflectionService.__o__8.NativeFieldInfoPtr___p__2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultReflectionService.__o__8.NativeFieldInfoPtr___p__2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000133 RID: 307
			// (get) Token: 0x0600035E RID: 862 RVA: 0x00010B24 File Offset: 0x0000ED24
			// (set) Token: 0x0600035F RID: 863 RVA: 0x00010B4F File Offset: 0x0000ED4F
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultReflectionService.__o__8.NativeFieldInfoPtr___p__3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultReflectionService.__o__8.NativeFieldInfoPtr___p__3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000134 RID: 308
			// (get) Token: 0x06000360 RID: 864 RVA: 0x00010B64 File Offset: 0x0000ED64
			// (set) Token: 0x06000361 RID: 865 RVA: 0x00010B8F File Offset: 0x0000ED8F
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultReflectionService.__o__8.NativeFieldInfoPtr___p__4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultReflectionService.__o__8.NativeFieldInfoPtr___p__4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000135 RID: 309
			// (get) Token: 0x06000362 RID: 866 RVA: 0x00010BA4 File Offset: 0x0000EDA4
			// (set) Token: 0x06000363 RID: 867 RVA: 0x00010BCF File Offset: 0x0000EDCF
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultReflectionService.__o__8.NativeFieldInfoPtr___p__5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultReflectionService.__o__8.NativeFieldInfoPtr___p__5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000136 RID: 310
			// (get) Token: 0x06000364 RID: 868 RVA: 0x00010BE4 File Offset: 0x0000EDE4
			// (set) Token: 0x06000365 RID: 869 RVA: 0x00010C0F File Offset: 0x0000EE0F
			public unsafe static CallSite<Func<CallSite, Object, Type>> __p__6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultReflectionService.__o__8.NativeFieldInfoPtr___p__6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Type>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultReflectionService.__o__8.NativeFieldInfoPtr___p__6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400021E RID: 542
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x0400021F RID: 543
			private static readonly IntPtr NativeFieldInfoPtr___p__1;

			// Token: 0x04000220 RID: 544
			private static readonly IntPtr NativeFieldInfoPtr___p__2;

			// Token: 0x04000221 RID: 545
			private static readonly IntPtr NativeFieldInfoPtr___p__3;

			// Token: 0x04000222 RID: 546
			private static readonly IntPtr NativeFieldInfoPtr___p__4;

			// Token: 0x04000223 RID: 547
			private static readonly IntPtr NativeFieldInfoPtr___p__5;

			// Token: 0x04000224 RID: 548
			private static readonly IntPtr NativeFieldInfoPtr___p__6;
		}
	}
}

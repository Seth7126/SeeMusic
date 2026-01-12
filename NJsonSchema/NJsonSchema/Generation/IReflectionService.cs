using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Namotion.Reflection;
using Newtonsoft.Json;

namespace NJsonSchema.Generation
{
	// Token: 0x0200004B RID: 75
	public class IReflectionService : Il2CppObjectBase
	{
		// Token: 0x0600036D RID: 877 RVA: 0x00010E98 File Offset: 0x0000F098
		[CallerCount(0)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IReflectionService.NativeMethodInfoPtr_GetDescription_Public_Abstract_Virtual_New_JsonTypeDescription_ContextualType_ReferenceTypeNullHandling_JsonSchemaGeneratorSettings_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonTypeDescription>(intPtr3) : null;
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00010F3C File Offset: 0x0000F13C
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IReflectionService.NativeMethodInfoPtr_GetDescription_Public_Abstract_Virtual_New_JsonTypeDescription_ContextualType_JsonSchemaGeneratorSettings_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonTypeDescription>(intPtr3) : null;
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00010FCC File Offset: 0x0000F1CC
		[CallerCount(0)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IReflectionService.NativeMethodInfoPtr_IsStringEnum_Public_Abstract_Virtual_New_Boolean_ContextualType_JsonSerializerSettings_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00011058 File Offset: 0x0000F258
		// Note: this type is marked as 'beforefieldinit'.
		static IReflectionService()
		{
			Il2CppClassPointerStore<IReflectionService>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Generation", "IReflectionService");
			IReflectionService.NativeMethodInfoPtr_GetDescription_Public_Abstract_Virtual_New_JsonTypeDescription_ContextualType_ReferenceTypeNullHandling_JsonSchemaGeneratorSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IReflectionService>.NativeClassPtr, 100663618);
			IReflectionService.NativeMethodInfoPtr_GetDescription_Public_Abstract_Virtual_New_JsonTypeDescription_ContextualType_JsonSchemaGeneratorSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IReflectionService>.NativeClassPtr, 100663619);
			IReflectionService.NativeMethodInfoPtr_IsStringEnum_Public_Abstract_Virtual_New_Boolean_ContextualType_JsonSerializerSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IReflectionService>.NativeClassPtr, 100663620);
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00002EE1 File Offset: 0x000010E1
		public IReflectionService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400022E RID: 558
		private static readonly IntPtr NativeMethodInfoPtr_GetDescription_Public_Abstract_Virtual_New_JsonTypeDescription_ContextualType_ReferenceTypeNullHandling_JsonSchemaGeneratorSettings_0;

		// Token: 0x0400022F RID: 559
		private static readonly IntPtr NativeMethodInfoPtr_GetDescription_Public_Abstract_Virtual_New_JsonTypeDescription_ContextualType_JsonSchemaGeneratorSettings_0;

		// Token: 0x04000230 RID: 560
		private static readonly IntPtr NativeMethodInfoPtr_IsStringEnum_Public_Abstract_Virtual_New_Boolean_ContextualType_JsonSerializerSettings_0;
	}
}

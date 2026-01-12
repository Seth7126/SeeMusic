using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Stores.Util;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000076 RID: 118
	public class AppleJsonProductDescriptionsDeserializer : JsonProductDescriptionsDeserializer
	{
		// Token: 0x06000469 RID: 1129 RVA: 0x000156C4 File Offset: 0x000138C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065918, XrefRangeEnd = 1065929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override ProductMetadata DeserializeMetadata(Dictionary<string, Object> data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AppleJsonProductDescriptionsDeserializer.NativeMethodInfoPtr_DeserializeMetadata_Internal_Virtual_ProductMetadata_Dictionary_2_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProductMetadata>(intPtr3) : null;
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0001573C File Offset: 0x0001393C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AppleJsonProductDescriptionsDeserializer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AppleJsonProductDescriptionsDeserializer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleJsonProductDescriptionsDeserializer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00015788 File Offset: 0x00013988
		// Note: this type is marked as 'beforefieldinit'.
		static AppleJsonProductDescriptionsDeserializer()
		{
			Il2CppClassPointerStore<AppleJsonProductDescriptionsDeserializer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "AppleJsonProductDescriptionsDeserializer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppleJsonProductDescriptionsDeserializer>.NativeClassPtr);
			AppleJsonProductDescriptionsDeserializer.NativeMethodInfoPtr_DeserializeMetadata_Internal_Virtual_ProductMetadata_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleJsonProductDescriptionsDeserializer>.NativeClassPtr, 100663701);
			AppleJsonProductDescriptionsDeserializer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleJsonProductDescriptionsDeserializer>.NativeClassPtr, 100663702);
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x000157E0 File Offset: 0x000139E0
		public AppleJsonProductDescriptionsDeserializer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000293 RID: 659
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeMetadata_Internal_Virtual_ProductMetadata_Dictionary_2_String_Object_0;

		// Token: 0x04000294 RID: 660
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}

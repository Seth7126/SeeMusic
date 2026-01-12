using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

namespace Stores.Util
{
	// Token: 0x02000005 RID: 5
	public class JsonProductDescriptionsDeserializer : Object
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00002370 File Offset: 0x00000570
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1061670, RefRangeEnd = 1061672, XrefRangeStart = 1061604, XrefRangeEnd = 1061670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<ProductDescription> DeserializeProductDescriptions(string json)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(json);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProductDescriptionsDeserializer.NativeMethodInfoPtr_DeserializeProductDescriptions_Public_List_1_ProductDescription_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<ProductDescription>>(intPtr3) : null;
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000023E0 File Offset: 0x000005E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1061701, RefRangeEnd = 1061702, XrefRangeStart = 1061672, XrefRangeEnd = 1061701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ProductMetadata DeserializeMetadata(Dictionary<string, Object> data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonProductDescriptionsDeserializer.NativeMethodInfoPtr_DeserializeMetadata_Internal_Virtual_New_ProductMetadata_Dictionary_2_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProductMetadata>(intPtr3) : null;
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002458 File Offset: 0x00000658
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonProductDescriptionsDeserializer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonProductDescriptionsDeserializer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonProductDescriptionsDeserializer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000024A4 File Offset: 0x000006A4
		// Note: this type is marked as 'beforefieldinit'.
		static JsonProductDescriptionsDeserializer()
		{
			Il2CppClassPointerStore<JsonProductDescriptionsDeserializer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "Stores.Util", "JsonProductDescriptionsDeserializer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonProductDescriptionsDeserializer>.NativeClassPtr);
			JsonProductDescriptionsDeserializer.NativeMethodInfoPtr_DeserializeProductDescriptions_Public_List_1_ProductDescription_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProductDescriptionsDeserializer>.NativeClassPtr, 100663301);
			JsonProductDescriptionsDeserializer.NativeMethodInfoPtr_DeserializeMetadata_Internal_Virtual_New_ProductMetadata_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProductDescriptionsDeserializer>.NativeClassPtr, 100663302);
			JsonProductDescriptionsDeserializer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonProductDescriptionsDeserializer>.NativeClassPtr, 100663303);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002510 File Offset: 0x00000710
		public JsonProductDescriptionsDeserializer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeProductDescriptions_Public_List_1_ProductDescription_String_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeMetadata_Internal_Virtual_New_ProductMetadata_Dictionary_2_String_Object_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}

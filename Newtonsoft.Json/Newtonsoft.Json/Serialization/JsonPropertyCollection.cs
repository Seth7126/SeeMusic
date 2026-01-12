using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000E5 RID: 229
	public class JsonPropertyCollection : KeyedCollection<string, JsonProperty>
	{
		// Token: 0x06000B07 RID: 2823 RVA: 0x0003BACC File Offset: 0x00039CCC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 890878, RefRangeEnd = 890885, XrefRangeStart = 890856, XrefRangeEnd = 890878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonPropertyCollection(Type type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonPropertyCollection>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPropertyCollection.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0003BB30 File Offset: 0x00039D30
		[CallerCount(0)]
		public unsafe override string GetKeyForItem(JsonProperty item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonPropertyCollection.NativeMethodInfoPtr_GetKeyForItem_Protected_Virtual_String_JsonProperty_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x0003BBA0 File Offset: 0x00039DA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 890913, RefRangeEnd = 890915, XrefRangeStart = 890885, XrefRangeEnd = 890913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddProperty(JsonProperty property)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(property);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPropertyCollection.NativeMethodInfoPtr_AddProperty_Public_Void_JsonProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x0003BBFC File Offset: 0x00039DFC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 890917, RefRangeEnd = 890920, XrefRangeStart = 890915, XrefRangeEnd = 890917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonProperty GetClosestMatchProperty(string propertyName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPropertyCollection.NativeMethodInfoPtr_GetClosestMatchProperty_Public_JsonProperty_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonProperty>(intPtr3) : null;
			}
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x0003BC6C File Offset: 0x00039E6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 890920, XrefRangeEnd = 890926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetProperty(string key, out JsonProperty item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(JsonPropertyCollection.NativeMethodInfoPtr_TryGetProperty_Private_Boolean_String_byref_JsonProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			item = ((intPtr4 == 0) ? null : new JsonProperty(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x0003BD04 File Offset: 0x00039F04
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 890940, RefRangeEnd = 890950, XrefRangeStart = 890926, XrefRangeEnd = 890940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonProperty GetProperty(string propertyName, StringComparison comparisonType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparisonType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPropertyCollection.NativeMethodInfoPtr_GetProperty_Public_JsonProperty_String_StringComparison_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonProperty>(intPtr3) : null;
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x0003BD84 File Offset: 0x00039F84
		// Note: this type is marked as 'beforefieldinit'.
		static JsonPropertyCollection()
		{
			Il2CppClassPointerStore<JsonPropertyCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "JsonPropertyCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonPropertyCollection>.NativeClassPtr);
			JsonPropertyCollection.NativeFieldInfoPtr__type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPropertyCollection>.NativeClassPtr, "_type");
			JsonPropertyCollection.NativeFieldInfoPtr__list = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPropertyCollection>.NativeClassPtr, "_list");
			JsonPropertyCollection.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPropertyCollection>.NativeClassPtr, 100664656);
			JsonPropertyCollection.NativeMethodInfoPtr_GetKeyForItem_Protected_Virtual_String_JsonProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPropertyCollection>.NativeClassPtr, 100664657);
			JsonPropertyCollection.NativeMethodInfoPtr_AddProperty_Public_Void_JsonProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPropertyCollection>.NativeClassPtr, 100664658);
			JsonPropertyCollection.NativeMethodInfoPtr_GetClosestMatchProperty_Public_JsonProperty_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPropertyCollection>.NativeClassPtr, 100664659);
			JsonPropertyCollection.NativeMethodInfoPtr_TryGetProperty_Private_Boolean_String_byref_JsonProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPropertyCollection>.NativeClassPtr, 100664660);
			JsonPropertyCollection.NativeMethodInfoPtr_GetProperty_Public_JsonProperty_String_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPropertyCollection>.NativeClassPtr, 100664661);
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x0003BE54 File Offset: 0x0003A054
		public JsonPropertyCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000B0F RID: 2831 RVA: 0x0003BE60 File Offset: 0x0003A060
		// (set) Token: 0x06000B10 RID: 2832 RVA: 0x0003BE94 File Offset: 0x0003A094
		public unsafe Type _type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyCollection.NativeFieldInfoPtr__type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyCollection.NativeFieldInfoPtr__type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000B11 RID: 2833 RVA: 0x0003BEBC File Offset: 0x0003A0BC
		// (set) Token: 0x06000B12 RID: 2834 RVA: 0x0003BEF0 File Offset: 0x0003A0F0
		public unsafe List<JsonProperty> _list
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyCollection.NativeFieldInfoPtr__list);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<JsonProperty>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPropertyCollection.NativeFieldInfoPtr__list), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000850 RID: 2128
		private static readonly IntPtr NativeFieldInfoPtr__type;

		// Token: 0x04000851 RID: 2129
		private static readonly IntPtr NativeFieldInfoPtr__list;

		// Token: 0x04000852 RID: 2130
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;

		// Token: 0x04000853 RID: 2131
		private static readonly IntPtr NativeMethodInfoPtr_GetKeyForItem_Protected_Virtual_String_JsonProperty_0;

		// Token: 0x04000854 RID: 2132
		private static readonly IntPtr NativeMethodInfoPtr_AddProperty_Public_Void_JsonProperty_0;

		// Token: 0x04000855 RID: 2133
		private static readonly IntPtr NativeMethodInfoPtr_GetClosestMatchProperty_Public_JsonProperty_String_0;

		// Token: 0x04000856 RID: 2134
		private static readonly IntPtr NativeMethodInfoPtr_TryGetProperty_Private_Boolean_String_byref_JsonProperty_0;

		// Token: 0x04000857 RID: 2135
		private static readonly IntPtr NativeMethodInfoPtr_GetProperty_Public_JsonProperty_String_StringComparison_0;
	}
}

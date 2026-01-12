using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json
{
	// Token: 0x02000016 RID: 22
	public class JsonContainerAttribute : Attribute
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002F68 File Offset: 0x00001168
		public unsafe Type ItemConverterType
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContainerAttribute.NativeMethodInfoPtr_get_ItemConverterType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00002FC0 File Offset: 0x000011C0
		public unsafe Il2CppReferenceArray<Object> ItemConverterParameters
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContainerAttribute.NativeMethodInfoPtr_get_ItemConverterParameters_Public_get_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00003018 File Offset: 0x00001218
		public unsafe Type NamingStrategyType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContainerAttribute.NativeMethodInfoPtr_get_NamingStrategyType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00003070 File Offset: 0x00001270
		public unsafe Il2CppReferenceArray<Object> NamingStrategyParameters
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContainerAttribute.NativeMethodInfoPtr_get_NamingStrategyParameters_Public_get_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000044 RID: 68 RVA: 0x000030C8 File Offset: 0x000012C8
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00003120 File Offset: 0x00001320
		public unsafe NamingStrategy NamingStrategyInstance
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContainerAttribute.NativeMethodInfoPtr_get_NamingStrategyInstance_Internal_get_NamingStrategy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NamingStrategy>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContainerAttribute.NativeMethodInfoPtr_set_NamingStrategyInstance_Internal_set_Void_NamingStrategy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x0000317C File Offset: 0x0000137C
		// Note: this type is marked as 'beforefieldinit'.
		static JsonContainerAttribute()
		{
			Il2CppClassPointerStore<JsonContainerAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json", "JsonContainerAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonContainerAttribute>.NativeClassPtr);
			JsonContainerAttribute.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContainerAttribute>.NativeClassPtr, "<ItemConverterType>k__BackingField");
			JsonContainerAttribute.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContainerAttribute>.NativeClassPtr, "<ItemConverterParameters>k__BackingField");
			JsonContainerAttribute.NativeFieldInfoPtr_field_Private_NamingStrategy_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContainerAttribute>.NativeClassPtr, "<NamingStrategyInstance>k__BackingField");
			JsonContainerAttribute.NativeFieldInfoPtr__isReference = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContainerAttribute>.NativeClassPtr, "_isReference");
			JsonContainerAttribute.NativeFieldInfoPtr__itemIsReference = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContainerAttribute>.NativeClassPtr, "_itemIsReference");
			JsonContainerAttribute.NativeFieldInfoPtr__itemReferenceLoopHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContainerAttribute>.NativeClassPtr, "_itemReferenceLoopHandling");
			JsonContainerAttribute.NativeFieldInfoPtr__itemTypeNameHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContainerAttribute>.NativeClassPtr, "_itemTypeNameHandling");
			JsonContainerAttribute.NativeFieldInfoPtr__namingStrategyType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContainerAttribute>.NativeClassPtr, "_namingStrategyType");
			JsonContainerAttribute.NativeFieldInfoPtr__namingStrategyParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContainerAttribute>.NativeClassPtr, "_namingStrategyParameters");
			JsonContainerAttribute.NativeMethodInfoPtr_get_ItemConverterType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContainerAttribute>.NativeClassPtr, 100663317);
			JsonContainerAttribute.NativeMethodInfoPtr_get_ItemConverterParameters_Public_get_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContainerAttribute>.NativeClassPtr, 100663318);
			JsonContainerAttribute.NativeMethodInfoPtr_get_NamingStrategyType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContainerAttribute>.NativeClassPtr, 100663319);
			JsonContainerAttribute.NativeMethodInfoPtr_get_NamingStrategyParameters_Public_get_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContainerAttribute>.NativeClassPtr, 100663320);
			JsonContainerAttribute.NativeMethodInfoPtr_get_NamingStrategyInstance_Internal_get_NamingStrategy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContainerAttribute>.NativeClassPtr, 100663321);
			JsonContainerAttribute.NativeMethodInfoPtr_set_NamingStrategyInstance_Internal_set_Void_NamingStrategy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContainerAttribute>.NativeClassPtr, 100663322);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000020D4 File Offset: 0x000002D4
		public JsonContainerAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000048 RID: 72 RVA: 0x000032D8 File Offset: 0x000014D8
		// (set) Token: 0x06000049 RID: 73 RVA: 0x0000330C File Offset: 0x0000150C
		public unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerAttribute.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerAttribute.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00003334 File Offset: 0x00001534
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00003368 File Offset: 0x00001568
		public unsafe Il2CppReferenceArray<Object> field_Private_Il2CppReferenceArray_1_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerAttribute.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerAttribute.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00003390 File Offset: 0x00001590
		// (set) Token: 0x0600004D RID: 77 RVA: 0x000033C4 File Offset: 0x000015C4
		public unsafe NamingStrategy field_Private_NamingStrategy_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerAttribute.NativeFieldInfoPtr_field_Private_NamingStrategy_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NamingStrategy>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerAttribute.NativeFieldInfoPtr_field_Private_NamingStrategy_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000033EC File Offset: 0x000015EC
		// (set) Token: 0x0600004F RID: 79 RVA: 0x00003420 File Offset: 0x00001620
		public unsafe Nullable<bool> _isReference
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerAttribute.NativeFieldInfoPtr__isReference);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerAttribute.NativeFieldInfoPtr__isReference), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00003448 File Offset: 0x00001648
		// (set) Token: 0x06000051 RID: 81 RVA: 0x0000347C File Offset: 0x0000167C
		public unsafe Nullable<bool> _itemIsReference
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerAttribute.NativeFieldInfoPtr__itemIsReference);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerAttribute.NativeFieldInfoPtr__itemIsReference), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000052 RID: 82 RVA: 0x000034A4 File Offset: 0x000016A4
		// (set) Token: 0x06000053 RID: 83 RVA: 0x000034D8 File Offset: 0x000016D8
		public unsafe Nullable<ReferenceLoopHandling> _itemReferenceLoopHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerAttribute.NativeFieldInfoPtr__itemReferenceLoopHandling);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<ReferenceLoopHandling>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerAttribute.NativeFieldInfoPtr__itemReferenceLoopHandling), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00003500 File Offset: 0x00001700
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00003534 File Offset: 0x00001734
		public unsafe Nullable<TypeNameHandling> _itemTypeNameHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerAttribute.NativeFieldInfoPtr__itemTypeNameHandling);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<TypeNameHandling>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerAttribute.NativeFieldInfoPtr__itemTypeNameHandling), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000056 RID: 86 RVA: 0x0000355C File Offset: 0x0000175C
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00003590 File Offset: 0x00001790
		public unsafe Type _namingStrategyType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerAttribute.NativeFieldInfoPtr__namingStrategyType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerAttribute.NativeFieldInfoPtr__namingStrategyType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000058 RID: 88 RVA: 0x000035B8 File Offset: 0x000017B8
		// (set) Token: 0x06000059 RID: 89 RVA: 0x000035EC File Offset: 0x000017EC
		public unsafe Il2CppReferenceArray<Object> _namingStrategyParameters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerAttribute.NativeFieldInfoPtr__namingStrategyParameters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContainerAttribute.NativeFieldInfoPtr__namingStrategyParameters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Object_0;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_NamingStrategy_0;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeFieldInfoPtr__isReference;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeFieldInfoPtr__itemIsReference;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeFieldInfoPtr__itemReferenceLoopHandling;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeFieldInfoPtr__itemTypeNameHandling;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeFieldInfoPtr__namingStrategyType;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeFieldInfoPtr__namingStrategyParameters;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_get_ItemConverterType_Public_get_Type_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_get_ItemConverterParameters_Public_get_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_get_NamingStrategyType_Public_get_Type_0;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeMethodInfoPtr_get_NamingStrategyParameters_Public_get_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr_get_NamingStrategyInstance_Internal_get_NamingStrategy_0;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeMethodInfoPtr_set_NamingStrategyInstance_Internal_set_Void_NamingStrategy_0;
	}
}

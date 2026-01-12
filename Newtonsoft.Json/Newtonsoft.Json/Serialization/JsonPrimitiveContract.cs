using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000E3 RID: 227
	public class JsonPrimitiveContract : JsonContract
	{
		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000A7F RID: 2687 RVA: 0x00039108 File Offset: 0x00037308
		// (set) Token: 0x06000A80 RID: 2688 RVA: 0x00039158 File Offset: 0x00037358
		public unsafe PrimitiveTypeCode TypeCode
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 536295, RefRangeEnd = 536307, XrefRangeStart = 536295, XrefRangeEnd = 536307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPrimitiveContract.NativeMethodInfoPtr_get_TypeCode_Internal_get_PrimitiveTypeCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPrimitiveContract.NativeMethodInfoPtr_set_TypeCode_Internal_set_Void_PrimitiveTypeCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x000391AC File Offset: 0x000373AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 890800, RefRangeEnd = 890802, XrefRangeStart = 890788, XrefRangeEnd = 890800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonPrimitiveContract(Type underlyingType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonPrimitiveContract>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(underlyingType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPrimitiveContract.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x00039210 File Offset: 0x00037410
		// Note: this type is marked as 'beforefieldinit'.
		static JsonPrimitiveContract()
		{
			Il2CppClassPointerStore<JsonPrimitiveContract>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "JsonPrimitiveContract");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonPrimitiveContract>.NativeClassPtr);
			JsonPrimitiveContract.NativeFieldInfoPtr_field_Private_PrimitiveTypeCode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPrimitiveContract>.NativeClassPtr, "<TypeCode>k__BackingField");
			JsonPrimitiveContract.NativeFieldInfoPtr_ReadTypeMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPrimitiveContract>.NativeClassPtr, "ReadTypeMap");
			JsonPrimitiveContract.NativeMethodInfoPtr_get_TypeCode_Internal_get_PrimitiveTypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPrimitiveContract>.NativeClassPtr, 100664591);
			JsonPrimitiveContract.NativeMethodInfoPtr_set_TypeCode_Internal_set_Void_PrimitiveTypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPrimitiveContract>.NativeClassPtr, 100664592);
			JsonPrimitiveContract.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPrimitiveContract>.NativeClassPtr, 100664593);
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x00034574 File Offset: 0x00032774
		public JsonPrimitiveContract(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000A84 RID: 2692 RVA: 0x000392A4 File Offset: 0x000374A4
		// (set) Token: 0x06000A85 RID: 2693 RVA: 0x000392CC File Offset: 0x000374CC
		public unsafe PrimitiveTypeCode field_Private_PrimitiveTypeCode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPrimitiveContract.NativeFieldInfoPtr_field_Private_PrimitiveTypeCode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPrimitiveContract.NativeFieldInfoPtr_field_Private_PrimitiveTypeCode_0)) = value;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000A86 RID: 2694 RVA: 0x000392F0 File Offset: 0x000374F0
		// (set) Token: 0x06000A87 RID: 2695 RVA: 0x0003931B File Offset: 0x0003751B
		public unsafe static Dictionary<Type, ReadType> ReadTypeMap
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonPrimitiveContract.NativeFieldInfoPtr_ReadTypeMap, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Type, ReadType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonPrimitiveContract.NativeFieldInfoPtr_ReadTypeMap, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007EE RID: 2030
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_PrimitiveTypeCode_0;

		// Token: 0x040007EF RID: 2031
		private static readonly IntPtr NativeFieldInfoPtr_ReadTypeMap;

		// Token: 0x040007F0 RID: 2032
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeCode_Internal_get_PrimitiveTypeCode_0;

		// Token: 0x040007F1 RID: 2033
		private static readonly IntPtr NativeMethodInfoPtr_set_TypeCode_Internal_set_Void_PrimitiveTypeCode_0;

		// Token: 0x040007F2 RID: 2034
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;
	}
}

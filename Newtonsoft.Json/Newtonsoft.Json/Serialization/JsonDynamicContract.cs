using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Dynamic;
using Il2CppSystem.Runtime.CompilerServices;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000DD RID: 221
	public class JsonDynamicContract : JsonContainerContract
	{
		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000A1C RID: 2588 RVA: 0x000371F4 File Offset: 0x000353F4
		public unsafe JsonPropertyCollection Properties
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDynamicContract.NativeMethodInfoPtr_get_Properties_Public_get_JsonPropertyCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonPropertyCollection>(intPtr3) : null;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x0003724C File Offset: 0x0003544C
		// (set) Token: 0x06000A1E RID: 2590 RVA: 0x000372A4 File Offset: 0x000354A4
		public unsafe Func<string, string> PropertyNameResolver
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDynamicContract.NativeMethodInfoPtr_get_PropertyNameResolver_Public_get_Func_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDynamicContract.NativeMethodInfoPtr_set_PropertyNameResolver_Public_set_Void_Func_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x00037300 File Offset: 0x00035500
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 890539, XrefRangeEnd = 890558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CallSite<Func<CallSite, Object, Object>> CreateCallSiteGetter(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDynamicContract.NativeMethodInfoPtr_CreateCallSiteGetter_Private_Static_CallSite_1_Func_3_CallSite_Object_Object_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr3) : null;
			}
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x00037360 File Offset: 0x00035560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 890558, XrefRangeEnd = 890577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CallSite<Func<CallSite, Object, Object, Object>> CreateCallSiteSetter(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDynamicContract.NativeMethodInfoPtr_CreateCallSiteSetter_Private_Static_CallSite_1_Func_4_CallSite_Object_Object_Object_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr3) : null;
			}
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x000373C0 File Offset: 0x000355C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 890610, RefRangeEnd = 890611, XrefRangeStart = 890577, XrefRangeEnd = 890610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonDynamicContract(Type underlyingType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonDynamicContract>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(underlyingType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDynamicContract.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x00037424 File Offset: 0x00035624
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 890611, XrefRangeEnd = 890622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetMember(IDynamicMetaObjectProvider dynamicProvider, string name, out Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dynamicProvider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(JsonDynamicContract.NativeMethodInfoPtr_TryGetMember_Internal_Boolean_IDynamicMetaObjectProvider_String_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			value = ((intPtr4 == 0) ? null : new Object(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x000374D4 File Offset: 0x000356D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 890622, XrefRangeEnd = 890632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TrySetMember(IDynamicMetaObjectProvider dynamicProvider, string name, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dynamicProvider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonDynamicContract.NativeMethodInfoPtr_TrySetMember_Internal_Boolean_IDynamicMetaObjectProvider_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x0003756C File Offset: 0x0003576C
		// Note: this type is marked as 'beforefieldinit'.
		static JsonDynamicContract()
		{
			Il2CppClassPointerStore<JsonDynamicContract>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "JsonDynamicContract");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonDynamicContract>.NativeClassPtr);
			JsonDynamicContract.NativeFieldInfoPtr_field_Private_JsonPropertyCollection_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonDynamicContract>.NativeClassPtr, "<Properties>k__BackingField");
			JsonDynamicContract.NativeFieldInfoPtr_field_Private_Func_2_String_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonDynamicContract>.NativeClassPtr, "<PropertyNameResolver>k__BackingField");
			JsonDynamicContract.NativeFieldInfoPtr__callSiteGetters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonDynamicContract>.NativeClassPtr, "_callSiteGetters");
			JsonDynamicContract.NativeFieldInfoPtr__callSiteSetters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonDynamicContract>.NativeClassPtr, "_callSiteSetters");
			JsonDynamicContract.NativeMethodInfoPtr_get_Properties_Public_get_JsonPropertyCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDynamicContract>.NativeClassPtr, 100664547);
			JsonDynamicContract.NativeMethodInfoPtr_get_PropertyNameResolver_Public_get_Func_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDynamicContract>.NativeClassPtr, 100664548);
			JsonDynamicContract.NativeMethodInfoPtr_set_PropertyNameResolver_Public_set_Void_Func_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDynamicContract>.NativeClassPtr, 100664549);
			JsonDynamicContract.NativeMethodInfoPtr_CreateCallSiteGetter_Private_Static_CallSite_1_Func_3_CallSite_Object_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDynamicContract>.NativeClassPtr, 100664550);
			JsonDynamicContract.NativeMethodInfoPtr_CreateCallSiteSetter_Private_Static_CallSite_1_Func_4_CallSite_Object_Object_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDynamicContract>.NativeClassPtr, 100664551);
			JsonDynamicContract.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDynamicContract>.NativeClassPtr, 100664552);
			JsonDynamicContract.NativeMethodInfoPtr_TryGetMember_Internal_Boolean_IDynamicMetaObjectProvider_String_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDynamicContract>.NativeClassPtr, 100664553);
			JsonDynamicContract.NativeMethodInfoPtr_TrySetMember_Internal_Boolean_IDynamicMetaObjectProvider_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonDynamicContract>.NativeClassPtr, 100664554);
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x00033B4C File Offset: 0x00031D4C
		public JsonDynamicContract(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000A26 RID: 2598 RVA: 0x0003768C File Offset: 0x0003588C
		// (set) Token: 0x06000A27 RID: 2599 RVA: 0x000376C0 File Offset: 0x000358C0
		public unsafe JsonPropertyCollection field_Private_JsonPropertyCollection_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDynamicContract.NativeFieldInfoPtr_field_Private_JsonPropertyCollection_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonPropertyCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDynamicContract.NativeFieldInfoPtr_field_Private_JsonPropertyCollection_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000A28 RID: 2600 RVA: 0x000376E8 File Offset: 0x000358E8
		// (set) Token: 0x06000A29 RID: 2601 RVA: 0x0003771C File Offset: 0x0003591C
		public unsafe Func<string, string> field_Private_Func_2_String_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDynamicContract.NativeFieldInfoPtr_field_Private_Func_2_String_String_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDynamicContract.NativeFieldInfoPtr_field_Private_Func_2_String_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x00037744 File Offset: 0x00035944
		// (set) Token: 0x06000A2B RID: 2603 RVA: 0x00037778 File Offset: 0x00035978
		public unsafe ThreadSafeStore<string, CallSite<Func<CallSite, Object, Object>>> _callSiteGetters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDynamicContract.NativeFieldInfoPtr__callSiteGetters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadSafeStore<string, CallSite<Func<CallSite, Object, Object>>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDynamicContract.NativeFieldInfoPtr__callSiteGetters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000A2C RID: 2604 RVA: 0x000377A0 File Offset: 0x000359A0
		// (set) Token: 0x06000A2D RID: 2605 RVA: 0x000377D4 File Offset: 0x000359D4
		public unsafe ThreadSafeStore<string, CallSite<Func<CallSite, Object, Object, Object>>> _callSiteSetters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDynamicContract.NativeFieldInfoPtr__callSiteSetters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadSafeStore<string, CallSite<Func<CallSite, Object, Object, Object>>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonDynamicContract.NativeFieldInfoPtr__callSiteSetters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007AB RID: 1963
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_JsonPropertyCollection_0;

		// Token: 0x040007AC RID: 1964
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_2_String_String_0;

		// Token: 0x040007AD RID: 1965
		private static readonly IntPtr NativeFieldInfoPtr__callSiteGetters;

		// Token: 0x040007AE RID: 1966
		private static readonly IntPtr NativeFieldInfoPtr__callSiteSetters;

		// Token: 0x040007AF RID: 1967
		private static readonly IntPtr NativeMethodInfoPtr_get_Properties_Public_get_JsonPropertyCollection_0;

		// Token: 0x040007B0 RID: 1968
		private static readonly IntPtr NativeMethodInfoPtr_get_PropertyNameResolver_Public_get_Func_2_String_String_0;

		// Token: 0x040007B1 RID: 1969
		private static readonly IntPtr NativeMethodInfoPtr_set_PropertyNameResolver_Public_set_Void_Func_2_String_String_0;

		// Token: 0x040007B2 RID: 1970
		private static readonly IntPtr NativeMethodInfoPtr_CreateCallSiteGetter_Private_Static_CallSite_1_Func_3_CallSite_Object_Object_String_0;

		// Token: 0x040007B3 RID: 1971
		private static readonly IntPtr NativeMethodInfoPtr_CreateCallSiteSetter_Private_Static_CallSite_1_Func_4_CallSite_Object_Object_Object_String_0;

		// Token: 0x040007B4 RID: 1972
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;

		// Token: 0x040007B5 RID: 1973
		private static readonly IntPtr NativeMethodInfoPtr_TryGetMember_Internal_Boolean_IDynamicMetaObjectProvider_String_byref_Object_0;

		// Token: 0x040007B6 RID: 1974
		private static readonly IntPtr NativeMethodInfoPtr_TrySetMember_Internal_Boolean_IDynamicMetaObjectProvider_String_Object_0;
	}
}

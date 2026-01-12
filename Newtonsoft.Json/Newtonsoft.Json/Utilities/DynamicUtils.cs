using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Dynamic;
using Il2CppSystem.Runtime.CompilerServices;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000070 RID: 112
	public static class DynamicUtils : Object
	{
		// Token: 0x060005CF RID: 1487 RVA: 0x00021224 File Offset: 0x0001F424
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 884902, RefRangeEnd = 884903, XrefRangeStart = 884893, XrefRangeEnd = 884902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<string> GetDynamicMemberNames(this IDynamicMetaObjectProvider dynamicProvider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dynamicProvider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicUtils.NativeMethodInfoPtr_GetDynamicMemberNames_Public_Static_IEnumerable_1_String_IDynamicMetaObjectProvider_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr3) : null;
			}
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00021282 File Offset: 0x0001F482
		// Note: this type is marked as 'beforefieldinit'.
		static DynamicUtils()
		{
			Il2CppClassPointerStore<DynamicUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "DynamicUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicUtils>.NativeClassPtr);
			DynamicUtils.NativeMethodInfoPtr_GetDynamicMemberNames_Public_Static_IEnumerable_1_String_IDynamicMetaObjectProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicUtils>.NativeClassPtr, 100664040);
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00002B3B File Offset: 0x00000D3B
		public DynamicUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004D9 RID: 1241
		private static readonly IntPtr NativeMethodInfoPtr_GetDynamicMemberNames_Public_Static_IEnumerable_1_String_IDynamicMetaObjectProvider_0;

		// Token: 0x02000071 RID: 113
		public static class BinderWrapper : Object
		{
			// Token: 0x060005D2 RID: 1490 RVA: 0x000212BC File Offset: 0x0001F4BC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 884723, RefRangeEnd = 884725, XrefRangeStart = 884695, XrefRangeEnd = 884723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Init()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicUtils.BinderWrapper.NativeMethodInfoPtr_Init_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005D3 RID: 1491 RVA: 0x000212F0 File Offset: 0x0001F4F0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 884767, RefRangeEnd = 884769, XrefRangeStart = 884725, XrefRangeEnd = 884767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static Object CreateSharpArgumentInfoArray(Il2CppStructArray<int> values = null)
			{
				if (values == null)
				{
					values = new Il2CppStructArray<int>(0L);
				}
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(values);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicUtils.BinderWrapper.NativeMethodInfoPtr_CreateSharpArgumentInfoArray_Private_Static_Object_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060005D4 RID: 1492 RVA: 0x00021364 File Offset: 0x0001F564
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 884850, RefRangeEnd = 884851, XrefRangeStart = 884769, XrefRangeEnd = 884850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void CreateMemberCalls()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicUtils.BinderWrapper.NativeMethodInfoPtr_CreateMemberCalls_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005D5 RID: 1493 RVA: 0x00021398 File Offset: 0x0001F598
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 884871, RefRangeEnd = 884872, XrefRangeStart = 884851, XrefRangeEnd = 884871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static CallSiteBinder GetMember(string name, Type context)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicUtils.BinderWrapper.NativeMethodInfoPtr_GetMember_Public_Static_CallSiteBinder_String_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallSiteBinder>(intPtr3) : null;
			}

			// Token: 0x060005D6 RID: 1494 RVA: 0x00021410 File Offset: 0x0001F610
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 884892, RefRangeEnd = 884893, XrefRangeStart = 884872, XrefRangeEnd = 884892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static CallSiteBinder SetMember(string name, Type context)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicUtils.BinderWrapper.NativeMethodInfoPtr_SetMember_Public_Static_CallSiteBinder_String_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallSiteBinder>(intPtr3) : null;
			}

			// Token: 0x060005D7 RID: 1495 RVA: 0x00021486 File Offset: 0x0001F686
			public static Object CreateSharpArgumentInfoArray(params int[] values)
			{
				return DynamicUtils.BinderWrapper.CreateSharpArgumentInfoArray(new Il2CppStructArray<int>(values));
			}

			// Token: 0x060005D8 RID: 1496 RVA: 0x00021498 File Offset: 0x0001F698
			// Note: this type is marked as 'beforefieldinit'.
			static BinderWrapper()
			{
				Il2CppClassPointerStore<DynamicUtils.BinderWrapper>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicUtils>.NativeClassPtr, "BinderWrapper");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicUtils.BinderWrapper>.NativeClassPtr);
				DynamicUtils.BinderWrapper.NativeFieldInfoPtr__getCSharpArgumentInfoArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicUtils.BinderWrapper>.NativeClassPtr, "_getCSharpArgumentInfoArray");
				DynamicUtils.BinderWrapper.NativeFieldInfoPtr__setCSharpArgumentInfoArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicUtils.BinderWrapper>.NativeClassPtr, "_setCSharpArgumentInfoArray");
				DynamicUtils.BinderWrapper.NativeFieldInfoPtr__getMemberCall = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicUtils.BinderWrapper>.NativeClassPtr, "_getMemberCall");
				DynamicUtils.BinderWrapper.NativeFieldInfoPtr__setMemberCall = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicUtils.BinderWrapper>.NativeClassPtr, "_setMemberCall");
				DynamicUtils.BinderWrapper.NativeFieldInfoPtr__init = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicUtils.BinderWrapper>.NativeClassPtr, "_init");
				DynamicUtils.BinderWrapper.NativeMethodInfoPtr_Init_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicUtils.BinderWrapper>.NativeClassPtr, 100664041);
				DynamicUtils.BinderWrapper.NativeMethodInfoPtr_CreateSharpArgumentInfoArray_Private_Static_Object_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicUtils.BinderWrapper>.NativeClassPtr, 100664042);
				DynamicUtils.BinderWrapper.NativeMethodInfoPtr_CreateMemberCalls_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicUtils.BinderWrapper>.NativeClassPtr, 100664043);
				DynamicUtils.BinderWrapper.NativeMethodInfoPtr_GetMember_Public_Static_CallSiteBinder_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicUtils.BinderWrapper>.NativeClassPtr, 100664044);
				DynamicUtils.BinderWrapper.NativeMethodInfoPtr_SetMember_Public_Static_CallSiteBinder_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicUtils.BinderWrapper>.NativeClassPtr, 100664045);
			}

			// Token: 0x060005D9 RID: 1497 RVA: 0x00002B3B File Offset: 0x00000D3B
			public BinderWrapper(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001A7 RID: 423
			// (get) Token: 0x060005DA RID: 1498 RVA: 0x0002158C File Offset: 0x0001F78C
			// (set) Token: 0x060005DB RID: 1499 RVA: 0x000215B7 File Offset: 0x0001F7B7
			public unsafe static Object _getCSharpArgumentInfoArray
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DynamicUtils.BinderWrapper.NativeFieldInfoPtr__getCSharpArgumentInfoArray, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DynamicUtils.BinderWrapper.NativeFieldInfoPtr__getCSharpArgumentInfoArray, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A8 RID: 424
			// (get) Token: 0x060005DC RID: 1500 RVA: 0x000215CC File Offset: 0x0001F7CC
			// (set) Token: 0x060005DD RID: 1501 RVA: 0x000215F7 File Offset: 0x0001F7F7
			public unsafe static Object _setCSharpArgumentInfoArray
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DynamicUtils.BinderWrapper.NativeFieldInfoPtr__setCSharpArgumentInfoArray, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DynamicUtils.BinderWrapper.NativeFieldInfoPtr__setCSharpArgumentInfoArray, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A9 RID: 425
			// (get) Token: 0x060005DE RID: 1502 RVA: 0x0002160C File Offset: 0x0001F80C
			// (set) Token: 0x060005DF RID: 1503 RVA: 0x00021637 File Offset: 0x0001F837
			public unsafe static MethodCall<Object, Object> _getMemberCall
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DynamicUtils.BinderWrapper.NativeFieldInfoPtr__getMemberCall, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DynamicUtils.BinderWrapper.NativeFieldInfoPtr__getMemberCall, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001AA RID: 426
			// (get) Token: 0x060005E0 RID: 1504 RVA: 0x0002164C File Offset: 0x0001F84C
			// (set) Token: 0x060005E1 RID: 1505 RVA: 0x00021677 File Offset: 0x0001F877
			public unsafe static MethodCall<Object, Object> _setMemberCall
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DynamicUtils.BinderWrapper.NativeFieldInfoPtr__setMemberCall, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DynamicUtils.BinderWrapper.NativeFieldInfoPtr__setMemberCall, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001AB RID: 427
			// (get) Token: 0x060005E2 RID: 1506 RVA: 0x0002168C File Offset: 0x0001F88C
			// (set) Token: 0x060005E3 RID: 1507 RVA: 0x000216AA File Offset: 0x0001F8AA
			public unsafe static bool _init
			{
				get
				{
					bool flag;
					IL2CPP.il2cpp_field_static_get_value(DynamicUtils.BinderWrapper.NativeFieldInfoPtr__init, (void*)(&flag));
					return flag;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DynamicUtils.BinderWrapper.NativeFieldInfoPtr__init, (void*)(&value));
				}
			}

			// Token: 0x040004DA RID: 1242
			private static readonly IntPtr NativeFieldInfoPtr__getCSharpArgumentInfoArray;

			// Token: 0x040004DB RID: 1243
			private static readonly IntPtr NativeFieldInfoPtr__setCSharpArgumentInfoArray;

			// Token: 0x040004DC RID: 1244
			private static readonly IntPtr NativeFieldInfoPtr__getMemberCall;

			// Token: 0x040004DD RID: 1245
			private static readonly IntPtr NativeFieldInfoPtr__setMemberCall;

			// Token: 0x040004DE RID: 1246
			private static readonly IntPtr NativeFieldInfoPtr__init;

			// Token: 0x040004DF RID: 1247
			private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Static_Void_0;

			// Token: 0x040004E0 RID: 1248
			private static readonly IntPtr NativeMethodInfoPtr_CreateSharpArgumentInfoArray_Private_Static_Object_Il2CppStructArray_1_Int32_0;

			// Token: 0x040004E1 RID: 1249
			private static readonly IntPtr NativeMethodInfoPtr_CreateMemberCalls_Private_Static_Void_0;

			// Token: 0x040004E2 RID: 1250
			private static readonly IntPtr NativeMethodInfoPtr_GetMember_Public_Static_CallSiteBinder_String_Type_0;

			// Token: 0x040004E3 RID: 1251
			private static readonly IntPtr NativeMethodInfoPtr_SetMember_Public_Static_CallSiteBinder_String_Type_0;
		}
	}
}

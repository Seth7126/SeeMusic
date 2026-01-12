using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Net.Http.Headers
{
	// Token: 0x0200002D RID: 45
	public class HeaderInfo : Object
	{
		// Token: 0x0600027A RID: 634 RVA: 0x0000DBA0 File Offset: 0x0000BDA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1129680, RefRangeEnd = 1129681, XrefRangeStart = 1129678, XrefRangeEnd = 1129680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HeaderInfo(string name, HttpHeaderKind headerKind)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref headerKind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HeaderInfo.NativeMethodInfoPtr__ctor_Protected_Void_String_HttpHeaderKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000DC18 File Offset: 0x0000BE18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129681, XrefRangeEnd = 1129684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static HeaderInfo CreateSingle<T>(string name, TryParseDelegate<T> parser, HttpHeaderKind headerKind, Func<Object, string> toString = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parser);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref headerKind;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(toString);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HeaderInfo.MethodInfoStoreGeneric_CreateSingle_Public_Static_HeaderInfo_String_TryParseDelegate_1_T_HttpHeaderKind_Func_2_Object_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<HeaderInfo>(intPtr3) : null;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000DCBC File Offset: 0x0000BEBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129684, XrefRangeEnd = 1129686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static HeaderInfo CreateMulti<T>(string name, TryParseListDelegate<T> elementParser, HttpHeaderKind headerKind, int minimalCount = 1, string separator = ", ") where T : class
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(elementParser);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref headerKind;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minimalCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(separator);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HeaderInfo.MethodInfoStoreGeneric_CreateMulti_Public_Static_HeaderInfo_String_TryParseListDelegate_1_T_HttpHeaderKind_Int32_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<HeaderInfo>(intPtr3) : null;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000DD70 File Offset: 0x0000BF70
		[CallerCount(0)]
		public unsafe Object CreateCollection(HttpHeaders headers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(headers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HeaderInfo.NativeMethodInfoPtr_CreateCollection_Public_Object_HttpHeaders_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000DDE0 File Offset: 0x0000BFE0
		// (set) Token: 0x0600027F RID: 639 RVA: 0x0000DE38 File Offset: 0x0000C038
		public unsafe Func<Object, string> CustomToString
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HeaderInfo.NativeMethodInfoPtr_get_CustomToString_Public_get_Func_2_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<Object, string>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HeaderInfo.NativeMethodInfoPtr_set_CustomToString_Private_set_Void_Func_2_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000DE94 File Offset: 0x0000C094
		public unsafe virtual string Separator
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129686, XrefRangeEnd = 1129692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HeaderInfo.NativeMethodInfoPtr_get_Separator_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000DEEC File Offset: 0x0000C0EC
		[CallerCount(0)]
		public unsafe virtual void AddToCollection(Object collection, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HeaderInfo.NativeMethodInfoPtr_AddToCollection_Public_Abstract_Virtual_New_Void_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000DF68 File Offset: 0x0000C168
		[CallerCount(0)]
		public unsafe virtual Object CreateCollection(HttpHeaders headers, HeaderInfo headerInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(headers);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(headerInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HeaderInfo.NativeMethodInfoPtr_CreateCollection_Protected_Abstract_Virtual_New_Object_HttpHeaders_HeaderInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000DFF8 File Offset: 0x0000C1F8
		[CallerCount(0)]
		public unsafe virtual List<string> ToStringCollection(Object collection)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HeaderInfo.NativeMethodInfoPtr_ToStringCollection_Public_Abstract_Virtual_New_List_1_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr3) : null;
			}
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000E070 File Offset: 0x0000C270
		[CallerCount(0)]
		public unsafe virtual bool TryParse(string value, out Object result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HeaderInfo.NativeMethodInfoPtr_TryParse_Public_Abstract_Virtual_New_Boolean_String_byref_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			result = ((intPtr4 == 0) ? null : new Object(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000E114 File Offset: 0x0000C314
		// Note: this type is marked as 'beforefieldinit'.
		static HeaderInfo()
		{
			Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http.Headers", "HeaderInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr);
			HeaderInfo.NativeFieldInfoPtr_AllowsMany = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, "AllowsMany");
			HeaderInfo.NativeFieldInfoPtr_HeaderKind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, "HeaderKind");
			HeaderInfo.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, "Name");
			HeaderInfo.NativeFieldInfoPtr_field_Private_Func_2_Object_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, "<CustomToString>k__BackingField");
			HeaderInfo.NativeMethodInfoPtr__ctor_Protected_Void_String_HttpHeaderKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, 100663549);
			HeaderInfo.NativeMethodInfoPtr_CreateSingle_Public_Static_HeaderInfo_String_TryParseDelegate_1_T_HttpHeaderKind_Func_2_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, 100663550);
			HeaderInfo.NativeMethodInfoPtr_CreateMulti_Public_Static_HeaderInfo_String_TryParseListDelegate_1_T_HttpHeaderKind_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, 100663551);
			HeaderInfo.NativeMethodInfoPtr_CreateCollection_Public_Object_HttpHeaders_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, 100663552);
			HeaderInfo.NativeMethodInfoPtr_get_CustomToString_Public_get_Func_2_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, 100663553);
			HeaderInfo.NativeMethodInfoPtr_set_CustomToString_Private_set_Void_Func_2_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, 100663554);
			HeaderInfo.NativeMethodInfoPtr_get_Separator_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, 100663555);
			HeaderInfo.NativeMethodInfoPtr_AddToCollection_Public_Abstract_Virtual_New_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, 100663556);
			HeaderInfo.NativeMethodInfoPtr_CreateCollection_Protected_Abstract_Virtual_New_Object_HttpHeaders_HeaderInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, 100663557);
			HeaderInfo.NativeMethodInfoPtr_ToStringCollection_Public_Abstract_Virtual_New_List_1_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, 100663558);
			HeaderInfo.NativeMethodInfoPtr_TryParse_Public_Abstract_Virtual_New_Boolean_String_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, 100663559);
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00002823 File Offset: 0x00000A23
		public HeaderInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000287 RID: 647 RVA: 0x0000E270 File Offset: 0x0000C470
		// (set) Token: 0x06000288 RID: 648 RVA: 0x0000E298 File Offset: 0x0000C498
		public unsafe bool AllowsMany
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.NativeFieldInfoPtr_AllowsMany);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.NativeFieldInfoPtr_AllowsMany)) = value;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000289 RID: 649 RVA: 0x0000E2BC File Offset: 0x0000C4BC
		// (set) Token: 0x0600028A RID: 650 RVA: 0x0000E2E4 File Offset: 0x0000C4E4
		public unsafe HttpHeaderKind HeaderKind
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.NativeFieldInfoPtr_HeaderKind);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.NativeFieldInfoPtr_HeaderKind)) = value;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0000E308 File Offset: 0x0000C508
		// (set) Token: 0x0600028C RID: 652 RVA: 0x0000E331 File Offset: 0x0000C531
		public unsafe string Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.NativeFieldInfoPtr_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600028D RID: 653 RVA: 0x0000E358 File Offset: 0x0000C558
		// (set) Token: 0x0600028E RID: 654 RVA: 0x0000E38C File Offset: 0x0000C58C
		public unsafe Func<Object, string> field_Private_Func_2_Object_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.NativeFieldInfoPtr_field_Private_Func_2_Object_String_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.NativeFieldInfoPtr_field_Private_Func_2_Object_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400019A RID: 410
		private static readonly IntPtr NativeFieldInfoPtr_AllowsMany;

		// Token: 0x0400019B RID: 411
		private static readonly IntPtr NativeFieldInfoPtr_HeaderKind;

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeFieldInfoPtr_Name;

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_2_Object_String_0;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_String_HttpHeaderKind_0;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeMethodInfoPtr_CreateSingle_Public_Static_HeaderInfo_String_TryParseDelegate_1_T_HttpHeaderKind_Func_2_Object_String_0;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeMethodInfoPtr_CreateMulti_Public_Static_HeaderInfo_String_TryParseListDelegate_1_T_HttpHeaderKind_Int32_String_0;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeMethodInfoPtr_CreateCollection_Public_Object_HttpHeaders_0;

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeMethodInfoPtr_get_CustomToString_Public_get_Func_2_Object_String_0;

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeMethodInfoPtr_set_CustomToString_Private_set_Void_Func_2_Object_String_0;

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeMethodInfoPtr_get_Separator_Public_Virtual_New_get_String_0;

		// Token: 0x040001A5 RID: 421
		private static readonly IntPtr NativeMethodInfoPtr_AddToCollection_Public_Abstract_Virtual_New_Void_Object_Object_0;

		// Token: 0x040001A6 RID: 422
		private static readonly IntPtr NativeMethodInfoPtr_CreateCollection_Protected_Abstract_Virtual_New_Object_HttpHeaders_HeaderInfo_0;

		// Token: 0x040001A7 RID: 423
		private static readonly IntPtr NativeMethodInfoPtr_ToStringCollection_Public_Abstract_Virtual_New_List_1_String_Object_0;

		// Token: 0x040001A8 RID: 424
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Abstract_Virtual_New_Boolean_String_byref_Object_0;

		// Token: 0x0200002E RID: 46
		public class HeaderTypeInfo<T, U> : HeaderInfo where U : class
		{
			// Token: 0x0600028F RID: 655 RVA: 0x0000E3B4 File Offset: 0x0000C5B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129635, XrefRangeEnd = 1129637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe HeaderTypeInfo(string name, TryParseDelegate<T> parser, HttpHeaderKind headerKind)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HeaderInfo.HeaderTypeInfo<T, U>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parser);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref headerKind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HeaderInfo.HeaderTypeInfo<T, U>.NativeMethodInfoPtr__ctor_Public_Void_String_TryParseDelegate_1_T_HttpHeaderKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000290 RID: 656 RVA: 0x0000E444 File Offset: 0x0000C644
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129637, XrefRangeEnd = 1129642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void AddToCollection(Object collection, Object value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HeaderInfo.HeaderTypeInfo<T, U>.NativeMethodInfoPtr_AddToCollection_Public_Virtual_Void_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000291 RID: 657 RVA: 0x0000E4C0 File Offset: 0x0000C6C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129642, XrefRangeEnd = 1129644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Object CreateCollection(HttpHeaders headers, HeaderInfo headerInfo)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(headers);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(headerInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HeaderInfo.HeaderTypeInfo<T, U>.NativeMethodInfoPtr_CreateCollection_Protected_Virtual_Object_HttpHeaders_HeaderInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000292 RID: 658 RVA: 0x0000E550 File Offset: 0x0000C750
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129644, XrefRangeEnd = 1129672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override List<string> ToStringCollection(Object collection)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HeaderInfo.HeaderTypeInfo<T, U>.NativeMethodInfoPtr_ToStringCollection_Public_Virtual_List_1_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr3) : null;
				}
			}

			// Token: 0x06000293 RID: 659 RVA: 0x0000E5C8 File Offset: 0x0000C7C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129672, XrefRangeEnd = 1129675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool TryParse(string value, out Object result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HeaderInfo.HeaderTypeInfo<T, U>.NativeMethodInfoPtr_TryParse_Public_Virtual_Boolean_String_byref_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				result = ((intPtr4 == 0) ? null : new Object(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}

			// Token: 0x06000294 RID: 660 RVA: 0x0000E66C File Offset: 0x0000C86C
			// Note: this type is marked as 'beforefieldinit'.
			static HeaderTypeInfo()
			{
				Il2CppClassPointerStore<HeaderInfo.HeaderTypeInfo<T, U>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, "HeaderTypeInfo`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HeaderInfo.HeaderTypeInfo<T, U>>.NativeClassPtr);
				HeaderInfo.HeaderTypeInfo<T, U>.NativeFieldInfoPtr_parser = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HeaderInfo.HeaderTypeInfo<T, U>>.NativeClassPtr, "parser");
				HeaderInfo.HeaderTypeInfo<T, U>.NativeMethodInfoPtr__ctor_Public_Void_String_TryParseDelegate_1_T_HttpHeaderKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfo.HeaderTypeInfo<T, U>>.NativeClassPtr, 100663560);
				HeaderInfo.HeaderTypeInfo<T, U>.NativeMethodInfoPtr_AddToCollection_Public_Virtual_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfo.HeaderTypeInfo<T, U>>.NativeClassPtr, 100663561);
				HeaderInfo.HeaderTypeInfo<T, U>.NativeMethodInfoPtr_CreateCollection_Protected_Virtual_Object_HttpHeaders_HeaderInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfo.HeaderTypeInfo<T, U>>.NativeClassPtr, 100663562);
				HeaderInfo.HeaderTypeInfo<T, U>.NativeMethodInfoPtr_ToStringCollection_Public_Virtual_List_1_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfo.HeaderTypeInfo<T, U>>.NativeClassPtr, 100663563);
				HeaderInfo.HeaderTypeInfo<T, U>.NativeMethodInfoPtr_TryParse_Public_Virtual_Boolean_String_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfo.HeaderTypeInfo<T, U>>.NativeClassPtr, 100663564);
			}

			// Token: 0x06000295 RID: 661 RVA: 0x0000E75C File Offset: 0x0000C95C
			public HeaderTypeInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000D1 RID: 209
			// (get) Token: 0x06000296 RID: 662 RVA: 0x0000E768 File Offset: 0x0000C968
			// (set) Token: 0x06000297 RID: 663 RVA: 0x0000E79C File Offset: 0x0000C99C
			public unsafe TryParseDelegate<T> parser
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.HeaderTypeInfo<T, U>.NativeFieldInfoPtr_parser);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TryParseDelegate<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.HeaderTypeInfo<T, U>.NativeFieldInfoPtr_parser), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001A9 RID: 425
			private static readonly IntPtr NativeFieldInfoPtr_parser;

			// Token: 0x040001AA RID: 426
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_TryParseDelegate_1_T_HttpHeaderKind_0;

			// Token: 0x040001AB RID: 427
			private static readonly IntPtr NativeMethodInfoPtr_AddToCollection_Public_Virtual_Void_Object_Object_0;

			// Token: 0x040001AC RID: 428
			private static readonly IntPtr NativeMethodInfoPtr_CreateCollection_Protected_Virtual_Object_HttpHeaders_HeaderInfo_0;

			// Token: 0x040001AD RID: 429
			private static readonly IntPtr NativeMethodInfoPtr_ToStringCollection_Public_Virtual_List_1_String_Object_0;

			// Token: 0x040001AE RID: 430
			private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Virtual_Boolean_String_byref_Object_0;
		}

		// Token: 0x0200002F RID: 47
		public class CollectionHeaderTypeInfo<T, U> : HeaderInfo.HeaderTypeInfo<T, U> where U : class
		{
			// Token: 0x06000298 RID: 664 RVA: 0x0000E7C4 File Offset: 0x0000C9C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129675, XrefRangeEnd = 1129677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CollectionHeaderTypeInfo(string name, TryParseListDelegate<T> parser, HttpHeaderKind headerKind, int minimalCount, string separator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HeaderInfo.CollectionHeaderTypeInfo<T, U>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parser);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref headerKind;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minimalCount;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(separator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HeaderInfo.CollectionHeaderTypeInfo<T, U>.NativeMethodInfoPtr__ctor_Public_Void_String_TryParseListDelegate_1_T_HttpHeaderKind_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000D5 RID: 213
			// (get) Token: 0x06000299 RID: 665 RVA: 0x0000E87C File Offset: 0x0000CA7C
			public unsafe override string Separator
			{
				[CallerCount(12)]
				[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HeaderInfo.CollectionHeaderTypeInfo<T, U>.NativeMethodInfoPtr_get_Separator_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x0600029A RID: 666 RVA: 0x0000E8D4 File Offset: 0x0000CAD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129677, XrefRangeEnd = 1129678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool TryParse(string value, out Object result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HeaderInfo.CollectionHeaderTypeInfo<T, U>.NativeMethodInfoPtr_TryParse_Public_Virtual_Boolean_String_byref_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				result = ((intPtr4 == 0) ? null : new Object(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}

			// Token: 0x0600029B RID: 667 RVA: 0x0000E978 File Offset: 0x0000CB78
			// Note: this type is marked as 'beforefieldinit'.
			static CollectionHeaderTypeInfo()
			{
				Il2CppClassPointerStore<HeaderInfo.CollectionHeaderTypeInfo<T, U>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, "CollectionHeaderTypeInfo`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HeaderInfo.CollectionHeaderTypeInfo<T, U>>.NativeClassPtr);
				HeaderInfo.CollectionHeaderTypeInfo<T, U>.NativeFieldInfoPtr_minimalCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HeaderInfo.CollectionHeaderTypeInfo<T, U>>.NativeClassPtr, "minimalCount");
				HeaderInfo.CollectionHeaderTypeInfo<T, U>.NativeFieldInfoPtr_separator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HeaderInfo.CollectionHeaderTypeInfo<T, U>>.NativeClassPtr, "separator");
				HeaderInfo.CollectionHeaderTypeInfo<T, U>.NativeFieldInfoPtr_parser = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HeaderInfo.CollectionHeaderTypeInfo<T, U>>.NativeClassPtr, "parser");
				HeaderInfo.CollectionHeaderTypeInfo<T, U>.NativeMethodInfoPtr__ctor_Public_Void_String_TryParseListDelegate_1_T_HttpHeaderKind_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfo.CollectionHeaderTypeInfo<T, U>>.NativeClassPtr, 100663565);
				HeaderInfo.CollectionHeaderTypeInfo<T, U>.NativeMethodInfoPtr_get_Separator_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfo.CollectionHeaderTypeInfo<T, U>>.NativeClassPtr, 100663566);
				HeaderInfo.CollectionHeaderTypeInfo<T, U>.NativeMethodInfoPtr_TryParse_Public_Virtual_Boolean_String_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfo.CollectionHeaderTypeInfo<T, U>>.NativeClassPtr, 100663567);
			}

			// Token: 0x0600029C RID: 668 RVA: 0x0000EA68 File Offset: 0x0000CC68
			public CollectionHeaderTypeInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000D2 RID: 210
			// (get) Token: 0x0600029D RID: 669 RVA: 0x0000EA74 File Offset: 0x0000CC74
			// (set) Token: 0x0600029E RID: 670 RVA: 0x0000EA9C File Offset: 0x0000CC9C
			public unsafe int minimalCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.CollectionHeaderTypeInfo<T, U>.NativeFieldInfoPtr_minimalCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.CollectionHeaderTypeInfo<T, U>.NativeFieldInfoPtr_minimalCount)) = value;
				}
			}

			// Token: 0x170000D3 RID: 211
			// (get) Token: 0x0600029F RID: 671 RVA: 0x0000EAC0 File Offset: 0x0000CCC0
			// (set) Token: 0x060002A0 RID: 672 RVA: 0x0000EAE9 File Offset: 0x0000CCE9
			public unsafe string separator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.CollectionHeaderTypeInfo<T, U>.NativeFieldInfoPtr_separator);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.CollectionHeaderTypeInfo<T, U>.NativeFieldInfoPtr_separator), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000D4 RID: 212
			// (get) Token: 0x060002A1 RID: 673 RVA: 0x0000EB10 File Offset: 0x0000CD10
			// (set) Token: 0x060002A2 RID: 674 RVA: 0x0000EB44 File Offset: 0x0000CD44
			public new unsafe TryParseListDelegate<T> parser
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.CollectionHeaderTypeInfo<T, U>.NativeFieldInfoPtr_parser);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TryParseListDelegate<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.CollectionHeaderTypeInfo<T, U>.NativeFieldInfoPtr_parser), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001AF RID: 431
			private static readonly IntPtr NativeFieldInfoPtr_minimalCount;

			// Token: 0x040001B0 RID: 432
			private static readonly IntPtr NativeFieldInfoPtr_separator;

			// Token: 0x040001B1 RID: 433
			private static readonly IntPtr NativeFieldInfoPtr_parser;

			// Token: 0x040001B2 RID: 434
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_TryParseListDelegate_1_T_HttpHeaderKind_Int32_String_0;

			// Token: 0x040001B3 RID: 435
			private static readonly IntPtr NativeMethodInfoPtr_get_Separator_Public_Virtual_get_String_0;

			// Token: 0x040001B4 RID: 436
			private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Virtual_Boolean_String_byref_Object_0;
		}

		// Token: 0x02000030 RID: 48
		private sealed class MethodInfoStoreGeneric_CreateSingle_Public_Static_HeaderInfo_String_TryParseDelegate_1_T_HttpHeaderKind_Func_2_Object_String_0<T>
		{
			// Token: 0x040001B5 RID: 437
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(HeaderInfo.NativeMethodInfoPtr_CreateSingle_Public_Static_HeaderInfo_String_TryParseDelegate_1_T_HttpHeaderKind_Func_2_Object_String_0, Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000031 RID: 49
		private sealed class MethodInfoStoreGeneric_CreateMulti_Public_Static_HeaderInfo_String_TryParseListDelegate_1_T_HttpHeaderKind_Int32_String_0<T>
		{
			// Token: 0x040001B6 RID: 438
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(HeaderInfo.NativeMethodInfoPtr_CreateMulti_Public_Static_HeaderInfo_String_TryParseListDelegate_1_T_HttpHeaderKind_Int32_String_0, Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}

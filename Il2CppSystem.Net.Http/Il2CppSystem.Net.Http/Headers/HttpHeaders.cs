using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Net.Http.Headers
{
	// Token: 0x02000035 RID: 53
	public class HttpHeaders : Object
	{
		// Token: 0x060002C6 RID: 710 RVA: 0x0000F7F0 File Offset: 0x0000D9F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129819, XrefRangeEnd = 1129835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpHeaders()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000F83C File Offset: 0x0000DA3C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1129850, RefRangeEnd = 1129857, XrefRangeStart = 1129835, XrefRangeEnd = 1129850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpHeaders(HttpHeaderKind headerKind)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref headerKind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.NativeMethodInfoPtr__ctor_Internal_Void_HttpHeaderKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000F89C File Offset: 0x0000DA9C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1129864, RefRangeEnd = 1129866, XrefRangeStart = 1129857, XrefRangeEnd = 1129864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(string name, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.NativeMethodInfoPtr_Add_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000F910 File Offset: 0x0000DB10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129866, XrefRangeEnd = 1129868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(string name, IEnumerable<string> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.NativeMethodInfoPtr_Add_Public_Void_String_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000F984 File Offset: 0x0000DB84
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1129911, RefRangeEnd = 1129914, XrefRangeStart = 1129868, XrefRangeEnd = 1129911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddInternal(string name, IEnumerable<string> values, HeaderInfo headerInfo, bool ignoreInvalid)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(headerInfo);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreInvalid;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.NativeMethodInfoPtr_AddInternal_Private_Boolean_String_IEnumerable_1_String_HeaderInfo_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0000FA30 File Offset: 0x0000DC30
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1129926, RefRangeEnd = 1129929, XrefRangeStart = 1129914, XrefRangeEnd = 1129926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryAddWithoutValidation(string name, IEnumerable<string> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.NativeMethodInfoPtr_TryAddWithoutValidation_Public_Boolean_String_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0000FAB0 File Offset: 0x0000DCB0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1129938, RefRangeEnd = 1129941, XrefRangeStart = 1129929, XrefRangeEnd = 1129938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HeaderInfo CheckName(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.NativeMethodInfoPtr_CheckName_Private_HeaderInfo_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HeaderInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000FB20 File Offset: 0x0000DD20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129941, XrefRangeEnd = 1129952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryCheckName(string name, out HeaderInfo headerInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.NativeMethodInfoPtr_TryCheckName_Private_Boolean_String_byref_HeaderInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			headerInfo = ((intPtr4 == 0) ? null : new HeaderInfo(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000FBB8 File Offset: 0x0000DDB8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1129957, RefRangeEnd = 1129962, XrefRangeStart = 1129952, XrefRangeEnd = 1129957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator<KeyValuePair<string, IEnumerable<string>>> GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<KeyValuePair<string, IEnumerable<string>>>>(intPtr3) : null;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000FC10 File Offset: 0x0000DE10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129962, XrefRangeEnd = 1129963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000FC68 File Offset: 0x0000DE68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1129968, RefRangeEnd = 1129969, XrefRangeStart = 1129963, XrefRangeEnd = 1129968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Remove(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.NativeMethodInfoPtr_Remove_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000FCD0 File Offset: 0x0000DED0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1130006, RefRangeEnd = 1130008, XrefRangeStart = 1129969, XrefRangeEnd = 1130006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetSingleHeaderString(string key, IEnumerable<string> values)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.NativeMethodInfoPtr_GetSingleHeaderString_Internal_Static_String_String_IEnumerable_1_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000FD3C File Offset: 0x0000DF3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130008, XrefRangeEnd = 1130041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpHeaders.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000FD94 File Offset: 0x0000DF94
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1130042, RefRangeEnd = 1130045, XrefRangeStart = 1130041, XrefRangeEnd = 1130042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddOrRemove<T>(string name, T value, Func<Object, string> converter = null) where T : class
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = value;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref value;
			}
			ptr2 = intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(converter);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.MethodInfoStoreGeneric_AddOrRemove_Internal_Void_String_T_Func_2_Object_String_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000FE5C File Offset: 0x0000E05C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1130045, RefRangeEnd = 1130046, XrefRangeStart = 1130045, XrefRangeEnd = 1130045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddOrRemove<T>(string name, Nullable<T> value, Func<Object, string> converter) where T : new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(converter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.MethodInfoStoreGeneric_AddOrRemove_Internal_Void_String_Nullable_1_T_Func_2_Object_String_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000FEEC File Offset: 0x0000E0EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1130067, RefRangeEnd = 1130068, XrefRangeStart = 1130046, XrefRangeEnd = 1130067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<string> GetAllHeaderValues(HttpHeaders.HeaderBucket bucket, HeaderInfo headerInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bucket);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(headerInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.NativeMethodInfoPtr_GetAllHeaderValues_Private_List_1_String_HeaderBucket_HeaderInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr3) : null;
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0000FF74 File Offset: 0x0000E174
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130068, XrefRangeEnd = 1130076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static HttpHeaderKind GetKnownHeaderKind(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.NativeMethodInfoPtr_GetKnownHeaderKind_Internal_Static_HttpHeaderKind_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000FFCC File Offset: 0x0000E1CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1130108, RefRangeEnd = 1130109, XrefRangeStart = 1130076, XrefRangeEnd = 1130108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetValue<T>(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.MethodInfoStoreGeneric_GetValue_Internal_T_String_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00010030 File Offset: 0x0000E230
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1130149, RefRangeEnd = 1130160, XrefRangeStart = 1130109, XrefRangeEnd = 1130149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpHeaderValueCollection<T> GetValues<T>(string name) where T : class
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.MethodInfoStoreGeneric_GetValues_Internal_HttpHeaderValueCollection_1_T_String_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HttpHeaderValueCollection<T>>(intPtr3) : null;
			}
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x000100A0 File Offset: 0x0000E2A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130160, XrefRangeEnd = 1130169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetValue<T>(string name, T value, Func<Object, string> toStringConverter = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = value;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref value;
			}
			ptr2 = intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(toStringConverter);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.MethodInfoStoreGeneric_SetValue_Internal_Void_String_T_Func_2_Object_String_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00010168 File Offset: 0x0000E368
		// Note: this type is marked as 'beforefieldinit'.
		static HttpHeaders()
		{
			Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http.Headers", "HttpHeaders");
			HttpHeaders.NativeFieldInfoPtr_known_headers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, "known_headers");
			HttpHeaders.NativeFieldInfoPtr_headers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, "headers");
			HttpHeaders.NativeFieldInfoPtr_HeaderKind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, "HeaderKind");
			HttpHeaders.NativeFieldInfoPtr_connectionclose = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, "connectionclose");
			HttpHeaders.NativeFieldInfoPtr_transferEncodingChunked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, "transferEncodingChunked");
			HttpHeaders.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, 100663588);
			HttpHeaders.NativeMethodInfoPtr__ctor_Internal_Void_HttpHeaderKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, 100663589);
			HttpHeaders.NativeMethodInfoPtr_Add_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, 100663590);
			HttpHeaders.NativeMethodInfoPtr_Add_Public_Void_String_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, 100663591);
			HttpHeaders.NativeMethodInfoPtr_AddInternal_Private_Boolean_String_IEnumerable_1_String_HeaderInfo_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, 100663592);
			HttpHeaders.NativeMethodInfoPtr_TryAddWithoutValidation_Public_Boolean_String_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, 100663593);
			HttpHeaders.NativeMethodInfoPtr_CheckName_Private_HeaderInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, 100663594);
			HttpHeaders.NativeMethodInfoPtr_TryCheckName_Private_Boolean_String_byref_HeaderInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, 100663595);
			HttpHeaders.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, 100663596);
			HttpHeaders.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, 100663597);
			HttpHeaders.NativeMethodInfoPtr_Remove_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, 100663598);
			HttpHeaders.NativeMethodInfoPtr_GetSingleHeaderString_Internal_Static_String_String_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, 100663599);
			HttpHeaders.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, 100663600);
			HttpHeaders.NativeMethodInfoPtr_AddOrRemove_Internal_Void_String_T_Func_2_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, 100663601);
			HttpHeaders.NativeMethodInfoPtr_AddOrRemove_Internal_Void_String_Nullable_1_T_Func_2_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, 100663602);
			HttpHeaders.NativeMethodInfoPtr_GetAllHeaderValues_Private_List_1_String_HeaderBucket_HeaderInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, 100663603);
			HttpHeaders.NativeMethodInfoPtr_GetKnownHeaderKind_Internal_Static_HttpHeaderKind_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, 100663604);
			HttpHeaders.NativeMethodInfoPtr_GetValue_Internal_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, 100663605);
			HttpHeaders.NativeMethodInfoPtr_GetValues_Internal_HttpHeaderValueCollection_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, 100663606);
			HttpHeaders.NativeMethodInfoPtr_SetValue_Internal_Void_String_T_Func_2_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, 100663607);
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00002823 File Offset: 0x00000A23
		public HttpHeaders(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060002DC RID: 732 RVA: 0x00010384 File Offset: 0x0000E584
		// (set) Token: 0x060002DD RID: 733 RVA: 0x000103AF File Offset: 0x0000E5AF
		public unsafe static Dictionary<string, HeaderInfo> known_headers
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HttpHeaders.NativeFieldInfoPtr_known_headers, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, HeaderInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HttpHeaders.NativeFieldInfoPtr_known_headers, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060002DE RID: 734 RVA: 0x000103C4 File Offset: 0x0000E5C4
		// (set) Token: 0x060002DF RID: 735 RVA: 0x000103F8 File Offset: 0x0000E5F8
		public unsafe Dictionary<string, HttpHeaders.HeaderBucket> headers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders.NativeFieldInfoPtr_headers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, HttpHeaders.HeaderBucket>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders.NativeFieldInfoPtr_headers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x00010420 File Offset: 0x0000E620
		// (set) Token: 0x060002E1 RID: 737 RVA: 0x00010448 File Offset: 0x0000E648
		public unsafe HttpHeaderKind HeaderKind
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders.NativeFieldInfoPtr_HeaderKind);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders.NativeFieldInfoPtr_HeaderKind)) = value;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x0001046C File Offset: 0x0000E66C
		// (set) Token: 0x060002E3 RID: 739 RVA: 0x0001049E File Offset: 0x0000E69E
		public Nullable<bool> connectionclose
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders.NativeFieldInfoPtr_connectionclose);
				return new Nullable<bool>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders.NativeFieldInfoPtr_connectionclose), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x000104D4 File Offset: 0x0000E6D4
		// (set) Token: 0x060002E5 RID: 741 RVA: 0x00010506 File Offset: 0x0000E706
		public Nullable<bool> transferEncodingChunked
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders.NativeFieldInfoPtr_transferEncodingChunked);
				return new Nullable<bool>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders.NativeFieldInfoPtr_transferEncodingChunked), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x040001D4 RID: 468
		private static readonly IntPtr NativeFieldInfoPtr_known_headers;

		// Token: 0x040001D5 RID: 469
		private static readonly IntPtr NativeFieldInfoPtr_headers;

		// Token: 0x040001D6 RID: 470
		private static readonly IntPtr NativeFieldInfoPtr_HeaderKind;

		// Token: 0x040001D7 RID: 471
		private static readonly IntPtr NativeFieldInfoPtr_connectionclose;

		// Token: 0x040001D8 RID: 472
		private static readonly IntPtr NativeFieldInfoPtr_transferEncodingChunked;

		// Token: 0x040001D9 RID: 473
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x040001DA RID: 474
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_HttpHeaderKind_0;

		// Token: 0x040001DB RID: 475
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_String_String_0;

		// Token: 0x040001DC RID: 476
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_String_IEnumerable_1_String_0;

		// Token: 0x040001DD RID: 477
		private static readonly IntPtr NativeMethodInfoPtr_AddInternal_Private_Boolean_String_IEnumerable_1_String_HeaderInfo_Boolean_0;

		// Token: 0x040001DE RID: 478
		private static readonly IntPtr NativeMethodInfoPtr_TryAddWithoutValidation_Public_Boolean_String_IEnumerable_1_String_0;

		// Token: 0x040001DF RID: 479
		private static readonly IntPtr NativeMethodInfoPtr_CheckName_Private_HeaderInfo_String_0;

		// Token: 0x040001E0 RID: 480
		private static readonly IntPtr NativeMethodInfoPtr_TryCheckName_Private_Boolean_String_byref_HeaderInfo_0;

		// Token: 0x040001E1 RID: 481
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_IEnumerable_1_String_0;

		// Token: 0x040001E2 RID: 482
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x040001E3 RID: 483
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Boolean_String_0;

		// Token: 0x040001E4 RID: 484
		private static readonly IntPtr NativeMethodInfoPtr_GetSingleHeaderString_Internal_Static_String_String_IEnumerable_1_String_0;

		// Token: 0x040001E5 RID: 485
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040001E6 RID: 486
		private static readonly IntPtr NativeMethodInfoPtr_AddOrRemove_Internal_Void_String_T_Func_2_Object_String_0;

		// Token: 0x040001E7 RID: 487
		private static readonly IntPtr NativeMethodInfoPtr_AddOrRemove_Internal_Void_String_Nullable_1_T_Func_2_Object_String_0;

		// Token: 0x040001E8 RID: 488
		private static readonly IntPtr NativeMethodInfoPtr_GetAllHeaderValues_Private_List_1_String_HeaderBucket_HeaderInfo_0;

		// Token: 0x040001E9 RID: 489
		private static readonly IntPtr NativeMethodInfoPtr_GetKnownHeaderKind_Internal_Static_HttpHeaderKind_String_0;

		// Token: 0x040001EA RID: 490
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Internal_T_String_0;

		// Token: 0x040001EB RID: 491
		private static readonly IntPtr NativeMethodInfoPtr_GetValues_Internal_HttpHeaderValueCollection_1_T_String_0;

		// Token: 0x040001EC RID: 492
		private static readonly IntPtr NativeMethodInfoPtr_SetValue_Internal_Void_String_T_Func_2_Object_String_0;

		// Token: 0x02000036 RID: 54
		public class HeaderBucket : Object
		{
			// Token: 0x060002E6 RID: 742 RVA: 0x0001053C File Offset: 0x0000E73C
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1064029, RefRangeEnd = 1064033, XrefRangeStart = 1064029, XrefRangeEnd = 1064033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe HeaderBucket(Object parsed, Func<Object, string> converter)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpHeaders.HeaderBucket>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(parsed);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(converter);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.HeaderBucket.NativeMethodInfoPtr__ctor_Public_Void_Object_Func_2_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000E8 RID: 232
			// (get) Token: 0x060002E7 RID: 743 RVA: 0x000105B8 File Offset: 0x0000E7B8
			public unsafe bool HasStringValues
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 1129753, RefRangeEnd = 1129755, XrefRangeStart = 1129752, XrefRangeEnd = 1129753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.HeaderBucket.NativeMethodInfoPtr_get_HasStringValues_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170000E9 RID: 233
			// (get) Token: 0x060002E8 RID: 744 RVA: 0x00010608 File Offset: 0x0000E808
			// (set) Token: 0x060002E9 RID: 745 RVA: 0x00010660 File Offset: 0x0000E860
			public unsafe List<string> Values
			{
				[CallerCount(7)]
				[CachedScanResults(RefRangeStart = 1129762, RefRangeEnd = 1129769, XrefRangeStart = 1129755, XrefRangeEnd = 1129762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.HeaderBucket.NativeMethodInfoPtr_get_Values_Public_get_List_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.HeaderBucket.NativeMethodInfoPtr_set_Values_Public_set_Void_List_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x060002EA RID: 746 RVA: 0x000106BC File Offset: 0x0000E8BC
			[CallerCount(0)]
			public unsafe string ParsedToString()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders.HeaderBucket.NativeMethodInfoPtr_ParsedToString_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060002EB RID: 747 RVA: 0x00010708 File Offset: 0x0000E908
			// Note: this type is marked as 'beforefieldinit'.
			static HeaderBucket()
			{
				Il2CppClassPointerStore<HttpHeaders.HeaderBucket>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, "HeaderBucket");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpHeaders.HeaderBucket>.NativeClassPtr);
				HttpHeaders.HeaderBucket.NativeFieldInfoPtr_Parsed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpHeaders.HeaderBucket>.NativeClassPtr, "Parsed");
				HttpHeaders.HeaderBucket.NativeFieldInfoPtr_values = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpHeaders.HeaderBucket>.NativeClassPtr, "values");
				HttpHeaders.HeaderBucket.NativeFieldInfoPtr_CustomToString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpHeaders.HeaderBucket>.NativeClassPtr, "CustomToString");
				HttpHeaders.HeaderBucket.NativeMethodInfoPtr__ctor_Public_Void_Object_Func_2_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders.HeaderBucket>.NativeClassPtr, 100663608);
				HttpHeaders.HeaderBucket.NativeMethodInfoPtr_get_HasStringValues_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders.HeaderBucket>.NativeClassPtr, 100663609);
				HttpHeaders.HeaderBucket.NativeMethodInfoPtr_get_Values_Public_get_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders.HeaderBucket>.NativeClassPtr, 100663610);
				HttpHeaders.HeaderBucket.NativeMethodInfoPtr_set_Values_Public_set_Void_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders.HeaderBucket>.NativeClassPtr, 100663611);
				HttpHeaders.HeaderBucket.NativeMethodInfoPtr_ParsedToString_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders.HeaderBucket>.NativeClassPtr, 100663612);
			}

			// Token: 0x060002EC RID: 748 RVA: 0x00002823 File Offset: 0x00000A23
			public HeaderBucket(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000E5 RID: 229
			// (get) Token: 0x060002ED RID: 749 RVA: 0x000107D4 File Offset: 0x0000E9D4
			// (set) Token: 0x060002EE RID: 750 RVA: 0x00010808 File Offset: 0x0000EA08
			public unsafe Object Parsed
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders.HeaderBucket.NativeFieldInfoPtr_Parsed);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders.HeaderBucket.NativeFieldInfoPtr_Parsed), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E6 RID: 230
			// (get) Token: 0x060002EF RID: 751 RVA: 0x00010830 File Offset: 0x0000EA30
			// (set) Token: 0x060002F0 RID: 752 RVA: 0x00010864 File Offset: 0x0000EA64
			public unsafe List<string> values
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders.HeaderBucket.NativeFieldInfoPtr_values);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders.HeaderBucket.NativeFieldInfoPtr_values), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E7 RID: 231
			// (get) Token: 0x060002F1 RID: 753 RVA: 0x0001088C File Offset: 0x0000EA8C
			// (set) Token: 0x060002F2 RID: 754 RVA: 0x000108C0 File Offset: 0x0000EAC0
			public unsafe Func<Object, string> CustomToString
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders.HeaderBucket.NativeFieldInfoPtr_CustomToString);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders.HeaderBucket.NativeFieldInfoPtr_CustomToString), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001ED RID: 493
			private static readonly IntPtr NativeFieldInfoPtr_Parsed;

			// Token: 0x040001EE RID: 494
			private static readonly IntPtr NativeFieldInfoPtr_values;

			// Token: 0x040001EF RID: 495
			private static readonly IntPtr NativeFieldInfoPtr_CustomToString;

			// Token: 0x040001F0 RID: 496
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_Func_2_Object_String_0;

			// Token: 0x040001F1 RID: 497
			private static readonly IntPtr NativeMethodInfoPtr_get_HasStringValues_Public_get_Boolean_0;

			// Token: 0x040001F2 RID: 498
			private static readonly IntPtr NativeMethodInfoPtr_get_Values_Public_get_List_1_String_0;

			// Token: 0x040001F3 RID: 499
			private static readonly IntPtr NativeMethodInfoPtr_set_Values_Public_set_Void_List_1_String_0;

			// Token: 0x040001F4 RID: 500
			private static readonly IntPtr NativeMethodInfoPtr_ParsedToString_Public_String_0;
		}

		// Token: 0x02000037 RID: 55
		[ObfuscatedName("System.Net.Http.Headers.HttpHeaders/<GetEnumerator>d__19")]
		public sealed class _GetEnumerator_d__19 : Object
		{
			// Token: 0x060002F3 RID: 755 RVA: 0x000108E8 File Offset: 0x0000EAE8
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetEnumerator_d__19(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpHeaders._GetEnumerator_d__19>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders._GetEnumerator_d__19.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002F4 RID: 756 RVA: 0x00010948 File Offset: 0x0000EB48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129769, XrefRangeEnd = 1129776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders._GetEnumerator_d__19.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002F5 RID: 757 RVA: 0x0001098C File Offset: 0x0000EB8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129776, XrefRangeEnd = 1129807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders._GetEnumerator_d__19.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002F6 RID: 758 RVA: 0x000109DC File Offset: 0x0000EBDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129807, XrefRangeEnd = 1129810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders._GetEnumerator_d__19.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000EE RID: 238
			// (get) Token: 0x060002F7 RID: 759 RVA: 0x00010A20 File Offset: 0x0000EC20
			public unsafe KeyValuePair<string, IEnumerable<string>> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Collections.Generic.IEnumerable<System.String>>>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders._GetEnumerator_d__19.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Collections_Generic_KeyValuePair_System_String_System_Collections_Generic_IEnumerable_System_String____get_Current_Private_Virtual_Final_New_get_KeyValuePair_2_String_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new KeyValuePair<string, IEnumerable<string>>(intPtr);
				}
			}

			// Token: 0x060002F8 RID: 760 RVA: 0x00010A6C File Offset: 0x0000EC6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129810, XrefRangeEnd = 1129816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders._GetEnumerator_d__19.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000EF RID: 239
			// (get) Token: 0x060002F9 RID: 761 RVA: 0x00010AB0 File Offset: 0x0000ECB0
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129816, XrefRangeEnd = 1129819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaders._GetEnumerator_d__19.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060002FA RID: 762 RVA: 0x00010B08 File Offset: 0x0000ED08
			// Note: this type is marked as 'beforefieldinit'.
			static _GetEnumerator_d__19()
			{
				Il2CppClassPointerStore<HttpHeaders._GetEnumerator_d__19>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr, "<GetEnumerator>d__19");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpHeaders._GetEnumerator_d__19>.NativeClassPtr);
				HttpHeaders._GetEnumerator_d__19.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpHeaders._GetEnumerator_d__19>.NativeClassPtr, "<>1__state");
				HttpHeaders._GetEnumerator_d__19.NativeFieldInfoPtr_field_Private_KeyValuePair_2_String_IEnumerable_1_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpHeaders._GetEnumerator_d__19>.NativeClassPtr, "<>2__current");
				HttpHeaders._GetEnumerator_d__19.NativeFieldInfoPtr_field_Public_HttpHeaders_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpHeaders._GetEnumerator_d__19>.NativeClassPtr, "<>4__this");
				HttpHeaders._GetEnumerator_d__19.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpHeaders._GetEnumerator_d__19>.NativeClassPtr, "<>7__wrap1");
				HttpHeaders._GetEnumerator_d__19.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders._GetEnumerator_d__19>.NativeClassPtr, 100663613);
				HttpHeaders._GetEnumerator_d__19.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders._GetEnumerator_d__19>.NativeClassPtr, 100663614);
				HttpHeaders._GetEnumerator_d__19.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders._GetEnumerator_d__19>.NativeClassPtr, 100663615);
				HttpHeaders._GetEnumerator_d__19.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders._GetEnumerator_d__19>.NativeClassPtr, 100663616);
				HttpHeaders._GetEnumerator_d__19.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Collections_Generic_KeyValuePair_System_String_System_Collections_Generic_IEnumerable_System_String____get_Current_Private_Virtual_Final_New_get_KeyValuePair_2_String_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders._GetEnumerator_d__19>.NativeClassPtr, 100663617);
				HttpHeaders._GetEnumerator_d__19.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders._GetEnumerator_d__19>.NativeClassPtr, 100663618);
				HttpHeaders._GetEnumerator_d__19.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaders._GetEnumerator_d__19>.NativeClassPtr, 100663619);
			}

			// Token: 0x060002FB RID: 763 RVA: 0x00002823 File Offset: 0x00000A23
			public _GetEnumerator_d__19(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000EA RID: 234
			// (get) Token: 0x060002FC RID: 764 RVA: 0x00010C10 File Offset: 0x0000EE10
			// (set) Token: 0x060002FD RID: 765 RVA: 0x00010C38 File Offset: 0x0000EE38
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders._GetEnumerator_d__19.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders._GetEnumerator_d__19.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170000EB RID: 235
			// (get) Token: 0x060002FE RID: 766 RVA: 0x00010C5C File Offset: 0x0000EE5C
			// (set) Token: 0x060002FF RID: 767 RVA: 0x00010C8E File Offset: 0x0000EE8E
			public KeyValuePair<string, IEnumerable<string>> field_Private_KeyValuePair_2_String_IEnumerable_1_String_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders._GetEnumerator_d__19.NativeFieldInfoPtr_field_Private_KeyValuePair_2_String_IEnumerable_1_String_0);
					return new KeyValuePair<string, IEnumerable<string>>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<KeyValuePair<string, IEnumerable<string>>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders._GetEnumerator_d__19.NativeFieldInfoPtr_field_Private_KeyValuePair_2_String_IEnumerable_1_String_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<KeyValuePair<string, IEnumerable<string>>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000EC RID: 236
			// (get) Token: 0x06000300 RID: 768 RVA: 0x00010CC4 File Offset: 0x0000EEC4
			// (set) Token: 0x06000301 RID: 769 RVA: 0x00010CF8 File Offset: 0x0000EEF8
			public unsafe HttpHeaders field_Public_HttpHeaders_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders._GetEnumerator_d__19.NativeFieldInfoPtr_field_Public_HttpHeaders_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpHeaders>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders._GetEnumerator_d__19.NativeFieldInfoPtr_field_Public_HttpHeaders_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000ED RID: 237
			// (get) Token: 0x06000302 RID: 770 RVA: 0x00010D20 File Offset: 0x0000EF20
			// (set) Token: 0x06000303 RID: 771 RVA: 0x00010D54 File Offset: 0x0000EF54
			public unsafe Dictionary<string, HttpHeaders.HeaderBucket>.Enumerator __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders._GetEnumerator_d__19.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, HttpHeaders.HeaderBucket>.Enumerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaders._GetEnumerator_d__19.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001F5 RID: 501
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040001F6 RID: 502
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_KeyValuePair_2_String_IEnumerable_1_String_0;

			// Token: 0x040001F7 RID: 503
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_HttpHeaders_0;

			// Token: 0x040001F8 RID: 504
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x040001F9 RID: 505
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040001FA RID: 506
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001FB RID: 507
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040001FC RID: 508
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x040001FD RID: 509
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Collections_Generic_KeyValuePair_System_String_System_Collections_Generic_IEnumerable_System_String____get_Current_Private_Virtual_Final_New_get_KeyValuePair_2_String_IEnumerable_1_String_0;

			// Token: 0x040001FE RID: 510
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001FF RID: 511
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x02000038 RID: 56
		private sealed class MethodInfoStoreGeneric_AddOrRemove_Internal_Void_String_T_Func_2_Object_String_0<T>
		{
			// Token: 0x04000200 RID: 512
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(HttpHeaders.NativeMethodInfoPtr_AddOrRemove_Internal_Void_String_T_Func_2_Object_String_0, Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000039 RID: 57
		private sealed class MethodInfoStoreGeneric_AddOrRemove_Internal_Void_String_Nullable_1_T_Func_2_Object_String_0<T>
		{
			// Token: 0x04000201 RID: 513
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(HttpHeaders.NativeMethodInfoPtr_AddOrRemove_Internal_Void_String_Nullable_1_T_Func_2_Object_String_0, Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200003A RID: 58
		private sealed class MethodInfoStoreGeneric_GetValue_Internal_T_String_0<T>
		{
			// Token: 0x04000202 RID: 514
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(HttpHeaders.NativeMethodInfoPtr_GetValue_Internal_T_String_0, Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200003B RID: 59
		private sealed class MethodInfoStoreGeneric_GetValues_Internal_HttpHeaderValueCollection_1_T_String_0<T>
		{
			// Token: 0x04000203 RID: 515
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(HttpHeaders.NativeMethodInfoPtr_GetValues_Internal_HttpHeaderValueCollection_1_T_String_0, Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200003C RID: 60
		private sealed class MethodInfoStoreGeneric_SetValue_Internal_Void_String_T_Func_2_Object_String_0<T>
		{
			// Token: 0x04000204 RID: 516
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(HttpHeaders.NativeMethodInfoPtr_SetValue_Internal_Void_String_T_Func_2_Object_String_0, Il2CppClassPointerStore<HttpHeaders>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}

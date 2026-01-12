using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.ComponentModel;
using Il2CppSystem.Linq.Expressions;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Dynamic
{
	// Token: 0x02000334 RID: 820
	public sealed class ExpandoObject : Object
	{
		// Token: 0x06001AC2 RID: 6850 RVA: 0x000961EC File Offset: 0x000943EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 874180, RefRangeEnd = 874181, XrefRangeStart = 874168, XrefRangeEnd = 874180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpandoObject()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AC3 RID: 6851 RVA: 0x00096238 File Offset: 0x00094438
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 874189, RefRangeEnd = 874190, XrefRangeStart = 874181, XrefRangeEnd = 874189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetValue(Object indexClass, int index, string name, bool ignoreCase, out Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indexClass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_TryGetValue_Internal_Boolean_Object_Int32_String_Boolean_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			value = ((intPtr4 == 0) ? null : new Object(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x0009630C File Offset: 0x0009450C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 874214, RefRangeEnd = 874219, XrefRangeStart = 874190, XrefRangeEnd = 874214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TrySetValue(Object indexClass, int index, Object value, string name, bool ignoreCase, bool add)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indexClass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref add;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_TrySetValue_Internal_Void_Object_Int32_Object_String_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x000963D0 File Offset: 0x000945D0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 874248, RefRangeEnd = 874251, XrefRangeStart = 874219, XrefRangeEnd = 874248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryDeleteValue(Object indexClass, int index, string name, bool ignoreCase, Object deleteValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indexClass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(deleteValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_TryDeleteValue_Internal_Boolean_Object_Int32_String_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x00096490 File Offset: 0x00094690
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 874255, RefRangeEnd = 874256, XrefRangeStart = 874251, XrefRangeEnd = 874255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsDeletedMember(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_IsDeletedMember_Internal_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06001AC7 RID: 6855 RVA: 0x000964F4 File Offset: 0x000946F4
		public unsafe ExpandoClass Class
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 345234, RefRangeEnd = 345240, XrefRangeStart = 345234, XrefRangeEnd = 345240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_get_Class_Internal_get_ExpandoClass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExpandoClass>(intPtr3) : null;
			}
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x0009654C File Offset: 0x0009474C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 874258, RefRangeEnd = 874259, XrefRangeStart = 874256, XrefRangeEnd = 874258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpandoObject.ExpandoData PromoteClassCore(ExpandoClass oldClass, ExpandoClass newClass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(oldClass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newClass);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_PromoteClassCore_Private_ExpandoData_ExpandoClass_ExpandoClass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExpandoObject.ExpandoData>(intPtr3) : null;
		}

		// Token: 0x06001AC9 RID: 6857 RVA: 0x000965D4 File Offset: 0x000947D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 874268, RefRangeEnd = 874269, XrefRangeStart = 874259, XrefRangeEnd = 874268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PromoteClass(Object oldClass, Object newClass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(oldClass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newClass);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_PromoteClass_Internal_Void_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ACA RID: 6858 RVA: 0x00096648 File Offset: 0x00094848
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874269, XrefRangeEnd = 874280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicMetaObject System_Dynamic_IDynamicMetaObjectProvider_GetMetaObject(Expression parameter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameter);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_System_Dynamic_IDynamicMetaObjectProvider_GetMetaObject_Private_Virtual_Final_New_DynamicMetaObject_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
			}
		}

		// Token: 0x06001ACB RID: 6859 RVA: 0x000966B8 File Offset: 0x000948B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874280, XrefRangeEnd = 874283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryAddMember(string key, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_TryAddMember_Private_Void_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ACC RID: 6860 RVA: 0x0009672C File Offset: 0x0009492C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 874290, RefRangeEnd = 874293, XrefRangeStart = 874283, XrefRangeEnd = 874290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetValueForKey(string key, out Object value)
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
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_TryGetValueForKey_Private_Boolean_String_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			value = ((intPtr4 == 0) ? null : new Object(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06001ACD RID: 6861 RVA: 0x000967C4 File Offset: 0x000949C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874293, XrefRangeEnd = 874294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ExpandoContainsKey(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_ExpandoContainsKey_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06001ACE RID: 6862 RVA: 0x0009682C File Offset: 0x00094A2C
		public unsafe ICollection<string> System.Collections.Generic.IDictionary<System.String,System.Object>.Keys
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874294, XrefRangeEnd = 874298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__get_Keys_Private_Virtual_Final_New_get_ICollection_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<string>>(intPtr3) : null;
			}
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06001ACF RID: 6863 RVA: 0x00096884 File Offset: 0x00094A84
		public unsafe ICollection<Object> System.Collections.Generic.IDictionary<System.String,System.Object>.Values
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874298, XrefRangeEnd = 874302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__get_Values_Private_Virtual_Final_New_get_ICollection_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06001AD0 RID: 6864 RVA: 0x000968DC File Offset: 0x00094ADC
		// (set) Token: 0x06001AD1 RID: 6865 RVA: 0x0009694C File Offset: 0x00094B4C
		public unsafe Object System.Collections.Generic.IDictionary<System.String,System.Object>.Item
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874302, XrefRangeEnd = 874303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__get_Item_Private_Virtual_Final_New_get_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874303, XrefRangeEnd = 874306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__set_Item_Private_Virtual_Final_New_set_Void_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x000969C0 File Offset: 0x00094BC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_Generic_IDictionary_System_String_System_Object__Add(string key, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__Add_Private_Virtual_Final_New_Void_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x00096A34 File Offset: 0x00094C34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874306, XrefRangeEnd = 874310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool System_Collections_Generic_IDictionary_System_String_System_Object__ContainsKey(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__ContainsKey_Private_Virtual_Final_New_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001AD4 RID: 6868 RVA: 0x00096A9C File Offset: 0x00094C9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874310, XrefRangeEnd = 874317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool System_Collections_Generic_IDictionary_System_String_System_Object__Remove(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__Remove_Private_Virtual_Final_New_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001AD5 RID: 6869 RVA: 0x00096B04 File Offset: 0x00094D04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874317, XrefRangeEnd = 874318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool System_Collections_Generic_IDictionary_System_String_System_Object__TryGetValue(string key, out Object value)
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
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__TryGetValue_Private_Virtual_Final_New_Boolean_String_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			value = ((intPtr4 == 0) ? null : new Object(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06001AD6 RID: 6870 RVA: 0x00096B9C File Offset: 0x00094D9C
		public unsafe int System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Count
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___get_Count_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06001AD7 RID: 6871 RVA: 0x00096BEC File Offset: 0x00094DEC
		public unsafe bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.IsReadOnly
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___get_IsReadOnly_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001AD8 RID: 6872 RVA: 0x00096C3C File Offset: 0x00094E3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874318, XrefRangeEnd = 874323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___Add(KeyValuePair<string, Object> item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(item));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___Add_Private_Virtual_Final_New_Void_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001AD9 RID: 6873 RVA: 0x00096C9C File Offset: 0x00094E9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874323, XrefRangeEnd = 874340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___Clear_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ADA RID: 6874 RVA: 0x00096CE0 File Offset: 0x00094EE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874340, XrefRangeEnd = 874344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___Contains(KeyValuePair<string, Object> item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(item));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___Contains_Private_Virtual_Final_New_Boolean_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001ADB RID: 6875 RVA: 0x00096D4C File Offset: 0x00094F4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874344, XrefRangeEnd = 874375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___CopyTo(Il2CppReferenceArray<KeyValuePair<string, Object>> array, int arrayIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arrayIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___CopyTo_Private_Virtual_Final_New_Void_Il2CppReferenceArray_1_KeyValuePair_2_String_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ADC RID: 6876 RVA: 0x00096DB8 File Offset: 0x00094FB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874375, XrefRangeEnd = 874378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___Remove(KeyValuePair<string, Object> item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(item));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___Remove_Private_Virtual_Final_New_Boolean_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001ADD RID: 6877 RVA: 0x00096E24 File Offset: 0x00095024
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874378, XrefRangeEnd = 874380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<KeyValuePair<string, Object>> System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_System_String_System_Object___GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_System_String_System_Object___GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<KeyValuePair<string, Object>>>(intPtr3) : null;
		}

		// Token: 0x06001ADE RID: 6878 RVA: 0x00096E7C File Offset: 0x0009507C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06001ADF RID: 6879 RVA: 0x00096ED4 File Offset: 0x000950D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 874386, RefRangeEnd = 874388, XrefRangeStart = 874380, XrefRangeEnd = 874386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<KeyValuePair<string, Object>> GetExpandoEnumerator(ExpandoObject.ExpandoData data, int version)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.NativeMethodInfoPtr_GetExpandoEnumerator_Private_IEnumerator_1_KeyValuePair_2_String_Object_ExpandoData_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<KeyValuePair<string, Object>>>(intPtr3) : null;
		}

		// Token: 0x06001AE0 RID: 6880 RVA: 0x00096F54 File Offset: 0x00095154
		// Note: this type is marked as 'beforefieldinit'.
		static ExpandoObject()
		{
			Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Dynamic", "ExpandoObject");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr);
			ExpandoObject.NativeFieldInfoPtr_s_expandoTryGetValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, "s_expandoTryGetValue");
			ExpandoObject.NativeFieldInfoPtr_s_expandoTrySetValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, "s_expandoTrySetValue");
			ExpandoObject.NativeFieldInfoPtr_s_expandoTryDeleteValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, "s_expandoTryDeleteValue");
			ExpandoObject.NativeFieldInfoPtr_s_expandoPromoteClass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, "s_expandoPromoteClass");
			ExpandoObject.NativeFieldInfoPtr_s_expandoCheckVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, "s_expandoCheckVersion");
			ExpandoObject.NativeFieldInfoPtr_LockObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, "LockObject");
			ExpandoObject.NativeFieldInfoPtr__data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, "_data");
			ExpandoObject.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, "_count");
			ExpandoObject.NativeFieldInfoPtr_Uninitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, "Uninitialized");
			ExpandoObject.NativeFieldInfoPtr__propertyChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, "_propertyChanged");
			ExpandoObject.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666587);
			ExpandoObject.NativeMethodInfoPtr_TryGetValue_Internal_Boolean_Object_Int32_String_Boolean_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666588);
			ExpandoObject.NativeMethodInfoPtr_TrySetValue_Internal_Void_Object_Int32_Object_String_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666589);
			ExpandoObject.NativeMethodInfoPtr_TryDeleteValue_Internal_Boolean_Object_Int32_String_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666590);
			ExpandoObject.NativeMethodInfoPtr_IsDeletedMember_Internal_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666591);
			ExpandoObject.NativeMethodInfoPtr_get_Class_Internal_get_ExpandoClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666592);
			ExpandoObject.NativeMethodInfoPtr_PromoteClassCore_Private_ExpandoData_ExpandoClass_ExpandoClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666593);
			ExpandoObject.NativeMethodInfoPtr_PromoteClass_Internal_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666594);
			ExpandoObject.NativeMethodInfoPtr_System_Dynamic_IDynamicMetaObjectProvider_GetMetaObject_Private_Virtual_Final_New_DynamicMetaObject_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666595);
			ExpandoObject.NativeMethodInfoPtr_TryAddMember_Private_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666596);
			ExpandoObject.NativeMethodInfoPtr_TryGetValueForKey_Private_Boolean_String_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666597);
			ExpandoObject.NativeMethodInfoPtr_ExpandoContainsKey_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666598);
			ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__get_Keys_Private_Virtual_Final_New_get_ICollection_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666599);
			ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__get_Values_Private_Virtual_Final_New_get_ICollection_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666600);
			ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__get_Item_Private_Virtual_Final_New_get_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666601);
			ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__set_Item_Private_Virtual_Final_New_set_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666602);
			ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__Add_Private_Virtual_Final_New_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666603);
			ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__ContainsKey_Private_Virtual_Final_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666604);
			ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__Remove_Private_Virtual_Final_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666605);
			ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__TryGetValue_Private_Virtual_Final_New_Boolean_String_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666606);
			ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___get_Count_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666607);
			ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___get_IsReadOnly_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666608);
			ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___Add_Private_Virtual_Final_New_Void_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666609);
			ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___Clear_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666610);
			ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___Contains_Private_Virtual_Final_New_Boolean_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666611);
			ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___CopyTo_Private_Virtual_Final_New_Void_Il2CppReferenceArray_1_KeyValuePair_2_String_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666612);
			ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___Remove_Private_Virtual_Final_New_Boolean_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666613);
			ExpandoObject.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_System_String_System_Object___GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666614);
			ExpandoObject.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666615);
			ExpandoObject.NativeMethodInfoPtr_GetExpandoEnumerator_Private_IEnumerator_1_KeyValuePair_2_String_Object_ExpandoData_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, 100666616);
		}

		// Token: 0x06001AE1 RID: 6881 RVA: 0x00002075 File Offset: 0x00000275
		public ExpandoObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06001AE2 RID: 6882 RVA: 0x000972A4 File Offset: 0x000954A4
		// (set) Token: 0x06001AE3 RID: 6883 RVA: 0x000972CF File Offset: 0x000954CF
		public unsafe static MethodInfo s_expandoTryGetValue
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExpandoObject.NativeFieldInfoPtr_s_expandoTryGetValue, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExpandoObject.NativeFieldInfoPtr_s_expandoTryGetValue, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06001AE4 RID: 6884 RVA: 0x000972E4 File Offset: 0x000954E4
		// (set) Token: 0x06001AE5 RID: 6885 RVA: 0x0009730F File Offset: 0x0009550F
		public unsafe static MethodInfo s_expandoTrySetValue
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExpandoObject.NativeFieldInfoPtr_s_expandoTrySetValue, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExpandoObject.NativeFieldInfoPtr_s_expandoTrySetValue, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06001AE6 RID: 6886 RVA: 0x00097324 File Offset: 0x00095524
		// (set) Token: 0x06001AE7 RID: 6887 RVA: 0x0009734F File Offset: 0x0009554F
		public unsafe static MethodInfo s_expandoTryDeleteValue
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExpandoObject.NativeFieldInfoPtr_s_expandoTryDeleteValue, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExpandoObject.NativeFieldInfoPtr_s_expandoTryDeleteValue, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06001AE8 RID: 6888 RVA: 0x00097364 File Offset: 0x00095564
		// (set) Token: 0x06001AE9 RID: 6889 RVA: 0x0009738F File Offset: 0x0009558F
		public unsafe static MethodInfo s_expandoPromoteClass
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExpandoObject.NativeFieldInfoPtr_s_expandoPromoteClass, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExpandoObject.NativeFieldInfoPtr_s_expandoPromoteClass, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06001AEA RID: 6890 RVA: 0x000973A4 File Offset: 0x000955A4
		// (set) Token: 0x06001AEB RID: 6891 RVA: 0x000973CF File Offset: 0x000955CF
		public unsafe static MethodInfo s_expandoCheckVersion
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExpandoObject.NativeFieldInfoPtr_s_expandoCheckVersion, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExpandoObject.NativeFieldInfoPtr_s_expandoCheckVersion, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06001AEC RID: 6892 RVA: 0x000973E4 File Offset: 0x000955E4
		// (set) Token: 0x06001AED RID: 6893 RVA: 0x00097418 File Offset: 0x00095618
		public unsafe Object LockObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.NativeFieldInfoPtr_LockObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.NativeFieldInfoPtr_LockObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06001AEE RID: 6894 RVA: 0x00097440 File Offset: 0x00095640
		// (set) Token: 0x06001AEF RID: 6895 RVA: 0x00097474 File Offset: 0x00095674
		public unsafe ExpandoObject.ExpandoData _data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.NativeFieldInfoPtr__data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpandoObject.ExpandoData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.NativeFieldInfoPtr__data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06001AF0 RID: 6896 RVA: 0x0009749C File Offset: 0x0009569C
		// (set) Token: 0x06001AF1 RID: 6897 RVA: 0x000974C4 File Offset: 0x000956C4
		public unsafe int _count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.NativeFieldInfoPtr__count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.NativeFieldInfoPtr__count)) = value;
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06001AF2 RID: 6898 RVA: 0x000974E8 File Offset: 0x000956E8
		// (set) Token: 0x06001AF3 RID: 6899 RVA: 0x00097513 File Offset: 0x00095713
		public unsafe static Object Uninitialized
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExpandoObject.NativeFieldInfoPtr_Uninitialized, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExpandoObject.NativeFieldInfoPtr_Uninitialized, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06001AF4 RID: 6900 RVA: 0x00097528 File Offset: 0x00095728
		// (set) Token: 0x06001AF5 RID: 6901 RVA: 0x0009755C File Offset: 0x0009575C
		public unsafe PropertyChangedEventHandler _propertyChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.NativeFieldInfoPtr__propertyChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyChangedEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.NativeFieldInfoPtr__propertyChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001202 RID: 4610
		private static readonly IntPtr NativeFieldInfoPtr_s_expandoTryGetValue;

		// Token: 0x04001203 RID: 4611
		private static readonly IntPtr NativeFieldInfoPtr_s_expandoTrySetValue;

		// Token: 0x04001204 RID: 4612
		private static readonly IntPtr NativeFieldInfoPtr_s_expandoTryDeleteValue;

		// Token: 0x04001205 RID: 4613
		private static readonly IntPtr NativeFieldInfoPtr_s_expandoPromoteClass;

		// Token: 0x04001206 RID: 4614
		private static readonly IntPtr NativeFieldInfoPtr_s_expandoCheckVersion;

		// Token: 0x04001207 RID: 4615
		private static readonly IntPtr NativeFieldInfoPtr_LockObject;

		// Token: 0x04001208 RID: 4616
		private static readonly IntPtr NativeFieldInfoPtr__data;

		// Token: 0x04001209 RID: 4617
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x0400120A RID: 4618
		private static readonly IntPtr NativeFieldInfoPtr_Uninitialized;

		// Token: 0x0400120B RID: 4619
		private static readonly IntPtr NativeFieldInfoPtr__propertyChanged;

		// Token: 0x0400120C RID: 4620
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400120D RID: 4621
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Internal_Boolean_Object_Int32_String_Boolean_byref_Object_0;

		// Token: 0x0400120E RID: 4622
		private static readonly IntPtr NativeMethodInfoPtr_TrySetValue_Internal_Void_Object_Int32_Object_String_Boolean_Boolean_0;

		// Token: 0x0400120F RID: 4623
		private static readonly IntPtr NativeMethodInfoPtr_TryDeleteValue_Internal_Boolean_Object_Int32_String_Boolean_Object_0;

		// Token: 0x04001210 RID: 4624
		private static readonly IntPtr NativeMethodInfoPtr_IsDeletedMember_Internal_Boolean_Int32_0;

		// Token: 0x04001211 RID: 4625
		private static readonly IntPtr NativeMethodInfoPtr_get_Class_Internal_get_ExpandoClass_0;

		// Token: 0x04001212 RID: 4626
		private static readonly IntPtr NativeMethodInfoPtr_PromoteClassCore_Private_ExpandoData_ExpandoClass_ExpandoClass_0;

		// Token: 0x04001213 RID: 4627
		private static readonly IntPtr NativeMethodInfoPtr_PromoteClass_Internal_Void_Object_Object_0;

		// Token: 0x04001214 RID: 4628
		private static readonly IntPtr NativeMethodInfoPtr_System_Dynamic_IDynamicMetaObjectProvider_GetMetaObject_Private_Virtual_Final_New_DynamicMetaObject_Expression_0;

		// Token: 0x04001215 RID: 4629
		private static readonly IntPtr NativeMethodInfoPtr_TryAddMember_Private_Void_String_Object_0;

		// Token: 0x04001216 RID: 4630
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValueForKey_Private_Boolean_String_byref_Object_0;

		// Token: 0x04001217 RID: 4631
		private static readonly IntPtr NativeMethodInfoPtr_ExpandoContainsKey_Private_Boolean_String_0;

		// Token: 0x04001218 RID: 4632
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__get_Keys_Private_Virtual_Final_New_get_ICollection_1_String_0;

		// Token: 0x04001219 RID: 4633
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__get_Values_Private_Virtual_Final_New_get_ICollection_1_Object_0;

		// Token: 0x0400121A RID: 4634
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__get_Item_Private_Virtual_Final_New_get_Object_String_0;

		// Token: 0x0400121B RID: 4635
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__set_Item_Private_Virtual_Final_New_set_Void_String_Object_0;

		// Token: 0x0400121C RID: 4636
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__Add_Private_Virtual_Final_New_Void_String_Object_0;

		// Token: 0x0400121D RID: 4637
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__ContainsKey_Private_Virtual_Final_New_Boolean_String_0;

		// Token: 0x0400121E RID: 4638
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__Remove_Private_Virtual_Final_New_Boolean_String_0;

		// Token: 0x0400121F RID: 4639
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IDictionary_System_String_System_Object__TryGetValue_Private_Virtual_Final_New_Boolean_String_byref_Object_0;

		// Token: 0x04001220 RID: 4640
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___get_Count_Private_Virtual_Final_New_get_Int32_0;

		// Token: 0x04001221 RID: 4641
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___get_IsReadOnly_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04001222 RID: 4642
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___Add_Private_Virtual_Final_New_Void_KeyValuePair_2_String_Object_0;

		// Token: 0x04001223 RID: 4643
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___Clear_Private_Virtual_Final_New_Void_0;

		// Token: 0x04001224 RID: 4644
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___Contains_Private_Virtual_Final_New_Boolean_KeyValuePair_2_String_Object_0;

		// Token: 0x04001225 RID: 4645
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___CopyTo_Private_Virtual_Final_New_Void_Il2CppReferenceArray_1_KeyValuePair_2_String_Object_Int32_0;

		// Token: 0x04001226 RID: 4646
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_Object___Remove_Private_Virtual_Final_New_Boolean_KeyValuePair_2_String_Object_0;

		// Token: 0x04001227 RID: 4647
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_System_String_System_Object___GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_Object_0;

		// Token: 0x04001228 RID: 4648
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x04001229 RID: 4649
		private static readonly IntPtr NativeMethodInfoPtr_GetExpandoEnumerator_Private_IEnumerator_1_KeyValuePair_2_String_Object_ExpandoData_Int32_0;

		// Token: 0x02000335 RID: 821
		public sealed class KeyCollectionDebugView : Object
		{
			// Token: 0x06001AF6 RID: 6902 RVA: 0x00097581 File Offset: 0x00095781
			// Note: this type is marked as 'beforefieldinit'.
			static KeyCollectionDebugView()
			{
				Il2CppClassPointerStore<ExpandoObject.KeyCollectionDebugView>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, "KeyCollectionDebugView");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpandoObject.KeyCollectionDebugView>.NativeClassPtr);
			}

			// Token: 0x06001AF7 RID: 6903 RVA: 0x00002075 File Offset: 0x00000275
			public KeyCollectionDebugView(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x02000336 RID: 822
		public class KeyCollection : Object
		{
			// Token: 0x06001AF8 RID: 6904 RVA: 0x000975A4 File Offset: 0x000957A4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 873653, RefRangeEnd = 873655, XrefRangeStart = 873646, XrefRangeEnd = 873653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe KeyCollection(ExpandoObject expando)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpandoObject.KeyCollection>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(expando);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.KeyCollection.NativeMethodInfoPtr__ctor_Internal_Void_ExpandoObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001AF9 RID: 6905 RVA: 0x00097608 File Offset: 0x00095808
			[CallerCount(0)]
			public unsafe void CheckVersion()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.KeyCollection.NativeMethodInfoPtr_CheckVersion_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001AFA RID: 6906 RVA: 0x0009764C File Offset: 0x0009584C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873655, XrefRangeEnd = 873658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void Add(string item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.KeyCollection.NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001AFB RID: 6907 RVA: 0x000976A8 File Offset: 0x000958A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873658, XrefRangeEnd = 873661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void Clear()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.KeyCollection.NativeMethodInfoPtr_Clear_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001AFC RID: 6908 RVA: 0x000976EC File Offset: 0x000958EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873661, XrefRangeEnd = 873666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool Contains(string item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.KeyCollection.NativeMethodInfoPtr_Contains_Public_Virtual_Final_New_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001AFD RID: 6909 RVA: 0x00097754 File Offset: 0x00095954
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873666, XrefRangeEnd = 873686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void CopyTo(Il2CppStringArray array, int arrayIndex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arrayIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.KeyCollection.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppStringArray_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170006CB RID: 1739
			// (get) Token: 0x06001AFE RID: 6910 RVA: 0x000977C0 File Offset: 0x000959C0
			public unsafe virtual int Count
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.KeyCollection.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170006CC RID: 1740
			// (get) Token: 0x06001AFF RID: 6911 RVA: 0x00097810 File Offset: 0x00095A10
			public unsafe virtual bool IsReadOnly
			{
				[CallerCount(21)]
				[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.KeyCollection.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001B00 RID: 6912 RVA: 0x00097860 File Offset: 0x00095A60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873686, XrefRangeEnd = 873689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool Remove(string item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.KeyCollection.NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001B01 RID: 6913 RVA: 0x000978C8 File Offset: 0x00095AC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873689, XrefRangeEnd = 873694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IEnumerator<string> GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.KeyCollection.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<string>>(intPtr3) : null;
			}

			// Token: 0x06001B02 RID: 6914 RVA: 0x00097920 File Offset: 0x00095B20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.KeyCollection.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06001B03 RID: 6915 RVA: 0x00097978 File Offset: 0x00095B78
			// Note: this type is marked as 'beforefieldinit'.
			static KeyCollection()
			{
				Il2CppClassPointerStore<ExpandoObject.KeyCollection>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, "KeyCollection");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpandoObject.KeyCollection>.NativeClassPtr);
				ExpandoObject.KeyCollection.NativeFieldInfoPtr__expando = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.KeyCollection>.NativeClassPtr, "_expando");
				ExpandoObject.KeyCollection.NativeFieldInfoPtr__expandoVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.KeyCollection>.NativeClassPtr, "_expandoVersion");
				ExpandoObject.KeyCollection.NativeFieldInfoPtr__expandoCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.KeyCollection>.NativeClassPtr, "_expandoCount");
				ExpandoObject.KeyCollection.NativeFieldInfoPtr__expandoData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.KeyCollection>.NativeClassPtr, "_expandoData");
				ExpandoObject.KeyCollection.NativeMethodInfoPtr__ctor_Internal_Void_ExpandoObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.KeyCollection>.NativeClassPtr, 100666618);
				ExpandoObject.KeyCollection.NativeMethodInfoPtr_CheckVersion_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.KeyCollection>.NativeClassPtr, 100666619);
				ExpandoObject.KeyCollection.NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.KeyCollection>.NativeClassPtr, 100666620);
				ExpandoObject.KeyCollection.NativeMethodInfoPtr_Clear_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.KeyCollection>.NativeClassPtr, 100666621);
				ExpandoObject.KeyCollection.NativeMethodInfoPtr_Contains_Public_Virtual_Final_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.KeyCollection>.NativeClassPtr, 100666622);
				ExpandoObject.KeyCollection.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppStringArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.KeyCollection>.NativeClassPtr, 100666623);
				ExpandoObject.KeyCollection.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.KeyCollection>.NativeClassPtr, 100666624);
				ExpandoObject.KeyCollection.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.KeyCollection>.NativeClassPtr, 100666625);
				ExpandoObject.KeyCollection.NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.KeyCollection>.NativeClassPtr, 100666626);
				ExpandoObject.KeyCollection.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.KeyCollection>.NativeClassPtr, 100666627);
				ExpandoObject.KeyCollection.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.KeyCollection>.NativeClassPtr, 100666628);
			}

			// Token: 0x06001B04 RID: 6916 RVA: 0x00002075 File Offset: 0x00000275
			public KeyCollection(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170006C7 RID: 1735
			// (get) Token: 0x06001B05 RID: 6917 RVA: 0x00097AD0 File Offset: 0x00095CD0
			// (set) Token: 0x06001B06 RID: 6918 RVA: 0x00097B04 File Offset: 0x00095D04
			public unsafe ExpandoObject _expando
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.KeyCollection.NativeFieldInfoPtr__expando);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpandoObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.KeyCollection.NativeFieldInfoPtr__expando), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006C8 RID: 1736
			// (get) Token: 0x06001B07 RID: 6919 RVA: 0x00097B2C File Offset: 0x00095D2C
			// (set) Token: 0x06001B08 RID: 6920 RVA: 0x00097B54 File Offset: 0x00095D54
			public unsafe int _expandoVersion
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.KeyCollection.NativeFieldInfoPtr__expandoVersion);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.KeyCollection.NativeFieldInfoPtr__expandoVersion)) = value;
				}
			}

			// Token: 0x170006C9 RID: 1737
			// (get) Token: 0x06001B09 RID: 6921 RVA: 0x00097B78 File Offset: 0x00095D78
			// (set) Token: 0x06001B0A RID: 6922 RVA: 0x00097BA0 File Offset: 0x00095DA0
			public unsafe int _expandoCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.KeyCollection.NativeFieldInfoPtr__expandoCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.KeyCollection.NativeFieldInfoPtr__expandoCount)) = value;
				}
			}

			// Token: 0x170006CA RID: 1738
			// (get) Token: 0x06001B0B RID: 6923 RVA: 0x00097BC4 File Offset: 0x00095DC4
			// (set) Token: 0x06001B0C RID: 6924 RVA: 0x00097BF8 File Offset: 0x00095DF8
			public unsafe ExpandoObject.ExpandoData _expandoData
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.KeyCollection.NativeFieldInfoPtr__expandoData);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpandoObject.ExpandoData>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.KeyCollection.NativeFieldInfoPtr__expandoData), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400122A RID: 4650
			private static readonly IntPtr NativeFieldInfoPtr__expando;

			// Token: 0x0400122B RID: 4651
			private static readonly IntPtr NativeFieldInfoPtr__expandoVersion;

			// Token: 0x0400122C RID: 4652
			private static readonly IntPtr NativeFieldInfoPtr__expandoCount;

			// Token: 0x0400122D RID: 4653
			private static readonly IntPtr NativeFieldInfoPtr__expandoData;

			// Token: 0x0400122E RID: 4654
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ExpandoObject_0;

			// Token: 0x0400122F RID: 4655
			private static readonly IntPtr NativeMethodInfoPtr_CheckVersion_Private_Void_0;

			// Token: 0x04001230 RID: 4656
			private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_String_0;

			// Token: 0x04001231 RID: 4657
			private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Virtual_Final_New_Void_0;

			// Token: 0x04001232 RID: 4658
			private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Virtual_Final_New_Boolean_String_0;

			// Token: 0x04001233 RID: 4659
			private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppStringArray_Int32_0;

			// Token: 0x04001234 RID: 4660
			private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0;

			// Token: 0x04001235 RID: 4661
			private static readonly IntPtr NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_Final_New_get_Boolean_0;

			// Token: 0x04001236 RID: 4662
			private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_String_0;

			// Token: 0x04001237 RID: 4663
			private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_String_0;

			// Token: 0x04001238 RID: 4664
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

			// Token: 0x02000337 RID: 823
			[ObfuscatedName("System.Dynamic.ExpandoObject/KeyCollection/<GetEnumerator>d__15")]
			public sealed class _GetEnumerator_d__15 : Object
			{
				// Token: 0x06001B0D RID: 6925 RVA: 0x00097C20 File Offset: 0x00095E20
				[CallerCount(337)]
				[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe _GetEnumerator_d__15(int param_1)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpandoObject.KeyCollection._GetEnumerator_d__15>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref param_1;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06001B0E RID: 6926 RVA: 0x00097C80 File Offset: 0x00095E80
				[CallerCount(14744)]
				[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void System_IDisposable_Dispose()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06001B0F RID: 6927 RVA: 0x00097CC4 File Offset: 0x00095EC4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873634, XrefRangeEnd = 873640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe bool MoveNext()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x170006D2 RID: 1746
				// (get) Token: 0x06001B10 RID: 6928 RVA: 0x00097D14 File Offset: 0x00095F14
				public unsafe string System.Collections.Generic.IEnumerator<System.String>.Current
				{
					[CallerCount(11)]
					[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_String__get_Current_Private_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return IL2CPP.Il2CppStringToManaged(intPtr);
					}
				}

				// Token: 0x06001B11 RID: 6929 RVA: 0x00097D60 File Offset: 0x00095F60
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873640, XrefRangeEnd = 873646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void System_Collections_IEnumerator_Reset()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x170006D3 RID: 1747
				// (get) Token: 0x06001B12 RID: 6930 RVA: 0x00097DA4 File Offset: 0x00095FA4
				public unsafe Object System.Collections.IEnumerator.Current
				{
					[CallerCount(11)]
					[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}

				// Token: 0x06001B13 RID: 6931 RVA: 0x00097DFC File Offset: 0x00095FFC
				// Note: this type is marked as 'beforefieldinit'.
				static _GetEnumerator_d__15()
				{
					Il2CppClassPointerStore<ExpandoObject.KeyCollection._GetEnumerator_d__15>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpandoObject.KeyCollection>.NativeClassPtr, "<GetEnumerator>d__15");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpandoObject.KeyCollection._GetEnumerator_d__15>.NativeClassPtr);
					ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.KeyCollection._GetEnumerator_d__15>.NativeClassPtr, "<>1__state");
					ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.KeyCollection._GetEnumerator_d__15>.NativeClassPtr, "<>2__current");
					ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeFieldInfoPtr_field_Public_KeyCollection_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.KeyCollection._GetEnumerator_d__15>.NativeClassPtr, "<>4__this");
					ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeFieldInfoPtr__i_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.KeyCollection._GetEnumerator_d__15>.NativeClassPtr, "<i>5__2");
					ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeFieldInfoPtr__n_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.KeyCollection._GetEnumerator_d__15>.NativeClassPtr, "<n>5__3");
					ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.KeyCollection._GetEnumerator_d__15>.NativeClassPtr, 100666629);
					ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.KeyCollection._GetEnumerator_d__15>.NativeClassPtr, 100666630);
					ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.KeyCollection._GetEnumerator_d__15>.NativeClassPtr, 100666631);
					ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_String__get_Current_Private_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.KeyCollection._GetEnumerator_d__15>.NativeClassPtr, 100666632);
					ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.KeyCollection._GetEnumerator_d__15>.NativeClassPtr, 100666633);
					ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.KeyCollection._GetEnumerator_d__15>.NativeClassPtr, 100666634);
				}

				// Token: 0x06001B14 RID: 6932 RVA: 0x00002075 File Offset: 0x00000275
				public _GetEnumerator_d__15(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170006CD RID: 1741
				// (get) Token: 0x06001B15 RID: 6933 RVA: 0x00097F04 File Offset: 0x00096104
				// (set) Token: 0x06001B16 RID: 6934 RVA: 0x00097F2C File Offset: 0x0009612C
				public unsafe int field_Private_Int32_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeFieldInfoPtr_field_Private_Int32_0);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
					}
				}

				// Token: 0x170006CE RID: 1742
				// (get) Token: 0x06001B17 RID: 6935 RVA: 0x00097F50 File Offset: 0x00096150
				// (set) Token: 0x06001B18 RID: 6936 RVA: 0x00097F79 File Offset: 0x00096179
				public unsafe string field_Private_String_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeFieldInfoPtr_field_Private_String_0);
						return IL2CPP.Il2CppStringToManaged(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x170006CF RID: 1743
				// (get) Token: 0x06001B19 RID: 6937 RVA: 0x00097FA0 File Offset: 0x000961A0
				// (set) Token: 0x06001B1A RID: 6938 RVA: 0x00097FD4 File Offset: 0x000961D4
				public unsafe ExpandoObject.KeyCollection field_Public_KeyCollection_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeFieldInfoPtr_field_Public_KeyCollection_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpandoObject.KeyCollection>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeFieldInfoPtr_field_Public_KeyCollection_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170006D0 RID: 1744
				// (get) Token: 0x06001B1B RID: 6939 RVA: 0x00097FFC File Offset: 0x000961FC
				// (set) Token: 0x06001B1C RID: 6940 RVA: 0x00098024 File Offset: 0x00096224
				public unsafe int _i_5__2
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeFieldInfoPtr__i_5__2);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeFieldInfoPtr__i_5__2)) = value;
					}
				}

				// Token: 0x170006D1 RID: 1745
				// (get) Token: 0x06001B1D RID: 6941 RVA: 0x00098048 File Offset: 0x00096248
				// (set) Token: 0x06001B1E RID: 6942 RVA: 0x00098070 File Offset: 0x00096270
				public unsafe int _n_5__3
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeFieldInfoPtr__n_5__3);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.KeyCollection._GetEnumerator_d__15.NativeFieldInfoPtr__n_5__3)) = value;
					}
				}

				// Token: 0x04001239 RID: 4665
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

				// Token: 0x0400123A RID: 4666
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

				// Token: 0x0400123B RID: 4667
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_KeyCollection_0;

				// Token: 0x0400123C RID: 4668
				private static readonly IntPtr NativeFieldInfoPtr__i_5__2;

				// Token: 0x0400123D RID: 4669
				private static readonly IntPtr NativeFieldInfoPtr__n_5__3;

				// Token: 0x0400123E RID: 4670
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

				// Token: 0x0400123F RID: 4671
				private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

				// Token: 0x04001240 RID: 4672
				private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

				// Token: 0x04001241 RID: 4673
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_String__get_Current_Private_Virtual_Final_New_get_String_0;

				// Token: 0x04001242 RID: 4674
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

				// Token: 0x04001243 RID: 4675
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
			}
		}

		// Token: 0x02000338 RID: 824
		public sealed class ValueCollectionDebugView : Object
		{
			// Token: 0x06001B1F RID: 6943 RVA: 0x00098091 File Offset: 0x00096291
			// Note: this type is marked as 'beforefieldinit'.
			static ValueCollectionDebugView()
			{
				Il2CppClassPointerStore<ExpandoObject.ValueCollectionDebugView>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, "ValueCollectionDebugView");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpandoObject.ValueCollectionDebugView>.NativeClassPtr);
			}

			// Token: 0x06001B20 RID: 6944 RVA: 0x00002075 File Offset: 0x00000275
			public ValueCollectionDebugView(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x02000339 RID: 825
		public class ValueCollection : Object
		{
			// Token: 0x06001B21 RID: 6945 RVA: 0x000980B4 File Offset: 0x000962B4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 873653, RefRangeEnd = 873655, XrefRangeStart = 873653, XrefRangeEnd = 873655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValueCollection(ExpandoObject expando)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpandoObject.ValueCollection>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(expando);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ValueCollection.NativeMethodInfoPtr__ctor_Internal_Void_ExpandoObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001B22 RID: 6946 RVA: 0x00098118 File Offset: 0x00096318
			[CallerCount(0)]
			public unsafe void CheckVersion()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ValueCollection.NativeMethodInfoPtr_CheckVersion_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001B23 RID: 6947 RVA: 0x0009815C File Offset: 0x0009635C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873707, XrefRangeEnd = 873710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void Add(Object item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ValueCollection.NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001B24 RID: 6948 RVA: 0x000981B8 File Offset: 0x000963B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873710, XrefRangeEnd = 873713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void Clear()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ValueCollection.NativeMethodInfoPtr_Clear_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001B25 RID: 6949 RVA: 0x000981FC File Offset: 0x000963FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873713, XrefRangeEnd = 873721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool Contains(Object item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ValueCollection.NativeMethodInfoPtr_Contains_Public_Virtual_Final_New_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001B26 RID: 6950 RVA: 0x00098264 File Offset: 0x00096464
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873721, XrefRangeEnd = 873741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void CopyTo(Il2CppReferenceArray<Object> array, int arrayIndex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arrayIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ValueCollection.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppReferenceArray_1_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170006D8 RID: 1752
			// (get) Token: 0x06001B27 RID: 6951 RVA: 0x000982D0 File Offset: 0x000964D0
			public unsafe virtual int Count
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ValueCollection.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170006D9 RID: 1753
			// (get) Token: 0x06001B28 RID: 6952 RVA: 0x00098320 File Offset: 0x00096520
			public unsafe virtual bool IsReadOnly
			{
				[CallerCount(21)]
				[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ValueCollection.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001B29 RID: 6953 RVA: 0x00098370 File Offset: 0x00096570
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873741, XrefRangeEnd = 873744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool Remove(Object item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ValueCollection.NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001B2A RID: 6954 RVA: 0x000983D8 File Offset: 0x000965D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873744, XrefRangeEnd = 873749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IEnumerator<Object> GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ValueCollection.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<Object>>(intPtr3) : null;
			}

			// Token: 0x06001B2B RID: 6955 RVA: 0x00098430 File Offset: 0x00096630
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ValueCollection.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06001B2C RID: 6956 RVA: 0x00098488 File Offset: 0x00096688
			// Note: this type is marked as 'beforefieldinit'.
			static ValueCollection()
			{
				Il2CppClassPointerStore<ExpandoObject.ValueCollection>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, "ValueCollection");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpandoObject.ValueCollection>.NativeClassPtr);
				ExpandoObject.ValueCollection.NativeFieldInfoPtr__expando = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.ValueCollection>.NativeClassPtr, "_expando");
				ExpandoObject.ValueCollection.NativeFieldInfoPtr__expandoVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.ValueCollection>.NativeClassPtr, "_expandoVersion");
				ExpandoObject.ValueCollection.NativeFieldInfoPtr__expandoCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.ValueCollection>.NativeClassPtr, "_expandoCount");
				ExpandoObject.ValueCollection.NativeFieldInfoPtr__expandoData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.ValueCollection>.NativeClassPtr, "_expandoData");
				ExpandoObject.ValueCollection.NativeMethodInfoPtr__ctor_Internal_Void_ExpandoObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ValueCollection>.NativeClassPtr, 100666635);
				ExpandoObject.ValueCollection.NativeMethodInfoPtr_CheckVersion_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ValueCollection>.NativeClassPtr, 100666636);
				ExpandoObject.ValueCollection.NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ValueCollection>.NativeClassPtr, 100666637);
				ExpandoObject.ValueCollection.NativeMethodInfoPtr_Clear_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ValueCollection>.NativeClassPtr, 100666638);
				ExpandoObject.ValueCollection.NativeMethodInfoPtr_Contains_Public_Virtual_Final_New_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ValueCollection>.NativeClassPtr, 100666639);
				ExpandoObject.ValueCollection.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppReferenceArray_1_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ValueCollection>.NativeClassPtr, 100666640);
				ExpandoObject.ValueCollection.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ValueCollection>.NativeClassPtr, 100666641);
				ExpandoObject.ValueCollection.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ValueCollection>.NativeClassPtr, 100666642);
				ExpandoObject.ValueCollection.NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ValueCollection>.NativeClassPtr, 100666643);
				ExpandoObject.ValueCollection.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ValueCollection>.NativeClassPtr, 100666644);
				ExpandoObject.ValueCollection.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ValueCollection>.NativeClassPtr, 100666645);
			}

			// Token: 0x06001B2D RID: 6957 RVA: 0x00002075 File Offset: 0x00000275
			public ValueCollection(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170006D4 RID: 1748
			// (get) Token: 0x06001B2E RID: 6958 RVA: 0x000985E0 File Offset: 0x000967E0
			// (set) Token: 0x06001B2F RID: 6959 RVA: 0x00098614 File Offset: 0x00096814
			public unsafe ExpandoObject _expando
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ValueCollection.NativeFieldInfoPtr__expando);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpandoObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ValueCollection.NativeFieldInfoPtr__expando), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006D5 RID: 1749
			// (get) Token: 0x06001B30 RID: 6960 RVA: 0x0009863C File Offset: 0x0009683C
			// (set) Token: 0x06001B31 RID: 6961 RVA: 0x00098664 File Offset: 0x00096864
			public unsafe int _expandoVersion
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ValueCollection.NativeFieldInfoPtr__expandoVersion);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ValueCollection.NativeFieldInfoPtr__expandoVersion)) = value;
				}
			}

			// Token: 0x170006D6 RID: 1750
			// (get) Token: 0x06001B32 RID: 6962 RVA: 0x00098688 File Offset: 0x00096888
			// (set) Token: 0x06001B33 RID: 6963 RVA: 0x000986B0 File Offset: 0x000968B0
			public unsafe int _expandoCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ValueCollection.NativeFieldInfoPtr__expandoCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ValueCollection.NativeFieldInfoPtr__expandoCount)) = value;
				}
			}

			// Token: 0x170006D7 RID: 1751
			// (get) Token: 0x06001B34 RID: 6964 RVA: 0x000986D4 File Offset: 0x000968D4
			// (set) Token: 0x06001B35 RID: 6965 RVA: 0x00098708 File Offset: 0x00096908
			public unsafe ExpandoObject.ExpandoData _expandoData
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ValueCollection.NativeFieldInfoPtr__expandoData);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpandoObject.ExpandoData>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ValueCollection.NativeFieldInfoPtr__expandoData), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001244 RID: 4676
			private static readonly IntPtr NativeFieldInfoPtr__expando;

			// Token: 0x04001245 RID: 4677
			private static readonly IntPtr NativeFieldInfoPtr__expandoVersion;

			// Token: 0x04001246 RID: 4678
			private static readonly IntPtr NativeFieldInfoPtr__expandoCount;

			// Token: 0x04001247 RID: 4679
			private static readonly IntPtr NativeFieldInfoPtr__expandoData;

			// Token: 0x04001248 RID: 4680
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ExpandoObject_0;

			// Token: 0x04001249 RID: 4681
			private static readonly IntPtr NativeMethodInfoPtr_CheckVersion_Private_Void_0;

			// Token: 0x0400124A RID: 4682
			private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_Object_0;

			// Token: 0x0400124B RID: 4683
			private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Virtual_Final_New_Void_0;

			// Token: 0x0400124C RID: 4684
			private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Virtual_Final_New_Boolean_Object_0;

			// Token: 0x0400124D RID: 4685
			private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppReferenceArray_1_Object_Int32_0;

			// Token: 0x0400124E RID: 4686
			private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0;

			// Token: 0x0400124F RID: 4687
			private static readonly IntPtr NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_Final_New_get_Boolean_0;

			// Token: 0x04001250 RID: 4688
			private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_Object_0;

			// Token: 0x04001251 RID: 4689
			private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_Object_0;

			// Token: 0x04001252 RID: 4690
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

			// Token: 0x0200033A RID: 826
			[ObfuscatedName("System.Dynamic.ExpandoObject/ValueCollection/<GetEnumerator>d__15")]
			public sealed class _GetEnumerator_d__15 : Object
			{
				// Token: 0x06001B36 RID: 6966 RVA: 0x00098730 File Offset: 0x00096930
				[CallerCount(337)]
				[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe _GetEnumerator_d__15(int param_1)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpandoObject.ValueCollection._GetEnumerator_d__15>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref param_1;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06001B37 RID: 6967 RVA: 0x00098790 File Offset: 0x00096990
				[CallerCount(14744)]
				[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void System_IDisposable_Dispose()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06001B38 RID: 6968 RVA: 0x000987D4 File Offset: 0x000969D4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873694, XrefRangeEnd = 873701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe bool MoveNext()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x170006DF RID: 1759
				// (get) Token: 0x06001B39 RID: 6969 RVA: 0x00098824 File Offset: 0x00096A24
				public unsafe Object System.Collections.Generic.IEnumerator<System.Object>.Current
				{
					[CallerCount(11)]
					[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}

				// Token: 0x06001B3A RID: 6970 RVA: 0x0009887C File Offset: 0x00096A7C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873701, XrefRangeEnd = 873707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void System_Collections_IEnumerator_Reset()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x170006E0 RID: 1760
				// (get) Token: 0x06001B3B RID: 6971 RVA: 0x000988C0 File Offset: 0x00096AC0
				public unsafe Object System.Collections.IEnumerator.Current
				{
					[CallerCount(11)]
					[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}

				// Token: 0x06001B3C RID: 6972 RVA: 0x00098918 File Offset: 0x00096B18
				// Note: this type is marked as 'beforefieldinit'.
				static _GetEnumerator_d__15()
				{
					Il2CppClassPointerStore<ExpandoObject.ValueCollection._GetEnumerator_d__15>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpandoObject.ValueCollection>.NativeClassPtr, "<GetEnumerator>d__15");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpandoObject.ValueCollection._GetEnumerator_d__15>.NativeClassPtr);
					ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.ValueCollection._GetEnumerator_d__15>.NativeClassPtr, "<>1__state");
					ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.ValueCollection._GetEnumerator_d__15>.NativeClassPtr, "<>2__current");
					ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeFieldInfoPtr_field_Public_ValueCollection_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.ValueCollection._GetEnumerator_d__15>.NativeClassPtr, "<>4__this");
					ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeFieldInfoPtr__data_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.ValueCollection._GetEnumerator_d__15>.NativeClassPtr, "<data>5__2");
					ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeFieldInfoPtr__i_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.ValueCollection._GetEnumerator_d__15>.NativeClassPtr, "<i>5__3");
					ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ValueCollection._GetEnumerator_d__15>.NativeClassPtr, 100666646);
					ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ValueCollection._GetEnumerator_d__15>.NativeClassPtr, 100666647);
					ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ValueCollection._GetEnumerator_d__15>.NativeClassPtr, 100666648);
					ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ValueCollection._GetEnumerator_d__15>.NativeClassPtr, 100666649);
					ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ValueCollection._GetEnumerator_d__15>.NativeClassPtr, 100666650);
					ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ValueCollection._GetEnumerator_d__15>.NativeClassPtr, 100666651);
				}

				// Token: 0x06001B3D RID: 6973 RVA: 0x00002075 File Offset: 0x00000275
				public _GetEnumerator_d__15(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170006DA RID: 1754
				// (get) Token: 0x06001B3E RID: 6974 RVA: 0x00098A20 File Offset: 0x00096C20
				// (set) Token: 0x06001B3F RID: 6975 RVA: 0x00098A48 File Offset: 0x00096C48
				public unsafe int field_Private_Int32_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeFieldInfoPtr_field_Private_Int32_0);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
					}
				}

				// Token: 0x170006DB RID: 1755
				// (get) Token: 0x06001B40 RID: 6976 RVA: 0x00098A6C File Offset: 0x00096C6C
				// (set) Token: 0x06001B41 RID: 6977 RVA: 0x00098AA0 File Offset: 0x00096CA0
				public unsafe Object field_Private_Object_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeFieldInfoPtr_field_Private_Object_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170006DC RID: 1756
				// (get) Token: 0x06001B42 RID: 6978 RVA: 0x00098AC8 File Offset: 0x00096CC8
				// (set) Token: 0x06001B43 RID: 6979 RVA: 0x00098AFC File Offset: 0x00096CFC
				public unsafe ExpandoObject.ValueCollection field_Public_ValueCollection_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeFieldInfoPtr_field_Public_ValueCollection_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpandoObject.ValueCollection>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeFieldInfoPtr_field_Public_ValueCollection_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170006DD RID: 1757
				// (get) Token: 0x06001B44 RID: 6980 RVA: 0x00098B24 File Offset: 0x00096D24
				// (set) Token: 0x06001B45 RID: 6981 RVA: 0x00098B58 File Offset: 0x00096D58
				public unsafe ExpandoObject.ExpandoData _data_5__2
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeFieldInfoPtr__data_5__2);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpandoObject.ExpandoData>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeFieldInfoPtr__data_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170006DE RID: 1758
				// (get) Token: 0x06001B46 RID: 6982 RVA: 0x00098B80 File Offset: 0x00096D80
				// (set) Token: 0x06001B47 RID: 6983 RVA: 0x00098BA8 File Offset: 0x00096DA8
				public unsafe int _i_5__3
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeFieldInfoPtr__i_5__3);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ValueCollection._GetEnumerator_d__15.NativeFieldInfoPtr__i_5__3)) = value;
					}
				}

				// Token: 0x04001253 RID: 4691
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

				// Token: 0x04001254 RID: 4692
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

				// Token: 0x04001255 RID: 4693
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ValueCollection_0;

				// Token: 0x04001256 RID: 4694
				private static readonly IntPtr NativeFieldInfoPtr__data_5__2;

				// Token: 0x04001257 RID: 4695
				private static readonly IntPtr NativeFieldInfoPtr__i_5__3;

				// Token: 0x04001258 RID: 4696
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

				// Token: 0x04001259 RID: 4697
				private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

				// Token: 0x0400125A RID: 4698
				private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

				// Token: 0x0400125B RID: 4699
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

				// Token: 0x0400125C RID: 4700
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

				// Token: 0x0400125D RID: 4701
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
			}
		}

		// Token: 0x0200033B RID: 827
		public class MetaExpando : DynamicMetaObject
		{
			// Token: 0x06001B48 RID: 6984 RVA: 0x00098BCC File Offset: 0x00096DCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873768, XrefRangeEnd = 873776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MetaExpando(Expression expression, ExpandoObject value)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpandoObject.MetaExpando>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.MetaExpando.NativeMethodInfoPtr__ctor_Public_Void_Expression_ExpandoObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001B49 RID: 6985 RVA: 0x00098C48 File Offset: 0x00096E48
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 873893, RefRangeEnd = 873895, XrefRangeStart = 873776, XrefRangeEnd = 873893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DynamicMetaObject BindGetOrInvokeMember(DynamicMetaObjectBinder binder, string name, bool ignoreCase, DynamicMetaObject fallback, Func<DynamicMetaObject, DynamicMetaObject> fallbackInvoke)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fallback);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fallbackInvoke);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.MetaExpando.NativeMethodInfoPtr_BindGetOrInvokeMember_Private_DynamicMetaObject_DynamicMetaObjectBinder_String_Boolean_DynamicMetaObject_Func_2_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
			}

			// Token: 0x06001B4A RID: 6986 RVA: 0x00098D10 File Offset: 0x00096F10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873895, XrefRangeEnd = 873898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override DynamicMetaObject BindGetMember(GetMemberBinder binder)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpandoObject.MetaExpando.NativeMethodInfoPtr_BindGetMember_Public_Virtual_DynamicMetaObject_GetMemberBinder_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
				}
			}

			// Token: 0x06001B4B RID: 6987 RVA: 0x00098D88 File Offset: 0x00096F88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873898, XrefRangeEnd = 873913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override DynamicMetaObject BindInvokeMember(InvokeMemberBinder binder, Il2CppReferenceArray<DynamicMetaObject> args)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpandoObject.MetaExpando.NativeMethodInfoPtr_BindInvokeMember_Public_Virtual_DynamicMetaObject_InvokeMemberBinder_Il2CppReferenceArray_1_DynamicMetaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
			}

			// Token: 0x06001B4C RID: 6988 RVA: 0x00098E18 File Offset: 0x00097018
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873913, XrefRangeEnd = 873980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override DynamicMetaObject BindSetMember(SetMemberBinder binder, DynamicMetaObject value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpandoObject.MetaExpando.NativeMethodInfoPtr_BindSetMember_Public_Virtual_DynamicMetaObject_SetMemberBinder_DynamicMetaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
			}

			// Token: 0x06001B4D RID: 6989 RVA: 0x00098EA8 File Offset: 0x000970A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873980, XrefRangeEnd = 874027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override DynamicMetaObject BindDeleteMember(DeleteMemberBinder binder)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpandoObject.MetaExpando.NativeMethodInfoPtr_BindDeleteMember_Public_Virtual_DynamicMetaObject_DeleteMemberBinder_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
				}
			}

			// Token: 0x06001B4E RID: 6990 RVA: 0x00098F20 File Offset: 0x00097120
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874027, XrefRangeEnd = 874033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override IEnumerable<string> GetDynamicMemberNames()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpandoObject.MetaExpando.NativeMethodInfoPtr_GetDynamicMemberNames_Public_Virtual_IEnumerable_1_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr3) : null;
			}

			// Token: 0x06001B4F RID: 6991 RVA: 0x00098F84 File Offset: 0x00097184
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 874076, RefRangeEnd = 874079, XrefRangeStart = 874033, XrefRangeEnd = 874076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DynamicMetaObject AddDynamicTestAndDefer(DynamicMetaObjectBinder binder, ExpandoClass klass, ExpandoClass originalClass, DynamicMetaObject succeeds)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(klass);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(originalClass);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(succeeds);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.MetaExpando.NativeMethodInfoPtr_AddDynamicTestAndDefer_Private_DynamicMetaObject_DynamicMetaObjectBinder_ExpandoClass_ExpandoClass_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
			}

			// Token: 0x06001B50 RID: 6992 RVA: 0x0009903C File Offset: 0x0009723C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874079, XrefRangeEnd = 874088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExpandoClass GetClassEnsureIndex(string name, bool caseInsensitive, ExpandoObject obj, out ExpandoClass klass, out int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref caseInsensitive;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &index;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.MetaExpando.NativeMethodInfoPtr_GetClassEnsureIndex_Private_ExpandoClass_String_Boolean_ExpandoObject_byref_ExpandoClass_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				klass = ((intPtr4 == 0) ? null : new ExpandoClass(intPtr4));
				IntPtr intPtr5 = intPtr2;
				return (intPtr5 != 0) ? Il2CppObjectPool.Get<ExpandoClass>(intPtr5) : null;
			}

			// Token: 0x06001B51 RID: 6993 RVA: 0x00099118 File Offset: 0x00097318
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 874102, RefRangeEnd = 874107, XrefRangeStart = 874088, XrefRangeEnd = 874102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Expression GetLimitedSelf()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.MetaExpando.NativeMethodInfoPtr_GetLimitedSelf_Private_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}

			// Token: 0x06001B52 RID: 6994 RVA: 0x00099170 File Offset: 0x00097370
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874107, XrefRangeEnd = 874111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BindingRestrictions GetRestrictions()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.MetaExpando.NativeMethodInfoPtr_GetRestrictions_Private_BindingRestrictions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BindingRestrictions>(intPtr3) : null;
			}

			// Token: 0x170006E1 RID: 1761
			// (get) Token: 0x06001B53 RID: 6995 RVA: 0x000991C8 File Offset: 0x000973C8
			public new unsafe ExpandoObject Value
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874111, XrefRangeEnd = 874114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.MetaExpando.NativeMethodInfoPtr_get_Value_Public_get_ExpandoObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExpandoObject>(intPtr3) : null;
				}
			}

			// Token: 0x06001B54 RID: 6996 RVA: 0x00099220 File Offset: 0x00097420
			// Note: this type is marked as 'beforefieldinit'.
			static MetaExpando()
			{
				Il2CppClassPointerStore<ExpandoObject.MetaExpando>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, "MetaExpando");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpandoObject.MetaExpando>.NativeClassPtr);
				ExpandoObject.MetaExpando.NativeMethodInfoPtr__ctor_Public_Void_Expression_ExpandoObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando>.NativeClassPtr, 100666652);
				ExpandoObject.MetaExpando.NativeMethodInfoPtr_BindGetOrInvokeMember_Private_DynamicMetaObject_DynamicMetaObjectBinder_String_Boolean_DynamicMetaObject_Func_2_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando>.NativeClassPtr, 100666653);
				ExpandoObject.MetaExpando.NativeMethodInfoPtr_BindGetMember_Public_Virtual_DynamicMetaObject_GetMemberBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando>.NativeClassPtr, 100666654);
				ExpandoObject.MetaExpando.NativeMethodInfoPtr_BindInvokeMember_Public_Virtual_DynamicMetaObject_InvokeMemberBinder_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando>.NativeClassPtr, 100666655);
				ExpandoObject.MetaExpando.NativeMethodInfoPtr_BindSetMember_Public_Virtual_DynamicMetaObject_SetMemberBinder_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando>.NativeClassPtr, 100666656);
				ExpandoObject.MetaExpando.NativeMethodInfoPtr_BindDeleteMember_Public_Virtual_DynamicMetaObject_DeleteMemberBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando>.NativeClassPtr, 100666657);
				ExpandoObject.MetaExpando.NativeMethodInfoPtr_GetDynamicMemberNames_Public_Virtual_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando>.NativeClassPtr, 100666658);
				ExpandoObject.MetaExpando.NativeMethodInfoPtr_AddDynamicTestAndDefer_Private_DynamicMetaObject_DynamicMetaObjectBinder_ExpandoClass_ExpandoClass_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando>.NativeClassPtr, 100666659);
				ExpandoObject.MetaExpando.NativeMethodInfoPtr_GetClassEnsureIndex_Private_ExpandoClass_String_Boolean_ExpandoObject_byref_ExpandoClass_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando>.NativeClassPtr, 100666660);
				ExpandoObject.MetaExpando.NativeMethodInfoPtr_GetLimitedSelf_Private_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando>.NativeClassPtr, 100666661);
				ExpandoObject.MetaExpando.NativeMethodInfoPtr_GetRestrictions_Private_BindingRestrictions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando>.NativeClassPtr, 100666662);
				ExpandoObject.MetaExpando.NativeMethodInfoPtr_get_Value_Public_get_ExpandoObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando>.NativeClassPtr, 100666663);
			}

			// Token: 0x06001B55 RID: 6997 RVA: 0x0009933B File Offset: 0x0009753B
			public MetaExpando(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400125E RID: 4702
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Expression_ExpandoObject_0;

			// Token: 0x0400125F RID: 4703
			private static readonly IntPtr NativeMethodInfoPtr_BindGetOrInvokeMember_Private_DynamicMetaObject_DynamicMetaObjectBinder_String_Boolean_DynamicMetaObject_Func_2_DynamicMetaObject_DynamicMetaObject_0;

			// Token: 0x04001260 RID: 4704
			private static readonly IntPtr NativeMethodInfoPtr_BindGetMember_Public_Virtual_DynamicMetaObject_GetMemberBinder_0;

			// Token: 0x04001261 RID: 4705
			private static readonly IntPtr NativeMethodInfoPtr_BindInvokeMember_Public_Virtual_DynamicMetaObject_InvokeMemberBinder_Il2CppReferenceArray_1_DynamicMetaObject_0;

			// Token: 0x04001262 RID: 4706
			private static readonly IntPtr NativeMethodInfoPtr_BindSetMember_Public_Virtual_DynamicMetaObject_SetMemberBinder_DynamicMetaObject_0;

			// Token: 0x04001263 RID: 4707
			private static readonly IntPtr NativeMethodInfoPtr_BindDeleteMember_Public_Virtual_DynamicMetaObject_DeleteMemberBinder_0;

			// Token: 0x04001264 RID: 4708
			private static readonly IntPtr NativeMethodInfoPtr_GetDynamicMemberNames_Public_Virtual_IEnumerable_1_String_0;

			// Token: 0x04001265 RID: 4709
			private static readonly IntPtr NativeMethodInfoPtr_AddDynamicTestAndDefer_Private_DynamicMetaObject_DynamicMetaObjectBinder_ExpandoClass_ExpandoClass_DynamicMetaObject_0;

			// Token: 0x04001266 RID: 4710
			private static readonly IntPtr NativeMethodInfoPtr_GetClassEnsureIndex_Private_ExpandoClass_String_Boolean_ExpandoObject_byref_ExpandoClass_byref_Int32_0;

			// Token: 0x04001267 RID: 4711
			private static readonly IntPtr NativeMethodInfoPtr_GetLimitedSelf_Private_Expression_0;

			// Token: 0x04001268 RID: 4712
			private static readonly IntPtr NativeMethodInfoPtr_GetRestrictions_Private_BindingRestrictions_0;

			// Token: 0x04001269 RID: 4713
			private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_ExpandoObject_0;

			// Token: 0x0200033C RID: 828
			[ObfuscatedName("System.Dynamic.ExpandoObject/MetaExpando/<>c__DisplayClass3_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedInbiDyarUnique : Object
			{
				// Token: 0x06001B56 RID: 6998 RVA: 0x00099344 File Offset: 0x00097544
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedInbiDyarUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpandoObject.MetaExpando.ObjectCompilerGeneratedNPrivateSealedInbiDyarUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.MetaExpando.ObjectCompilerGeneratedNPrivateSealedInbiDyarUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06001B57 RID: 6999 RVA: 0x00099390 File Offset: 0x00097590
				[CallerCount(0)]
				public unsafe DynamicMetaObject _BindInvokeMember_b__0(DynamicMetaObject value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.MetaExpando.ObjectCompilerGeneratedNPrivateSealedInbiDyarUnique.NativeMethodInfoPtr__BindInvokeMember_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
					}
				}

				// Token: 0x06001B58 RID: 7000 RVA: 0x00099400 File Offset: 0x00097600
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedInbiDyarUnique()
				{
					Il2CppClassPointerStore<ExpandoObject.MetaExpando.ObjectCompilerGeneratedNPrivateSealedInbiDyarUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpandoObject.MetaExpando>.NativeClassPtr, "<>c__DisplayClass3_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpandoObject.MetaExpando.ObjectCompilerGeneratedNPrivateSealedInbiDyarUnique>.NativeClassPtr);
					ExpandoObject.MetaExpando.ObjectCompilerGeneratedNPrivateSealedInbiDyarUnique.NativeFieldInfoPtr_binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.MetaExpando.ObjectCompilerGeneratedNPrivateSealedInbiDyarUnique>.NativeClassPtr, "binder");
					ExpandoObject.MetaExpando.ObjectCompilerGeneratedNPrivateSealedInbiDyarUnique.NativeFieldInfoPtr_args = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.MetaExpando.ObjectCompilerGeneratedNPrivateSealedInbiDyarUnique>.NativeClassPtr, "args");
					ExpandoObject.MetaExpando.ObjectCompilerGeneratedNPrivateSealedInbiDyarUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando.ObjectCompilerGeneratedNPrivateSealedInbiDyarUnique>.NativeClassPtr, 100666664);
					ExpandoObject.MetaExpando.ObjectCompilerGeneratedNPrivateSealedInbiDyarUnique.NativeMethodInfoPtr__BindInvokeMember_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando.ObjectCompilerGeneratedNPrivateSealedInbiDyarUnique>.NativeClassPtr, 100666665);
				}

				// Token: 0x06001B59 RID: 7001 RVA: 0x00002075 File Offset: 0x00000275
				public ObjectCompilerGeneratedNPrivateSealedInbiDyarUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170006E2 RID: 1762
				// (get) Token: 0x06001B5A RID: 7002 RVA: 0x0009947C File Offset: 0x0009767C
				// (set) Token: 0x06001B5B RID: 7003 RVA: 0x000994B0 File Offset: 0x000976B0
				public unsafe InvokeMemberBinder binder
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.MetaExpando.ObjectCompilerGeneratedNPrivateSealedInbiDyarUnique.NativeFieldInfoPtr_binder);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<InvokeMemberBinder>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.MetaExpando.ObjectCompilerGeneratedNPrivateSealedInbiDyarUnique.NativeFieldInfoPtr_binder), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170006E3 RID: 1763
				// (get) Token: 0x06001B5C RID: 7004 RVA: 0x000994D8 File Offset: 0x000976D8
				// (set) Token: 0x06001B5D RID: 7005 RVA: 0x0009950C File Offset: 0x0009770C
				public unsafe Il2CppReferenceArray<DynamicMetaObject> args
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.MetaExpando.ObjectCompilerGeneratedNPrivateSealedInbiDyarUnique.NativeFieldInfoPtr_args);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DynamicMetaObject>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.MetaExpando.ObjectCompilerGeneratedNPrivateSealedInbiDyarUnique.NativeFieldInfoPtr_args), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400126A RID: 4714
				private static readonly IntPtr NativeFieldInfoPtr_binder;

				// Token: 0x0400126B RID: 4715
				private static readonly IntPtr NativeFieldInfoPtr_args;

				// Token: 0x0400126C RID: 4716
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x0400126D RID: 4717
				private static readonly IntPtr NativeMethodInfoPtr__BindInvokeMember_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0;
			}

			// Token: 0x0200033D RID: 829
			[ObfuscatedName("System.Dynamic.ExpandoObject/MetaExpando/<GetDynamicMemberNames>d__6")]
			public sealed class _GetDynamicMemberNames_d__6 : Object
			{
				// Token: 0x06001B5E RID: 7006 RVA: 0x00099534 File Offset: 0x00097734
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe _GetDynamicMemberNames_d__6(int param_1)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref param_1;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06001B5F RID: 7007 RVA: 0x00099594 File Offset: 0x00097794
				[CallerCount(14744)]
				[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void System_IDisposable_Dispose()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06001B60 RID: 7008 RVA: 0x000995D8 File Offset: 0x000977D8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873749, XrefRangeEnd = 873760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe bool MoveNext()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x170006EB RID: 1771
				// (get) Token: 0x06001B61 RID: 7009 RVA: 0x00099628 File Offset: 0x00097828
				public unsafe string System.Collections.Generic.IEnumerator<System.String>.Current
				{
					[CallerCount(11)]
					[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_String__get_Current_Private_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return IL2CPP.Il2CppStringToManaged(intPtr);
					}
				}

				// Token: 0x06001B62 RID: 7010 RVA: 0x00099674 File Offset: 0x00097874
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873760, XrefRangeEnd = 873766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void System_Collections_IEnumerator_Reset()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x170006EC RID: 1772
				// (get) Token: 0x06001B63 RID: 7011 RVA: 0x000996B8 File Offset: 0x000978B8
				public unsafe Object System.Collections.IEnumerator.Current
				{
					[CallerCount(11)]
					[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}

				// Token: 0x06001B64 RID: 7012 RVA: 0x00099710 File Offset: 0x00097910
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873766, XrefRangeEnd = 873768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe IEnumerator<string> System_Collections_Generic_IEnumerable_System_String__GetEnumerator()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_String__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<string>>(intPtr3) : null;
				}

				// Token: 0x06001B65 RID: 7013 RVA: 0x00099768 File Offset: 0x00097968
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
				}

				// Token: 0x06001B66 RID: 7014 RVA: 0x000997C0 File Offset: 0x000979C0
				// Note: this type is marked as 'beforefieldinit'.
				static _GetDynamicMemberNames_d__6()
				{
					Il2CppClassPointerStore<ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpandoObject.MetaExpando>.NativeClassPtr, "<GetDynamicMemberNames>d__6");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6>.NativeClassPtr);
					ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6>.NativeClassPtr, "<>1__state");
					ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6>.NativeClassPtr, "<>2__current");
					ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6>.NativeClassPtr, "<>l__initialThreadId");
					ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeFieldInfoPtr_field_Public_MetaExpando_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6>.NativeClassPtr, "<>4__this");
					ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeFieldInfoPtr__expandoData_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6>.NativeClassPtr, "<expandoData>5__2");
					ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeFieldInfoPtr__klass_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6>.NativeClassPtr, "<klass>5__3");
					ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeFieldInfoPtr__i_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6>.NativeClassPtr, "<i>5__4");
					ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6>.NativeClassPtr, 100666666);
					ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6>.NativeClassPtr, 100666667);
					ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6>.NativeClassPtr, 100666668);
					ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_String__get_Current_Private_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6>.NativeClassPtr, 100666669);
					ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6>.NativeClassPtr, 100666670);
					ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6>.NativeClassPtr, 100666671);
					ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_String__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6>.NativeClassPtr, 100666672);
					ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6>.NativeClassPtr, 100666673);
				}

				// Token: 0x06001B67 RID: 7015 RVA: 0x00002075 File Offset: 0x00000275
				public _GetDynamicMemberNames_d__6(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170006E4 RID: 1764
				// (get) Token: 0x06001B68 RID: 7016 RVA: 0x00099918 File Offset: 0x00097B18
				// (set) Token: 0x06001B69 RID: 7017 RVA: 0x00099940 File Offset: 0x00097B40
				public unsafe int field_Private_Int32_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeFieldInfoPtr_field_Private_Int32_0);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
					}
				}

				// Token: 0x170006E5 RID: 1765
				// (get) Token: 0x06001B6A RID: 7018 RVA: 0x00099964 File Offset: 0x00097B64
				// (set) Token: 0x06001B6B RID: 7019 RVA: 0x0009998D File Offset: 0x00097B8D
				public unsafe string field_Private_String_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeFieldInfoPtr_field_Private_String_0);
						return IL2CPP.Il2CppStringToManaged(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x170006E6 RID: 1766
				// (get) Token: 0x06001B6C RID: 7020 RVA: 0x000999B4 File Offset: 0x00097BB4
				// (set) Token: 0x06001B6D RID: 7021 RVA: 0x000999DC File Offset: 0x00097BDC
				public unsafe int field_Private_Int32_1
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeFieldInfoPtr_field_Private_Int32_1);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
					}
				}

				// Token: 0x170006E7 RID: 1767
				// (get) Token: 0x06001B6E RID: 7022 RVA: 0x00099A00 File Offset: 0x00097C00
				// (set) Token: 0x06001B6F RID: 7023 RVA: 0x00099A34 File Offset: 0x00097C34
				public unsafe ExpandoObject.MetaExpando field_Public_MetaExpando_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeFieldInfoPtr_field_Public_MetaExpando_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpandoObject.MetaExpando>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeFieldInfoPtr_field_Public_MetaExpando_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170006E8 RID: 1768
				// (get) Token: 0x06001B70 RID: 7024 RVA: 0x00099A5C File Offset: 0x00097C5C
				// (set) Token: 0x06001B71 RID: 7025 RVA: 0x00099A90 File Offset: 0x00097C90
				public unsafe ExpandoObject.ExpandoData _expandoData_5__2
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeFieldInfoPtr__expandoData_5__2);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpandoObject.ExpandoData>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeFieldInfoPtr__expandoData_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170006E9 RID: 1769
				// (get) Token: 0x06001B72 RID: 7026 RVA: 0x00099AB8 File Offset: 0x00097CB8
				// (set) Token: 0x06001B73 RID: 7027 RVA: 0x00099AEC File Offset: 0x00097CEC
				public unsafe ExpandoClass _klass_5__3
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeFieldInfoPtr__klass_5__3);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpandoClass>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeFieldInfoPtr__klass_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170006EA RID: 1770
				// (get) Token: 0x06001B74 RID: 7028 RVA: 0x00099B14 File Offset: 0x00097D14
				// (set) Token: 0x06001B75 RID: 7029 RVA: 0x00099B3C File Offset: 0x00097D3C
				public unsafe int _i_5__4
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeFieldInfoPtr__i_5__4);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.MetaExpando._GetDynamicMemberNames_d__6.NativeFieldInfoPtr__i_5__4)) = value;
					}
				}

				// Token: 0x0400126E RID: 4718
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

				// Token: 0x0400126F RID: 4719
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

				// Token: 0x04001270 RID: 4720
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

				// Token: 0x04001271 RID: 4721
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_MetaExpando_0;

				// Token: 0x04001272 RID: 4722
				private static readonly IntPtr NativeFieldInfoPtr__expandoData_5__2;

				// Token: 0x04001273 RID: 4723
				private static readonly IntPtr NativeFieldInfoPtr__klass_5__3;

				// Token: 0x04001274 RID: 4724
				private static readonly IntPtr NativeFieldInfoPtr__i_5__4;

				// Token: 0x04001275 RID: 4725
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

				// Token: 0x04001276 RID: 4726
				private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

				// Token: 0x04001277 RID: 4727
				private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

				// Token: 0x04001278 RID: 4728
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_String__get_Current_Private_Virtual_Final_New_get_String_0;

				// Token: 0x04001279 RID: 4729
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

				// Token: 0x0400127A RID: 4730
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

				// Token: 0x0400127B RID: 4731
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_String__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_String_0;

				// Token: 0x0400127C RID: 4732
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
			}
		}

		// Token: 0x0200033E RID: 830
		public class ExpandoData : Object
		{
			// Token: 0x170006F1 RID: 1777
			public unsafe Object this[int index]
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ExpandoData.NativeMethodInfoPtr_get_Item_Internal_get_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874114, XrefRangeEnd = 874120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ExpandoData.NativeMethodInfoPtr_set_Item_Internal_set_Void_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x170006F2 RID: 1778
			// (get) Token: 0x06001B78 RID: 7032 RVA: 0x00099C34 File Offset: 0x00097E34
			public unsafe int Version
			{
				[CallerCount(16)]
				[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ExpandoData.NativeMethodInfoPtr_get_Version_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170006F3 RID: 1779
			// (get) Token: 0x06001B79 RID: 7033 RVA: 0x00099C84 File Offset: 0x00097E84
			public unsafe int Length
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 43162, RefRangeEnd = 43173, XrefRangeStart = 43162, XrefRangeEnd = 43173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ExpandoData.NativeMethodInfoPtr_get_Length_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001B7A RID: 7034 RVA: 0x00099CD4 File Offset: 0x00097ED4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874120, XrefRangeEnd = 874130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExpandoData()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpandoObject.ExpandoData>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ExpandoData.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001B7B RID: 7035 RVA: 0x00099D20 File Offset: 0x00097F20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExpandoData(ExpandoClass klass, Il2CppReferenceArray<Object> data, int version)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpandoObject.ExpandoData>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(klass);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ExpandoData.NativeMethodInfoPtr__ctor_Internal_Void_ExpandoClass_Il2CppReferenceArray_1_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001B7C RID: 7036 RVA: 0x00099DB0 File Offset: 0x00097FB0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 874148, RefRangeEnd = 874150, XrefRangeStart = 874130, XrefRangeEnd = 874148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExpandoObject.ExpandoData UpdateClass(ExpandoClass newClass)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(newClass);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ExpandoData.NativeMethodInfoPtr_UpdateClass_Internal_ExpandoData_ExpandoClass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExpandoObject.ExpandoData>(intPtr3) : null;
				}
			}

			// Token: 0x06001B7D RID: 7037 RVA: 0x00099E20 File Offset: 0x00098020
			[CallerCount(0)]
			public unsafe static int GetAlignedSize(int len)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref len;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject.ExpandoData.NativeMethodInfoPtr_GetAlignedSize_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001B7E RID: 7038 RVA: 0x00099E74 File Offset: 0x00098074
			// Note: this type is marked as 'beforefieldinit'.
			static ExpandoData()
			{
				Il2CppClassPointerStore<ExpandoObject.ExpandoData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, "ExpandoData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpandoObject.ExpandoData>.NativeClassPtr);
				ExpandoObject.ExpandoData.NativeFieldInfoPtr_Empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.ExpandoData>.NativeClassPtr, "Empty");
				ExpandoObject.ExpandoData.NativeFieldInfoPtr_Class = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.ExpandoData>.NativeClassPtr, "Class");
				ExpandoObject.ExpandoData.NativeFieldInfoPtr__dataArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.ExpandoData>.NativeClassPtr, "_dataArray");
				ExpandoObject.ExpandoData.NativeFieldInfoPtr__version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject.ExpandoData>.NativeClassPtr, "_version");
				ExpandoObject.ExpandoData.NativeMethodInfoPtr_get_Item_Internal_get_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ExpandoData>.NativeClassPtr, 100666674);
				ExpandoObject.ExpandoData.NativeMethodInfoPtr_set_Item_Internal_set_Void_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ExpandoData>.NativeClassPtr, 100666675);
				ExpandoObject.ExpandoData.NativeMethodInfoPtr_get_Version_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ExpandoData>.NativeClassPtr, 100666676);
				ExpandoObject.ExpandoData.NativeMethodInfoPtr_get_Length_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ExpandoData>.NativeClassPtr, 100666677);
				ExpandoObject.ExpandoData.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ExpandoData>.NativeClassPtr, 100666678);
				ExpandoObject.ExpandoData.NativeMethodInfoPtr__ctor_Internal_Void_ExpandoClass_Il2CppReferenceArray_1_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ExpandoData>.NativeClassPtr, 100666679);
				ExpandoObject.ExpandoData.NativeMethodInfoPtr_UpdateClass_Internal_ExpandoData_ExpandoClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ExpandoData>.NativeClassPtr, 100666680);
				ExpandoObject.ExpandoData.NativeMethodInfoPtr_GetAlignedSize_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject.ExpandoData>.NativeClassPtr, 100666681);
			}

			// Token: 0x06001B7F RID: 7039 RVA: 0x00002075 File Offset: 0x00000275
			public ExpandoData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170006ED RID: 1773
			// (get) Token: 0x06001B80 RID: 7040 RVA: 0x00099F90 File Offset: 0x00098190
			// (set) Token: 0x06001B81 RID: 7041 RVA: 0x00099FBB File Offset: 0x000981BB
			public unsafe static ExpandoObject.ExpandoData Empty
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ExpandoObject.ExpandoData.NativeFieldInfoPtr_Empty, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpandoObject.ExpandoData>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ExpandoObject.ExpandoData.NativeFieldInfoPtr_Empty, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006EE RID: 1774
			// (get) Token: 0x06001B82 RID: 7042 RVA: 0x00099FD0 File Offset: 0x000981D0
			// (set) Token: 0x06001B83 RID: 7043 RVA: 0x0009A004 File Offset: 0x00098204
			public unsafe ExpandoClass Class
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ExpandoData.NativeFieldInfoPtr_Class);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpandoClass>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ExpandoData.NativeFieldInfoPtr_Class), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006EF RID: 1775
			// (get) Token: 0x06001B84 RID: 7044 RVA: 0x0009A02C File Offset: 0x0009822C
			// (set) Token: 0x06001B85 RID: 7045 RVA: 0x0009A060 File Offset: 0x00098260
			public unsafe Il2CppReferenceArray<Object> _dataArray
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ExpandoData.NativeFieldInfoPtr__dataArray);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ExpandoData.NativeFieldInfoPtr__dataArray), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006F0 RID: 1776
			// (get) Token: 0x06001B86 RID: 7046 RVA: 0x0009A088 File Offset: 0x00098288
			// (set) Token: 0x06001B87 RID: 7047 RVA: 0x0009A0B0 File Offset: 0x000982B0
			public unsafe int _version
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ExpandoData.NativeFieldInfoPtr__version);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject.ExpandoData.NativeFieldInfoPtr__version)) = value;
				}
			}

			// Token: 0x0400127D RID: 4733
			private static readonly IntPtr NativeFieldInfoPtr_Empty;

			// Token: 0x0400127E RID: 4734
			private static readonly IntPtr NativeFieldInfoPtr_Class;

			// Token: 0x0400127F RID: 4735
			private static readonly IntPtr NativeFieldInfoPtr__dataArray;

			// Token: 0x04001280 RID: 4736
			private static readonly IntPtr NativeFieldInfoPtr__version;

			// Token: 0x04001281 RID: 4737
			private static readonly IntPtr NativeMethodInfoPtr_get_Item_Internal_get_Object_Int32_0;

			// Token: 0x04001282 RID: 4738
			private static readonly IntPtr NativeMethodInfoPtr_set_Item_Internal_set_Void_Int32_Object_0;

			// Token: 0x04001283 RID: 4739
			private static readonly IntPtr NativeMethodInfoPtr_get_Version_Internal_get_Int32_0;

			// Token: 0x04001284 RID: 4740
			private static readonly IntPtr NativeMethodInfoPtr_get_Length_Internal_get_Int32_0;

			// Token: 0x04001285 RID: 4741
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

			// Token: 0x04001286 RID: 4742
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ExpandoClass_Il2CppReferenceArray_1_Object_Int32_0;

			// Token: 0x04001287 RID: 4743
			private static readonly IntPtr NativeMethodInfoPtr_UpdateClass_Internal_ExpandoData_ExpandoClass_0;

			// Token: 0x04001288 RID: 4744
			private static readonly IntPtr NativeMethodInfoPtr_GetAlignedSize_Private_Static_Int32_Int32_0;
		}

		// Token: 0x0200033F RID: 831
		[ObfuscatedName("System.Dynamic.ExpandoObject/<GetExpandoEnumerator>d__51")]
		public sealed class _GetExpandoEnumerator_d__51 : Object
		{
			// Token: 0x06001B88 RID: 7048 RVA: 0x0009A0D4 File Offset: 0x000982D4
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetExpandoEnumerator_d__51(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpandoObject._GetExpandoEnumerator_d__51>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject._GetExpandoEnumerator_d__51.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001B89 RID: 7049 RVA: 0x0009A134 File Offset: 0x00098334
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject._GetExpandoEnumerator_d__51.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001B8A RID: 7050 RVA: 0x0009A178 File Offset: 0x00098378
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874150, XrefRangeEnd = 874159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject._GetExpandoEnumerator_d__51.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170006FA RID: 1786
			// (get) Token: 0x06001B8B RID: 7051 RVA: 0x0009A1C8 File Offset: 0x000983C8
			public unsafe KeyValuePair<string, Object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject._GetExpandoEnumerator_d__51.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Collections_Generic_KeyValuePair_System_String_System_Object___get_Current_Private_Virtual_Final_New_get_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new KeyValuePair<string, Object>(intPtr);
				}
			}

			// Token: 0x06001B8C RID: 7052 RVA: 0x0009A214 File Offset: 0x00098414
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874159, XrefRangeEnd = 874165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject._GetExpandoEnumerator_d__51.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170006FB RID: 1787
			// (get) Token: 0x06001B8D RID: 7053 RVA: 0x0009A258 File Offset: 0x00098458
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874165, XrefRangeEnd = 874168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoObject._GetExpandoEnumerator_d__51.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06001B8E RID: 7054 RVA: 0x0009A2B0 File Offset: 0x000984B0
			// Note: this type is marked as 'beforefieldinit'.
			static _GetExpandoEnumerator_d__51()
			{
				Il2CppClassPointerStore<ExpandoObject._GetExpandoEnumerator_d__51>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpandoObject>.NativeClassPtr, "<GetExpandoEnumerator>d__51");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpandoObject._GetExpandoEnumerator_d__51>.NativeClassPtr);
				ExpandoObject._GetExpandoEnumerator_d__51.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject._GetExpandoEnumerator_d__51>.NativeClassPtr, "<>1__state");
				ExpandoObject._GetExpandoEnumerator_d__51.NativeFieldInfoPtr_field_Private_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject._GetExpandoEnumerator_d__51>.NativeClassPtr, "<>2__current");
				ExpandoObject._GetExpandoEnumerator_d__51.NativeFieldInfoPtr_field_Public_ExpandoObject_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject._GetExpandoEnumerator_d__51>.NativeClassPtr, "<>4__this");
				ExpandoObject._GetExpandoEnumerator_d__51.NativeFieldInfoPtr_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject._GetExpandoEnumerator_d__51>.NativeClassPtr, "version");
				ExpandoObject._GetExpandoEnumerator_d__51.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject._GetExpandoEnumerator_d__51>.NativeClassPtr, "data");
				ExpandoObject._GetExpandoEnumerator_d__51.NativeFieldInfoPtr__i_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoObject._GetExpandoEnumerator_d__51>.NativeClassPtr, "<i>5__2");
				ExpandoObject._GetExpandoEnumerator_d__51.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject._GetExpandoEnumerator_d__51>.NativeClassPtr, 100666683);
				ExpandoObject._GetExpandoEnumerator_d__51.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject._GetExpandoEnumerator_d__51>.NativeClassPtr, 100666684);
				ExpandoObject._GetExpandoEnumerator_d__51.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject._GetExpandoEnumerator_d__51>.NativeClassPtr, 100666685);
				ExpandoObject._GetExpandoEnumerator_d__51.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Collections_Generic_KeyValuePair_System_String_System_Object___get_Current_Private_Virtual_Final_New_get_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject._GetExpandoEnumerator_d__51>.NativeClassPtr, 100666686);
				ExpandoObject._GetExpandoEnumerator_d__51.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject._GetExpandoEnumerator_d__51>.NativeClassPtr, 100666687);
				ExpandoObject._GetExpandoEnumerator_d__51.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoObject._GetExpandoEnumerator_d__51>.NativeClassPtr, 100666688);
			}

			// Token: 0x06001B8F RID: 7055 RVA: 0x00002075 File Offset: 0x00000275
			public _GetExpandoEnumerator_d__51(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170006F4 RID: 1780
			// (get) Token: 0x06001B90 RID: 7056 RVA: 0x0009A3CC File Offset: 0x000985CC
			// (set) Token: 0x06001B91 RID: 7057 RVA: 0x0009A3F4 File Offset: 0x000985F4
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject._GetExpandoEnumerator_d__51.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject._GetExpandoEnumerator_d__51.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170006F5 RID: 1781
			// (get) Token: 0x06001B92 RID: 7058 RVA: 0x0009A418 File Offset: 0x00098618
			// (set) Token: 0x06001B93 RID: 7059 RVA: 0x0009A44A File Offset: 0x0009864A
			public KeyValuePair<string, Object> field_Private_KeyValuePair_2_String_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject._GetExpandoEnumerator_d__51.NativeFieldInfoPtr_field_Private_KeyValuePair_2_String_Object_0);
					return new KeyValuePair<string, Object>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<KeyValuePair<string, Object>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject._GetExpandoEnumerator_d__51.NativeFieldInfoPtr_field_Private_KeyValuePair_2_String_Object_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<KeyValuePair<string, Object>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170006F6 RID: 1782
			// (get) Token: 0x06001B94 RID: 7060 RVA: 0x0009A480 File Offset: 0x00098680
			// (set) Token: 0x06001B95 RID: 7061 RVA: 0x0009A4B4 File Offset: 0x000986B4
			public unsafe ExpandoObject field_Public_ExpandoObject_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject._GetExpandoEnumerator_d__51.NativeFieldInfoPtr_field_Public_ExpandoObject_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpandoObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject._GetExpandoEnumerator_d__51.NativeFieldInfoPtr_field_Public_ExpandoObject_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006F7 RID: 1783
			// (get) Token: 0x06001B96 RID: 7062 RVA: 0x0009A4DC File Offset: 0x000986DC
			// (set) Token: 0x06001B97 RID: 7063 RVA: 0x0009A504 File Offset: 0x00098704
			public unsafe int version
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject._GetExpandoEnumerator_d__51.NativeFieldInfoPtr_version);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject._GetExpandoEnumerator_d__51.NativeFieldInfoPtr_version)) = value;
				}
			}

			// Token: 0x170006F8 RID: 1784
			// (get) Token: 0x06001B98 RID: 7064 RVA: 0x0009A528 File Offset: 0x00098728
			// (set) Token: 0x06001B99 RID: 7065 RVA: 0x0009A55C File Offset: 0x0009875C
			public unsafe ExpandoObject.ExpandoData data
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject._GetExpandoEnumerator_d__51.NativeFieldInfoPtr_data);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpandoObject.ExpandoData>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject._GetExpandoEnumerator_d__51.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006F9 RID: 1785
			// (get) Token: 0x06001B9A RID: 7066 RVA: 0x0009A584 File Offset: 0x00098784
			// (set) Token: 0x06001B9B RID: 7067 RVA: 0x0009A5AC File Offset: 0x000987AC
			public unsafe int _i_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject._GetExpandoEnumerator_d__51.NativeFieldInfoPtr__i_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoObject._GetExpandoEnumerator_d__51.NativeFieldInfoPtr__i_5__2)) = value;
				}
			}

			// Token: 0x04001289 RID: 4745
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400128A RID: 4746
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_KeyValuePair_2_String_Object_0;

			// Token: 0x0400128B RID: 4747
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ExpandoObject_0;

			// Token: 0x0400128C RID: 4748
			private static readonly IntPtr NativeFieldInfoPtr_version;

			// Token: 0x0400128D RID: 4749
			private static readonly IntPtr NativeFieldInfoPtr_data;

			// Token: 0x0400128E RID: 4750
			private static readonly IntPtr NativeFieldInfoPtr__i_5__2;

			// Token: 0x0400128F RID: 4751
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04001290 RID: 4752
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001291 RID: 4753
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04001292 RID: 4754
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Collections_Generic_KeyValuePair_System_String_System_Object___get_Current_Private_Virtual_Final_New_get_KeyValuePair_2_String_Object_0;

			// Token: 0x04001293 RID: 4755
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001294 RID: 4756
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}

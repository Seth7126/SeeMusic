using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppSystem.Resources
{
	// Token: 0x020005C9 RID: 1481
	public sealed class RuntimeResourceSet : ResourceSet
	{
		// Token: 0x06004514 RID: 17684 RVA: 0x00173EBC File Offset: 0x001720BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339039, XrefRangeEnd = 1339062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeResourceSet(string fileName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeResourceSet>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeResourceSet.NativeMethodInfoPtr__ctor_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004515 RID: 17685 RVA: 0x00173F20 File Offset: 0x00172120
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339062, XrefRangeEnd = 1339081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeResourceSet(Stream stream)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeResourceSet>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeResourceSet.NativeMethodInfoPtr__ctor_Internal_Void_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004516 RID: 17686 RVA: 0x00173F84 File Offset: 0x00172184
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339081, XrefRangeEnd = 1339094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeResourceSet.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004517 RID: 17687 RVA: 0x00173FD8 File Offset: 0x001721D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339094, XrefRangeEnd = 1339095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IDictionaryEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeResourceSet.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_IDictionaryEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionaryEnumerator>(intPtr3) : null;
		}

		// Token: 0x06004518 RID: 17688 RVA: 0x00174030 File Offset: 0x00172230
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeResourceSet.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06004519 RID: 17689 RVA: 0x00174088 File Offset: 0x00172288
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1339105, RefRangeEnd = 1339107, XrefRangeStart = 1339095, XrefRangeEnd = 1339105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IDictionaryEnumerator GetEnumeratorHelper()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeResourceSet.NativeMethodInfoPtr_GetEnumeratorHelper_Private_IDictionaryEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionaryEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600451A RID: 17690 RVA: 0x001740E0 File Offset: 0x001722E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339107, XrefRangeEnd = 1339110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetString(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeResourceSet.NativeMethodInfoPtr_GetString_Public_Virtual_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600451B RID: 17691 RVA: 0x00174144 File Offset: 0x00172344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339110, XrefRangeEnd = 1339113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetString(string key, bool ignoreCase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeResourceSet.NativeMethodInfoPtr_GetString_Public_Virtual_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600451C RID: 17692 RVA: 0x001741BC File Offset: 0x001723BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339113, XrefRangeEnd = 1339114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object GetObject(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeResourceSet.NativeMethodInfoPtr_GetObject_Public_Virtual_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600451D RID: 17693 RVA: 0x0017422C File Offset: 0x0017242C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339114, XrefRangeEnd = 1339115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object GetObject(string key, bool ignoreCase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeResourceSet.NativeMethodInfoPtr_GetObject_Public_Virtual_Object_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600451E RID: 17694 RVA: 0x001742AC File Offset: 0x001724AC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1339187, RefRangeEnd = 1339191, XrefRangeStart = 1339115, XrefRangeEnd = 1339187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetObject(string key, bool ignoreCase, bool isString)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isString;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeResourceSet.NativeMethodInfoPtr_GetObject_Private_Object_String_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600451F RID: 17695 RVA: 0x00174340 File Offset: 0x00172540
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1339204, RefRangeEnd = 1339206, XrefRangeStart = 1339191, XrefRangeEnd = 1339204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ResolveResourceLocator(ResourceLocator resLocation, string key, Dictionary<string, ResourceLocator> copyOfCache, bool keyInWrongCase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(resLocation));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(copyOfCache);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyInWrongCase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeResourceSet.NativeMethodInfoPtr_ResolveResourceLocator_Private_Object_ResourceLocator_String_Dictionary_2_String_ResourceLocator_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06004520 RID: 17696 RVA: 0x001743F8 File Offset: 0x001725F8
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeResourceSet()
		{
			Il2CppClassPointerStore<RuntimeResourceSet>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Resources", "RuntimeResourceSet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeResourceSet>.NativeClassPtr);
			RuntimeResourceSet.NativeFieldInfoPtr_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeResourceSet>.NativeClassPtr, "Version");
			RuntimeResourceSet.NativeFieldInfoPtr__resCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeResourceSet>.NativeClassPtr, "_resCache");
			RuntimeResourceSet.NativeFieldInfoPtr__defaultReader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeResourceSet>.NativeClassPtr, "_defaultReader");
			RuntimeResourceSet.NativeFieldInfoPtr__caseInsensitiveTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeResourceSet>.NativeClassPtr, "_caseInsensitiveTable");
			RuntimeResourceSet.NativeFieldInfoPtr__haveReadFromReader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeResourceSet>.NativeClassPtr, "_haveReadFromReader");
			RuntimeResourceSet.NativeMethodInfoPtr__ctor_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeResourceSet>.NativeClassPtr, 100672419);
			RuntimeResourceSet.NativeMethodInfoPtr__ctor_Internal_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeResourceSet>.NativeClassPtr, 100672420);
			RuntimeResourceSet.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeResourceSet>.NativeClassPtr, 100672421);
			RuntimeResourceSet.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_IDictionaryEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeResourceSet>.NativeClassPtr, 100672422);
			RuntimeResourceSet.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeResourceSet>.NativeClassPtr, 100672423);
			RuntimeResourceSet.NativeMethodInfoPtr_GetEnumeratorHelper_Private_IDictionaryEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeResourceSet>.NativeClassPtr, 100672424);
			RuntimeResourceSet.NativeMethodInfoPtr_GetString_Public_Virtual_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeResourceSet>.NativeClassPtr, 100672425);
			RuntimeResourceSet.NativeMethodInfoPtr_GetString_Public_Virtual_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeResourceSet>.NativeClassPtr, 100672426);
			RuntimeResourceSet.NativeMethodInfoPtr_GetObject_Public_Virtual_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeResourceSet>.NativeClassPtr, 100672427);
			RuntimeResourceSet.NativeMethodInfoPtr_GetObject_Public_Virtual_Object_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeResourceSet>.NativeClassPtr, 100672428);
			RuntimeResourceSet.NativeMethodInfoPtr_GetObject_Private_Object_String_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeResourceSet>.NativeClassPtr, 100672429);
			RuntimeResourceSet.NativeMethodInfoPtr_ResolveResourceLocator_Private_Object_ResourceLocator_String_Dictionary_2_String_ResourceLocator_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeResourceSet>.NativeClassPtr, 100672430);
		}

		// Token: 0x06004521 RID: 17697 RVA: 0x0017457C File Offset: 0x0017277C
		public RuntimeResourceSet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001051 RID: 4177
		// (get) Token: 0x06004522 RID: 17698 RVA: 0x00174588 File Offset: 0x00172788
		// (set) Token: 0x06004523 RID: 17699 RVA: 0x001745A6 File Offset: 0x001727A6
		public unsafe static int Version
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RuntimeResourceSet.NativeFieldInfoPtr_Version, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RuntimeResourceSet.NativeFieldInfoPtr_Version, (void*)(&value));
			}
		}

		// Token: 0x17001052 RID: 4178
		// (get) Token: 0x06004524 RID: 17700 RVA: 0x001745B8 File Offset: 0x001727B8
		// (set) Token: 0x06004525 RID: 17701 RVA: 0x001745EC File Offset: 0x001727EC
		public unsafe Dictionary<string, ResourceLocator> _resCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeResourceSet.NativeFieldInfoPtr__resCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResourceLocator>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeResourceSet.NativeFieldInfoPtr__resCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001053 RID: 4179
		// (get) Token: 0x06004526 RID: 17702 RVA: 0x00174614 File Offset: 0x00172814
		// (set) Token: 0x06004527 RID: 17703 RVA: 0x00174648 File Offset: 0x00172848
		public unsafe ResourceReader _defaultReader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeResourceSet.NativeFieldInfoPtr__defaultReader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeResourceSet.NativeFieldInfoPtr__defaultReader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001054 RID: 4180
		// (get) Token: 0x06004528 RID: 17704 RVA: 0x00174670 File Offset: 0x00172870
		// (set) Token: 0x06004529 RID: 17705 RVA: 0x001746A4 File Offset: 0x001728A4
		public new unsafe Dictionary<string, ResourceLocator> _caseInsensitiveTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeResourceSet.NativeFieldInfoPtr__caseInsensitiveTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResourceLocator>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeResourceSet.NativeFieldInfoPtr__caseInsensitiveTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001055 RID: 4181
		// (get) Token: 0x0600452A RID: 17706 RVA: 0x001746CC File Offset: 0x001728CC
		// (set) Token: 0x0600452B RID: 17707 RVA: 0x001746F4 File Offset: 0x001728F4
		public unsafe bool _haveReadFromReader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeResourceSet.NativeFieldInfoPtr__haveReadFromReader);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeResourceSet.NativeFieldInfoPtr__haveReadFromReader)) = value;
			}
		}

		// Token: 0x04003977 RID: 14711
		private static readonly IntPtr NativeFieldInfoPtr_Version;

		// Token: 0x04003978 RID: 14712
		private static readonly IntPtr NativeFieldInfoPtr__resCache;

		// Token: 0x04003979 RID: 14713
		private static readonly IntPtr NativeFieldInfoPtr__defaultReader;

		// Token: 0x0400397A RID: 14714
		private static readonly IntPtr NativeFieldInfoPtr__caseInsensitiveTable;

		// Token: 0x0400397B RID: 14715
		private static readonly IntPtr NativeFieldInfoPtr__haveReadFromReader;

		// Token: 0x0400397C RID: 14716
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_0;

		// Token: 0x0400397D RID: 14717
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Stream_0;

		// Token: 0x0400397E RID: 14718
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x0400397F RID: 14719
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_IDictionaryEnumerator_0;

		// Token: 0x04003980 RID: 14720
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x04003981 RID: 14721
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumeratorHelper_Private_IDictionaryEnumerator_0;

		// Token: 0x04003982 RID: 14722
		private static readonly IntPtr NativeMethodInfoPtr_GetString_Public_Virtual_String_String_0;

		// Token: 0x04003983 RID: 14723
		private static readonly IntPtr NativeMethodInfoPtr_GetString_Public_Virtual_String_String_Boolean_0;

		// Token: 0x04003984 RID: 14724
		private static readonly IntPtr NativeMethodInfoPtr_GetObject_Public_Virtual_Object_String_0;

		// Token: 0x04003985 RID: 14725
		private static readonly IntPtr NativeMethodInfoPtr_GetObject_Public_Virtual_Object_String_Boolean_0;

		// Token: 0x04003986 RID: 14726
		private static readonly IntPtr NativeMethodInfoPtr_GetObject_Private_Object_String_Boolean_Boolean_0;

		// Token: 0x04003987 RID: 14727
		private static readonly IntPtr NativeMethodInfoPtr_ResolveResourceLocator_Private_Object_ResourceLocator_String_Dictionary_2_String_ResourceLocator_Boolean_0;
	}
}

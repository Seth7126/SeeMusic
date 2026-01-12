using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Collections
{
	// Token: 0x020006E6 RID: 1766
	[Serializable]
	public class Hashtable : Object
	{
		// Token: 0x170015DB RID: 5595
		// (get) Token: 0x06005622 RID: 22050 RVA: 0x001D1204 File Offset: 0x001CF404
		public unsafe static ConditionalWeakTable<Object, SerializationInfo> SerializationInfoTable
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358322, XrefRangeEnd = 1358327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr_get_SerializationInfoTable_Private_Static_get_ConditionalWeakTable_2_Object_SerializationInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConditionalWeakTable<Object, SerializationInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x06005623 RID: 22051 RVA: 0x001D124C File Offset: 0x001CF44C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Hashtable(bool trash)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Hashtable>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trash;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005624 RID: 22052 RVA: 0x001D12AC File Offset: 0x001CF4AC
		[CallerCount(138)]
		[CachedScanResults(RefRangeStart = 1358328, RefRangeEnd = 1358466, XrefRangeStart = 1358327, XrefRangeEnd = 1358328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Hashtable()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Hashtable>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005625 RID: 22053 RVA: 0x001D12F8 File Offset: 0x001CF4F8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1358467, RefRangeEnd = 1358472, XrefRangeStart = 1358466, XrefRangeEnd = 1358467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Hashtable(int capacity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Hashtable>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005626 RID: 22054 RVA: 0x001D1358 File Offset: 0x001CF558
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1358483, RefRangeEnd = 1358492, XrefRangeStart = 1358472, XrefRangeEnd = 1358483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Hashtable(int capacity, float loadFactor)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Hashtable>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref loadFactor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr__ctor_Public_Void_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005627 RID: 22055 RVA: 0x001D13C8 File Offset: 0x001CF5C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358492, XrefRangeEnd = 1358494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Hashtable(int capacity, float loadFactor, IEqualityComparer equalityComparer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Hashtable>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref loadFactor;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(equalityComparer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr__ctor_Public_Void_Int32_Single_IEqualityComparer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005628 RID: 22056 RVA: 0x001D1450 File Offset: 0x001CF650
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1358502, RefRangeEnd = 1358504, XrefRangeStart = 1358494, XrefRangeEnd = 1358502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Hashtable(IHashCodeProvider hcp, IComparer comparer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Hashtable>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hcp);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr__ctor_Public_Void_IHashCodeProvider_IComparer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005629 RID: 22057 RVA: 0x001D14CC File Offset: 0x001CF6CC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1358506, RefRangeEnd = 1358512, XrefRangeStart = 1358504, XrefRangeEnd = 1358506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Hashtable(IEqualityComparer equalityComparer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Hashtable>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(equalityComparer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr__ctor_Public_Void_IEqualityComparer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600562A RID: 22058 RVA: 0x001D1530 File Offset: 0x001CF730
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1358514, RefRangeEnd = 1358516, XrefRangeStart = 1358512, XrefRangeEnd = 1358514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Hashtable(int capacity, IEqualityComparer equalityComparer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Hashtable>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(equalityComparer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr__ctor_Public_Void_Int32_IEqualityComparer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600562B RID: 22059 RVA: 0x001D15A8 File Offset: 0x001CF7A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358516, XrefRangeEnd = 1358524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Hashtable(int capacity, float loadFactor, IHashCodeProvider hcp, IComparer comparer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Hashtable>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref loadFactor;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(hcp);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr__ctor_Public_Void_Int32_Single_IHashCodeProvider_IComparer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600562C RID: 22060 RVA: 0x001D1648 File Offset: 0x001CF848
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1358534, RefRangeEnd = 1358536, XrefRangeStart = 1358524, XrefRangeEnd = 1358534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Hashtable(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Hashtable>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600562D RID: 22061 RVA: 0x001D16C8 File Offset: 0x001CF8C8
		[CallerCount(0)]
		public unsafe uint InitHash(Object key, int hashsize, out uint seed, out uint incr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hashsize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &seed;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &incr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr_InitHash_Private_UInt32_Object_Int32_byref_UInt32_byref_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600562E RID: 22062 RVA: 0x001D176C File Offset: 0x001CF96C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358536, XrefRangeEnd = 1358537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Add(Object key, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.NativeMethodInfoPtr_Add_Public_Virtual_New_Void_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600562F RID: 22063 RVA: 0x001D17E8 File Offset: 0x001CF9E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1358544, RefRangeEnd = 1358545, XrefRangeStart = 1358537, XrefRangeEnd = 1358544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.NativeMethodInfoPtr_Clear_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005630 RID: 22064 RVA: 0x001D1838 File Offset: 0x001CFA38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358545, XrefRangeEnd = 1358552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.NativeMethodInfoPtr_Clone_Public_Virtual_New_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06005631 RID: 22065 RVA: 0x001D189C File Offset: 0x001CFA9C
		[CallerCount(0)]
		public unsafe virtual bool Contains(Object key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.NativeMethodInfoPtr_Contains_Public_Virtual_New_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005632 RID: 22066 RVA: 0x001D1910 File Offset: 0x001CFB10
		[CallerCount(0)]
		public unsafe virtual bool ContainsKey(Object key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.NativeMethodInfoPtr_ContainsKey_Public_Virtual_New_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005633 RID: 22067 RVA: 0x001D1984 File Offset: 0x001CFB84
		[CallerCount(0)]
		public unsafe virtual bool ContainsValue(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.NativeMethodInfoPtr_ContainsValue_Public_Virtual_New_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005634 RID: 22068 RVA: 0x001D19F8 File Offset: 0x001CFBF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358552, XrefRangeEnd = 1358553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyKeys(Array array, int arrayIndex)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr_CopyKeys_Private_Void_Array_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005635 RID: 22069 RVA: 0x001D1A64 File Offset: 0x001CFC64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358553, XrefRangeEnd = 1358559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyEntries(Array array, int arrayIndex)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr_CopyEntries_Private_Void_Array_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005636 RID: 22070 RVA: 0x001D1AD0 File Offset: 0x001CFCD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358559, XrefRangeEnd = 1358567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CopyTo(Array array, int arrayIndex)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.NativeMethodInfoPtr_CopyTo_Public_Virtual_New_Void_Array_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005637 RID: 22071 RVA: 0x001D1B48 File Offset: 0x001CFD48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358567, XrefRangeEnd = 1358568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyValues(Array array, int arrayIndex)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr_CopyValues_Private_Void_Array_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170015DC RID: 5596
		public unsafe virtual Object this[Object key]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358568, XrefRangeEnd = 1358576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.NativeMethodInfoPtr_get_Item_Public_Virtual_New_get_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358576, XrefRangeEnd = 1358577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.NativeMethodInfoPtr_set_Item_Public_Virtual_New_set_Void_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600563A RID: 22074 RVA: 0x001D1CA8 File Offset: 0x001CFEA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358577, XrefRangeEnd = 1358586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void expand()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr_expand_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600563B RID: 22075 RVA: 0x001D1CEC File Offset: 0x001CFEEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358586, XrefRangeEnd = 1358588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void rehash()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr_rehash_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600563C RID: 22076 RVA: 0x001D1D30 File Offset: 0x001CFF30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358588, XrefRangeEnd = 1358590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateVersion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr_UpdateVersion_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600563D RID: 22077 RVA: 0x001D1D74 File Offset: 0x001CFF74
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1358600, RefRangeEnd = 1358603, XrefRangeStart = 1358590, XrefRangeEnd = 1358600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void rehash(int newsize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newsize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr_rehash_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600563E RID: 22078 RVA: 0x001D1DC8 File Offset: 0x001CFFC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358603, XrefRangeEnd = 1358609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600563F RID: 22079 RVA: 0x001D1E20 File Offset: 0x001D0020
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358609, XrefRangeEnd = 1358615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IDictionaryEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_New_IDictionaryEnumerator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionaryEnumerator>(intPtr3) : null;
		}

		// Token: 0x06005640 RID: 22080 RVA: 0x001D1E84 File Offset: 0x001D0084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358615, XrefRangeEnd = 1358619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetHash(Object key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.NativeMethodInfoPtr_GetHash_Protected_Virtual_New_Int32_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170015DD RID: 5597
		// (get) Token: 0x06005641 RID: 22081 RVA: 0x001D1EF8 File Offset: 0x001D00F8
		public unsafe virtual bool IsReadOnly
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170015DE RID: 5598
		// (get) Token: 0x06005642 RID: 22082 RVA: 0x001D1F54 File Offset: 0x001D0154
		public unsafe virtual bool IsSynchronized
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005643 RID: 22083 RVA: 0x001D1FB0 File Offset: 0x001D01B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358619, XrefRangeEnd = 1358623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool KeyEquals(Object item, Object key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.NativeMethodInfoPtr_KeyEquals_Protected_Virtual_New_Boolean_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170015DF RID: 5599
		// (get) Token: 0x06005644 RID: 22084 RVA: 0x001D203C File Offset: 0x001D023C
		public unsafe virtual ICollection Keys
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358623, XrefRangeEnd = 1358629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.NativeMethodInfoPtr_get_Keys_Public_Virtual_New_get_ICollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr3) : null;
			}
		}

		// Token: 0x170015E0 RID: 5600
		// (get) Token: 0x06005645 RID: 22085 RVA: 0x001D20A0 File Offset: 0x001D02A0
		public unsafe virtual ICollection Values
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358629, XrefRangeEnd = 1358635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.NativeMethodInfoPtr_get_Values_Public_Virtual_New_get_ICollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr3) : null;
			}
		}

		// Token: 0x06005646 RID: 22086 RVA: 0x001D2104 File Offset: 0x001D0304
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1358659, RefRangeEnd = 1358662, XrefRangeStart = 1358635, XrefRangeEnd = 1358659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Insert(Object key, Object nvalue, bool add)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nvalue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref add;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr_Insert_Private_Void_Object_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005647 RID: 22087 RVA: 0x001D2188 File Offset: 0x001D0388
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1358665, RefRangeEnd = 1358666, XrefRangeStart = 1358662, XrefRangeEnd = 1358665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void putEntry(Il2CppReferenceArray<Hashtable.bucket> newBuckets, Object key, Object nvalue, int hashcode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newBuckets);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nvalue);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hashcode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr_putEntry_Private_Void_Il2CppReferenceArray_1_bucket_Object_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005648 RID: 22088 RVA: 0x001D2224 File Offset: 0x001D0424
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1358666, RefRangeEnd = 1358667, XrefRangeStart = 1358666, XrefRangeEnd = 1358666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Remove(Object key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.NativeMethodInfoPtr_Remove_Public_Virtual_New_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170015E1 RID: 5601
		// (get) Token: 0x06005649 RID: 22089 RVA: 0x001D2288 File Offset: 0x001D0488
		public unsafe virtual Object SyncRoot
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358667, XrefRangeEnd = 1358672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x170015E2 RID: 5602
		// (get) Token: 0x0600564A RID: 22090 RVA: 0x001D22EC File Offset: 0x001D04EC
		public unsafe virtual int Count
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.NativeMethodInfoPtr_get_Count_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600564B RID: 22091 RVA: 0x001D2348 File Offset: 0x001D0548
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1358677, RefRangeEnd = 1358681, XrefRangeStart = 1358672, XrefRangeEnd = 1358677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Hashtable Synchronized(Hashtable table)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.NativeMethodInfoPtr_Synchronized_Public_Static_Hashtable_Hashtable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr3) : null;
			}
		}

		// Token: 0x0600564C RID: 22092 RVA: 0x001D23A8 File Offset: 0x001D05A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358681, XrefRangeEnd = 1358754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600564D RID: 22093 RVA: 0x001D242C File Offset: 0x001D062C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358754, XrefRangeEnd = 1358881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnDeserialization(Object sender)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.NativeMethodInfoPtr_OnDeserialization_Public_Virtual_New_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600564E RID: 22094 RVA: 0x001D2490 File Offset: 0x001D0690
		// Note: this type is marked as 'beforefieldinit'.
		static Hashtable()
		{
			Il2CppClassPointerStore<Hashtable>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections", "Hashtable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Hashtable>.NativeClassPtr);
			Hashtable.NativeFieldInfoPtr_HashPrime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "HashPrime");
			Hashtable.NativeFieldInfoPtr_InitialSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "InitialSize");
			Hashtable.NativeFieldInfoPtr_LoadFactorName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "LoadFactorName");
			Hashtable.NativeFieldInfoPtr_VersionName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "VersionName");
			Hashtable.NativeFieldInfoPtr_ComparerName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "ComparerName");
			Hashtable.NativeFieldInfoPtr_HashCodeProviderName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "HashCodeProviderName");
			Hashtable.NativeFieldInfoPtr_HashSizeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "HashSizeName");
			Hashtable.NativeFieldInfoPtr_KeysName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "KeysName");
			Hashtable.NativeFieldInfoPtr_ValuesName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "ValuesName");
			Hashtable.NativeFieldInfoPtr_KeyComparerName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "KeyComparerName");
			Hashtable.NativeFieldInfoPtr__buckets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "_buckets");
			Hashtable.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "_count");
			Hashtable.NativeFieldInfoPtr__occupancy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "_occupancy");
			Hashtable.NativeFieldInfoPtr__loadsize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "_loadsize");
			Hashtable.NativeFieldInfoPtr__loadFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "_loadFactor");
			Hashtable.NativeFieldInfoPtr__version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "_version");
			Hashtable.NativeFieldInfoPtr__isWriterInProgress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "_isWriterInProgress");
			Hashtable.NativeFieldInfoPtr__keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "_keys");
			Hashtable.NativeFieldInfoPtr__values = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "_values");
			Hashtable.NativeFieldInfoPtr__keycomparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "_keycomparer");
			Hashtable.NativeFieldInfoPtr__syncRoot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "_syncRoot");
			Hashtable.NativeFieldInfoPtr_s_serializationInfoTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "s_serializationInfoTable");
			Hashtable.NativeMethodInfoPtr_get_SerializationInfoTable_Private_Static_get_ConditionalWeakTable_2_Object_SerializationInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674793);
			Hashtable.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674794);
			Hashtable.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674795);
			Hashtable.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674796);
			Hashtable.NativeMethodInfoPtr__ctor_Public_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674797);
			Hashtable.NativeMethodInfoPtr__ctor_Public_Void_Int32_Single_IEqualityComparer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674798);
			Hashtable.NativeMethodInfoPtr__ctor_Public_Void_IHashCodeProvider_IComparer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674799);
			Hashtable.NativeMethodInfoPtr__ctor_Public_Void_IEqualityComparer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674800);
			Hashtable.NativeMethodInfoPtr__ctor_Public_Void_Int32_IEqualityComparer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674801);
			Hashtable.NativeMethodInfoPtr__ctor_Public_Void_Int32_Single_IHashCodeProvider_IComparer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674802);
			Hashtable.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674803);
			Hashtable.NativeMethodInfoPtr_InitHash_Private_UInt32_Object_Int32_byref_UInt32_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674804);
			Hashtable.NativeMethodInfoPtr_Add_Public_Virtual_New_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674805);
			Hashtable.NativeMethodInfoPtr_Clear_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674806);
			Hashtable.NativeMethodInfoPtr_Clone_Public_Virtual_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674807);
			Hashtable.NativeMethodInfoPtr_Contains_Public_Virtual_New_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674808);
			Hashtable.NativeMethodInfoPtr_ContainsKey_Public_Virtual_New_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674809);
			Hashtable.NativeMethodInfoPtr_ContainsValue_Public_Virtual_New_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674810);
			Hashtable.NativeMethodInfoPtr_CopyKeys_Private_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674811);
			Hashtable.NativeMethodInfoPtr_CopyEntries_Private_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674812);
			Hashtable.NativeMethodInfoPtr_CopyTo_Public_Virtual_New_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674813);
			Hashtable.NativeMethodInfoPtr_CopyValues_Private_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674814);
			Hashtable.NativeMethodInfoPtr_get_Item_Public_Virtual_New_get_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674815);
			Hashtable.NativeMethodInfoPtr_set_Item_Public_Virtual_New_set_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674816);
			Hashtable.NativeMethodInfoPtr_expand_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674817);
			Hashtable.NativeMethodInfoPtr_rehash_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674818);
			Hashtable.NativeMethodInfoPtr_UpdateVersion_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674819);
			Hashtable.NativeMethodInfoPtr_rehash_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674820);
			Hashtable.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674821);
			Hashtable.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_New_IDictionaryEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674822);
			Hashtable.NativeMethodInfoPtr_GetHash_Protected_Virtual_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674823);
			Hashtable.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674824);
			Hashtable.NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674825);
			Hashtable.NativeMethodInfoPtr_KeyEquals_Protected_Virtual_New_Boolean_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674826);
			Hashtable.NativeMethodInfoPtr_get_Keys_Public_Virtual_New_get_ICollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674827);
			Hashtable.NativeMethodInfoPtr_get_Values_Public_Virtual_New_get_ICollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674828);
			Hashtable.NativeMethodInfoPtr_Insert_Private_Void_Object_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674829);
			Hashtable.NativeMethodInfoPtr_putEntry_Private_Void_Il2CppReferenceArray_1_bucket_Object_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674830);
			Hashtable.NativeMethodInfoPtr_Remove_Public_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674831);
			Hashtable.NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674832);
			Hashtable.NativeMethodInfoPtr_get_Count_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674833);
			Hashtable.NativeMethodInfoPtr_Synchronized_Public_Static_Hashtable_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674834);
			Hashtable.NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674835);
			Hashtable.NativeMethodInfoPtr_OnDeserialization_Public_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, 100674836);
		}

		// Token: 0x0600564F RID: 22095 RVA: 0x0000215C File Offset: 0x0000035C
		public Hashtable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170015C5 RID: 5573
		// (get) Token: 0x06005650 RID: 22096 RVA: 0x001D29E8 File Offset: 0x001D0BE8
		// (set) Token: 0x06005651 RID: 22097 RVA: 0x001D2A06 File Offset: 0x001D0C06
		public unsafe static int HashPrime
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Hashtable.NativeFieldInfoPtr_HashPrime, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Hashtable.NativeFieldInfoPtr_HashPrime, (void*)(&value));
			}
		}

		// Token: 0x170015C6 RID: 5574
		// (get) Token: 0x06005652 RID: 22098 RVA: 0x001D2A18 File Offset: 0x001D0C18
		// (set) Token: 0x06005653 RID: 22099 RVA: 0x001D2A36 File Offset: 0x001D0C36
		public unsafe static int InitialSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Hashtable.NativeFieldInfoPtr_InitialSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Hashtable.NativeFieldInfoPtr_InitialSize, (void*)(&value));
			}
		}

		// Token: 0x170015C7 RID: 5575
		// (get) Token: 0x06005654 RID: 22100 RVA: 0x001D2A48 File Offset: 0x001D0C48
		// (set) Token: 0x06005655 RID: 22101 RVA: 0x001D2A68 File Offset: 0x001D0C68
		public unsafe static string LoadFactorName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Hashtable.NativeFieldInfoPtr_LoadFactorName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Hashtable.NativeFieldInfoPtr_LoadFactorName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170015C8 RID: 5576
		// (get) Token: 0x06005656 RID: 22102 RVA: 0x001D2A80 File Offset: 0x001D0C80
		// (set) Token: 0x06005657 RID: 22103 RVA: 0x001D2AA0 File Offset: 0x001D0CA0
		public unsafe static string VersionName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Hashtable.NativeFieldInfoPtr_VersionName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Hashtable.NativeFieldInfoPtr_VersionName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170015C9 RID: 5577
		// (get) Token: 0x06005658 RID: 22104 RVA: 0x001D2AB8 File Offset: 0x001D0CB8
		// (set) Token: 0x06005659 RID: 22105 RVA: 0x001D2AD8 File Offset: 0x001D0CD8
		public unsafe static string ComparerName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Hashtable.NativeFieldInfoPtr_ComparerName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Hashtable.NativeFieldInfoPtr_ComparerName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170015CA RID: 5578
		// (get) Token: 0x0600565A RID: 22106 RVA: 0x001D2AF0 File Offset: 0x001D0CF0
		// (set) Token: 0x0600565B RID: 22107 RVA: 0x001D2B10 File Offset: 0x001D0D10
		public unsafe static string HashCodeProviderName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Hashtable.NativeFieldInfoPtr_HashCodeProviderName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Hashtable.NativeFieldInfoPtr_HashCodeProviderName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170015CB RID: 5579
		// (get) Token: 0x0600565C RID: 22108 RVA: 0x001D2B28 File Offset: 0x001D0D28
		// (set) Token: 0x0600565D RID: 22109 RVA: 0x001D2B48 File Offset: 0x001D0D48
		public unsafe static string HashSizeName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Hashtable.NativeFieldInfoPtr_HashSizeName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Hashtable.NativeFieldInfoPtr_HashSizeName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170015CC RID: 5580
		// (get) Token: 0x0600565E RID: 22110 RVA: 0x001D2B60 File Offset: 0x001D0D60
		// (set) Token: 0x0600565F RID: 22111 RVA: 0x001D2B80 File Offset: 0x001D0D80
		public unsafe static string KeysName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Hashtable.NativeFieldInfoPtr_KeysName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Hashtable.NativeFieldInfoPtr_KeysName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170015CD RID: 5581
		// (get) Token: 0x06005660 RID: 22112 RVA: 0x001D2B98 File Offset: 0x001D0D98
		// (set) Token: 0x06005661 RID: 22113 RVA: 0x001D2BB8 File Offset: 0x001D0DB8
		public unsafe static string ValuesName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Hashtable.NativeFieldInfoPtr_ValuesName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Hashtable.NativeFieldInfoPtr_ValuesName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170015CE RID: 5582
		// (get) Token: 0x06005662 RID: 22114 RVA: 0x001D2BD0 File Offset: 0x001D0DD0
		// (set) Token: 0x06005663 RID: 22115 RVA: 0x001D2BF0 File Offset: 0x001D0DF0
		public unsafe static string KeyComparerName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Hashtable.NativeFieldInfoPtr_KeyComparerName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Hashtable.NativeFieldInfoPtr_KeyComparerName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170015CF RID: 5583
		// (get) Token: 0x06005664 RID: 22116 RVA: 0x001D2C08 File Offset: 0x001D0E08
		// (set) Token: 0x06005665 RID: 22117 RVA: 0x001D2C3C File Offset: 0x001D0E3C
		public unsafe Il2CppReferenceArray<Hashtable.bucket> _buckets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__buckets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Hashtable.bucket>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__buckets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015D0 RID: 5584
		// (get) Token: 0x06005666 RID: 22118 RVA: 0x001D2C64 File Offset: 0x001D0E64
		// (set) Token: 0x06005667 RID: 22119 RVA: 0x001D2C8C File Offset: 0x001D0E8C
		public unsafe int _count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__count)) = value;
			}
		}

		// Token: 0x170015D1 RID: 5585
		// (get) Token: 0x06005668 RID: 22120 RVA: 0x001D2CB0 File Offset: 0x001D0EB0
		// (set) Token: 0x06005669 RID: 22121 RVA: 0x001D2CD8 File Offset: 0x001D0ED8
		public unsafe int _occupancy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__occupancy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__occupancy)) = value;
			}
		}

		// Token: 0x170015D2 RID: 5586
		// (get) Token: 0x0600566A RID: 22122 RVA: 0x001D2CFC File Offset: 0x001D0EFC
		// (set) Token: 0x0600566B RID: 22123 RVA: 0x001D2D24 File Offset: 0x001D0F24
		public unsafe int _loadsize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__loadsize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__loadsize)) = value;
			}
		}

		// Token: 0x170015D3 RID: 5587
		// (get) Token: 0x0600566C RID: 22124 RVA: 0x001D2D48 File Offset: 0x001D0F48
		// (set) Token: 0x0600566D RID: 22125 RVA: 0x001D2D70 File Offset: 0x001D0F70
		public unsafe float _loadFactor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__loadFactor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__loadFactor)) = value;
			}
		}

		// Token: 0x170015D4 RID: 5588
		// (get) Token: 0x0600566E RID: 22126 RVA: 0x001D2D94 File Offset: 0x001D0F94
		// (set) Token: 0x0600566F RID: 22127 RVA: 0x001D2DBC File Offset: 0x001D0FBC
		public unsafe int _version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__version)) = value;
			}
		}

		// Token: 0x170015D5 RID: 5589
		// (get) Token: 0x06005670 RID: 22128 RVA: 0x001D2DE0 File Offset: 0x001D0FE0
		// (set) Token: 0x06005671 RID: 22129 RVA: 0x001D2E08 File Offset: 0x001D1008
		public unsafe bool _isWriterInProgress
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__isWriterInProgress);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__isWriterInProgress)) = value;
			}
		}

		// Token: 0x170015D6 RID: 5590
		// (get) Token: 0x06005672 RID: 22130 RVA: 0x001D2E2C File Offset: 0x001D102C
		// (set) Token: 0x06005673 RID: 22131 RVA: 0x001D2E60 File Offset: 0x001D1060
		public unsafe ICollection _keys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__keys);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__keys), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015D7 RID: 5591
		// (get) Token: 0x06005674 RID: 22132 RVA: 0x001D2E88 File Offset: 0x001D1088
		// (set) Token: 0x06005675 RID: 22133 RVA: 0x001D2EBC File Offset: 0x001D10BC
		public unsafe ICollection _values
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__values);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__values), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015D8 RID: 5592
		// (get) Token: 0x06005676 RID: 22134 RVA: 0x001D2EE4 File Offset: 0x001D10E4
		// (set) Token: 0x06005677 RID: 22135 RVA: 0x001D2F18 File Offset: 0x001D1118
		public unsafe IEqualityComparer _keycomparer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__keycomparer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEqualityComparer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__keycomparer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015D9 RID: 5593
		// (get) Token: 0x06005678 RID: 22136 RVA: 0x001D2F40 File Offset: 0x001D1140
		// (set) Token: 0x06005679 RID: 22137 RVA: 0x001D2F74 File Offset: 0x001D1174
		public unsafe Object _syncRoot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__syncRoot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.NativeFieldInfoPtr__syncRoot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015DA RID: 5594
		// (get) Token: 0x0600567A RID: 22138 RVA: 0x001D2F9C File Offset: 0x001D119C
		// (set) Token: 0x0600567B RID: 22139 RVA: 0x001D2FC7 File Offset: 0x001D11C7
		public unsafe static ConditionalWeakTable<Object, SerializationInfo> s_serializationInfoTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Hashtable.NativeFieldInfoPtr_s_serializationInfoTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConditionalWeakTable<Object, SerializationInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Hashtable.NativeFieldInfoPtr_s_serializationInfoTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040048A5 RID: 18597
		private static readonly IntPtr NativeFieldInfoPtr_HashPrime;

		// Token: 0x040048A6 RID: 18598
		private static readonly IntPtr NativeFieldInfoPtr_InitialSize;

		// Token: 0x040048A7 RID: 18599
		private static readonly IntPtr NativeFieldInfoPtr_LoadFactorName;

		// Token: 0x040048A8 RID: 18600
		private static readonly IntPtr NativeFieldInfoPtr_VersionName;

		// Token: 0x040048A9 RID: 18601
		private static readonly IntPtr NativeFieldInfoPtr_ComparerName;

		// Token: 0x040048AA RID: 18602
		private static readonly IntPtr NativeFieldInfoPtr_HashCodeProviderName;

		// Token: 0x040048AB RID: 18603
		private static readonly IntPtr NativeFieldInfoPtr_HashSizeName;

		// Token: 0x040048AC RID: 18604
		private static readonly IntPtr NativeFieldInfoPtr_KeysName;

		// Token: 0x040048AD RID: 18605
		private static readonly IntPtr NativeFieldInfoPtr_ValuesName;

		// Token: 0x040048AE RID: 18606
		private static readonly IntPtr NativeFieldInfoPtr_KeyComparerName;

		// Token: 0x040048AF RID: 18607
		private static readonly IntPtr NativeFieldInfoPtr__buckets;

		// Token: 0x040048B0 RID: 18608
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x040048B1 RID: 18609
		private static readonly IntPtr NativeFieldInfoPtr__occupancy;

		// Token: 0x040048B2 RID: 18610
		private static readonly IntPtr NativeFieldInfoPtr__loadsize;

		// Token: 0x040048B3 RID: 18611
		private static readonly IntPtr NativeFieldInfoPtr__loadFactor;

		// Token: 0x040048B4 RID: 18612
		private static readonly IntPtr NativeFieldInfoPtr__version;

		// Token: 0x040048B5 RID: 18613
		private static readonly IntPtr NativeFieldInfoPtr__isWriterInProgress;

		// Token: 0x040048B6 RID: 18614
		private static readonly IntPtr NativeFieldInfoPtr__keys;

		// Token: 0x040048B7 RID: 18615
		private static readonly IntPtr NativeFieldInfoPtr__values;

		// Token: 0x040048B8 RID: 18616
		private static readonly IntPtr NativeFieldInfoPtr__keycomparer;

		// Token: 0x040048B9 RID: 18617
		private static readonly IntPtr NativeFieldInfoPtr__syncRoot;

		// Token: 0x040048BA RID: 18618
		private static readonly IntPtr NativeFieldInfoPtr_s_serializationInfoTable;

		// Token: 0x040048BB RID: 18619
		private static readonly IntPtr NativeMethodInfoPtr_get_SerializationInfoTable_Private_Static_get_ConditionalWeakTable_2_Object_SerializationInfo_0;

		// Token: 0x040048BC RID: 18620
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Boolean_0;

		// Token: 0x040048BD RID: 18621
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040048BE RID: 18622
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x040048BF RID: 18623
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Single_0;

		// Token: 0x040048C0 RID: 18624
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Single_IEqualityComparer_0;

		// Token: 0x040048C1 RID: 18625
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IHashCodeProvider_IComparer_0;

		// Token: 0x040048C2 RID: 18626
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IEqualityComparer_0;

		// Token: 0x040048C3 RID: 18627
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_IEqualityComparer_0;

		// Token: 0x040048C4 RID: 18628
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Single_IHashCodeProvider_IComparer_0;

		// Token: 0x040048C5 RID: 18629
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040048C6 RID: 18630
		private static readonly IntPtr NativeMethodInfoPtr_InitHash_Private_UInt32_Object_Int32_byref_UInt32_byref_UInt32_0;

		// Token: 0x040048C7 RID: 18631
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Virtual_New_Void_Object_Object_0;

		// Token: 0x040048C8 RID: 18632
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Virtual_New_Void_0;

		// Token: 0x040048C9 RID: 18633
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_New_Object_0;

		// Token: 0x040048CA RID: 18634
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Virtual_New_Boolean_Object_0;

		// Token: 0x040048CB RID: 18635
		private static readonly IntPtr NativeMethodInfoPtr_ContainsKey_Public_Virtual_New_Boolean_Object_0;

		// Token: 0x040048CC RID: 18636
		private static readonly IntPtr NativeMethodInfoPtr_ContainsValue_Public_Virtual_New_Boolean_Object_0;

		// Token: 0x040048CD RID: 18637
		private static readonly IntPtr NativeMethodInfoPtr_CopyKeys_Private_Void_Array_Int32_0;

		// Token: 0x040048CE RID: 18638
		private static readonly IntPtr NativeMethodInfoPtr_CopyEntries_Private_Void_Array_Int32_0;

		// Token: 0x040048CF RID: 18639
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_New_Void_Array_Int32_0;

		// Token: 0x040048D0 RID: 18640
		private static readonly IntPtr NativeMethodInfoPtr_CopyValues_Private_Void_Array_Int32_0;

		// Token: 0x040048D1 RID: 18641
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_New_get_Object_Object_0;

		// Token: 0x040048D2 RID: 18642
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_Virtual_New_set_Void_Object_Object_0;

		// Token: 0x040048D3 RID: 18643
		private static readonly IntPtr NativeMethodInfoPtr_expand_Private_Void_0;

		// Token: 0x040048D4 RID: 18644
		private static readonly IntPtr NativeMethodInfoPtr_rehash_Private_Void_0;

		// Token: 0x040048D5 RID: 18645
		private static readonly IntPtr NativeMethodInfoPtr_UpdateVersion_Private_Void_0;

		// Token: 0x040048D6 RID: 18646
		private static readonly IntPtr NativeMethodInfoPtr_rehash_Private_Void_Int32_0;

		// Token: 0x040048D7 RID: 18647
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x040048D8 RID: 18648
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_New_IDictionaryEnumerator_0;

		// Token: 0x040048D9 RID: 18649
		private static readonly IntPtr NativeMethodInfoPtr_GetHash_Protected_Virtual_New_Int32_Object_0;

		// Token: 0x040048DA RID: 18650
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_New_get_Boolean_0;

		// Token: 0x040048DB RID: 18651
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_New_get_Boolean_0;

		// Token: 0x040048DC RID: 18652
		private static readonly IntPtr NativeMethodInfoPtr_KeyEquals_Protected_Virtual_New_Boolean_Object_Object_0;

		// Token: 0x040048DD RID: 18653
		private static readonly IntPtr NativeMethodInfoPtr_get_Keys_Public_Virtual_New_get_ICollection_0;

		// Token: 0x040048DE RID: 18654
		private static readonly IntPtr NativeMethodInfoPtr_get_Values_Public_Virtual_New_get_ICollection_0;

		// Token: 0x040048DF RID: 18655
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Private_Void_Object_Object_Boolean_0;

		// Token: 0x040048E0 RID: 18656
		private static readonly IntPtr NativeMethodInfoPtr_putEntry_Private_Void_Il2CppReferenceArray_1_bucket_Object_Object_Int32_0;

		// Token: 0x040048E1 RID: 18657
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Virtual_New_Void_Object_0;

		// Token: 0x040048E2 RID: 18658
		private static readonly IntPtr NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_New_get_Object_0;

		// Token: 0x040048E3 RID: 18659
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_New_get_Int32_0;

		// Token: 0x040048E4 RID: 18660
		private static readonly IntPtr NativeMethodInfoPtr_Synchronized_Public_Static_Hashtable_Hashtable_0;

		// Token: 0x040048E5 RID: 18661
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040048E6 RID: 18662
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserialization_Public_Virtual_New_Void_Object_0;

		// Token: 0x020006E7 RID: 1767
		public sealed class bucket : ValueType
		{
			// Token: 0x0600567C RID: 22140 RVA: 0x001D2FDC File Offset: 0x001D11DC
			// Note: this type is marked as 'beforefieldinit'.
			static bucket()
			{
				Il2CppClassPointerStore<Hashtable.bucket>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "bucket");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Hashtable.bucket>.NativeClassPtr);
				Hashtable.bucket.NativeFieldInfoPtr_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable.bucket>.NativeClassPtr, "key");
				Hashtable.bucket.NativeFieldInfoPtr_val = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable.bucket>.NativeClassPtr, "val");
				Hashtable.bucket.NativeFieldInfoPtr_hash_coll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable.bucket>.NativeClassPtr, "hash_coll");
			}

			// Token: 0x0600567D RID: 22141 RVA: 0x00007B0B File Offset: 0x00005D0B
			public bucket(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600567E RID: 22142 RVA: 0x001D3043 File Offset: 0x001D1243
			public bucket()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Hashtable.bucket>.NativeClassPtr))
			{
			}

			// Token: 0x170015E3 RID: 5603
			// (get) Token: 0x0600567F RID: 22143 RVA: 0x001D3058 File Offset: 0x001D1258
			// (set) Token: 0x06005680 RID: 22144 RVA: 0x001D308C File Offset: 0x001D128C
			public unsafe Object key
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.bucket.NativeFieldInfoPtr_key);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.bucket.NativeFieldInfoPtr_key), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170015E4 RID: 5604
			// (get) Token: 0x06005681 RID: 22145 RVA: 0x001D30B4 File Offset: 0x001D12B4
			// (set) Token: 0x06005682 RID: 22146 RVA: 0x001D30E8 File Offset: 0x001D12E8
			public unsafe Object val
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.bucket.NativeFieldInfoPtr_val);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.bucket.NativeFieldInfoPtr_val), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170015E5 RID: 5605
			// (get) Token: 0x06005683 RID: 22147 RVA: 0x001D3110 File Offset: 0x001D1310
			// (set) Token: 0x06005684 RID: 22148 RVA: 0x001D3138 File Offset: 0x001D1338
			public unsafe int hash_coll
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.bucket.NativeFieldInfoPtr_hash_coll);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.bucket.NativeFieldInfoPtr_hash_coll)) = value;
				}
			}

			// Token: 0x040048E7 RID: 18663
			private static readonly IntPtr NativeFieldInfoPtr_key;

			// Token: 0x040048E8 RID: 18664
			private static readonly IntPtr NativeFieldInfoPtr_val;

			// Token: 0x040048E9 RID: 18665
			private static readonly IntPtr NativeFieldInfoPtr_hash_coll;
		}

		// Token: 0x020006E8 RID: 1768
		[Serializable]
		public class KeyCollection : Object
		{
			// Token: 0x06005685 RID: 22149 RVA: 0x001D315C File Offset: 0x001D135C
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe KeyCollection(Hashtable hashtable)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Hashtable.KeyCollection>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(hashtable);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.KeyCollection.NativeMethodInfoPtr__ctor_Internal_Void_Hashtable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005686 RID: 22150 RVA: 0x001D31C0 File Offset: 0x001D13C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358206, XrefRangeEnd = 1358209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void CopyTo(Array array, int arrayIndex)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.KeyCollection.NativeMethodInfoPtr_CopyTo_Public_Virtual_New_Void_Array_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005687 RID: 22151 RVA: 0x001D3238 File Offset: 0x001D1438
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358209, XrefRangeEnd = 1358215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IEnumerator GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.KeyCollection.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_New_IEnumerator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x170015E7 RID: 5607
			// (get) Token: 0x06005688 RID: 22152 RVA: 0x001D329C File Offset: 0x001D149C
			public unsafe virtual bool IsSynchronized
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.KeyCollection.NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170015E8 RID: 5608
			// (get) Token: 0x06005689 RID: 22153 RVA: 0x001D32F8 File Offset: 0x001D14F8
			public unsafe virtual Object SyncRoot
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358215, XrefRangeEnd = 1358216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.KeyCollection.NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x170015E9 RID: 5609
			// (get) Token: 0x0600568A RID: 22154 RVA: 0x001D335C File Offset: 0x001D155C
			public unsafe virtual int Count
			{
				[CallerCount(167)]
				[CachedScanResults(RefRangeStart = 726975, RefRangeEnd = 727142, XrefRangeStart = 726975, XrefRangeEnd = 727142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.KeyCollection.NativeMethodInfoPtr_get_Count_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600568B RID: 22155 RVA: 0x001D33B8 File Offset: 0x001D15B8
			// Note: this type is marked as 'beforefieldinit'.
			static KeyCollection()
			{
				Il2CppClassPointerStore<Hashtable.KeyCollection>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "KeyCollection");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Hashtable.KeyCollection>.NativeClassPtr);
				Hashtable.KeyCollection.NativeFieldInfoPtr__hashtable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable.KeyCollection>.NativeClassPtr, "_hashtable");
				Hashtable.KeyCollection.NativeMethodInfoPtr__ctor_Internal_Void_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.KeyCollection>.NativeClassPtr, 100674837);
				Hashtable.KeyCollection.NativeMethodInfoPtr_CopyTo_Public_Virtual_New_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.KeyCollection>.NativeClassPtr, 100674838);
				Hashtable.KeyCollection.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.KeyCollection>.NativeClassPtr, 100674839);
				Hashtable.KeyCollection.NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.KeyCollection>.NativeClassPtr, 100674840);
				Hashtable.KeyCollection.NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.KeyCollection>.NativeClassPtr, 100674841);
				Hashtable.KeyCollection.NativeMethodInfoPtr_get_Count_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.KeyCollection>.NativeClassPtr, 100674842);
			}

			// Token: 0x0600568C RID: 22156 RVA: 0x0000215C File Offset: 0x0000035C
			public KeyCollection(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170015E6 RID: 5606
			// (get) Token: 0x0600568D RID: 22157 RVA: 0x001D3470 File Offset: 0x001D1670
			// (set) Token: 0x0600568E RID: 22158 RVA: 0x001D34A4 File Offset: 0x001D16A4
			public unsafe Hashtable _hashtable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.KeyCollection.NativeFieldInfoPtr__hashtable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.KeyCollection.NativeFieldInfoPtr__hashtable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040048EA RID: 18666
			private static readonly IntPtr NativeFieldInfoPtr__hashtable;

			// Token: 0x040048EB RID: 18667
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Hashtable_0;

			// Token: 0x040048EC RID: 18668
			private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_New_Void_Array_Int32_0;

			// Token: 0x040048ED RID: 18669
			private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_New_IEnumerator_0;

			// Token: 0x040048EE RID: 18670
			private static readonly IntPtr NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_New_get_Boolean_0;

			// Token: 0x040048EF RID: 18671
			private static readonly IntPtr NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_New_get_Object_0;

			// Token: 0x040048F0 RID: 18672
			private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_New_get_Int32_0;
		}

		// Token: 0x020006E9 RID: 1769
		[Serializable]
		public class ValueCollection : Object
		{
			// Token: 0x0600568F RID: 22159 RVA: 0x001D34CC File Offset: 0x001D16CC
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValueCollection(Hashtable hashtable)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Hashtable.ValueCollection>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(hashtable);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.ValueCollection.NativeMethodInfoPtr__ctor_Internal_Void_Hashtable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005690 RID: 22160 RVA: 0x001D3530 File Offset: 0x001D1730
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358216, XrefRangeEnd = 1358219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void CopyTo(Array array, int arrayIndex)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.ValueCollection.NativeMethodInfoPtr_CopyTo_Public_Virtual_New_Void_Array_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005691 RID: 22161 RVA: 0x001D35A8 File Offset: 0x001D17A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358219, XrefRangeEnd = 1358225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IEnumerator GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.ValueCollection.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_New_IEnumerator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x170015EB RID: 5611
			// (get) Token: 0x06005692 RID: 22162 RVA: 0x001D360C File Offset: 0x001D180C
			public unsafe virtual bool IsSynchronized
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.ValueCollection.NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170015EC RID: 5612
			// (get) Token: 0x06005693 RID: 22163 RVA: 0x001D3668 File Offset: 0x001D1868
			public unsafe virtual Object SyncRoot
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.ValueCollection.NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x170015ED RID: 5613
			// (get) Token: 0x06005694 RID: 22164 RVA: 0x001D36CC File Offset: 0x001D18CC
			public unsafe virtual int Count
			{
				[CallerCount(167)]
				[CachedScanResults(RefRangeStart = 726975, RefRangeEnd = 727142, XrefRangeStart = 726975, XrefRangeEnd = 727142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.ValueCollection.NativeMethodInfoPtr_get_Count_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06005695 RID: 22165 RVA: 0x001D3728 File Offset: 0x001D1928
			// Note: this type is marked as 'beforefieldinit'.
			static ValueCollection()
			{
				Il2CppClassPointerStore<Hashtable.ValueCollection>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "ValueCollection");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Hashtable.ValueCollection>.NativeClassPtr);
				Hashtable.ValueCollection.NativeFieldInfoPtr__hashtable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable.ValueCollection>.NativeClassPtr, "_hashtable");
				Hashtable.ValueCollection.NativeMethodInfoPtr__ctor_Internal_Void_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.ValueCollection>.NativeClassPtr, 100674843);
				Hashtable.ValueCollection.NativeMethodInfoPtr_CopyTo_Public_Virtual_New_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.ValueCollection>.NativeClassPtr, 100674844);
				Hashtable.ValueCollection.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.ValueCollection>.NativeClassPtr, 100674845);
				Hashtable.ValueCollection.NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.ValueCollection>.NativeClassPtr, 100674846);
				Hashtable.ValueCollection.NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.ValueCollection>.NativeClassPtr, 100674847);
				Hashtable.ValueCollection.NativeMethodInfoPtr_get_Count_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.ValueCollection>.NativeClassPtr, 100674848);
			}

			// Token: 0x06005696 RID: 22166 RVA: 0x0000215C File Offset: 0x0000035C
			public ValueCollection(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170015EA RID: 5610
			// (get) Token: 0x06005697 RID: 22167 RVA: 0x001D37E0 File Offset: 0x001D19E0
			// (set) Token: 0x06005698 RID: 22168 RVA: 0x001D3814 File Offset: 0x001D1A14
			public unsafe Hashtable _hashtable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.ValueCollection.NativeFieldInfoPtr__hashtable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.ValueCollection.NativeFieldInfoPtr__hashtable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040048F1 RID: 18673
			private static readonly IntPtr NativeFieldInfoPtr__hashtable;

			// Token: 0x040048F2 RID: 18674
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Hashtable_0;

			// Token: 0x040048F3 RID: 18675
			private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_New_Void_Array_Int32_0;

			// Token: 0x040048F4 RID: 18676
			private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_New_IEnumerator_0;

			// Token: 0x040048F5 RID: 18677
			private static readonly IntPtr NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_New_get_Boolean_0;

			// Token: 0x040048F6 RID: 18678
			private static readonly IntPtr NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_New_get_Object_0;

			// Token: 0x040048F7 RID: 18679
			private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_New_get_Int32_0;
		}

		// Token: 0x020006EA RID: 1770
		[Serializable]
		public class SyncHashtable : Hashtable
		{
			// Token: 0x06005699 RID: 22169 RVA: 0x001D383C File Offset: 0x001D1A3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358225, XrefRangeEnd = 1358227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SyncHashtable(Hashtable table)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.SyncHashtable.NativeMethodInfoPtr__ctor_Internal_Void_Hashtable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600569A RID: 22170 RVA: 0x001D38A0 File Offset: 0x001D1AA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358227, XrefRangeEnd = 1358234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SyncHashtable(SerializationInfo info, StreamingContext context)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.SyncHashtable.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600569B RID: 22171 RVA: 0x001D3920 File Offset: 0x001D1B20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358234, XrefRangeEnd = 1358240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void GetObjectData(SerializationInfo info, StreamingContext context)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.SyncHashtable.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170015EF RID: 5615
			// (get) Token: 0x0600569C RID: 22172 RVA: 0x001D39A4 File Offset: 0x001D1BA4
			public unsafe override int Count
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358240, XrefRangeEnd = 1358241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.SyncHashtable.NativeMethodInfoPtr_get_Count_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170015F0 RID: 5616
			// (get) Token: 0x0600569D RID: 22173 RVA: 0x001D3A00 File Offset: 0x001D1C00
			public unsafe override bool IsReadOnly
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358241, XrefRangeEnd = 1358242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.SyncHashtable.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170015F1 RID: 5617
			// (get) Token: 0x0600569E RID: 22174 RVA: 0x001D3A5C File Offset: 0x001D1C5C
			public unsafe override bool IsSynchronized
			{
				[CallerCount(21)]
				[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.SyncHashtable.NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170015F2 RID: 5618
			public unsafe override Object this[Object key]
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358242, XrefRangeEnd = 1358243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.SyncHashtable.NativeMethodInfoPtr_get_Item_Public_Virtual_get_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358243, XrefRangeEnd = 1358247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.SyncHashtable.NativeMethodInfoPtr_set_Item_Public_Virtual_set_Void_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x170015F3 RID: 5619
			// (get) Token: 0x060056A1 RID: 22177 RVA: 0x001D3BAC File Offset: 0x001D1DAC
			public unsafe override Object SyncRoot
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358247, XrefRangeEnd = 1358248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.SyncHashtable.NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060056A2 RID: 22178 RVA: 0x001D3C10 File Offset: 0x001D1E10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358248, XrefRangeEnd = 1358252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Add(Object key, Object value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.SyncHashtable.NativeMethodInfoPtr_Add_Public_Virtual_Void_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060056A3 RID: 22179 RVA: 0x001D3C8C File Offset: 0x001D1E8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358252, XrefRangeEnd = 1358256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Clear()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.SyncHashtable.NativeMethodInfoPtr_Clear_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060056A4 RID: 22180 RVA: 0x001D3CDC File Offset: 0x001D1EDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358256, XrefRangeEnd = 1358257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Contains(Object key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.SyncHashtable.NativeMethodInfoPtr_Contains_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060056A5 RID: 22181 RVA: 0x001D3D50 File Offset: 0x001D1F50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358257, XrefRangeEnd = 1358266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool ContainsKey(Object key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.SyncHashtable.NativeMethodInfoPtr_ContainsKey_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060056A6 RID: 22182 RVA: 0x001D3DC4 File Offset: 0x001D1FC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358266, XrefRangeEnd = 1358270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool ContainsValue(Object key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.SyncHashtable.NativeMethodInfoPtr_ContainsValue_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060056A7 RID: 22183 RVA: 0x001D3E38 File Offset: 0x001D2038
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358270, XrefRangeEnd = 1358274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void CopyTo(Array array, int arrayIndex)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.SyncHashtable.NativeMethodInfoPtr_CopyTo_Public_Virtual_Void_Array_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060056A8 RID: 22184 RVA: 0x001D3EB0 File Offset: 0x001D20B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358274, XrefRangeEnd = 1358285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Object Clone()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.SyncHashtable.NativeMethodInfoPtr_Clone_Public_Virtual_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x060056A9 RID: 22185 RVA: 0x001D3F14 File Offset: 0x001D2114
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358285, XrefRangeEnd = 1358286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public new unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.SyncHashtable.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060056AA RID: 22186 RVA: 0x001D3F6C File Offset: 0x001D216C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override IDictionaryEnumerator GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.SyncHashtable.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_IDictionaryEnumerator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionaryEnumerator>(intPtr3) : null;
			}

			// Token: 0x170015F4 RID: 5620
			// (get) Token: 0x060056AB RID: 22187 RVA: 0x001D3FD0 File Offset: 0x001D21D0
			public unsafe override ICollection Keys
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358286, XrefRangeEnd = 1358290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.SyncHashtable.NativeMethodInfoPtr_get_Keys_Public_Virtual_get_ICollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr3) : null;
				}
			}

			// Token: 0x170015F5 RID: 5621
			// (get) Token: 0x060056AC RID: 22188 RVA: 0x001D4034 File Offset: 0x001D2234
			public unsafe override ICollection Values
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358290, XrefRangeEnd = 1358294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.SyncHashtable.NativeMethodInfoPtr_get_Values_Public_Virtual_get_ICollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr3) : null;
				}
			}

			// Token: 0x060056AD RID: 22189 RVA: 0x001D4098 File Offset: 0x001D2298
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358294, XrefRangeEnd = 1358298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Remove(Object key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.SyncHashtable.NativeMethodInfoPtr_Remove_Public_Virtual_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060056AE RID: 22190 RVA: 0x001D40FC File Offset: 0x001D22FC
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void OnDeserialization(Object sender)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.SyncHashtable.NativeMethodInfoPtr_OnDeserialization_Public_Virtual_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060056AF RID: 22191 RVA: 0x001D4160 File Offset: 0x001D2360
			// Note: this type is marked as 'beforefieldinit'.
			static SyncHashtable()
			{
				Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "SyncHashtable");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr);
				Hashtable.SyncHashtable.NativeFieldInfoPtr__table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, "_table");
				Hashtable.SyncHashtable.NativeMethodInfoPtr__ctor_Internal_Void_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674849);
				Hashtable.SyncHashtable.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674850);
				Hashtable.SyncHashtable.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674851);
				Hashtable.SyncHashtable.NativeMethodInfoPtr_get_Count_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674852);
				Hashtable.SyncHashtable.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674853);
				Hashtable.SyncHashtable.NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674854);
				Hashtable.SyncHashtable.NativeMethodInfoPtr_get_Item_Public_Virtual_get_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674855);
				Hashtable.SyncHashtable.NativeMethodInfoPtr_set_Item_Public_Virtual_set_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674856);
				Hashtable.SyncHashtable.NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674857);
				Hashtable.SyncHashtable.NativeMethodInfoPtr_Add_Public_Virtual_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674858);
				Hashtable.SyncHashtable.NativeMethodInfoPtr_Clear_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674859);
				Hashtable.SyncHashtable.NativeMethodInfoPtr_Contains_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674860);
				Hashtable.SyncHashtable.NativeMethodInfoPtr_ContainsKey_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674861);
				Hashtable.SyncHashtable.NativeMethodInfoPtr_ContainsValue_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674862);
				Hashtable.SyncHashtable.NativeMethodInfoPtr_CopyTo_Public_Virtual_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674863);
				Hashtable.SyncHashtable.NativeMethodInfoPtr_Clone_Public_Virtual_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674864);
				Hashtable.SyncHashtable.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674865);
				Hashtable.SyncHashtable.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_IDictionaryEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674866);
				Hashtable.SyncHashtable.NativeMethodInfoPtr_get_Keys_Public_Virtual_get_ICollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674867);
				Hashtable.SyncHashtable.NativeMethodInfoPtr_get_Values_Public_Virtual_get_ICollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674868);
				Hashtable.SyncHashtable.NativeMethodInfoPtr_Remove_Public_Virtual_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674869);
				Hashtable.SyncHashtable.NativeMethodInfoPtr_OnDeserialization_Public_Virtual_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.SyncHashtable>.NativeClassPtr, 100674870);
			}

			// Token: 0x060056B0 RID: 22192 RVA: 0x001D4357 File Offset: 0x001D2557
			public SyncHashtable(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170015EE RID: 5614
			// (get) Token: 0x060056B1 RID: 22193 RVA: 0x001D4360 File Offset: 0x001D2560
			// (set) Token: 0x060056B2 RID: 22194 RVA: 0x001D4394 File Offset: 0x001D2594
			public unsafe Hashtable _table
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.SyncHashtable.NativeFieldInfoPtr__table);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.SyncHashtable.NativeFieldInfoPtr__table), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040048F8 RID: 18680
			private static readonly IntPtr NativeFieldInfoPtr__table;

			// Token: 0x040048F9 RID: 18681
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Hashtable_0;

			// Token: 0x040048FA RID: 18682
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0;

			// Token: 0x040048FB RID: 18683
			private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0;

			// Token: 0x040048FC RID: 18684
			private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_get_Int32_0;

			// Token: 0x040048FD RID: 18685
			private static readonly IntPtr NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_get_Boolean_0;

			// Token: 0x040048FE RID: 18686
			private static readonly IntPtr NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_get_Boolean_0;

			// Token: 0x040048FF RID: 18687
			private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_get_Object_Object_0;

			// Token: 0x04004900 RID: 18688
			private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_Virtual_set_Void_Object_Object_0;

			// Token: 0x04004901 RID: 18689
			private static readonly IntPtr NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_get_Object_0;

			// Token: 0x04004902 RID: 18690
			private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Virtual_Void_Object_Object_0;

			// Token: 0x04004903 RID: 18691
			private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Virtual_Void_0;

			// Token: 0x04004904 RID: 18692
			private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Virtual_Boolean_Object_0;

			// Token: 0x04004905 RID: 18693
			private static readonly IntPtr NativeMethodInfoPtr_ContainsKey_Public_Virtual_Boolean_Object_0;

			// Token: 0x04004906 RID: 18694
			private static readonly IntPtr NativeMethodInfoPtr_ContainsValue_Public_Virtual_Boolean_Object_0;

			// Token: 0x04004907 RID: 18695
			private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_Void_Array_Int32_0;

			// Token: 0x04004908 RID: 18696
			private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_Object_0;

			// Token: 0x04004909 RID: 18697
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

			// Token: 0x0400490A RID: 18698
			private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_IDictionaryEnumerator_0;

			// Token: 0x0400490B RID: 18699
			private static readonly IntPtr NativeMethodInfoPtr_get_Keys_Public_Virtual_get_ICollection_0;

			// Token: 0x0400490C RID: 18700
			private static readonly IntPtr NativeMethodInfoPtr_get_Values_Public_Virtual_get_ICollection_0;

			// Token: 0x0400490D RID: 18701
			private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Virtual_Void_Object_0;

			// Token: 0x0400490E RID: 18702
			private static readonly IntPtr NativeMethodInfoPtr_OnDeserialization_Public_Virtual_Void_Object_0;
		}

		// Token: 0x020006EB RID: 1771
		[Serializable]
		public class HashtableEnumerator : Object
		{
			// Token: 0x060056B3 RID: 22195 RVA: 0x001D43BC File Offset: 0x001D25BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358298, XrefRangeEnd = 1358301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe HashtableEnumerator(Hashtable hashtable, int getObjRetType)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Hashtable.HashtableEnumerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(hashtable);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref getObjRetType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.HashtableEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_Hashtable_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060056B4 RID: 22196 RVA: 0x001D4434 File Offset: 0x001D2634
			[CallerCount(107)]
			[CachedScanResults(RefRangeStart = 276925, RefRangeEnd = 277032, XrefRangeStart = 276925, XrefRangeEnd = 277032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual Object Clone()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hashtable.HashtableEnumerator.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x170015FD RID: 5629
			// (get) Token: 0x060056B5 RID: 22197 RVA: 0x001D448C File Offset: 0x001D268C
			public unsafe virtual Object Key
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.HashtableEnumerator.NativeMethodInfoPtr_get_Key_Public_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060056B6 RID: 22198 RVA: 0x001D44F0 File Offset: 0x001D26F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358301, XrefRangeEnd = 1358304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.HashtableEnumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170015FE RID: 5630
			// (get) Token: 0x060056B7 RID: 22199 RVA: 0x001D454C File Offset: 0x001D274C
			public unsafe virtual DictionaryEntry Entry
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358304, XrefRangeEnd = 1358306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.HashtableEnumerator.NativeMethodInfoPtr_get_Entry_Public_Virtual_New_get_DictionaryEntry_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new DictionaryEntry(intPtr);
				}
			}

			// Token: 0x170015FF RID: 5631
			// (get) Token: 0x060056B8 RID: 22200 RVA: 0x001D45A4 File Offset: 0x001D27A4
			public unsafe virtual Object Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358306, XrefRangeEnd = 1358311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.HashtableEnumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x17001600 RID: 5632
			// (get) Token: 0x060056B9 RID: 22201 RVA: 0x001D4608 File Offset: 0x001D2808
			public unsafe virtual Object Value
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.HashtableEnumerator.NativeMethodInfoPtr_get_Value_Public_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060056BA RID: 22202 RVA: 0x001D466C File Offset: 0x001D286C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358311, XrefRangeEnd = 1358322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Hashtable.HashtableEnumerator.NativeMethodInfoPtr_Reset_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060056BB RID: 22203 RVA: 0x001D46BC File Offset: 0x001D28BC
			// Note: this type is marked as 'beforefieldinit'.
			static HashtableEnumerator()
			{
				Il2CppClassPointerStore<Hashtable.HashtableEnumerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "HashtableEnumerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Hashtable.HashtableEnumerator>.NativeClassPtr);
				Hashtable.HashtableEnumerator.NativeFieldInfoPtr__hashtable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable.HashtableEnumerator>.NativeClassPtr, "_hashtable");
				Hashtable.HashtableEnumerator.NativeFieldInfoPtr__bucket = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable.HashtableEnumerator>.NativeClassPtr, "_bucket");
				Hashtable.HashtableEnumerator.NativeFieldInfoPtr__version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable.HashtableEnumerator>.NativeClassPtr, "_version");
				Hashtable.HashtableEnumerator.NativeFieldInfoPtr__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable.HashtableEnumerator>.NativeClassPtr, "_current");
				Hashtable.HashtableEnumerator.NativeFieldInfoPtr__getObjectRetType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable.HashtableEnumerator>.NativeClassPtr, "_getObjectRetType");
				Hashtable.HashtableEnumerator.NativeFieldInfoPtr__currentKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable.HashtableEnumerator>.NativeClassPtr, "_currentKey");
				Hashtable.HashtableEnumerator.NativeFieldInfoPtr__currentValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hashtable.HashtableEnumerator>.NativeClassPtr, "_currentValue");
				Hashtable.HashtableEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_Hashtable_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.HashtableEnumerator>.NativeClassPtr, 100674871);
				Hashtable.HashtableEnumerator.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.HashtableEnumerator>.NativeClassPtr, 100674872);
				Hashtable.HashtableEnumerator.NativeMethodInfoPtr_get_Key_Public_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.HashtableEnumerator>.NativeClassPtr, 100674873);
				Hashtable.HashtableEnumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.HashtableEnumerator>.NativeClassPtr, 100674874);
				Hashtable.HashtableEnumerator.NativeMethodInfoPtr_get_Entry_Public_Virtual_New_get_DictionaryEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.HashtableEnumerator>.NativeClassPtr, 100674875);
				Hashtable.HashtableEnumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.HashtableEnumerator>.NativeClassPtr, 100674876);
				Hashtable.HashtableEnumerator.NativeMethodInfoPtr_get_Value_Public_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.HashtableEnumerator>.NativeClassPtr, 100674877);
				Hashtable.HashtableEnumerator.NativeMethodInfoPtr_Reset_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hashtable.HashtableEnumerator>.NativeClassPtr, 100674878);
			}

			// Token: 0x060056BC RID: 22204 RVA: 0x0000215C File Offset: 0x0000035C
			public HashtableEnumerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170015F6 RID: 5622
			// (get) Token: 0x060056BD RID: 22205 RVA: 0x001D4814 File Offset: 0x001D2A14
			// (set) Token: 0x060056BE RID: 22206 RVA: 0x001D4848 File Offset: 0x001D2A48
			public unsafe Hashtable _hashtable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.HashtableEnumerator.NativeFieldInfoPtr__hashtable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.HashtableEnumerator.NativeFieldInfoPtr__hashtable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170015F7 RID: 5623
			// (get) Token: 0x060056BF RID: 22207 RVA: 0x001D4870 File Offset: 0x001D2A70
			// (set) Token: 0x060056C0 RID: 22208 RVA: 0x001D4898 File Offset: 0x001D2A98
			public unsafe int _bucket
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.HashtableEnumerator.NativeFieldInfoPtr__bucket);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.HashtableEnumerator.NativeFieldInfoPtr__bucket)) = value;
				}
			}

			// Token: 0x170015F8 RID: 5624
			// (get) Token: 0x060056C1 RID: 22209 RVA: 0x001D48BC File Offset: 0x001D2ABC
			// (set) Token: 0x060056C2 RID: 22210 RVA: 0x001D48E4 File Offset: 0x001D2AE4
			public unsafe int _version
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.HashtableEnumerator.NativeFieldInfoPtr__version);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.HashtableEnumerator.NativeFieldInfoPtr__version)) = value;
				}
			}

			// Token: 0x170015F9 RID: 5625
			// (get) Token: 0x060056C3 RID: 22211 RVA: 0x001D4908 File Offset: 0x001D2B08
			// (set) Token: 0x060056C4 RID: 22212 RVA: 0x001D4930 File Offset: 0x001D2B30
			public unsafe bool _current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.HashtableEnumerator.NativeFieldInfoPtr__current);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.HashtableEnumerator.NativeFieldInfoPtr__current)) = value;
				}
			}

			// Token: 0x170015FA RID: 5626
			// (get) Token: 0x060056C5 RID: 22213 RVA: 0x001D4954 File Offset: 0x001D2B54
			// (set) Token: 0x060056C6 RID: 22214 RVA: 0x001D497C File Offset: 0x001D2B7C
			public unsafe int _getObjectRetType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.HashtableEnumerator.NativeFieldInfoPtr__getObjectRetType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.HashtableEnumerator.NativeFieldInfoPtr__getObjectRetType)) = value;
				}
			}

			// Token: 0x170015FB RID: 5627
			// (get) Token: 0x060056C7 RID: 22215 RVA: 0x001D49A0 File Offset: 0x001D2BA0
			// (set) Token: 0x060056C8 RID: 22216 RVA: 0x001D49D4 File Offset: 0x001D2BD4
			public unsafe Object _currentKey
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.HashtableEnumerator.NativeFieldInfoPtr__currentKey);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.HashtableEnumerator.NativeFieldInfoPtr__currentKey), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170015FC RID: 5628
			// (get) Token: 0x060056C9 RID: 22217 RVA: 0x001D49FC File Offset: 0x001D2BFC
			// (set) Token: 0x060056CA RID: 22218 RVA: 0x001D4A30 File Offset: 0x001D2C30
			public unsafe Object _currentValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.HashtableEnumerator.NativeFieldInfoPtr__currentValue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Hashtable.HashtableEnumerator.NativeFieldInfoPtr__currentValue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400490F RID: 18703
			private static readonly IntPtr NativeFieldInfoPtr__hashtable;

			// Token: 0x04004910 RID: 18704
			private static readonly IntPtr NativeFieldInfoPtr__bucket;

			// Token: 0x04004911 RID: 18705
			private static readonly IntPtr NativeFieldInfoPtr__version;

			// Token: 0x04004912 RID: 18706
			private static readonly IntPtr NativeFieldInfoPtr__current;

			// Token: 0x04004913 RID: 18707
			private static readonly IntPtr NativeFieldInfoPtr__getObjectRetType;

			// Token: 0x04004914 RID: 18708
			private static readonly IntPtr NativeFieldInfoPtr__currentKey;

			// Token: 0x04004915 RID: 18709
			private static readonly IntPtr NativeFieldInfoPtr__currentValue;

			// Token: 0x04004916 RID: 18710
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Hashtable_Int32_0;

			// Token: 0x04004917 RID: 18711
			private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0;

			// Token: 0x04004918 RID: 18712
			private static readonly IntPtr NativeMethodInfoPtr_get_Key_Public_Virtual_New_get_Object_0;

			// Token: 0x04004919 RID: 18713
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_New_Boolean_0;

			// Token: 0x0400491A RID: 18714
			private static readonly IntPtr NativeMethodInfoPtr_get_Entry_Public_Virtual_New_get_DictionaryEntry_0;

			// Token: 0x0400491B RID: 18715
			private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_Virtual_New_get_Object_0;

			// Token: 0x0400491C RID: 18716
			private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_Virtual_New_get_Object_0;

			// Token: 0x0400491D RID: 18717
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_New_Void_0;
		}

		// Token: 0x020006EC RID: 1772
		public class HashtableDebugView : Object
		{
			// Token: 0x060056CB RID: 22219 RVA: 0x001D4A55 File Offset: 0x001D2C55
			// Note: this type is marked as 'beforefieldinit'.
			static HashtableDebugView()
			{
				Il2CppClassPointerStore<Hashtable.HashtableDebugView>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Hashtable>.NativeClassPtr, "HashtableDebugView");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Hashtable.HashtableDebugView>.NativeClassPtr);
			}

			// Token: 0x060056CC RID: 22220 RVA: 0x0000215C File Offset: 0x0000035C
			public HashtableDebugView(IntPtr pointer)
				: base(pointer)
			{
			}
		}
	}
}

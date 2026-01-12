using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000398 RID: 920
	public class InstanceDataCollectionCollection : DictionaryBase
	{
		// Token: 0x0600337D RID: 13181 RVA: 0x00105A34 File Offset: 0x00103C34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620096, XrefRangeEnd = 620099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InstanceDataCollectionCollection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InstanceDataCollectionCollection>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstanceDataCollectionCollection.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000FBA RID: 4026
		public unsafe InstanceDataCollection this[string counterName]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620099, XrefRangeEnd = 620102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(counterName);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstanceDataCollectionCollection.NativeMethodInfoPtr_get_Item_Public_get_InstanceDataCollection_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<InstanceDataCollection>(intPtr3) : null;
				}
			}
		}

		// Token: 0x17000FBB RID: 4027
		// (get) Token: 0x0600337F RID: 13183 RVA: 0x00105AF0 File Offset: 0x00103CF0
		public unsafe ICollection Keys
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620102, XrefRangeEnd = 620105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstanceDataCollectionCollection.NativeMethodInfoPtr_get_Keys_Public_get_ICollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr3) : null;
			}
		}

		// Token: 0x17000FBC RID: 4028
		// (get) Token: 0x06003380 RID: 13184 RVA: 0x00105B48 File Offset: 0x00103D48
		public unsafe ICollection Values
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620105, XrefRangeEnd = 620108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstanceDataCollectionCollection.NativeMethodInfoPtr_get_Values_Public_get_ICollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr3) : null;
			}
		}

		// Token: 0x06003381 RID: 13185 RVA: 0x00105BA0 File Offset: 0x00103DA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620108, XrefRangeEnd = 620111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Contains(string counterName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(counterName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstanceDataCollectionCollection.NativeMethodInfoPtr_Contains_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003382 RID: 13186 RVA: 0x00105C08 File Offset: 0x00103E08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620111, XrefRangeEnd = 620114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(Il2CppReferenceArray<InstanceDataCollection> counters, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(counters);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstanceDataCollectionCollection.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_InstanceDataCollection_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003383 RID: 13187 RVA: 0x00105C74 File Offset: 0x00103E74
		// Note: this type is marked as 'beforefieldinit'.
		static InstanceDataCollectionCollection()
		{
			Il2CppClassPointerStore<InstanceDataCollectionCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "InstanceDataCollectionCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InstanceDataCollectionCollection>.NativeClassPtr);
			InstanceDataCollectionCollection.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstanceDataCollectionCollection>.NativeClassPtr, 100669661);
			InstanceDataCollectionCollection.NativeMethodInfoPtr_get_Item_Public_get_InstanceDataCollection_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstanceDataCollectionCollection>.NativeClassPtr, 100669662);
			InstanceDataCollectionCollection.NativeMethodInfoPtr_get_Keys_Public_get_ICollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstanceDataCollectionCollection>.NativeClassPtr, 100669663);
			InstanceDataCollectionCollection.NativeMethodInfoPtr_get_Values_Public_get_ICollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstanceDataCollectionCollection>.NativeClassPtr, 100669664);
			InstanceDataCollectionCollection.NativeMethodInfoPtr_Contains_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstanceDataCollectionCollection>.NativeClassPtr, 100669665);
			InstanceDataCollectionCollection.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_InstanceDataCollection_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstanceDataCollectionCollection>.NativeClassPtr, 100669666);
		}

		// Token: 0x06003384 RID: 13188 RVA: 0x00105A28 File Offset: 0x00103C28
		public InstanceDataCollectionCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040027E8 RID: 10216
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040027E9 RID: 10217
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_InstanceDataCollection_String_0;

		// Token: 0x040027EA RID: 10218
		private static readonly IntPtr NativeMethodInfoPtr_get_Keys_Public_get_ICollection_0;

		// Token: 0x040027EB RID: 10219
		private static readonly IntPtr NativeMethodInfoPtr_get_Values_Public_get_ICollection_0;

		// Token: 0x040027EC RID: 10220
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Boolean_String_0;

		// Token: 0x040027ED RID: 10221
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_InstanceDataCollection_Int32_0;
	}
}

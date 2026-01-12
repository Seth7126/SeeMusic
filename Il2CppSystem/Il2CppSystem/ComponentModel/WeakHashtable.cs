using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002FC RID: 764
	public sealed class WeakHashtable : Hashtable
	{
		// Token: 0x06002C50 RID: 11344 RVA: 0x000DE810 File Offset: 0x000DCA10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615214, XrefRangeEnd = 615219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WeakHashtable()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WeakHashtable>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeakHashtable.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C51 RID: 11345 RVA: 0x000DE85C File Offset: 0x000DCA5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615219, XrefRangeEnd = 615220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeakHashtable.NativeMethodInfoPtr_Clear_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C52 RID: 11346 RVA: 0x000DE8A0 File Offset: 0x000DCAA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615220, XrefRangeEnd = 615230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Remove(Object key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeakHashtable.NativeMethodInfoPtr_Remove_Public_Virtual_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002C53 RID: 11347 RVA: 0x000DE8FC File Offset: 0x000DCAFC
		// Note: this type is marked as 'beforefieldinit'.
		static WeakHashtable()
		{
			Il2CppClassPointerStore<WeakHashtable>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "WeakHashtable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WeakHashtable>.NativeClassPtr);
			WeakHashtable.NativeFieldInfoPtr__comparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeakHashtable>.NativeClassPtr, "_comparer");
			WeakHashtable.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeakHashtable>.NativeClassPtr, 100668631);
			WeakHashtable.NativeMethodInfoPtr_Clear_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeakHashtable>.NativeClassPtr, 100668632);
			WeakHashtable.NativeMethodInfoPtr_Remove_Public_Virtual_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeakHashtable>.NativeClassPtr, 100668633);
		}

		// Token: 0x06002C54 RID: 11348 RVA: 0x000DE97C File Offset: 0x000DCB7C
		public WeakHashtable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x06002C55 RID: 11349 RVA: 0x000DE988 File Offset: 0x000DCB88
		// (set) Token: 0x06002C56 RID: 11350 RVA: 0x000DE9B3 File Offset: 0x000DCBB3
		public unsafe static IEqualityComparer _comparer
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WeakHashtable.NativeFieldInfoPtr__comparer, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEqualityComparer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WeakHashtable.NativeFieldInfoPtr__comparer, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040022A6 RID: 8870
		private static readonly IntPtr NativeFieldInfoPtr__comparer;

		// Token: 0x040022A7 RID: 8871
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x040022A8 RID: 8872
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Virtual_Void_0;

		// Token: 0x040022A9 RID: 8873
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Virtual_Void_Object_0;

		// Token: 0x020002FD RID: 765
		public class WeakKeyComparer : Object
		{
			// Token: 0x06002C57 RID: 11351 RVA: 0x000DE9C8 File Offset: 0x000DCBC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615209, XrefRangeEnd = 615213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool System_Collections_IEqualityComparer_Equals(Object x, Object y)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeakHashtable.WeakKeyComparer.NativeMethodInfoPtr_System_Collections_IEqualityComparer_Equals_Private_Virtual_Final_New_Boolean_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002C58 RID: 11352 RVA: 0x000DEA48 File Offset: 0x000DCC48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615213, XrefRangeEnd = 615214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int System_Collections_IEqualityComparer_GetHashCode(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeakHashtable.WeakKeyComparer.NativeMethodInfoPtr_System_Collections_IEqualityComparer_GetHashCode_Private_Virtual_Final_New_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002C59 RID: 11353 RVA: 0x000DEAB0 File Offset: 0x000DCCB0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WeakKeyComparer()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WeakHashtable.WeakKeyComparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeakHashtable.WeakKeyComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002C5A RID: 11354 RVA: 0x000DEAFC File Offset: 0x000DCCFC
			// Note: this type is marked as 'beforefieldinit'.
			static WeakKeyComparer()
			{
				Il2CppClassPointerStore<WeakHashtable.WeakKeyComparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WeakHashtable>.NativeClassPtr, "WeakKeyComparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WeakHashtable.WeakKeyComparer>.NativeClassPtr);
				WeakHashtable.WeakKeyComparer.NativeMethodInfoPtr_System_Collections_IEqualityComparer_Equals_Private_Virtual_Final_New_Boolean_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeakHashtable.WeakKeyComparer>.NativeClassPtr, 100668635);
				WeakHashtable.WeakKeyComparer.NativeMethodInfoPtr_System_Collections_IEqualityComparer_GetHashCode_Private_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeakHashtable.WeakKeyComparer>.NativeClassPtr, 100668636);
				WeakHashtable.WeakKeyComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeakHashtable.WeakKeyComparer>.NativeClassPtr, 100668637);
			}

			// Token: 0x06002C5B RID: 11355 RVA: 0x0000257C File Offset: 0x0000077C
			public WeakKeyComparer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040022AA RID: 8874
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEqualityComparer_Equals_Private_Virtual_Final_New_Boolean_Object_Object_0;

			// Token: 0x040022AB RID: 8875
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEqualityComparer_GetHashCode_Private_Virtual_Final_New_Int32_Object_0;

			// Token: 0x040022AC RID: 8876
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}

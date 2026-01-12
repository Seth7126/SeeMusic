using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000045 RID: 69
	public class BidirectionalDictionary<TFirst, TSecond> : Object
	{
		// Token: 0x060003C1 RID: 961 RVA: 0x00015CC8 File Offset: 0x00013EC8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 881940, RefRangeEnd = 881942, XrefRangeStart = 881930, XrefRangeEnd = 881940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BidirectionalDictionary(IEqualityComparer<TFirst> firstEqualityComparer, IEqualityComparer<TSecond> secondEqualityComparer, string duplicateFirstErrorMessage, string duplicateSecondErrorMessage)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BidirectionalDictionary<TFirst, TSecond>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(firstEqualityComparer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(secondEqualityComparer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(duplicateFirstErrorMessage);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(duplicateSecondErrorMessage);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BidirectionalDictionary<TFirst, TSecond>.NativeMethodInfoPtr__ctor_Public_Void_IEqualityComparer_1_TFirst_IEqualityComparer_1_TSecond_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00015D74 File Offset: 0x00013F74
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 881954, RefRangeEnd = 881956, XrefRangeStart = 881942, XrefRangeEnd = 881954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Set(TFirst first, TSecond second)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TFirst).IsValueType)
				{
					TFirst tfirst = first;
					intPtr = ((tfirst is string) ? IL2CPP.ManagedStringToIl2Cpp(tfirst as string) : IL2CPP.Il2CppObjectBaseToPtr(tfirst as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref first;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(TSecond).IsValueType)
			{
				TSecond tsecond = second;
				intPtr2 = ((tsecond is string) ? IL2CPP.ManagedStringToIl2Cpp(tsecond as string) : IL2CPP.Il2CppObjectBaseToPtr(tsecond as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref second;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(BidirectionalDictionary<TFirst, TSecond>.NativeMethodInfoPtr_Set_Public_Void_TFirst_TSecond_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00015E64 File Offset: 0x00014064
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 881958, RefRangeEnd = 881959, XrefRangeStart = 881956, XrefRangeEnd = 881958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetByFirst(TFirst first, out TSecond second)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TFirst).IsValueType)
				{
					TFirst tfirst = first;
					intPtr = ((tfirst is string) ? IL2CPP.ManagedStringToIl2Cpp(tfirst as string) : IL2CPP.Il2CppObjectBaseToPtr(tfirst as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref first;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			IntPtr intPtr3;
			if (!typeof(TSecond).IsValueType)
			{
				intPtr2 = 0;
				intPtr3 = &intPtr2;
			}
			else
			{
				intPtr3 = ref second;
			}
			ptr3 = intPtr3;
			IntPtr intPtr5;
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(BidirectionalDictionary<TFirst, TSecond>.NativeMethodInfoPtr_TryGetByFirst_Public_Boolean_TFirst_byref_TSecond_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
			if (!typeof(TSecond).IsValueType)
			{
				IntPtr intPtr6 = intPtr2;
				second = ((intPtr6 == 0) ? null : IL2CPP.PointerToValueGeneric<TSecond>(intPtr6, false, false));
			}
			return *IL2CPP.il2cpp_object_unbox(intPtr4);
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00015F70 File Offset: 0x00014170
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 881961, RefRangeEnd = 881963, XrefRangeStart = 881959, XrefRangeEnd = 881961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetBySecond(TSecond second, out TFirst first)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TSecond).IsValueType)
				{
					TSecond tsecond = second;
					intPtr = ((tsecond is string) ? IL2CPP.ManagedStringToIl2Cpp(tsecond as string) : IL2CPP.Il2CppObjectBaseToPtr(tsecond as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref second;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			IntPtr intPtr3;
			if (!typeof(TFirst).IsValueType)
			{
				intPtr2 = 0;
				intPtr3 = &intPtr2;
			}
			else
			{
				intPtr3 = ref first;
			}
			ptr3 = intPtr3;
			IntPtr intPtr5;
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(BidirectionalDictionary<TFirst, TSecond>.NativeMethodInfoPtr_TryGetBySecond_Public_Boolean_TSecond_byref_TFirst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
			if (!typeof(TFirst).IsValueType)
			{
				IntPtr intPtr6 = intPtr2;
				first = ((intPtr6 == 0) ? null : IL2CPP.PointerToValueGeneric<TFirst>(intPtr6, false, false));
			}
			return *IL2CPP.il2cpp_object_unbox(intPtr4);
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0001607C File Offset: 0x0001427C
		// Note: this type is marked as 'beforefieldinit'.
		static BidirectionalDictionary()
		{
			Il2CppClassPointerStore<BidirectionalDictionary<TFirst, TSecond>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "BidirectionalDictionary`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TFirst>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSecond>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BidirectionalDictionary<TFirst, TSecond>>.NativeClassPtr);
			BidirectionalDictionary<TFirst, TSecond>.NativeFieldInfoPtr__firstToSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BidirectionalDictionary<TFirst, TSecond>>.NativeClassPtr, "_firstToSecond");
			BidirectionalDictionary<TFirst, TSecond>.NativeFieldInfoPtr__secondToFirst = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BidirectionalDictionary<TFirst, TSecond>>.NativeClassPtr, "_secondToFirst");
			BidirectionalDictionary<TFirst, TSecond>.NativeFieldInfoPtr__duplicateFirstErrorMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BidirectionalDictionary<TFirst, TSecond>>.NativeClassPtr, "_duplicateFirstErrorMessage");
			BidirectionalDictionary<TFirst, TSecond>.NativeFieldInfoPtr__duplicateSecondErrorMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BidirectionalDictionary<TFirst, TSecond>>.NativeClassPtr, "_duplicateSecondErrorMessage");
			BidirectionalDictionary<TFirst, TSecond>.NativeMethodInfoPtr__ctor_Public_Void_IEqualityComparer_1_TFirst_IEqualityComparer_1_TSecond_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BidirectionalDictionary<TFirst, TSecond>>.NativeClassPtr, 100663810);
			BidirectionalDictionary<TFirst, TSecond>.NativeMethodInfoPtr_Set_Public_Void_TFirst_TSecond_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BidirectionalDictionary<TFirst, TSecond>>.NativeClassPtr, 100663811);
			BidirectionalDictionary<TFirst, TSecond>.NativeMethodInfoPtr_TryGetByFirst_Public_Boolean_TFirst_byref_TSecond_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BidirectionalDictionary<TFirst, TSecond>>.NativeClassPtr, 100663812);
			BidirectionalDictionary<TFirst, TSecond>.NativeMethodInfoPtr_TryGetBySecond_Public_Boolean_TSecond_byref_TFirst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BidirectionalDictionary<TFirst, TSecond>>.NativeClassPtr, 100663813);
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00002B3B File Offset: 0x00000D3B
		public BidirectionalDictionary(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x0001619C File Offset: 0x0001439C
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x000161D0 File Offset: 0x000143D0
		public unsafe IDictionary<TFirst, TSecond> _firstToSecond
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BidirectionalDictionary<TFirst, TSecond>.NativeFieldInfoPtr__firstToSecond);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<TFirst, TSecond>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BidirectionalDictionary<TFirst, TSecond>.NativeFieldInfoPtr__firstToSecond), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x000161F8 File Offset: 0x000143F8
		// (set) Token: 0x060003CA RID: 970 RVA: 0x0001622C File Offset: 0x0001442C
		public unsafe IDictionary<TSecond, TFirst> _secondToFirst
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BidirectionalDictionary<TFirst, TSecond>.NativeFieldInfoPtr__secondToFirst);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<TSecond, TFirst>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BidirectionalDictionary<TFirst, TSecond>.NativeFieldInfoPtr__secondToFirst), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060003CB RID: 971 RVA: 0x00016254 File Offset: 0x00014454
		// (set) Token: 0x060003CC RID: 972 RVA: 0x0001627D File Offset: 0x0001447D
		public unsafe string _duplicateFirstErrorMessage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BidirectionalDictionary<TFirst, TSecond>.NativeFieldInfoPtr__duplicateFirstErrorMessage);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BidirectionalDictionary<TFirst, TSecond>.NativeFieldInfoPtr__duplicateFirstErrorMessage), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060003CD RID: 973 RVA: 0x000162A4 File Offset: 0x000144A4
		// (set) Token: 0x060003CE RID: 974 RVA: 0x000162CD File Offset: 0x000144CD
		public unsafe string _duplicateSecondErrorMessage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BidirectionalDictionary<TFirst, TSecond>.NativeFieldInfoPtr__duplicateSecondErrorMessage);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BidirectionalDictionary<TFirst, TSecond>.NativeFieldInfoPtr__duplicateSecondErrorMessage), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000348 RID: 840
		private static readonly IntPtr NativeFieldInfoPtr__firstToSecond;

		// Token: 0x04000349 RID: 841
		private static readonly IntPtr NativeFieldInfoPtr__secondToFirst;

		// Token: 0x0400034A RID: 842
		private static readonly IntPtr NativeFieldInfoPtr__duplicateFirstErrorMessage;

		// Token: 0x0400034B RID: 843
		private static readonly IntPtr NativeFieldInfoPtr__duplicateSecondErrorMessage;

		// Token: 0x0400034C RID: 844
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IEqualityComparer_1_TFirst_IEqualityComparer_1_TSecond_String_String_0;

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeMethodInfoPtr_Set_Public_Void_TFirst_TSecond_0;

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeMethodInfoPtr_TryGetByFirst_Public_Boolean_TFirst_byref_TSecond_0;

		// Token: 0x0400034F RID: 847
		private static readonly IntPtr NativeMethodInfoPtr_TryGetBySecond_Public_Boolean_TSecond_byref_TFirst_0;
	}
}

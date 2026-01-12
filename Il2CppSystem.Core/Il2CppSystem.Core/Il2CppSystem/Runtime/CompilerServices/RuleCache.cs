using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x0200031E RID: 798
	public class RuleCache<T> : Object where T : class
	{
		// Token: 0x060019E2 RID: 6626 RVA: 0x00091544 File Offset: 0x0008F744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872643, XrefRangeEnd = 872651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuleCache()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuleCache<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuleCache<T>.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019E3 RID: 6627 RVA: 0x00091590 File Offset: 0x0008F790
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppArrayBase<T> GetRules()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuleCache<T>.NativeMethodInfoPtr_GetRules_Internal_Il2CppArrayBase_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x000915DC File Offset: 0x0008F7DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872651, XrefRangeEnd = 872665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveRule(T rule, int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = rule;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref rule;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RuleCache<T>.NativeMethodInfoPtr_MoveRule_Internal_Void_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x00091688 File Offset: 0x0008F888
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872665, XrefRangeEnd = 872670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRule(T newRule)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = newRule;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref newRule;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RuleCache<T>.NativeMethodInfoPtr_AddRule_Internal_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x00091720 File Offset: 0x0008F920
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872670, XrefRangeEnd = 872677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> AddOrInsert(Il2CppArrayBase<T> rules, T item)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rules);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = item;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref item;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RuleCache<T>.NativeMethodInfoPtr_AddOrInsert_Private_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr2);
		}

		// Token: 0x060019E7 RID: 6631 RVA: 0x000917CC File Offset: 0x0008F9CC
		// Note: this type is marked as 'beforefieldinit'.
		static RuleCache()
		{
			Il2CppClassPointerStore<RuleCache<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.Core.dll", "System.Runtime.CompilerServices", "RuleCache`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuleCache<T>>.NativeClassPtr);
			RuleCache<T>.NativeFieldInfoPtr__rules = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuleCache<T>>.NativeClassPtr, "_rules");
			RuleCache<T>.NativeFieldInfoPtr__cacheLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuleCache<T>>.NativeClassPtr, "_cacheLock");
			RuleCache<T>.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuleCache<T>>.NativeClassPtr, 100666471);
			RuleCache<T>.NativeMethodInfoPtr_GetRules_Internal_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuleCache<T>>.NativeClassPtr, 100666472);
			RuleCache<T>.NativeMethodInfoPtr_MoveRule_Internal_Void_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuleCache<T>>.NativeClassPtr, 100666473);
			RuleCache<T>.NativeMethodInfoPtr_AddRule_Internal_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuleCache<T>>.NativeClassPtr, 100666474);
			RuleCache<T>.NativeMethodInfoPtr_AddOrInsert_Private_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuleCache<T>>.NativeClassPtr, 100666475);
		}

		// Token: 0x060019E8 RID: 6632 RVA: 0x00002075 File Offset: 0x00000275
		public RuleCache(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x060019E9 RID: 6633 RVA: 0x000918C4 File Offset: 0x0008FAC4
		// (set) Token: 0x060019EA RID: 6634 RVA: 0x000918ED File Offset: 0x0008FAED
		public unsafe Il2CppArrayBase<T> _rules
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuleCache<T>.NativeFieldInfoPtr__rules);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuleCache<T>.NativeFieldInfoPtr__rules), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x060019EB RID: 6635 RVA: 0x00091914 File Offset: 0x0008FB14
		// (set) Token: 0x060019EC RID: 6636 RVA: 0x00091948 File Offset: 0x0008FB48
		public unsafe Object _cacheLock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuleCache<T>.NativeFieldInfoPtr__cacheLock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuleCache<T>.NativeFieldInfoPtr__cacheLock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001171 RID: 4465
		private static readonly IntPtr NativeFieldInfoPtr__rules;

		// Token: 0x04001172 RID: 4466
		private static readonly IntPtr NativeFieldInfoPtr__cacheLock;

		// Token: 0x04001173 RID: 4467
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04001174 RID: 4468
		private static readonly IntPtr NativeMethodInfoPtr_GetRules_Internal_Il2CppArrayBase_1_T_0;

		// Token: 0x04001175 RID: 4469
		private static readonly IntPtr NativeMethodInfoPtr_MoveRule_Internal_Void_T_Int32_0;

		// Token: 0x04001176 RID: 4470
		private static readonly IntPtr NativeMethodInfoPtr_AddRule_Internal_Void_T_0;

		// Token: 0x04001177 RID: 4471
		private static readonly IntPtr NativeMethodInfoPtr_AddOrInsert_Private_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0;
	}
}

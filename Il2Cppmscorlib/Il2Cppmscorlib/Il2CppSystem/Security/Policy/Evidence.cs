using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Security.Policy
{
	// Token: 0x02000389 RID: 905
	[Serializable]
	public sealed class Evidence : Object
	{
		// Token: 0x06002BEB RID: 11243 RVA: 0x000FB1F0 File Offset: 0x000F93F0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Evidence()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Evidence>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Evidence.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x06002BEC RID: 11244 RVA: 0x000FB23C File Offset: 0x000F943C
		public unsafe int Count
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Evidence.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x06002BED RID: 11245 RVA: 0x000FB28C File Offset: 0x000F948C
		public unsafe bool IsSynchronized
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Evidence.NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x06002BEE RID: 11246 RVA: 0x000FB2DC File Offset: 0x000F94DC
		public unsafe Object SyncRoot
		{
			[CallerCount(941)]
			[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Evidence.NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x000FB334 File Offset: 0x000F9534
		[CallerCount(0)]
		public unsafe void CopyTo(Array array, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Evidence.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Array_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002BF0 RID: 11248 RVA: 0x000FB3A0 File Offset: 0x000F95A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311219, XrefRangeEnd = 1311226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Evidence.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06002BF1 RID: 11249 RVA: 0x000FB3F8 File Offset: 0x000F95F8
		// Note: this type is marked as 'beforefieldinit'.
		static Evidence()
		{
			Il2CppClassPointerStore<Evidence>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Policy", "Evidence");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Evidence>.NativeClassPtr);
			Evidence.NativeFieldInfoPtr__locked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Evidence>.NativeClassPtr, "_locked");
			Evidence.NativeFieldInfoPtr_hostEvidenceList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Evidence>.NativeClassPtr, "hostEvidenceList");
			Evidence.NativeFieldInfoPtr_assemblyEvidenceList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Evidence>.NativeClassPtr, "assemblyEvidenceList");
			Evidence.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Evidence>.NativeClassPtr, 100669616);
			Evidence.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Evidence>.NativeClassPtr, 100669617);
			Evidence.NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Evidence>.NativeClassPtr, 100669618);
			Evidence.NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Evidence>.NativeClassPtr, 100669619);
			Evidence.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Evidence>.NativeClassPtr, 100669620);
			Evidence.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Evidence>.NativeClassPtr, 100669621);
		}

		// Token: 0x06002BF2 RID: 11250 RVA: 0x0000215C File Offset: 0x0000035C
		public Evidence(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x06002BF3 RID: 11251 RVA: 0x000FB4DC File Offset: 0x000F96DC
		// (set) Token: 0x06002BF4 RID: 11252 RVA: 0x000FB504 File Offset: 0x000F9704
		public unsafe bool _locked
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Evidence.NativeFieldInfoPtr__locked);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Evidence.NativeFieldInfoPtr__locked)) = value;
			}
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06002BF5 RID: 11253 RVA: 0x000FB528 File Offset: 0x000F9728
		// (set) Token: 0x06002BF6 RID: 11254 RVA: 0x000FB55C File Offset: 0x000F975C
		public unsafe ArrayList hostEvidenceList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Evidence.NativeFieldInfoPtr_hostEvidenceList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Evidence.NativeFieldInfoPtr_hostEvidenceList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06002BF7 RID: 11255 RVA: 0x000FB584 File Offset: 0x000F9784
		// (set) Token: 0x06002BF8 RID: 11256 RVA: 0x000FB5B8 File Offset: 0x000F97B8
		public unsafe ArrayList assemblyEvidenceList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Evidence.NativeFieldInfoPtr_assemblyEvidenceList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Evidence.NativeFieldInfoPtr_assemblyEvidenceList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002714 RID: 10004
		private static readonly IntPtr NativeFieldInfoPtr__locked;

		// Token: 0x04002715 RID: 10005
		private static readonly IntPtr NativeFieldInfoPtr_hostEvidenceList;

		// Token: 0x04002716 RID: 10006
		private static readonly IntPtr NativeFieldInfoPtr_assemblyEvidenceList;

		// Token: 0x04002717 RID: 10007
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002718 RID: 10008
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x04002719 RID: 10009
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x0400271A RID: 10010
		private static readonly IntPtr NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_Final_New_get_Object_0;

		// Token: 0x0400271B RID: 10011
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Array_Int32_0;

		// Token: 0x0400271C RID: 10012
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0;

		// Token: 0x0200038A RID: 906
		public class EvidenceEnumerator : Object
		{
			// Token: 0x06002BF9 RID: 11257 RVA: 0x000FB5E0 File Offset: 0x000F97E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311198, XrefRangeEnd = 1311202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EvidenceEnumerator(IEnumerator hostenum, IEnumerator assemblyenum)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Evidence.EvidenceEnumerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(hostenum);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assemblyenum);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Evidence.EvidenceEnumerator.NativeMethodInfoPtr__ctor_Public_Void_IEnumerator_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002BFA RID: 11258 RVA: 0x000FB65C File Offset: 0x000F985C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311202, XrefRangeEnd = 1311208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Evidence.EvidenceEnumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002BFB RID: 11259 RVA: 0x000FB6AC File Offset: 0x000F98AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311208, XrefRangeEnd = 1311215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Evidence.EvidenceEnumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000912 RID: 2322
			// (get) Token: 0x06002BFC RID: 11260 RVA: 0x000FB6F0 File Offset: 0x000F98F0
			public unsafe virtual Object Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311215, XrefRangeEnd = 1311219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Evidence.EvidenceEnumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06002BFD RID: 11261 RVA: 0x000FB748 File Offset: 0x000F9948
			// Note: this type is marked as 'beforefieldinit'.
			static EvidenceEnumerator()
			{
				Il2CppClassPointerStore<Evidence.EvidenceEnumerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Evidence>.NativeClassPtr, "EvidenceEnumerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Evidence.EvidenceEnumerator>.NativeClassPtr);
				Evidence.EvidenceEnumerator.NativeFieldInfoPtr_currentEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Evidence.EvidenceEnumerator>.NativeClassPtr, "currentEnum");
				Evidence.EvidenceEnumerator.NativeFieldInfoPtr_hostEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Evidence.EvidenceEnumerator>.NativeClassPtr, "hostEnum");
				Evidence.EvidenceEnumerator.NativeFieldInfoPtr_assemblyEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Evidence.EvidenceEnumerator>.NativeClassPtr, "assemblyEnum");
				Evidence.EvidenceEnumerator.NativeMethodInfoPtr__ctor_Public_Void_IEnumerator_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Evidence.EvidenceEnumerator>.NativeClassPtr, 100669622);
				Evidence.EvidenceEnumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Evidence.EvidenceEnumerator>.NativeClassPtr, 100669623);
				Evidence.EvidenceEnumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Evidence.EvidenceEnumerator>.NativeClassPtr, 100669624);
				Evidence.EvidenceEnumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Evidence.EvidenceEnumerator>.NativeClassPtr, 100669625);
			}

			// Token: 0x06002BFE RID: 11262 RVA: 0x0000215C File Offset: 0x0000035C
			public EvidenceEnumerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700090F RID: 2319
			// (get) Token: 0x06002BFF RID: 11263 RVA: 0x000FB800 File Offset: 0x000F9A00
			// (set) Token: 0x06002C00 RID: 11264 RVA: 0x000FB834 File Offset: 0x000F9A34
			public unsafe IEnumerator currentEnum
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Evidence.EvidenceEnumerator.NativeFieldInfoPtr_currentEnum);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Evidence.EvidenceEnumerator.NativeFieldInfoPtr_currentEnum), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000910 RID: 2320
			// (get) Token: 0x06002C01 RID: 11265 RVA: 0x000FB85C File Offset: 0x000F9A5C
			// (set) Token: 0x06002C02 RID: 11266 RVA: 0x000FB890 File Offset: 0x000F9A90
			public unsafe IEnumerator hostEnum
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Evidence.EvidenceEnumerator.NativeFieldInfoPtr_hostEnum);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Evidence.EvidenceEnumerator.NativeFieldInfoPtr_hostEnum), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000911 RID: 2321
			// (get) Token: 0x06002C03 RID: 11267 RVA: 0x000FB8B8 File Offset: 0x000F9AB8
			// (set) Token: 0x06002C04 RID: 11268 RVA: 0x000FB8EC File Offset: 0x000F9AEC
			public unsafe IEnumerator assemblyEnum
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Evidence.EvidenceEnumerator.NativeFieldInfoPtr_assemblyEnum);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Evidence.EvidenceEnumerator.NativeFieldInfoPtr_assemblyEnum), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400271D RID: 10013
			private static readonly IntPtr NativeFieldInfoPtr_currentEnum;

			// Token: 0x0400271E RID: 10014
			private static readonly IntPtr NativeFieldInfoPtr_hostEnum;

			// Token: 0x0400271F RID: 10015
			private static readonly IntPtr NativeFieldInfoPtr_assemblyEnum;

			// Token: 0x04002720 RID: 10016
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IEnumerator_IEnumerator_0;

			// Token: 0x04002721 RID: 10017
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0;

			// Token: 0x04002722 RID: 10018
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0;

			// Token: 0x04002723 RID: 10019
			private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_Object_0;
		}
	}
}

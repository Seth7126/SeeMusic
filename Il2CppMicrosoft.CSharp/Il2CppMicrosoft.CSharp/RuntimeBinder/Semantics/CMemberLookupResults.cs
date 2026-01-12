using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200006C RID: 108
	public class CMemberLookupResults : Object
	{
		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x00020470 File Offset: 0x0001E670
		public unsafe TypeArray ContainingTypes
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CMemberLookupResults.NativeMethodInfoPtr_get_ContainingTypes_Private_get_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
			}
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x000204C8 File Offset: 0x0001E6C8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 543128, RefRangeEnd = 543131, XrefRangeStart = 543128, XrefRangeEnd = 543131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CMemberLookupResults(TypeArray containingTypes, Name name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CMemberLookupResults>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(containingTypes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CMemberLookupResults.NativeMethodInfoPtr__ctor_Public_Void_TypeArray_Name_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00020544 File Offset: 0x0001E744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971137, XrefRangeEnd = 971146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CMemberLookupResults.CMethodIterator GetMethodIterator(CType qualifyingType, AggregateSymbol context, int arity, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, symbmask_t mask, ArgInfos nonTrailingNamedArguments)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qualifyingType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mask;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nonTrailingNamedArguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CMemberLookupResults.NativeMethodInfoPtr_GetMethodIterator_Public_CMethodIterator_CType_AggregateSymbol_Int32_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_symbmask_t_ArgInfos_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CMemberLookupResults.CMethodIterator>(intPtr3) : null;
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0002061C File Offset: 0x0001E81C
		// Note: this type is marked as 'beforefieldinit'.
		static CMemberLookupResults()
		{
			Il2CppClassPointerStore<CMemberLookupResults>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "CMemberLookupResults");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CMemberLookupResults>.NativeClassPtr);
			CMemberLookupResults.NativeFieldInfoPtr_field_Private_TypeArray_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CMemberLookupResults>.NativeClassPtr, "<ContainingTypes>k__BackingField");
			CMemberLookupResults.NativeFieldInfoPtr__pName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CMemberLookupResults>.NativeClassPtr, "_pName");
			CMemberLookupResults.NativeMethodInfoPtr_get_ContainingTypes_Private_get_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CMemberLookupResults>.NativeClassPtr, 100664006);
			CMemberLookupResults.NativeMethodInfoPtr__ctor_Public_Void_TypeArray_Name_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CMemberLookupResults>.NativeClassPtr, 100664007);
			CMemberLookupResults.NativeMethodInfoPtr_GetMethodIterator_Public_CMethodIterator_CType_AggregateSymbol_Int32_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_symbmask_t_ArgInfos_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CMemberLookupResults>.NativeClassPtr, 100664008);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x000020F4 File Offset: 0x000002F4
		public CMemberLookupResults(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x000206B0 File Offset: 0x0001E8B0
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x000206E4 File Offset: 0x0001E8E4
		public unsafe TypeArray field_Private_TypeArray_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.NativeFieldInfoPtr_field_Private_TypeArray_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.NativeFieldInfoPtr_field_Private_TypeArray_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x0002070C File Offset: 0x0001E90C
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x00020740 File Offset: 0x0001E940
		public unsafe Name _pName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.NativeFieldInfoPtr__pName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Name>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.NativeFieldInfoPtr__pName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000609 RID: 1545
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TypeArray_0;

		// Token: 0x0400060A RID: 1546
		private static readonly IntPtr NativeFieldInfoPtr__pName;

		// Token: 0x0400060B RID: 1547
		private static readonly IntPtr NativeMethodInfoPtr_get_ContainingTypes_Private_get_TypeArray_0;

		// Token: 0x0400060C RID: 1548
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TypeArray_Name_0;

		// Token: 0x0400060D RID: 1549
		private static readonly IntPtr NativeMethodInfoPtr_GetMethodIterator_Public_CMethodIterator_CType_AggregateSymbol_Int32_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_symbmask_t_ArgInfos_0;

		// Token: 0x0200006D RID: 109
		public class CMethodIterator : Object
		{
			// Token: 0x060004F2 RID: 1266 RVA: 0x00020768 File Offset: 0x0001E968
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971073, XrefRangeEnd = 971079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CMethodIterator(Name name, TypeArray containingTypes, CType qualifyingType, AggregateSymbol context, int arity, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, symbmask_t mask, ArgInfos nonTrailingNamedArguments)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containingTypes);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(qualifyingType);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arity;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mask;
				ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nonTrailingNamedArguments);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr__ctor_Public_Void_Name_TypeArray_CType_AggregateSymbol_Int32_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_symbmask_t_ArgInfos_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000139 RID: 313
			// (get) Token: 0x060004F3 RID: 1267 RVA: 0x00020864 File Offset: 0x0001EA64
			// (set) Token: 0x060004F4 RID: 1268 RVA: 0x000208BC File Offset: 0x0001EABC
			public unsafe MethodOrPropertySymbol CurrentSymbol
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_get_CurrentSymbol_Public_get_MethodOrPropertySymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodOrPropertySymbol>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_set_CurrentSymbol_Private_set_Void_MethodOrPropertySymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700013A RID: 314
			// (get) Token: 0x060004F5 RID: 1269 RVA: 0x00020918 File Offset: 0x0001EB18
			// (set) Token: 0x060004F6 RID: 1270 RVA: 0x00020970 File Offset: 0x0001EB70
			public unsafe AggregateType CurrentType
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_get_CurrentType_Public_get_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_set_CurrentType_Private_set_Void_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700013B RID: 315
			// (get) Token: 0x060004F7 RID: 1271 RVA: 0x000209CC File Offset: 0x0001EBCC
			// (set) Token: 0x060004F8 RID: 1272 RVA: 0x00020A1C File Offset: 0x0001EC1C
			public unsafe bool IsCurrentSymbolInaccessible
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_get_IsCurrentSymbolInaccessible_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_set_IsCurrentSymbolInaccessible_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700013C RID: 316
			// (get) Token: 0x060004F9 RID: 1273 RVA: 0x00020A70 File Offset: 0x0001EC70
			// (set) Token: 0x060004FA RID: 1274 RVA: 0x00020AC0 File Offset: 0x0001ECC0
			public unsafe bool IsCurrentSymbolBogus
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_get_IsCurrentSymbolBogus_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_set_IsCurrentSymbolBogus_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700013D RID: 317
			// (get) Token: 0x060004FB RID: 1275 RVA: 0x00020B14 File Offset: 0x0001ED14
			// (set) Token: 0x060004FC RID: 1276 RVA: 0x00020B64 File Offset: 0x0001ED64
			public unsafe bool IsCurrentSymbolMisnamed
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_get_IsCurrentSymbolMisnamed_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_set_IsCurrentSymbolMisnamed_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x060004FD RID: 1277 RVA: 0x00020BB8 File Offset: 0x0001EDB8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 971080, RefRangeEnd = 971082, XrefRangeStart = 971079, XrefRangeEnd = 971080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_MoveNext_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700013E RID: 318
			// (get) Token: 0x060004FE RID: 1278 RVA: 0x00020C08 File Offset: 0x0001EE08
			public unsafe bool AtEnd
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_get_AtEnd_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x1700013F RID: 319
			// (get) Token: 0x060004FF RID: 1279 RVA: 0x00020C58 File Offset: 0x0001EE58
			public unsafe bool CanUseCurrentSymbol
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 971108, RefRangeEnd = 971109, XrefRangeStart = 971082, XrefRangeEnd = 971108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_get_CanUseCurrentSymbol_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000500 RID: 1280 RVA: 0x00020CA8 File Offset: 0x0001EEA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971109, XrefRangeEnd = 971121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool CheckArgumentNames()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_CheckArgumentNames_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000501 RID: 1281 RVA: 0x00020CF8 File Offset: 0x0001EEF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971121, XrefRangeEnd = 971130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool FindNextMethod()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_FindNextMethod_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000502 RID: 1282 RVA: 0x00020D48 File Offset: 0x0001EF48
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 971135, RefRangeEnd = 971137, XrefRangeStart = 971130, XrefRangeEnd = 971135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool FindNextTypeForInstanceMethods()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_FindNextTypeForInstanceMethods_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000503 RID: 1283 RVA: 0x00020D98 File Offset: 0x0001EF98
			// Note: this type is marked as 'beforefieldinit'.
			static CMethodIterator()
			{
				Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CMemberLookupResults>.NativeClassPtr, "CMethodIterator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr);
				CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, "_context");
				CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__containingTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, "_containingTypes");
				CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__qualifyingType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, "_qualifyingType");
				CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, "_name");
				CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__arity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, "_arity");
				CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__mask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, "_mask");
				CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, "_flags");
				CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__nonTrailingNamedArguments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, "_nonTrailingNamedArguments");
				CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__currentTypeIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, "_currentTypeIndex");
				CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr_field_Private_MethodOrPropertySymbol_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, "<CurrentSymbol>k__BackingField");
				CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr_field_Private_AggregateType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, "<CurrentType>k__BackingField");
				CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, "<IsCurrentSymbolInaccessible>k__BackingField");
				CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, "<IsCurrentSymbolBogus>k__BackingField");
				CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, "<IsCurrentSymbolMisnamed>k__BackingField");
				CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr__ctor_Public_Void_Name_TypeArray_CType_AggregateSymbol_Int32_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_symbmask_t_ArgInfos_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, 100664009);
				CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_get_CurrentSymbol_Public_get_MethodOrPropertySymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, 100664010);
				CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_set_CurrentSymbol_Private_set_Void_MethodOrPropertySymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, 100664011);
				CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_get_CurrentType_Public_get_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, 100664012);
				CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_set_CurrentType_Private_set_Void_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, 100664013);
				CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_get_IsCurrentSymbolInaccessible_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, 100664014);
				CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_set_IsCurrentSymbolInaccessible_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, 100664015);
				CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_get_IsCurrentSymbolBogus_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, 100664016);
				CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_set_IsCurrentSymbolBogus_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, 100664017);
				CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_get_IsCurrentSymbolMisnamed_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, 100664018);
				CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_set_IsCurrentSymbolMisnamed_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, 100664019);
				CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_MoveNext_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, 100664020);
				CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_get_AtEnd_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, 100664021);
				CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_get_CanUseCurrentSymbol_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, 100664022);
				CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_CheckArgumentNames_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, 100664023);
				CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_FindNextMethod_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, 100664024);
				CMemberLookupResults.CMethodIterator.NativeMethodInfoPtr_FindNextTypeForInstanceMethods_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CMemberLookupResults.CMethodIterator>.NativeClassPtr, 100664025);
			}

			// Token: 0x06000504 RID: 1284 RVA: 0x000020F4 File Offset: 0x000002F4
			public CMethodIterator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700012B RID: 299
			// (get) Token: 0x06000505 RID: 1285 RVA: 0x00021030 File Offset: 0x0001F230
			// (set) Token: 0x06000506 RID: 1286 RVA: 0x00021064 File Offset: 0x0001F264
			public unsafe AggregateSymbol _context
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__context);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AggregateSymbol>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__context), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700012C RID: 300
			// (get) Token: 0x06000507 RID: 1287 RVA: 0x0002108C File Offset: 0x0001F28C
			// (set) Token: 0x06000508 RID: 1288 RVA: 0x000210C0 File Offset: 0x0001F2C0
			public unsafe TypeArray _containingTypes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__containingTypes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__containingTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700012D RID: 301
			// (get) Token: 0x06000509 RID: 1289 RVA: 0x000210E8 File Offset: 0x0001F2E8
			// (set) Token: 0x0600050A RID: 1290 RVA: 0x0002111C File Offset: 0x0001F31C
			public unsafe CType _qualifyingType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__qualifyingType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__qualifyingType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700012E RID: 302
			// (get) Token: 0x0600050B RID: 1291 RVA: 0x00021144 File Offset: 0x0001F344
			// (set) Token: 0x0600050C RID: 1292 RVA: 0x00021178 File Offset: 0x0001F378
			public unsafe Name _name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__name);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Name>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__name), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700012F RID: 303
			// (get) Token: 0x0600050D RID: 1293 RVA: 0x000211A0 File Offset: 0x0001F3A0
			// (set) Token: 0x0600050E RID: 1294 RVA: 0x000211C8 File Offset: 0x0001F3C8
			public unsafe int _arity
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__arity);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__arity)) = value;
				}
			}

			// Token: 0x17000130 RID: 304
			// (get) Token: 0x0600050F RID: 1295 RVA: 0x000211EC File Offset: 0x0001F3EC
			// (set) Token: 0x06000510 RID: 1296 RVA: 0x00021214 File Offset: 0x0001F414
			public unsafe symbmask_t _mask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__mask);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__mask)) = value;
				}
			}

			// Token: 0x17000131 RID: 305
			// (get) Token: 0x06000511 RID: 1297 RVA: 0x00021238 File Offset: 0x0001F438
			// (set) Token: 0x06000512 RID: 1298 RVA: 0x00021260 File Offset: 0x0001F460
			public unsafe EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique _flags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__flags);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__flags)) = value;
				}
			}

			// Token: 0x17000132 RID: 306
			// (get) Token: 0x06000513 RID: 1299 RVA: 0x00021284 File Offset: 0x0001F484
			// (set) Token: 0x06000514 RID: 1300 RVA: 0x000212B8 File Offset: 0x0001F4B8
			public unsafe ArgInfos _nonTrailingNamedArguments
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__nonTrailingNamedArguments);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArgInfos>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__nonTrailingNamedArguments), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000133 RID: 307
			// (get) Token: 0x06000515 RID: 1301 RVA: 0x000212E0 File Offset: 0x0001F4E0
			// (set) Token: 0x06000516 RID: 1302 RVA: 0x00021308 File Offset: 0x0001F508
			public unsafe int _currentTypeIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__currentTypeIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr__currentTypeIndex)) = value;
				}
			}

			// Token: 0x17000134 RID: 308
			// (get) Token: 0x06000517 RID: 1303 RVA: 0x0002132C File Offset: 0x0001F52C
			// (set) Token: 0x06000518 RID: 1304 RVA: 0x00021360 File Offset: 0x0001F560
			public unsafe MethodOrPropertySymbol field_Private_MethodOrPropertySymbol_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr_field_Private_MethodOrPropertySymbol_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodOrPropertySymbol>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr_field_Private_MethodOrPropertySymbol_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000135 RID: 309
			// (get) Token: 0x06000519 RID: 1305 RVA: 0x00021388 File Offset: 0x0001F588
			// (set) Token: 0x0600051A RID: 1306 RVA: 0x000213BC File Offset: 0x0001F5BC
			public unsafe AggregateType field_Private_AggregateType_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr_field_Private_AggregateType_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr_field_Private_AggregateType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000136 RID: 310
			// (get) Token: 0x0600051B RID: 1307 RVA: 0x000213E4 File Offset: 0x0001F5E4
			// (set) Token: 0x0600051C RID: 1308 RVA: 0x0002140C File Offset: 0x0001F60C
			public unsafe bool field_Private_Boolean_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr_field_Private_Boolean_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
				}
			}

			// Token: 0x17000137 RID: 311
			// (get) Token: 0x0600051D RID: 1309 RVA: 0x00021430 File Offset: 0x0001F630
			// (set) Token: 0x0600051E RID: 1310 RVA: 0x00021458 File Offset: 0x0001F658
			public unsafe bool field_Private_Boolean_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr_field_Private_Boolean_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
				}
			}

			// Token: 0x17000138 RID: 312
			// (get) Token: 0x0600051F RID: 1311 RVA: 0x0002147C File Offset: 0x0001F67C
			// (set) Token: 0x06000520 RID: 1312 RVA: 0x000214A4 File Offset: 0x0001F6A4
			public unsafe bool field_Private_Boolean_2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr_field_Private_Boolean_2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CMemberLookupResults.CMethodIterator.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
				}
			}

			// Token: 0x0400060E RID: 1550
			private static readonly IntPtr NativeFieldInfoPtr__context;

			// Token: 0x0400060F RID: 1551
			private static readonly IntPtr NativeFieldInfoPtr__containingTypes;

			// Token: 0x04000610 RID: 1552
			private static readonly IntPtr NativeFieldInfoPtr__qualifyingType;

			// Token: 0x04000611 RID: 1553
			private static readonly IntPtr NativeFieldInfoPtr__name;

			// Token: 0x04000612 RID: 1554
			private static readonly IntPtr NativeFieldInfoPtr__arity;

			// Token: 0x04000613 RID: 1555
			private static readonly IntPtr NativeFieldInfoPtr__mask;

			// Token: 0x04000614 RID: 1556
			private static readonly IntPtr NativeFieldInfoPtr__flags;

			// Token: 0x04000615 RID: 1557
			private static readonly IntPtr NativeFieldInfoPtr__nonTrailingNamedArguments;

			// Token: 0x04000616 RID: 1558
			private static readonly IntPtr NativeFieldInfoPtr__currentTypeIndex;

			// Token: 0x04000617 RID: 1559
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethodOrPropertySymbol_0;

			// Token: 0x04000618 RID: 1560
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_AggregateType_0;

			// Token: 0x04000619 RID: 1561
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

			// Token: 0x0400061A RID: 1562
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

			// Token: 0x0400061B RID: 1563
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

			// Token: 0x0400061C RID: 1564
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Name_TypeArray_CType_AggregateSymbol_Int32_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_symbmask_t_ArgInfos_0;

			// Token: 0x0400061D RID: 1565
			private static readonly IntPtr NativeMethodInfoPtr_get_CurrentSymbol_Public_get_MethodOrPropertySymbol_0;

			// Token: 0x0400061E RID: 1566
			private static readonly IntPtr NativeMethodInfoPtr_set_CurrentSymbol_Private_set_Void_MethodOrPropertySymbol_0;

			// Token: 0x0400061F RID: 1567
			private static readonly IntPtr NativeMethodInfoPtr_get_CurrentType_Public_get_AggregateType_0;

			// Token: 0x04000620 RID: 1568
			private static readonly IntPtr NativeMethodInfoPtr_set_CurrentType_Private_set_Void_AggregateType_0;

			// Token: 0x04000621 RID: 1569
			private static readonly IntPtr NativeMethodInfoPtr_get_IsCurrentSymbolInaccessible_Public_get_Boolean_0;

			// Token: 0x04000622 RID: 1570
			private static readonly IntPtr NativeMethodInfoPtr_set_IsCurrentSymbolInaccessible_Private_set_Void_Boolean_0;

			// Token: 0x04000623 RID: 1571
			private static readonly IntPtr NativeMethodInfoPtr_get_IsCurrentSymbolBogus_Public_get_Boolean_0;

			// Token: 0x04000624 RID: 1572
			private static readonly IntPtr NativeMethodInfoPtr_set_IsCurrentSymbolBogus_Private_set_Void_Boolean_0;

			// Token: 0x04000625 RID: 1573
			private static readonly IntPtr NativeMethodInfoPtr_get_IsCurrentSymbolMisnamed_Public_get_Boolean_0;

			// Token: 0x04000626 RID: 1574
			private static readonly IntPtr NativeMethodInfoPtr_set_IsCurrentSymbolMisnamed_Private_set_Void_Boolean_0;

			// Token: 0x04000627 RID: 1575
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Boolean_0;

			// Token: 0x04000628 RID: 1576
			private static readonly IntPtr NativeMethodInfoPtr_get_AtEnd_Public_get_Boolean_0;

			// Token: 0x04000629 RID: 1577
			private static readonly IntPtr NativeMethodInfoPtr_get_CanUseCurrentSymbol_Public_get_Boolean_0;

			// Token: 0x0400062A RID: 1578
			private static readonly IntPtr NativeMethodInfoPtr_CheckArgumentNames_Private_Boolean_0;

			// Token: 0x0400062B RID: 1579
			private static readonly IntPtr NativeMethodInfoPtr_FindNextMethod_Private_Boolean_0;

			// Token: 0x0400062C RID: 1580
			private static readonly IntPtr NativeMethodInfoPtr_FindNextTypeForInstanceMethods_Private_Boolean_0;
		}
	}
}

using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000B9 RID: 185
	public sealed class AggregateType : CType
	{
		// Token: 0x06000928 RID: 2344 RVA: 0x0003762C File Offset: 0x0003582C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974328, XrefRangeEnd = 974337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AggregateType(AggregateSymbol parent, TypeArray typeArgsThis, AggregateType outerType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AggregateType>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsThis);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outerType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr__ctor_Public_Void_AggregateSymbol_TypeArray_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000929 RID: 2345 RVA: 0x000376C0 File Offset: 0x000358C0
		public unsafe AggregateType OuterType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_OuterType_Public_get_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x00037718 File Offset: 0x00035918
		public unsafe AggregateSymbol OwningAggregate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_OwningAggregate_Public_get_AggregateSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateSymbol>(intPtr3) : null;
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x00037770 File Offset: 0x00035970
		public unsafe AggregateType BaseClass
		{
			[CallerCount(19)]
			[CachedScanResults(RefRangeStart = 974372, RefRangeEnd = 974391, XrefRangeStart = 974337, XrefRangeEnd = 974372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_BaseClass_Public_get_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x0600092C RID: 2348 RVA: 0x000377C8 File Offset: 0x000359C8
		public unsafe IEnumerable<AggregateType> TypeHierarchy
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 974397, RefRangeEnd = 974398, XrefRangeStart = 974391, XrefRangeEnd = 974397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_TypeHierarchy_Public_get_IEnumerable_1_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<AggregateType>>(intPtr3) : null;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x00037820 File Offset: 0x00035A20
		public unsafe TypeArray TypeArgsThis
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_TypeArgsThis_Public_get_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x0600092E RID: 2350 RVA: 0x00037878 File Offset: 0x00035A78
		public unsafe TypeArray TypeArgsAll
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_TypeArgsAll_Public_get_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x000378D0 File Offset: 0x00035AD0
		public unsafe TypeArray IfacesAll
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 974406, RefRangeEnd = 974417, XrefRangeStart = 974398, XrefRangeEnd = 974406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_IfacesAll_Public_get_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000930 RID: 2352 RVA: 0x00037928 File Offset: 0x00035B28
		public unsafe bool IsCollectionType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 974487, RefRangeEnd = 974488, XrefRangeStart = 974417, XrefRangeEnd = 974487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_IsCollectionType_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x00037978 File Offset: 0x00035B78
		public unsafe TypeArray WinRTCollectionIfacesAll
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 974511, RefRangeEnd = 974514, XrefRangeStart = 974488, XrefRangeEnd = 974511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_WinRTCollectionIfacesAll_Public_get_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x000379D0 File Offset: 0x00035BD0
		public unsafe override bool IsReferenceType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_IsReferenceType_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x00037A20 File Offset: 0x00035C20
		public unsafe override bool IsNonNullableValueType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_IsNonNullableValueType_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x00037A70 File Offset: 0x00035C70
		public unsafe override bool IsValueType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_IsValueType_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x00037AC0 File Offset: 0x00035CC0
		public unsafe override bool IsStaticClass
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_IsStaticClass_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000936 RID: 2358 RVA: 0x00037B10 File Offset: 0x00035D10
		public unsafe override bool IsPredefined
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_IsPredefined_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000937 RID: 2359 RVA: 0x00037B60 File Offset: 0x00035D60
		public unsafe override PredefinedType PredefinedType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_PredefinedType_Public_Virtual_get_PredefinedType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x00037BB0 File Offset: 0x00035DB0
		[CallerCount(0)]
		public unsafe override bool IsPredefType(PredefinedType pt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_IsPredefType_Public_Virtual_Boolean_PredefinedType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000939 RID: 2361 RVA: 0x00037C14 File Offset: 0x00035E14
		public unsafe override bool IsDelegateType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_IsDelegateType_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x00037C64 File Offset: 0x00035E64
		public unsafe override bool IsSimpleType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974514, XrefRangeEnd = 974515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_IsSimpleType_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x00037CB4 File Offset: 0x00035EB4
		public unsafe override bool IsSimpleOrEnum
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974515, XrefRangeEnd = 974518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_IsSimpleOrEnum_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x0600093C RID: 2364 RVA: 0x00037D04 File Offset: 0x00035F04
		public unsafe override bool IsSimpleOrEnumOrString
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974518, XrefRangeEnd = 974519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_IsSimpleOrEnumOrString_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x0600093D RID: 2365 RVA: 0x00037D54 File Offset: 0x00035F54
		public unsafe override bool IsNumericType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974519, XrefRangeEnd = 974520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_IsNumericType_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x0600093E RID: 2366 RVA: 0x00037DA4 File Offset: 0x00035FA4
		public unsafe override bool IsStructType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_IsStructType_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x0600093F RID: 2367 RVA: 0x00037DF4 File Offset: 0x00035FF4
		public unsafe override bool IsEnumType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_IsEnumType_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000940 RID: 2368 RVA: 0x00037E44 File Offset: 0x00036044
		public unsafe override bool IsInterfaceType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_IsInterfaceType_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000941 RID: 2369 RVA: 0x00037E94 File Offset: 0x00036094
		public unsafe override bool IsClassType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_IsClassType_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000942 RID: 2370 RVA: 0x00037EE4 File Offset: 0x000360E4
		public unsafe override AggregateType UnderlyingEnumType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_UnderlyingEnumType_Public_Virtual_get_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000943 RID: 2371 RVA: 0x00037F3C File Offset: 0x0003613C
		public unsafe override Type AssociatedSystemType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974520, XrefRangeEnd = 974522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_AssociatedSystemType_Public_Virtual_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x00037F94 File Offset: 0x00036194
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 974529, RefRangeEnd = 974530, XrefRangeStart = 974522, XrefRangeEnd = 974529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type CalculateAssociatedSystemType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_CalculateAssociatedSystemType_Private_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000945 RID: 2373 RVA: 0x00037FEC File Offset: 0x000361EC
		public unsafe override EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique FundamentalType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974530, XrefRangeEnd = 974531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_FundamentalType_Public_Virtual_get_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x0003803C File Offset: 0x0003623C
		public unsafe override ConstValKind ConstValKind
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_get_ConstValKind_Public_Virtual_get_ConstValKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0003808C File Offset: 0x0003628C
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override AggregateType GetAts()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType.NativeMethodInfoPtr_GetAts_Public_Virtual_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x000380E4 File Offset: 0x000362E4
		// Note: this type is marked as 'beforefieldinit'.
		static AggregateType()
		{
			Il2CppClassPointerStore<AggregateType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "AggregateType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AggregateType>.NativeClassPtr);
			AggregateType.NativeFieldInfoPtr__baseType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, "_baseType");
			AggregateType.NativeFieldInfoPtr__ifacesAll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, "_ifacesAll");
			AggregateType.NativeFieldInfoPtr__winrtifacesAll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, "_winrtifacesAll");
			AggregateType.NativeFieldInfoPtr__associatedSystemType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, "_associatedSystemType");
			AggregateType.NativeFieldInfoPtr_ConstraintError = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, "ConstraintError");
			AggregateType.NativeFieldInfoPtr_AllHidden = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, "AllHidden");
			AggregateType.NativeFieldInfoPtr_DiffHidden = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, "DiffHidden");
			AggregateType.NativeFieldInfoPtr_field_Private_AggregateType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, "<OuterType>k__BackingField");
			AggregateType.NativeFieldInfoPtr_field_Private_AggregateSymbol_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, "<OwningAggregate>k__BackingField");
			AggregateType.NativeFieldInfoPtr_field_Private_TypeArray_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, "<TypeArgsThis>k__BackingField");
			AggregateType.NativeFieldInfoPtr_field_Private_TypeArray_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, "<TypeArgsAll>k__BackingField");
			AggregateType.NativeMethodInfoPtr__ctor_Public_Void_AggregateSymbol_TypeArray_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664583);
			AggregateType.NativeMethodInfoPtr_get_OuterType_Public_get_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664584);
			AggregateType.NativeMethodInfoPtr_get_OwningAggregate_Public_get_AggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664585);
			AggregateType.NativeMethodInfoPtr_get_BaseClass_Public_get_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664586);
			AggregateType.NativeMethodInfoPtr_get_TypeHierarchy_Public_get_IEnumerable_1_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664587);
			AggregateType.NativeMethodInfoPtr_get_TypeArgsThis_Public_get_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664588);
			AggregateType.NativeMethodInfoPtr_get_TypeArgsAll_Public_get_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664589);
			AggregateType.NativeMethodInfoPtr_get_IfacesAll_Public_get_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664590);
			AggregateType.NativeMethodInfoPtr_get_IsCollectionType_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664591);
			AggregateType.NativeMethodInfoPtr_get_WinRTCollectionIfacesAll_Public_get_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664592);
			AggregateType.NativeMethodInfoPtr_get_IsReferenceType_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664593);
			AggregateType.NativeMethodInfoPtr_get_IsNonNullableValueType_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664594);
			AggregateType.NativeMethodInfoPtr_get_IsValueType_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664595);
			AggregateType.NativeMethodInfoPtr_get_IsStaticClass_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664596);
			AggregateType.NativeMethodInfoPtr_get_IsPredefined_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664597);
			AggregateType.NativeMethodInfoPtr_get_PredefinedType_Public_Virtual_get_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664598);
			AggregateType.NativeMethodInfoPtr_IsPredefType_Public_Virtual_Boolean_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664599);
			AggregateType.NativeMethodInfoPtr_get_IsDelegateType_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664600);
			AggregateType.NativeMethodInfoPtr_get_IsSimpleType_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664601);
			AggregateType.NativeMethodInfoPtr_get_IsSimpleOrEnum_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664602);
			AggregateType.NativeMethodInfoPtr_get_IsSimpleOrEnumOrString_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664603);
			AggregateType.NativeMethodInfoPtr_get_IsNumericType_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664604);
			AggregateType.NativeMethodInfoPtr_get_IsStructType_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664605);
			AggregateType.NativeMethodInfoPtr_get_IsEnumType_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664606);
			AggregateType.NativeMethodInfoPtr_get_IsInterfaceType_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664607);
			AggregateType.NativeMethodInfoPtr_get_IsClassType_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664608);
			AggregateType.NativeMethodInfoPtr_get_UnderlyingEnumType_Public_Virtual_get_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664609);
			AggregateType.NativeMethodInfoPtr_get_AssociatedSystemType_Public_Virtual_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664610);
			AggregateType.NativeMethodInfoPtr_CalculateAssociatedSystemType_Private_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664611);
			AggregateType.NativeMethodInfoPtr_get_FundamentalType_Public_Virtual_get_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664612);
			AggregateType.NativeMethodInfoPtr_get_ConstValKind_Public_Virtual_get_ConstValKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664613);
			AggregateType.NativeMethodInfoPtr_GetAts_Public_Virtual_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, 100664614);
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x00038470 File Offset: 0x00036670
		public AggregateType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x0003847C File Offset: 0x0003667C
		// (set) Token: 0x0600094B RID: 2379 RVA: 0x000384B0 File Offset: 0x000366B0
		public unsafe AggregateType _baseType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr__baseType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr__baseType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x0600094C RID: 2380 RVA: 0x000384D8 File Offset: 0x000366D8
		// (set) Token: 0x0600094D RID: 2381 RVA: 0x0003850C File Offset: 0x0003670C
		public unsafe TypeArray _ifacesAll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr__ifacesAll);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr__ifacesAll), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x0600094E RID: 2382 RVA: 0x00038534 File Offset: 0x00036734
		// (set) Token: 0x0600094F RID: 2383 RVA: 0x00038568 File Offset: 0x00036768
		public unsafe TypeArray _winrtifacesAll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr__winrtifacesAll);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr__winrtifacesAll), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000950 RID: 2384 RVA: 0x00038590 File Offset: 0x00036790
		// (set) Token: 0x06000951 RID: 2385 RVA: 0x000385C4 File Offset: 0x000367C4
		public unsafe Type _associatedSystemType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr__associatedSystemType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr__associatedSystemType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000952 RID: 2386 RVA: 0x000385EC File Offset: 0x000367EC
		// (set) Token: 0x06000953 RID: 2387 RVA: 0x00038620 File Offset: 0x00036820
		public unsafe Nullable<bool> ConstraintError
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr_ConstraintError);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr_ConstraintError), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x00038648 File Offset: 0x00036848
		// (set) Token: 0x06000955 RID: 2389 RVA: 0x00038670 File Offset: 0x00036870
		public unsafe bool AllHidden
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr_AllHidden);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr_AllHidden)) = value;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x00038694 File Offset: 0x00036894
		// (set) Token: 0x06000957 RID: 2391 RVA: 0x000386BC File Offset: 0x000368BC
		public unsafe bool DiffHidden
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr_DiffHidden);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr_DiffHidden)) = value;
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000958 RID: 2392 RVA: 0x000386E0 File Offset: 0x000368E0
		// (set) Token: 0x06000959 RID: 2393 RVA: 0x00038714 File Offset: 0x00036914
		public unsafe AggregateType field_Private_AggregateType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr_field_Private_AggregateType_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr_field_Private_AggregateType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x0600095A RID: 2394 RVA: 0x0003873C File Offset: 0x0003693C
		// (set) Token: 0x0600095B RID: 2395 RVA: 0x00038770 File Offset: 0x00036970
		public unsafe AggregateSymbol field_Private_AggregateSymbol_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr_field_Private_AggregateSymbol_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AggregateSymbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr_field_Private_AggregateSymbol_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x0600095C RID: 2396 RVA: 0x00038798 File Offset: 0x00036998
		// (set) Token: 0x0600095D RID: 2397 RVA: 0x000387CC File Offset: 0x000369CC
		public unsafe TypeArray field_Private_TypeArray_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr_field_Private_TypeArray_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr_field_Private_TypeArray_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x0600095E RID: 2398 RVA: 0x000387F4 File Offset: 0x000369F4
		// (set) Token: 0x0600095F RID: 2399 RVA: 0x00038828 File Offset: 0x00036A28
		public unsafe TypeArray field_Private_TypeArray_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr_field_Private_TypeArray_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType.NativeFieldInfoPtr_field_Private_TypeArray_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040009C4 RID: 2500
		private static readonly IntPtr NativeFieldInfoPtr__baseType;

		// Token: 0x040009C5 RID: 2501
		private static readonly IntPtr NativeFieldInfoPtr__ifacesAll;

		// Token: 0x040009C6 RID: 2502
		private static readonly IntPtr NativeFieldInfoPtr__winrtifacesAll;

		// Token: 0x040009C7 RID: 2503
		private static readonly IntPtr NativeFieldInfoPtr__associatedSystemType;

		// Token: 0x040009C8 RID: 2504
		private static readonly IntPtr NativeFieldInfoPtr_ConstraintError;

		// Token: 0x040009C9 RID: 2505
		private static readonly IntPtr NativeFieldInfoPtr_AllHidden;

		// Token: 0x040009CA RID: 2506
		private static readonly IntPtr NativeFieldInfoPtr_DiffHidden;

		// Token: 0x040009CB RID: 2507
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_AggregateType_0;

		// Token: 0x040009CC RID: 2508
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_AggregateSymbol_0;

		// Token: 0x040009CD RID: 2509
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TypeArray_0;

		// Token: 0x040009CE RID: 2510
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TypeArray_1;

		// Token: 0x040009CF RID: 2511
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AggregateSymbol_TypeArray_AggregateType_0;

		// Token: 0x040009D0 RID: 2512
		private static readonly IntPtr NativeMethodInfoPtr_get_OuterType_Public_get_AggregateType_0;

		// Token: 0x040009D1 RID: 2513
		private static readonly IntPtr NativeMethodInfoPtr_get_OwningAggregate_Public_get_AggregateSymbol_0;

		// Token: 0x040009D2 RID: 2514
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseClass_Public_get_AggregateType_0;

		// Token: 0x040009D3 RID: 2515
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeHierarchy_Public_get_IEnumerable_1_AggregateType_0;

		// Token: 0x040009D4 RID: 2516
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeArgsThis_Public_get_TypeArray_0;

		// Token: 0x040009D5 RID: 2517
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeArgsAll_Public_get_TypeArray_0;

		// Token: 0x040009D6 RID: 2518
		private static readonly IntPtr NativeMethodInfoPtr_get_IfacesAll_Public_get_TypeArray_0;

		// Token: 0x040009D7 RID: 2519
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCollectionType_Private_get_Boolean_0;

		// Token: 0x040009D8 RID: 2520
		private static readonly IntPtr NativeMethodInfoPtr_get_WinRTCollectionIfacesAll_Public_get_TypeArray_0;

		// Token: 0x040009D9 RID: 2521
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReferenceType_Public_Virtual_get_Boolean_0;

		// Token: 0x040009DA RID: 2522
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNonNullableValueType_Public_Virtual_get_Boolean_0;

		// Token: 0x040009DB RID: 2523
		private static readonly IntPtr NativeMethodInfoPtr_get_IsValueType_Public_Virtual_get_Boolean_0;

		// Token: 0x040009DC RID: 2524
		private static readonly IntPtr NativeMethodInfoPtr_get_IsStaticClass_Public_Virtual_get_Boolean_0;

		// Token: 0x040009DD RID: 2525
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPredefined_Public_Virtual_get_Boolean_0;

		// Token: 0x040009DE RID: 2526
		private static readonly IntPtr NativeMethodInfoPtr_get_PredefinedType_Public_Virtual_get_PredefinedType_0;

		// Token: 0x040009DF RID: 2527
		private static readonly IntPtr NativeMethodInfoPtr_IsPredefType_Public_Virtual_Boolean_PredefinedType_0;

		// Token: 0x040009E0 RID: 2528
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDelegateType_Public_Virtual_get_Boolean_0;

		// Token: 0x040009E1 RID: 2529
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSimpleType_Public_Virtual_get_Boolean_0;

		// Token: 0x040009E2 RID: 2530
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSimpleOrEnum_Public_Virtual_get_Boolean_0;

		// Token: 0x040009E3 RID: 2531
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSimpleOrEnumOrString_Public_Virtual_get_Boolean_0;

		// Token: 0x040009E4 RID: 2532
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNumericType_Public_Virtual_get_Boolean_0;

		// Token: 0x040009E5 RID: 2533
		private static readonly IntPtr NativeMethodInfoPtr_get_IsStructType_Public_Virtual_get_Boolean_0;

		// Token: 0x040009E6 RID: 2534
		private static readonly IntPtr NativeMethodInfoPtr_get_IsEnumType_Public_Virtual_get_Boolean_0;

		// Token: 0x040009E7 RID: 2535
		private static readonly IntPtr NativeMethodInfoPtr_get_IsInterfaceType_Public_Virtual_get_Boolean_0;

		// Token: 0x040009E8 RID: 2536
		private static readonly IntPtr NativeMethodInfoPtr_get_IsClassType_Public_Virtual_get_Boolean_0;

		// Token: 0x040009E9 RID: 2537
		private static readonly IntPtr NativeMethodInfoPtr_get_UnderlyingEnumType_Public_Virtual_get_AggregateType_0;

		// Token: 0x040009EA RID: 2538
		private static readonly IntPtr NativeMethodInfoPtr_get_AssociatedSystemType_Public_Virtual_get_Type_0;

		// Token: 0x040009EB RID: 2539
		private static readonly IntPtr NativeMethodInfoPtr_CalculateAssociatedSystemType_Private_Type_0;

		// Token: 0x040009EC RID: 2540
		private static readonly IntPtr NativeMethodInfoPtr_get_FundamentalType_Public_Virtual_get_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0;

		// Token: 0x040009ED RID: 2541
		private static readonly IntPtr NativeMethodInfoPtr_get_ConstValKind_Public_Virtual_get_ConstValKind_0;

		// Token: 0x040009EE RID: 2542
		private static readonly IntPtr NativeMethodInfoPtr_GetAts_Public_Virtual_AggregateType_0;

		// Token: 0x020000BA RID: 186
		[ObfuscatedName("Microsoft.CSharp.RuntimeBinder.Semantics.AggregateType/<get_TypeHierarchy>d__17")]
		public sealed class _get_TypeHierarchy_d__17 : Object
		{
			// Token: 0x06000960 RID: 2400 RVA: 0x00038850 File Offset: 0x00036A50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _get_TypeHierarchy_d__17(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AggregateType._get_TypeHierarchy_d__17>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType._get_TypeHierarchy_d__17.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000961 RID: 2401 RVA: 0x000388B0 File Offset: 0x00036AB0
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType._get_TypeHierarchy_d__17.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000962 RID: 2402 RVA: 0x000388F4 File Offset: 0x00036AF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974310, XrefRangeEnd = 974320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType._get_TypeHierarchy_d__17.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700027F RID: 639
			// (get) Token: 0x06000963 RID: 2403 RVA: 0x00038944 File Offset: 0x00036B44
			public unsafe AggregateType System.Collections.Generic.IEnumerator<Microsoft.CSharp.RuntimeBinder.Semantics.AggregateType>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType._get_TypeHierarchy_d__17.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_Microsoft_CSharp_RuntimeBinder_Semantics_AggregateType__get_Current_Private_Virtual_Final_New_get_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
				}
			}

			// Token: 0x06000964 RID: 2404 RVA: 0x0003899C File Offset: 0x00036B9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974320, XrefRangeEnd = 974326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType._get_TypeHierarchy_d__17.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000280 RID: 640
			// (get) Token: 0x06000965 RID: 2405 RVA: 0x000389E0 File Offset: 0x00036BE0
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType._get_TypeHierarchy_d__17.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000966 RID: 2406 RVA: 0x00038A38 File Offset: 0x00036C38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974326, XrefRangeEnd = 974328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<AggregateType> System_Collections_Generic_IEnumerable_Microsoft_CSharp_RuntimeBinder_Semantics_AggregateType__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType._get_TypeHierarchy_d__17.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_Microsoft_CSharp_RuntimeBinder_Semantics_AggregateType__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<AggregateType>>(intPtr3) : null;
			}

			// Token: 0x06000967 RID: 2407 RVA: 0x00038A90 File Offset: 0x00036C90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateType._get_TypeHierarchy_d__17.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06000968 RID: 2408 RVA: 0x00038AE8 File Offset: 0x00036CE8
			// Note: this type is marked as 'beforefieldinit'.
			static _get_TypeHierarchy_d__17()
			{
				Il2CppClassPointerStore<AggregateType._get_TypeHierarchy_d__17>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AggregateType>.NativeClassPtr, "<get_TypeHierarchy>d__17");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AggregateType._get_TypeHierarchy_d__17>.NativeClassPtr);
				AggregateType._get_TypeHierarchy_d__17.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateType._get_TypeHierarchy_d__17>.NativeClassPtr, "<>1__state");
				AggregateType._get_TypeHierarchy_d__17.NativeFieldInfoPtr_field_Private_AggregateType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateType._get_TypeHierarchy_d__17>.NativeClassPtr, "<>2__current");
				AggregateType._get_TypeHierarchy_d__17.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateType._get_TypeHierarchy_d__17>.NativeClassPtr, "<>l__initialThreadId");
				AggregateType._get_TypeHierarchy_d__17.NativeFieldInfoPtr_field_Public_AggregateType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateType._get_TypeHierarchy_d__17>.NativeClassPtr, "<>4__this");
				AggregateType._get_TypeHierarchy_d__17.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateType._get_TypeHierarchy_d__17>.NativeClassPtr, "<>7__wrap1");
				AggregateType._get_TypeHierarchy_d__17.NativeFieldInfoPtr___7__wrap2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateType._get_TypeHierarchy_d__17>.NativeClassPtr, "<>7__wrap2");
				AggregateType._get_TypeHierarchy_d__17.NativeFieldInfoPtr__agg_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateType._get_TypeHierarchy_d__17>.NativeClassPtr, "<agg>5__4");
				AggregateType._get_TypeHierarchy_d__17.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType._get_TypeHierarchy_d__17>.NativeClassPtr, 100664615);
				AggregateType._get_TypeHierarchy_d__17.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType._get_TypeHierarchy_d__17>.NativeClassPtr, 100664616);
				AggregateType._get_TypeHierarchy_d__17.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType._get_TypeHierarchy_d__17>.NativeClassPtr, 100664617);
				AggregateType._get_TypeHierarchy_d__17.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_Microsoft_CSharp_RuntimeBinder_Semantics_AggregateType__get_Current_Private_Virtual_Final_New_get_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType._get_TypeHierarchy_d__17>.NativeClassPtr, 100664618);
				AggregateType._get_TypeHierarchy_d__17.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType._get_TypeHierarchy_d__17>.NativeClassPtr, 100664619);
				AggregateType._get_TypeHierarchy_d__17.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType._get_TypeHierarchy_d__17>.NativeClassPtr, 100664620);
				AggregateType._get_TypeHierarchy_d__17.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_Microsoft_CSharp_RuntimeBinder_Semantics_AggregateType__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType._get_TypeHierarchy_d__17>.NativeClassPtr, 100664621);
				AggregateType._get_TypeHierarchy_d__17.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateType._get_TypeHierarchy_d__17>.NativeClassPtr, 100664622);
			}

			// Token: 0x06000969 RID: 2409 RVA: 0x000020F4 File Offset: 0x000002F4
			public _get_TypeHierarchy_d__17(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000278 RID: 632
			// (get) Token: 0x0600096A RID: 2410 RVA: 0x00038C40 File Offset: 0x00036E40
			// (set) Token: 0x0600096B RID: 2411 RVA: 0x00038C68 File Offset: 0x00036E68
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType._get_TypeHierarchy_d__17.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType._get_TypeHierarchy_d__17.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000279 RID: 633
			// (get) Token: 0x0600096C RID: 2412 RVA: 0x00038C8C File Offset: 0x00036E8C
			// (set) Token: 0x0600096D RID: 2413 RVA: 0x00038CC0 File Offset: 0x00036EC0
			public unsafe AggregateType field_Private_AggregateType_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType._get_TypeHierarchy_d__17.NativeFieldInfoPtr_field_Private_AggregateType_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType._get_TypeHierarchy_d__17.NativeFieldInfoPtr_field_Private_AggregateType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700027A RID: 634
			// (get) Token: 0x0600096E RID: 2414 RVA: 0x00038CE8 File Offset: 0x00036EE8
			// (set) Token: 0x0600096F RID: 2415 RVA: 0x00038D10 File Offset: 0x00036F10
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType._get_TypeHierarchy_d__17.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType._get_TypeHierarchy_d__17.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x1700027B RID: 635
			// (get) Token: 0x06000970 RID: 2416 RVA: 0x00038D34 File Offset: 0x00036F34
			// (set) Token: 0x06000971 RID: 2417 RVA: 0x00038D68 File Offset: 0x00036F68
			public unsafe AggregateType field_Public_AggregateType_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType._get_TypeHierarchy_d__17.NativeFieldInfoPtr_field_Public_AggregateType_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType._get_TypeHierarchy_d__17.NativeFieldInfoPtr_field_Public_AggregateType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700027C RID: 636
			// (get) Token: 0x06000972 RID: 2418 RVA: 0x00038D90 File Offset: 0x00036F90
			// (set) Token: 0x06000973 RID: 2419 RVA: 0x00038DC4 File Offset: 0x00036FC4
			public unsafe Il2CppReferenceArray<CType> __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType._get_TypeHierarchy_d__17.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType._get_TypeHierarchy_d__17.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700027D RID: 637
			// (get) Token: 0x06000974 RID: 2420 RVA: 0x00038DEC File Offset: 0x00036FEC
			// (set) Token: 0x06000975 RID: 2421 RVA: 0x00038E14 File Offset: 0x00037014
			public unsafe int __7__wrap2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType._get_TypeHierarchy_d__17.NativeFieldInfoPtr___7__wrap2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType._get_TypeHierarchy_d__17.NativeFieldInfoPtr___7__wrap2)) = value;
				}
			}

			// Token: 0x1700027E RID: 638
			// (get) Token: 0x06000976 RID: 2422 RVA: 0x00038E38 File Offset: 0x00037038
			// (set) Token: 0x06000977 RID: 2423 RVA: 0x00038E6C File Offset: 0x0003706C
			public unsafe AggregateType _agg_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType._get_TypeHierarchy_d__17.NativeFieldInfoPtr__agg_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateType._get_TypeHierarchy_d__17.NativeFieldInfoPtr__agg_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040009EF RID: 2543
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040009F0 RID: 2544
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_AggregateType_0;

			// Token: 0x040009F1 RID: 2545
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x040009F2 RID: 2546
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_AggregateType_0;

			// Token: 0x040009F3 RID: 2547
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x040009F4 RID: 2548
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap2;

			// Token: 0x040009F5 RID: 2549
			private static readonly IntPtr NativeFieldInfoPtr__agg_5__4;

			// Token: 0x040009F6 RID: 2550
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040009F7 RID: 2551
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040009F8 RID: 2552
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040009F9 RID: 2553
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_Microsoft_CSharp_RuntimeBinder_Semantics_AggregateType__get_Current_Private_Virtual_Final_New_get_AggregateType_0;

			// Token: 0x040009FA RID: 2554
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040009FB RID: 2555
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040009FC RID: 2556
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_Microsoft_CSharp_RuntimeBinder_Semantics_AggregateType__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_AggregateType_0;

			// Token: 0x040009FD RID: 2557
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}

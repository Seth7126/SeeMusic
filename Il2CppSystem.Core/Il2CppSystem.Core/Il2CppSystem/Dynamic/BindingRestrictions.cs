using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Linq.Expressions;

namespace Il2CppSystem.Dynamic
{
	// Token: 0x02000324 RID: 804
	public class BindingRestrictions : Object
	{
		// Token: 0x06001A0E RID: 6670 RVA: 0x000924F8 File Offset: 0x000906F8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BindingRestrictions()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BindingRestrictions>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A0F RID: 6671 RVA: 0x00092544 File Offset: 0x00090744
		[CallerCount(0)]
		public unsafe virtual Expression GetExpression()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BindingRestrictions.NativeMethodInfoPtr_GetExpression_Internal_Abstract_Virtual_New_Expression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x06001A10 RID: 6672 RVA: 0x000925A8 File Offset: 0x000907A8
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 872952, RefRangeEnd = 872964, XrefRangeStart = 872934, XrefRangeEnd = 872952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BindingRestrictions Merge(BindingRestrictions restrictions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(restrictions);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.NativeMethodInfoPtr_Merge_Public_BindingRestrictions_BindingRestrictions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BindingRestrictions>(intPtr3) : null;
			}
		}

		// Token: 0x06001A11 RID: 6673 RVA: 0x00092618 File Offset: 0x00090818
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 872979, RefRangeEnd = 872981, XrefRangeStart = 872964, XrefRangeEnd = 872979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BindingRestrictions GetTypeRestriction(Expression expression, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.NativeMethodInfoPtr_GetTypeRestriction_Public_Static_BindingRestrictions_Expression_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BindingRestrictions>(intPtr3) : null;
		}

		// Token: 0x06001A12 RID: 6674 RVA: 0x00092690 File Offset: 0x00090890
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 873001, RefRangeEnd = 873003, XrefRangeStart = 872981, XrefRangeEnd = 873001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BindingRestrictions GetTypeRestriction(DynamicMetaObject obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.NativeMethodInfoPtr_GetTypeRestriction_Internal_Static_BindingRestrictions_DynamicMetaObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BindingRestrictions>(intPtr3) : null;
			}
		}

		// Token: 0x06001A13 RID: 6675 RVA: 0x000926F0 File Offset: 0x000908F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 873015, RefRangeEnd = 873016, XrefRangeStart = 873003, XrefRangeEnd = 873015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BindingRestrictions GetInstanceRestriction(Expression expression, Object instance)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.NativeMethodInfoPtr_GetInstanceRestriction_Public_Static_BindingRestrictions_Expression_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BindingRestrictions>(intPtr3) : null;
		}

		// Token: 0x06001A14 RID: 6676 RVA: 0x00092768 File Offset: 0x00090968
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 873036, RefRangeEnd = 873038, XrefRangeStart = 873016, XrefRangeEnd = 873036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BindingRestrictions GetExpressionRestriction(Expression expression)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.NativeMethodInfoPtr_GetExpressionRestriction_Public_Static_BindingRestrictions_Expression_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BindingRestrictions>(intPtr3) : null;
			}
		}

		// Token: 0x06001A15 RID: 6677 RVA: 0x000927C8 File Offset: 0x000909C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 873060, RefRangeEnd = 873061, XrefRangeStart = 873038, XrefRangeEnd = 873060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BindingRestrictions Combine(IList<DynamicMetaObject> contributingObjects)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contributingObjects);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.NativeMethodInfoPtr_Combine_Public_Static_BindingRestrictions_IList_1_DynamicMetaObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BindingRestrictions>(intPtr3) : null;
			}
		}

		// Token: 0x06001A16 RID: 6678 RVA: 0x00092828 File Offset: 0x00090A28
		[CallerCount(0)]
		public unsafe Expression ToExpression()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.NativeMethodInfoPtr_ToExpression_Public_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x06001A17 RID: 6679 RVA: 0x00092880 File Offset: 0x00090A80
		// Note: this type is marked as 'beforefieldinit'.
		static BindingRestrictions()
		{
			Il2CppClassPointerStore<BindingRestrictions>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Dynamic", "BindingRestrictions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BindingRestrictions>.NativeClassPtr);
			BindingRestrictions.NativeFieldInfoPtr_Empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingRestrictions>.NativeClassPtr, "Empty");
			BindingRestrictions.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions>.NativeClassPtr, 100666493);
			BindingRestrictions.NativeMethodInfoPtr_GetExpression_Internal_Abstract_Virtual_New_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions>.NativeClassPtr, 100666494);
			BindingRestrictions.NativeMethodInfoPtr_Merge_Public_BindingRestrictions_BindingRestrictions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions>.NativeClassPtr, 100666495);
			BindingRestrictions.NativeMethodInfoPtr_GetTypeRestriction_Public_Static_BindingRestrictions_Expression_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions>.NativeClassPtr, 100666496);
			BindingRestrictions.NativeMethodInfoPtr_GetTypeRestriction_Internal_Static_BindingRestrictions_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions>.NativeClassPtr, 100666497);
			BindingRestrictions.NativeMethodInfoPtr_GetInstanceRestriction_Public_Static_BindingRestrictions_Expression_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions>.NativeClassPtr, 100666498);
			BindingRestrictions.NativeMethodInfoPtr_GetExpressionRestriction_Public_Static_BindingRestrictions_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions>.NativeClassPtr, 100666499);
			BindingRestrictions.NativeMethodInfoPtr_Combine_Public_Static_BindingRestrictions_IList_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions>.NativeClassPtr, 100666500);
			BindingRestrictions.NativeMethodInfoPtr_ToExpression_Public_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions>.NativeClassPtr, 100666501);
		}

		// Token: 0x06001A18 RID: 6680 RVA: 0x00002075 File Offset: 0x00000275
		public BindingRestrictions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06001A19 RID: 6681 RVA: 0x00092978 File Offset: 0x00090B78
		// (set) Token: 0x06001A1A RID: 6682 RVA: 0x000929A3 File Offset: 0x00090BA3
		public unsafe static BindingRestrictions Empty
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BindingRestrictions.NativeFieldInfoPtr_Empty, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BindingRestrictions>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BindingRestrictions.NativeFieldInfoPtr_Empty, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400118C RID: 4492
		private static readonly IntPtr NativeFieldInfoPtr_Empty;

		// Token: 0x0400118D RID: 4493
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x0400118E RID: 4494
		private static readonly IntPtr NativeMethodInfoPtr_GetExpression_Internal_Abstract_Virtual_New_Expression_0;

		// Token: 0x0400118F RID: 4495
		private static readonly IntPtr NativeMethodInfoPtr_Merge_Public_BindingRestrictions_BindingRestrictions_0;

		// Token: 0x04001190 RID: 4496
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeRestriction_Public_Static_BindingRestrictions_Expression_Type_0;

		// Token: 0x04001191 RID: 4497
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeRestriction_Internal_Static_BindingRestrictions_DynamicMetaObject_0;

		// Token: 0x04001192 RID: 4498
		private static readonly IntPtr NativeMethodInfoPtr_GetInstanceRestriction_Public_Static_BindingRestrictions_Expression_Object_0;

		// Token: 0x04001193 RID: 4499
		private static readonly IntPtr NativeMethodInfoPtr_GetExpressionRestriction_Public_Static_BindingRestrictions_Expression_0;

		// Token: 0x04001194 RID: 4500
		private static readonly IntPtr NativeMethodInfoPtr_Combine_Public_Static_BindingRestrictions_IList_1_DynamicMetaObject_0;

		// Token: 0x04001195 RID: 4501
		private static readonly IntPtr NativeMethodInfoPtr_ToExpression_Public_Expression_0;

		// Token: 0x02000325 RID: 805
		public sealed class TestBuilder : Object
		{
			// Token: 0x06001A1B RID: 6683 RVA: 0x000929B8 File Offset: 0x00090BB8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 872742, RefRangeEnd = 872743, XrefRangeStart = 872723, XrefRangeEnd = 872742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Append(BindingRestrictions restrictions)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(restrictions);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.TestBuilder.NativeMethodInfoPtr_Append_Internal_Void_BindingRestrictions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001A1C RID: 6684 RVA: 0x00092A14 File Offset: 0x00090C14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872743, XrefRangeEnd = 872754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Expression ToExpression()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.TestBuilder.NativeMethodInfoPtr_ToExpression_Internal_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}

			// Token: 0x06001A1D RID: 6685 RVA: 0x00092A6C File Offset: 0x00090C6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872754, XrefRangeEnd = 872770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Push(Expression node, int depth)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.TestBuilder.NativeMethodInfoPtr_Push_Private_Void_Expression_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001A1E RID: 6686 RVA: 0x00092AD8 File Offset: 0x00090CD8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872770, XrefRangeEnd = 872786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TestBuilder()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BindingRestrictions.TestBuilder>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.TestBuilder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001A1F RID: 6687 RVA: 0x00092B24 File Offset: 0x00090D24
			// Note: this type is marked as 'beforefieldinit'.
			static TestBuilder()
			{
				Il2CppClassPointerStore<BindingRestrictions.TestBuilder>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BindingRestrictions>.NativeClassPtr, "TestBuilder");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BindingRestrictions.TestBuilder>.NativeClassPtr);
				BindingRestrictions.TestBuilder.NativeFieldInfoPtr__unique = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingRestrictions.TestBuilder>.NativeClassPtr, "_unique");
				BindingRestrictions.TestBuilder.NativeFieldInfoPtr__tests = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingRestrictions.TestBuilder>.NativeClassPtr, "_tests");
				BindingRestrictions.TestBuilder.NativeMethodInfoPtr_Append_Internal_Void_BindingRestrictions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions.TestBuilder>.NativeClassPtr, 100666503);
				BindingRestrictions.TestBuilder.NativeMethodInfoPtr_ToExpression_Internal_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions.TestBuilder>.NativeClassPtr, 100666504);
				BindingRestrictions.TestBuilder.NativeMethodInfoPtr_Push_Private_Void_Expression_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions.TestBuilder>.NativeClassPtr, 100666505);
				BindingRestrictions.TestBuilder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions.TestBuilder>.NativeClassPtr, 100666506);
			}

			// Token: 0x06001A20 RID: 6688 RVA: 0x00002075 File Offset: 0x00000275
			public TestBuilder(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700068C RID: 1676
			// (get) Token: 0x06001A21 RID: 6689 RVA: 0x00092BC8 File Offset: 0x00090DC8
			// (set) Token: 0x06001A22 RID: 6690 RVA: 0x00092BFC File Offset: 0x00090DFC
			public unsafe HashSet<BindingRestrictions> _unique
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.TestBuilder.NativeFieldInfoPtr__unique);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<BindingRestrictions>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.TestBuilder.NativeFieldInfoPtr__unique), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700068D RID: 1677
			// (get) Token: 0x06001A23 RID: 6691 RVA: 0x00092C24 File Offset: 0x00090E24
			// (set) Token: 0x06001A24 RID: 6692 RVA: 0x00092C58 File Offset: 0x00090E58
			public unsafe Stack<BindingRestrictions.TestBuilder.AndNode> _tests
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.TestBuilder.NativeFieldInfoPtr__tests);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<BindingRestrictions.TestBuilder.AndNode>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.TestBuilder.NativeFieldInfoPtr__tests), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001196 RID: 4502
			private static readonly IntPtr NativeFieldInfoPtr__unique;

			// Token: 0x04001197 RID: 4503
			private static readonly IntPtr NativeFieldInfoPtr__tests;

			// Token: 0x04001198 RID: 4504
			private static readonly IntPtr NativeMethodInfoPtr_Append_Internal_Void_BindingRestrictions_0;

			// Token: 0x04001199 RID: 4505
			private static readonly IntPtr NativeMethodInfoPtr_ToExpression_Internal_Expression_0;

			// Token: 0x0400119A RID: 4506
			private static readonly IntPtr NativeMethodInfoPtr_Push_Private_Void_Expression_Int32_0;

			// Token: 0x0400119B RID: 4507
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x02000326 RID: 806
			public sealed class AndNode : ValueType
			{
				// Token: 0x06001A25 RID: 6693 RVA: 0x00092C80 File Offset: 0x00090E80
				// Note: this type is marked as 'beforefieldinit'.
				static AndNode()
				{
					Il2CppClassPointerStore<BindingRestrictions.TestBuilder.AndNode>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BindingRestrictions.TestBuilder>.NativeClassPtr, "AndNode");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BindingRestrictions.TestBuilder.AndNode>.NativeClassPtr);
					BindingRestrictions.TestBuilder.AndNode.NativeFieldInfoPtr_Depth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingRestrictions.TestBuilder.AndNode>.NativeClassPtr, "Depth");
					BindingRestrictions.TestBuilder.AndNode.NativeFieldInfoPtr_Node = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingRestrictions.TestBuilder.AndNode>.NativeClassPtr, "Node");
				}

				// Token: 0x06001A26 RID: 6694 RVA: 0x0001C4B6 File Offset: 0x0001A6B6
				public AndNode(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x06001A27 RID: 6695 RVA: 0x00092CD3 File Offset: 0x00090ED3
				public AndNode()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BindingRestrictions.TestBuilder.AndNode>.NativeClassPtr))
				{
				}

				// Token: 0x1700068E RID: 1678
				// (get) Token: 0x06001A28 RID: 6696 RVA: 0x00092CE8 File Offset: 0x00090EE8
				// (set) Token: 0x06001A29 RID: 6697 RVA: 0x00092D10 File Offset: 0x00090F10
				public unsafe int Depth
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.TestBuilder.AndNode.NativeFieldInfoPtr_Depth);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.TestBuilder.AndNode.NativeFieldInfoPtr_Depth)) = value;
					}
				}

				// Token: 0x1700068F RID: 1679
				// (get) Token: 0x06001A2A RID: 6698 RVA: 0x00092D34 File Offset: 0x00090F34
				// (set) Token: 0x06001A2B RID: 6699 RVA: 0x00092D68 File Offset: 0x00090F68
				public unsafe Expression Node
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.TestBuilder.AndNode.NativeFieldInfoPtr_Node);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.TestBuilder.AndNode.NativeFieldInfoPtr_Node), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400119C RID: 4508
				private static readonly IntPtr NativeFieldInfoPtr_Depth;

				// Token: 0x0400119D RID: 4509
				private static readonly IntPtr NativeFieldInfoPtr_Node;
			}
		}

		// Token: 0x02000327 RID: 807
		public sealed class MergedRestriction : BindingRestrictions
		{
			// Token: 0x06001A2C RID: 6700 RVA: 0x00092D90 File Offset: 0x00090F90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872786, XrefRangeEnd = 872792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MergedRestriction(BindingRestrictions left, BindingRestrictions right)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BindingRestrictions.MergedRestriction>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.MergedRestriction.NativeMethodInfoPtr__ctor_Internal_Void_BindingRestrictions_BindingRestrictions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001A2D RID: 6701 RVA: 0x00092E0C File Offset: 0x0009100C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872792, XrefRangeEnd = 872839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Expression GetExpression()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.MergedRestriction.NativeMethodInfoPtr_GetExpression_Internal_Virtual_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}

			// Token: 0x06001A2E RID: 6702 RVA: 0x00092E64 File Offset: 0x00091064
			// Note: this type is marked as 'beforefieldinit'.
			static MergedRestriction()
			{
				Il2CppClassPointerStore<BindingRestrictions.MergedRestriction>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BindingRestrictions>.NativeClassPtr, "MergedRestriction");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BindingRestrictions.MergedRestriction>.NativeClassPtr);
				BindingRestrictions.MergedRestriction.NativeFieldInfoPtr_Left = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingRestrictions.MergedRestriction>.NativeClassPtr, "Left");
				BindingRestrictions.MergedRestriction.NativeFieldInfoPtr_Right = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingRestrictions.MergedRestriction>.NativeClassPtr, "Right");
				BindingRestrictions.MergedRestriction.NativeMethodInfoPtr__ctor_Internal_Void_BindingRestrictions_BindingRestrictions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions.MergedRestriction>.NativeClassPtr, 100666507);
				BindingRestrictions.MergedRestriction.NativeMethodInfoPtr_GetExpression_Internal_Virtual_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions.MergedRestriction>.NativeClassPtr, 100666508);
			}

			// Token: 0x06001A2F RID: 6703 RVA: 0x00092EDF File Offset: 0x000910DF
			public MergedRestriction(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000690 RID: 1680
			// (get) Token: 0x06001A30 RID: 6704 RVA: 0x00092EE8 File Offset: 0x000910E8
			// (set) Token: 0x06001A31 RID: 6705 RVA: 0x00092F1C File Offset: 0x0009111C
			public unsafe BindingRestrictions Left
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.MergedRestriction.NativeFieldInfoPtr_Left);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BindingRestrictions>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.MergedRestriction.NativeFieldInfoPtr_Left), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000691 RID: 1681
			// (get) Token: 0x06001A32 RID: 6706 RVA: 0x00092F44 File Offset: 0x00091144
			// (set) Token: 0x06001A33 RID: 6707 RVA: 0x00092F78 File Offset: 0x00091178
			public unsafe BindingRestrictions Right
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.MergedRestriction.NativeFieldInfoPtr_Right);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BindingRestrictions>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.MergedRestriction.NativeFieldInfoPtr_Right), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400119E RID: 4510
			private static readonly IntPtr NativeFieldInfoPtr_Left;

			// Token: 0x0400119F RID: 4511
			private static readonly IntPtr NativeFieldInfoPtr_Right;

			// Token: 0x040011A0 RID: 4512
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_BindingRestrictions_BindingRestrictions_0;

			// Token: 0x040011A1 RID: 4513
			private static readonly IntPtr NativeMethodInfoPtr_GetExpression_Internal_Virtual_Expression_0;
		}

		// Token: 0x02000328 RID: 808
		public sealed class CustomRestriction : BindingRestrictions
		{
			// Token: 0x06001A34 RID: 6708 RVA: 0x00092FA0 File Offset: 0x000911A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872839, XrefRangeEnd = 872844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CustomRestriction(Expression expression)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BindingRestrictions.CustomRestriction>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.CustomRestriction.NativeMethodInfoPtr__ctor_Internal_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001A35 RID: 6709 RVA: 0x00093004 File Offset: 0x00091204
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872844, XrefRangeEnd = 872846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Equals(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.CustomRestriction.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001A36 RID: 6710 RVA: 0x0009306C File Offset: 0x0009126C
			[CallerCount(0)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.CustomRestriction.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001A37 RID: 6711 RVA: 0x000930BC File Offset: 0x000912BC
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Expression GetExpression()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.CustomRestriction.NativeMethodInfoPtr_GetExpression_Internal_Virtual_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}

			// Token: 0x06001A38 RID: 6712 RVA: 0x00093114 File Offset: 0x00091314
			// Note: this type is marked as 'beforefieldinit'.
			static CustomRestriction()
			{
				Il2CppClassPointerStore<BindingRestrictions.CustomRestriction>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BindingRestrictions>.NativeClassPtr, "CustomRestriction");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BindingRestrictions.CustomRestriction>.NativeClassPtr);
				BindingRestrictions.CustomRestriction.NativeFieldInfoPtr__expression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingRestrictions.CustomRestriction>.NativeClassPtr, "_expression");
				BindingRestrictions.CustomRestriction.NativeMethodInfoPtr__ctor_Internal_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions.CustomRestriction>.NativeClassPtr, 100666509);
				BindingRestrictions.CustomRestriction.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions.CustomRestriction>.NativeClassPtr, 100666510);
				BindingRestrictions.CustomRestriction.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions.CustomRestriction>.NativeClassPtr, 100666511);
				BindingRestrictions.CustomRestriction.NativeMethodInfoPtr_GetExpression_Internal_Virtual_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions.CustomRestriction>.NativeClassPtr, 100666512);
			}

			// Token: 0x06001A39 RID: 6713 RVA: 0x00092EDF File Offset: 0x000910DF
			public CustomRestriction(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000692 RID: 1682
			// (get) Token: 0x06001A3A RID: 6714 RVA: 0x000931A4 File Offset: 0x000913A4
			// (set) Token: 0x06001A3B RID: 6715 RVA: 0x000931D8 File Offset: 0x000913D8
			public unsafe Expression _expression
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.CustomRestriction.NativeFieldInfoPtr__expression);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.CustomRestriction.NativeFieldInfoPtr__expression), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040011A2 RID: 4514
			private static readonly IntPtr NativeFieldInfoPtr__expression;

			// Token: 0x040011A3 RID: 4515
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Expression_0;

			// Token: 0x040011A4 RID: 4516
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

			// Token: 0x040011A5 RID: 4517
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

			// Token: 0x040011A6 RID: 4518
			private static readonly IntPtr NativeMethodInfoPtr_GetExpression_Internal_Virtual_Expression_0;
		}

		// Token: 0x02000329 RID: 809
		public sealed class TypeRestriction : BindingRestrictions
		{
			// Token: 0x06001A3C RID: 6716 RVA: 0x00093200 File Offset: 0x00091400
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872846, XrefRangeEnd = 872852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TypeRestriction(Expression parameter, Type type)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BindingRestrictions.TypeRestriction>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameter);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.TypeRestriction.NativeMethodInfoPtr__ctor_Internal_Void_Expression_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001A3D RID: 6717 RVA: 0x0009327C File Offset: 0x0009147C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872852, XrefRangeEnd = 872855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Equals(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.TypeRestriction.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001A3E RID: 6718 RVA: 0x000932E4 File Offset: 0x000914E4
			[CallerCount(0)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.TypeRestriction.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001A3F RID: 6719 RVA: 0x00093334 File Offset: 0x00091534
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872855, XrefRangeEnd = 872859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Expression GetExpression()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.TypeRestriction.NativeMethodInfoPtr_GetExpression_Internal_Virtual_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}

			// Token: 0x06001A40 RID: 6720 RVA: 0x0009338C File Offset: 0x0009158C
			// Note: this type is marked as 'beforefieldinit'.
			static TypeRestriction()
			{
				Il2CppClassPointerStore<BindingRestrictions.TypeRestriction>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BindingRestrictions>.NativeClassPtr, "TypeRestriction");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BindingRestrictions.TypeRestriction>.NativeClassPtr);
				BindingRestrictions.TypeRestriction.NativeFieldInfoPtr__expression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingRestrictions.TypeRestriction>.NativeClassPtr, "_expression");
				BindingRestrictions.TypeRestriction.NativeFieldInfoPtr__type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingRestrictions.TypeRestriction>.NativeClassPtr, "_type");
				BindingRestrictions.TypeRestriction.NativeMethodInfoPtr__ctor_Internal_Void_Expression_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions.TypeRestriction>.NativeClassPtr, 100666513);
				BindingRestrictions.TypeRestriction.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions.TypeRestriction>.NativeClassPtr, 100666514);
				BindingRestrictions.TypeRestriction.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions.TypeRestriction>.NativeClassPtr, 100666515);
				BindingRestrictions.TypeRestriction.NativeMethodInfoPtr_GetExpression_Internal_Virtual_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions.TypeRestriction>.NativeClassPtr, 100666516);
			}

			// Token: 0x06001A41 RID: 6721 RVA: 0x00092EDF File Offset: 0x000910DF
			public TypeRestriction(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000693 RID: 1683
			// (get) Token: 0x06001A42 RID: 6722 RVA: 0x00093430 File Offset: 0x00091630
			// (set) Token: 0x06001A43 RID: 6723 RVA: 0x00093464 File Offset: 0x00091664
			public unsafe Expression _expression
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.TypeRestriction.NativeFieldInfoPtr__expression);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.TypeRestriction.NativeFieldInfoPtr__expression), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000694 RID: 1684
			// (get) Token: 0x06001A44 RID: 6724 RVA: 0x0009348C File Offset: 0x0009168C
			// (set) Token: 0x06001A45 RID: 6725 RVA: 0x000934C0 File Offset: 0x000916C0
			public unsafe Type _type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.TypeRestriction.NativeFieldInfoPtr__type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.TypeRestriction.NativeFieldInfoPtr__type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040011A7 RID: 4519
			private static readonly IntPtr NativeFieldInfoPtr__expression;

			// Token: 0x040011A8 RID: 4520
			private static readonly IntPtr NativeFieldInfoPtr__type;

			// Token: 0x040011A9 RID: 4521
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Expression_Type_0;

			// Token: 0x040011AA RID: 4522
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

			// Token: 0x040011AB RID: 4523
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

			// Token: 0x040011AC RID: 4524
			private static readonly IntPtr NativeMethodInfoPtr_GetExpression_Internal_Virtual_Expression_0;
		}

		// Token: 0x0200032A RID: 810
		public sealed class InstanceRestriction : BindingRestrictions
		{
			// Token: 0x06001A46 RID: 6726 RVA: 0x000934E8 File Offset: 0x000916E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872859, XrefRangeEnd = 872865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe InstanceRestriction(Expression parameter, Object instance)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BindingRestrictions.InstanceRestriction>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameter);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.InstanceRestriction.NativeMethodInfoPtr__ctor_Internal_Void_Expression_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001A47 RID: 6727 RVA: 0x00093564 File Offset: 0x00091764
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872865, XrefRangeEnd = 872867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Equals(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.InstanceRestriction.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001A48 RID: 6728 RVA: 0x000935CC File Offset: 0x000917CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872867, XrefRangeEnd = 872868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.InstanceRestriction.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001A49 RID: 6729 RVA: 0x0009361C File Offset: 0x0009181C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872868, XrefRangeEnd = 872934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Expression GetExpression()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingRestrictions.InstanceRestriction.NativeMethodInfoPtr_GetExpression_Internal_Virtual_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}

			// Token: 0x06001A4A RID: 6730 RVA: 0x00093674 File Offset: 0x00091874
			// Note: this type is marked as 'beforefieldinit'.
			static InstanceRestriction()
			{
				Il2CppClassPointerStore<BindingRestrictions.InstanceRestriction>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BindingRestrictions>.NativeClassPtr, "InstanceRestriction");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BindingRestrictions.InstanceRestriction>.NativeClassPtr);
				BindingRestrictions.InstanceRestriction.NativeFieldInfoPtr__expression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingRestrictions.InstanceRestriction>.NativeClassPtr, "_expression");
				BindingRestrictions.InstanceRestriction.NativeFieldInfoPtr__instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingRestrictions.InstanceRestriction>.NativeClassPtr, "_instance");
				BindingRestrictions.InstanceRestriction.NativeMethodInfoPtr__ctor_Internal_Void_Expression_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions.InstanceRestriction>.NativeClassPtr, 100666517);
				BindingRestrictions.InstanceRestriction.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions.InstanceRestriction>.NativeClassPtr, 100666518);
				BindingRestrictions.InstanceRestriction.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions.InstanceRestriction>.NativeClassPtr, 100666519);
				BindingRestrictions.InstanceRestriction.NativeMethodInfoPtr_GetExpression_Internal_Virtual_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingRestrictions.InstanceRestriction>.NativeClassPtr, 100666520);
			}

			// Token: 0x06001A4B RID: 6731 RVA: 0x00092EDF File Offset: 0x000910DF
			public InstanceRestriction(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000695 RID: 1685
			// (get) Token: 0x06001A4C RID: 6732 RVA: 0x00093718 File Offset: 0x00091918
			// (set) Token: 0x06001A4D RID: 6733 RVA: 0x0009374C File Offset: 0x0009194C
			public unsafe Expression _expression
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.InstanceRestriction.NativeFieldInfoPtr__expression);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.InstanceRestriction.NativeFieldInfoPtr__expression), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000696 RID: 1686
			// (get) Token: 0x06001A4E RID: 6734 RVA: 0x00093774 File Offset: 0x00091974
			// (set) Token: 0x06001A4F RID: 6735 RVA: 0x000937A8 File Offset: 0x000919A8
			public unsafe Object _instance
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.InstanceRestriction.NativeFieldInfoPtr__instance);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingRestrictions.InstanceRestriction.NativeFieldInfoPtr__instance), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040011AD RID: 4525
			private static readonly IntPtr NativeFieldInfoPtr__expression;

			// Token: 0x040011AE RID: 4526
			private static readonly IntPtr NativeFieldInfoPtr__instance;

			// Token: 0x040011AF RID: 4527
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Expression_Object_0;

			// Token: 0x040011B0 RID: 4528
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

			// Token: 0x040011B1 RID: 4529
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

			// Token: 0x040011B2 RID: 4530
			private static readonly IntPtr NativeMethodInfoPtr_GetExpression_Internal_Virtual_Expression_0;
		}

		// Token: 0x0200032B RID: 811
		public sealed class BindingRestrictionsProxy : Object
		{
			// Token: 0x06001A50 RID: 6736 RVA: 0x000937CD File Offset: 0x000919CD
			// Note: this type is marked as 'beforefieldinit'.
			static BindingRestrictionsProxy()
			{
				Il2CppClassPointerStore<BindingRestrictions.BindingRestrictionsProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BindingRestrictions>.NativeClassPtr, "BindingRestrictionsProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BindingRestrictions.BindingRestrictionsProxy>.NativeClassPtr);
			}

			// Token: 0x06001A51 RID: 6737 RVA: 0x00002075 File Offset: 0x00000275
			public BindingRestrictionsProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}
	}
}

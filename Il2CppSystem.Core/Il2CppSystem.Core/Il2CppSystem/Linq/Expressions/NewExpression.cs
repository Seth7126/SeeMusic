using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x02000123 RID: 291
	public class NewExpression : Expression
	{
		// Token: 0x06000A7E RID: 2686 RVA: 0x00043AE4 File Offset: 0x00041CE4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 859958, RefRangeEnd = 859961, XrefRangeStart = 859951, XrefRangeEnd = 859958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NewExpression(ConstructorInfo constructor, IReadOnlyList<Expression> arguments, ReadOnlyCollection<MemberInfo> members)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NewExpression>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(constructor);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(members);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewExpression.NativeMethodInfoPtr__ctor_Internal_Void_ConstructorInfo_IReadOnlyList_1_Expression_ReadOnlyCollection_1_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000A7F RID: 2687 RVA: 0x00043B78 File Offset: 0x00041D78
		public unsafe override Type Type
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859961, XrefRangeEnd = 859962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NewExpression.NativeMethodInfoPtr_get_Type_Public_Virtual_get_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000A80 RID: 2688 RVA: 0x00043BDC File Offset: 0x00041DDC
		public unsafe override ExpressionType NodeType
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 526182, RefRangeEnd = 526185, XrefRangeStart = 526182, XrefRangeEnd = 526185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewExpression.NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000A81 RID: 2689 RVA: 0x00043C2C File Offset: 0x00041E2C
		public unsafe ConstructorInfo Constructor
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewExpression.NativeMethodInfoPtr_get_Constructor_Public_get_ConstructorInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConstructorInfo>(intPtr3) : null;
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000A82 RID: 2690 RVA: 0x00043C84 File Offset: 0x00041E84
		public unsafe ReadOnlyCollection<Expression> Arguments
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859962, XrefRangeEnd = 859965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewExpression.NativeMethodInfoPtr_get_Arguments_Public_get_ReadOnlyCollection_1_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<Expression>>(intPtr3) : null;
			}
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x00043CDC File Offset: 0x00041EDC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 859969, RefRangeEnd = 859971, XrefRangeStart = 859965, XrefRangeEnd = 859969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expression GetArgument(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewExpression.NativeMethodInfoPtr_GetArgument_Public_Virtual_Final_New_Expression_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000A84 RID: 2692 RVA: 0x00043D44 File Offset: 0x00041F44
		public unsafe virtual int ArgumentCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859971, XrefRangeEnd = 859975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewExpression.NativeMethodInfoPtr_get_ArgumentCount_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000A85 RID: 2693 RVA: 0x00043D94 File Offset: 0x00041F94
		public unsafe ReadOnlyCollection<MemberInfo> Members
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewExpression.NativeMethodInfoPtr_get_Members_Public_get_ReadOnlyCollection_1_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<MemberInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x00043DEC File Offset: 0x00041FEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859975, XrefRangeEnd = 859976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression Accept(ExpressionVisitor visitor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(visitor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NewExpression.NativeMethodInfoPtr_Accept_FamOrAssem_Virtual_Expression_ExpressionVisitor_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x00043E64 File Offset: 0x00042064
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859976, XrefRangeEnd = 859986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NewExpression Update(IEnumerable<Expression> arguments)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arguments);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewExpression.NativeMethodInfoPtr_Update_Public_NewExpression_IEnumerable_1_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NewExpression>(intPtr3) : null;
			}
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x00043ED4 File Offset: 0x000420D4
		// Note: this type is marked as 'beforefieldinit'.
		static NewExpression()
		{
			Il2CppClassPointerStore<NewExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "NewExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NewExpression>.NativeClassPtr);
			NewExpression.NativeFieldInfoPtr__arguments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NewExpression>.NativeClassPtr, "_arguments");
			NewExpression.NativeFieldInfoPtr_field_Private_ConstructorInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NewExpression>.NativeClassPtr, "<Constructor>k__BackingField");
			NewExpression.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_MemberInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NewExpression>.NativeClassPtr, "<Members>k__BackingField");
			NewExpression.NativeMethodInfoPtr__ctor_Internal_Void_ConstructorInfo_IReadOnlyList_1_Expression_ReadOnlyCollection_1_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewExpression>.NativeClassPtr, 100664679);
			NewExpression.NativeMethodInfoPtr_get_Type_Public_Virtual_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewExpression>.NativeClassPtr, 100664680);
			NewExpression.NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewExpression>.NativeClassPtr, 100664681);
			NewExpression.NativeMethodInfoPtr_get_Constructor_Public_get_ConstructorInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewExpression>.NativeClassPtr, 100664682);
			NewExpression.NativeMethodInfoPtr_get_Arguments_Public_get_ReadOnlyCollection_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewExpression>.NativeClassPtr, 100664683);
			NewExpression.NativeMethodInfoPtr_GetArgument_Public_Virtual_Final_New_Expression_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewExpression>.NativeClassPtr, 100664684);
			NewExpression.NativeMethodInfoPtr_get_ArgumentCount_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewExpression>.NativeClassPtr, 100664685);
			NewExpression.NativeMethodInfoPtr_get_Members_Public_get_ReadOnlyCollection_1_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewExpression>.NativeClassPtr, 100664686);
			NewExpression.NativeMethodInfoPtr_Accept_FamOrAssem_Virtual_Expression_ExpressionVisitor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewExpression>.NativeClassPtr, 100664687);
			NewExpression.NativeMethodInfoPtr_Update_Public_NewExpression_IEnumerable_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewExpression>.NativeClassPtr, 100664688);
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x0001F3C4 File Offset: 0x0001D5C4
		public NewExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000A8A RID: 2698 RVA: 0x00044008 File Offset: 0x00042208
		// (set) Token: 0x06000A8B RID: 2699 RVA: 0x0004403C File Offset: 0x0004223C
		public unsafe IReadOnlyList<Expression> _arguments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewExpression.NativeFieldInfoPtr__arguments);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<Expression>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewExpression.NativeFieldInfoPtr__arguments), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000A8C RID: 2700 RVA: 0x00044064 File Offset: 0x00042264
		// (set) Token: 0x06000A8D RID: 2701 RVA: 0x00044098 File Offset: 0x00042298
		public unsafe ConstructorInfo field_Private_ConstructorInfo_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewExpression.NativeFieldInfoPtr_field_Private_ConstructorInfo_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConstructorInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewExpression.NativeFieldInfoPtr_field_Private_ConstructorInfo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000A8E RID: 2702 RVA: 0x000440C0 File Offset: 0x000422C0
		// (set) Token: 0x06000A8F RID: 2703 RVA: 0x000440F4 File Offset: 0x000422F4
		public unsafe ReadOnlyCollection<MemberInfo> field_Private_ReadOnlyCollection_1_MemberInfo_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewExpression.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_MemberInfo_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<MemberInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewExpression.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_MemberInfo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007C1 RID: 1985
		private static readonly IntPtr NativeFieldInfoPtr__arguments;

		// Token: 0x040007C2 RID: 1986
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ConstructorInfo_0;

		// Token: 0x040007C3 RID: 1987
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_MemberInfo_0;

		// Token: 0x040007C4 RID: 1988
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ConstructorInfo_IReadOnlyList_1_Expression_ReadOnlyCollection_1_MemberInfo_0;

		// Token: 0x040007C5 RID: 1989
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_get_Type_0;

		// Token: 0x040007C6 RID: 1990
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0;

		// Token: 0x040007C7 RID: 1991
		private static readonly IntPtr NativeMethodInfoPtr_get_Constructor_Public_get_ConstructorInfo_0;

		// Token: 0x040007C8 RID: 1992
		private static readonly IntPtr NativeMethodInfoPtr_get_Arguments_Public_get_ReadOnlyCollection_1_Expression_0;

		// Token: 0x040007C9 RID: 1993
		private static readonly IntPtr NativeMethodInfoPtr_GetArgument_Public_Virtual_Final_New_Expression_Int32_0;

		// Token: 0x040007CA RID: 1994
		private static readonly IntPtr NativeMethodInfoPtr_get_ArgumentCount_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x040007CB RID: 1995
		private static readonly IntPtr NativeMethodInfoPtr_get_Members_Public_get_ReadOnlyCollection_1_MemberInfo_0;

		// Token: 0x040007CC RID: 1996
		private static readonly IntPtr NativeMethodInfoPtr_Accept_FamOrAssem_Virtual_Expression_ExpressionVisitor_0;

		// Token: 0x040007CD RID: 1997
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_NewExpression_IEnumerable_1_Expression_0;
	}
}

using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.CompilerServices;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x020000D8 RID: 216
	public class TypedDynamicExpressionN : DynamicExpressionN
	{
		// Token: 0x06000733 RID: 1843 RVA: 0x0002FD88 File Offset: 0x0002DF88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 857041, XrefRangeEnd = 857044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypedDynamicExpressionN(Type returnType, Type delegateType, CallSiteBinder binder, IReadOnlyList<Expression> arguments)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypedDynamicExpressionN>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(returnType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(delegateType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedDynamicExpressionN.NativeMethodInfoPtr__ctor_Internal_Void_Type_Type_CallSiteBinder_IReadOnlyList_1_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x0002FE34 File Offset: 0x0002E034
		public unsafe override Type Type
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedDynamicExpressionN.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x0002FE8C File Offset: 0x0002E08C
		// Note: this type is marked as 'beforefieldinit'.
		static TypedDynamicExpressionN()
		{
			Il2CppClassPointerStore<TypedDynamicExpressionN>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "TypedDynamicExpressionN");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypedDynamicExpressionN>.NativeClassPtr);
			TypedDynamicExpressionN.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypedDynamicExpressionN>.NativeClassPtr, "<Type>k__BackingField");
			TypedDynamicExpressionN.NativeMethodInfoPtr__ctor_Internal_Void_Type_Type_CallSiteBinder_IReadOnlyList_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedDynamicExpressionN>.NativeClassPtr, 100664174);
			TypedDynamicExpressionN.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedDynamicExpressionN>.NativeClassPtr, 100664175);
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x0002FEF8 File Offset: 0x0002E0F8
		public TypedDynamicExpressionN(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000737 RID: 1847 RVA: 0x0002FF04 File Offset: 0x0002E104
		// (set) Token: 0x06000738 RID: 1848 RVA: 0x0002FF38 File Offset: 0x0002E138
		public new unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedDynamicExpressionN.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedDynamicExpressionN.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004FE RID: 1278
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x040004FF RID: 1279
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_Type_CallSiteBinder_IReadOnlyList_1_Expression_0;

		// Token: 0x04000500 RID: 1280
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0;
	}
}

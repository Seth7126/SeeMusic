using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.CompilerServices;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x020000DA RID: 218
	public sealed class TypedDynamicExpression1 : DynamicExpression1
	{
		// Token: 0x06000742 RID: 1858 RVA: 0x0003028C File Offset: 0x0002E48C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypedDynamicExpression1(Type retType, Type delegateType, CallSiteBinder binder, Expression arg0)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypedDynamicExpression1>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(retType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(delegateType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedDynamicExpression1.NativeMethodInfoPtr__ctor_Internal_Void_Type_Type_CallSiteBinder_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x00030338 File Offset: 0x0002E538
		public unsafe override Type Type
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedDynamicExpression1.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00030390 File Offset: 0x0002E590
		// Note: this type is marked as 'beforefieldinit'.
		static TypedDynamicExpression1()
		{
			Il2CppClassPointerStore<TypedDynamicExpression1>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "TypedDynamicExpression1");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypedDynamicExpression1>.NativeClassPtr);
			TypedDynamicExpression1.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypedDynamicExpression1>.NativeClassPtr, "<Type>k__BackingField");
			TypedDynamicExpression1.NativeMethodInfoPtr__ctor_Internal_Void_Type_Type_CallSiteBinder_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedDynamicExpression1>.NativeClassPtr, 100664181);
			TypedDynamicExpression1.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedDynamicExpression1>.NativeClassPtr, 100664182);
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x000303FC File Offset: 0x0002E5FC
		public TypedDynamicExpression1(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x00030408 File Offset: 0x0002E608
		// (set) Token: 0x06000747 RID: 1863 RVA: 0x0003043C File Offset: 0x0002E63C
		public new unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedDynamicExpression1.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedDynamicExpression1.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000507 RID: 1287
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x04000508 RID: 1288
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_Type_CallSiteBinder_Expression_0;

		// Token: 0x04000509 RID: 1289
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0;
	}
}

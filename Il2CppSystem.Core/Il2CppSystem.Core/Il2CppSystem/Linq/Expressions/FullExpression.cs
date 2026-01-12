using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x02000106 RID: 262
	public sealed class FullExpression<TDelegate> : ExpressionN<TDelegate>
	{
		// Token: 0x06000977 RID: 2423 RVA: 0x0003E6E8 File Offset: 0x0003C8E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859556, XrefRangeEnd = 859557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FullExpression(Expression body, string name, bool tailCall, IReadOnlyList<ParameterExpression> parameters)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FullExpression<TDelegate>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(body);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tailCall;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FullExpression<TDelegate>.NativeMethodInfoPtr__ctor_Public_Void_Expression_String_Boolean_IReadOnlyList_1_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x0003E790 File Offset: 0x0003C990
		public unsafe override string NameCore
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FullExpression<TDelegate>.NativeMethodInfoPtr_get_NameCore_Internal_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000979 RID: 2425 RVA: 0x0003E7DC File Offset: 0x0003C9DC
		public unsafe override bool TailCallCore
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FullExpression<TDelegate>.NativeMethodInfoPtr_get_TailCallCore_Internal_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x0003E82C File Offset: 0x0003CA2C
		// Note: this type is marked as 'beforefieldinit'.
		static FullExpression()
		{
			Il2CppClassPointerStore<FullExpression<TDelegate>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "FullExpression`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TDelegate>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FullExpression<TDelegate>>.NativeClassPtr);
			FullExpression<TDelegate>.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FullExpression<TDelegate>>.NativeClassPtr, "<NameCore>k__BackingField");
			FullExpression<TDelegate>.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FullExpression<TDelegate>>.NativeClassPtr, "<TailCallCore>k__BackingField");
			FullExpression<TDelegate>.NativeMethodInfoPtr__ctor_Public_Void_Expression_String_Boolean_IReadOnlyList_1_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FullExpression<TDelegate>>.NativeClassPtr, 100664560);
			FullExpression<TDelegate>.NativeMethodInfoPtr_get_NameCore_Internal_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FullExpression<TDelegate>>.NativeClassPtr, 100664561);
			FullExpression<TDelegate>.NativeMethodInfoPtr_get_TailCallCore_Internal_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FullExpression<TDelegate>>.NativeClassPtr, 100664562);
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x0003E8FB File Offset: 0x0003CAFB
		public FullExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x0600097C RID: 2428 RVA: 0x0003E904 File Offset: 0x0003CB04
		// (set) Token: 0x0600097D RID: 2429 RVA: 0x0003E92D File Offset: 0x0003CB2D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FullExpression<TDelegate>.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FullExpression<TDelegate>.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x0600097E RID: 2430 RVA: 0x0003E954 File Offset: 0x0003CB54
		// (set) Token: 0x0600097F RID: 2431 RVA: 0x0003E97C File Offset: 0x0003CB7C
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FullExpression<TDelegate>.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FullExpression<TDelegate>.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x0400071A RID: 1818
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x0400071B RID: 1819
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400071C RID: 1820
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Expression_String_Boolean_IReadOnlyList_1_ParameterExpression_0;

		// Token: 0x0400071D RID: 1821
		private static readonly IntPtr NativeMethodInfoPtr_get_NameCore_Internal_Virtual_get_String_0;

		// Token: 0x0400071E RID: 1822
		private static readonly IntPtr NativeMethodInfoPtr_get_TailCallCore_Internal_Virtual_get_Boolean_0;
	}
}

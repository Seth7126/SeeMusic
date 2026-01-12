using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000268 RID: 616
	public sealed class LocalVariable : Object
	{
		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x060014FC RID: 5372 RVA: 0x0007B398 File Offset: 0x00079598
		// (set) Token: 0x060014FD RID: 5373 RVA: 0x0007B3E8 File Offset: 0x000795E8
		public unsafe bool IsBoxed
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 869186, RefRangeEnd = 869188, XrefRangeStart = 869186, XrefRangeEnd = 869186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalVariable.NativeMethodInfoPtr_get_IsBoxed_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalVariable.NativeMethodInfoPtr_set_IsBoxed_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x060014FE RID: 5374 RVA: 0x0007B43C File Offset: 0x0007963C
		public unsafe bool InClosure
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 869188, RefRangeEnd = 869191, XrefRangeStart = 869188, XrefRangeEnd = 869188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalVariable.NativeMethodInfoPtr_get_InClosure_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060014FF RID: 5375 RVA: 0x0007B48C File Offset: 0x0007968C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869191, XrefRangeEnd = 869192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalVariable(int index, bool closure)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LocalVariable>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref closure;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalVariable.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001500 RID: 5376 RVA: 0x0007B4FC File Offset: 0x000796FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869192, XrefRangeEnd = 869207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalVariable.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001501 RID: 5377 RVA: 0x0007B548 File Offset: 0x00079748
		// Note: this type is marked as 'beforefieldinit'.
		static LocalVariable()
		{
			Il2CppClassPointerStore<LocalVariable>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "LocalVariable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LocalVariable>.NativeClassPtr);
			LocalVariable.NativeFieldInfoPtr_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalVariable>.NativeClassPtr, "Index");
			LocalVariable.NativeFieldInfoPtr__flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalVariable>.NativeClassPtr, "_flags");
			LocalVariable.NativeMethodInfoPtr_get_IsBoxed_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalVariable>.NativeClassPtr, 100665937);
			LocalVariable.NativeMethodInfoPtr_set_IsBoxed_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalVariable>.NativeClassPtr, 100665938);
			LocalVariable.NativeMethodInfoPtr_get_InClosure_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalVariable>.NativeClassPtr, 100665939);
			LocalVariable.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalVariable>.NativeClassPtr, 100665940);
			LocalVariable.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalVariable>.NativeClassPtr, 100665941);
		}

		// Token: 0x06001502 RID: 5378 RVA: 0x00002075 File Offset: 0x00000275
		public LocalVariable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06001503 RID: 5379 RVA: 0x0007B604 File Offset: 0x00079804
		// (set) Token: 0x06001504 RID: 5380 RVA: 0x0007B62C File Offset: 0x0007982C
		public unsafe int Index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariable.NativeFieldInfoPtr_Index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariable.NativeFieldInfoPtr_Index)) = value;
			}
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06001505 RID: 5381 RVA: 0x0007B650 File Offset: 0x00079850
		// (set) Token: 0x06001506 RID: 5382 RVA: 0x0007B678 File Offset: 0x00079878
		public unsafe int _flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariable.NativeFieldInfoPtr__flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariable.NativeFieldInfoPtr__flags)) = value;
			}
		}

		// Token: 0x04000E9A RID: 3738
		private static readonly IntPtr NativeFieldInfoPtr_Index;

		// Token: 0x04000E9B RID: 3739
		private static readonly IntPtr NativeFieldInfoPtr__flags;

		// Token: 0x04000E9C RID: 3740
		private static readonly IntPtr NativeMethodInfoPtr_get_IsBoxed_Public_get_Boolean_0;

		// Token: 0x04000E9D RID: 3741
		private static readonly IntPtr NativeMethodInfoPtr_set_IsBoxed_Public_set_Void_Boolean_0;

		// Token: 0x04000E9E RID: 3742
		private static readonly IntPtr NativeMethodInfoPtr_get_InClosure_Public_get_Boolean_0;

		// Token: 0x04000E9F RID: 3743
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Boolean_0;

		// Token: 0x04000EA0 RID: 3744
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}

using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Principal
{
	// Token: 0x020003E9 RID: 1001
	public class IdentityReference : Object
	{
		// Token: 0x060030D5 RID: 12501 RVA: 0x00112B3C File Offset: 0x00110D3C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdentityReference()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IdentityReference>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentityReference.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x060030D6 RID: 12502 RVA: 0x00112B88 File Offset: 0x00110D88
		public unsafe virtual string Value
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IdentityReference.NativeMethodInfoPtr_get_Value_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060030D7 RID: 12503 RVA: 0x00112BE0 File Offset: 0x00110DE0
		[CallerCount(0)]
		public unsafe override bool Equals(Object o)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IdentityReference.NativeMethodInfoPtr_Equals_Public_Abstract_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060030D8 RID: 12504 RVA: 0x00112C54 File Offset: 0x00110E54
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IdentityReference.NativeMethodInfoPtr_GetHashCode_Public_Abstract_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060030D9 RID: 12505 RVA: 0x00112CB0 File Offset: 0x00110EB0
		[CallerCount(0)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IdentityReference.NativeMethodInfoPtr_ToString_Public_Abstract_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060030DA RID: 12506 RVA: 0x00112D08 File Offset: 0x00110F08
		[CallerCount(0)]
		public unsafe virtual IdentityReference Translate(Type targetType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(targetType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IdentityReference.NativeMethodInfoPtr_Translate_Public_Abstract_Virtual_New_IdentityReference_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentityReference>(intPtr3) : null;
			}
		}

		// Token: 0x060030DB RID: 12507 RVA: 0x00112D80 File Offset: 0x00110F80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316159, XrefRangeEnd = 1316160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(IdentityReference left, IdentityReference right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentityReference.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_IdentityReference_IdentityReference_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060030DC RID: 12508 RVA: 0x00112DF0 File Offset: 0x00110FF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1316161, RefRangeEnd = 1316162, XrefRangeStart = 1316160, XrefRangeEnd = 1316161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(IdentityReference left, IdentityReference right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentityReference.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_IdentityReference_IdentityReference_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060030DD RID: 12509 RVA: 0x00112E60 File Offset: 0x00111060
		// Note: this type is marked as 'beforefieldinit'.
		static IdentityReference()
		{
			Il2CppClassPointerStore<IdentityReference>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Principal", "IdentityReference");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IdentityReference>.NativeClassPtr);
			IdentityReference.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentityReference>.NativeClassPtr, 100670181);
			IdentityReference.NativeMethodInfoPtr_get_Value_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentityReference>.NativeClassPtr, 100670182);
			IdentityReference.NativeMethodInfoPtr_Equals_Public_Abstract_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentityReference>.NativeClassPtr, 100670183);
			IdentityReference.NativeMethodInfoPtr_GetHashCode_Public_Abstract_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentityReference>.NativeClassPtr, 100670184);
			IdentityReference.NativeMethodInfoPtr_ToString_Public_Abstract_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentityReference>.NativeClassPtr, 100670185);
			IdentityReference.NativeMethodInfoPtr_Translate_Public_Abstract_Virtual_New_IdentityReference_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentityReference>.NativeClassPtr, 100670186);
			IdentityReference.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_IdentityReference_IdentityReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentityReference>.NativeClassPtr, 100670187);
			IdentityReference.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_IdentityReference_IdentityReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentityReference>.NativeClassPtr, 100670188);
		}

		// Token: 0x060030DE RID: 12510 RVA: 0x0000215C File Offset: 0x0000035C
		public IdentityReference(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002A82 RID: 10882
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04002A83 RID: 10883
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04002A84 RID: 10884
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Abstract_Virtual_Boolean_Object_0;

		// Token: 0x04002A85 RID: 10885
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Abstract_Virtual_Int32_0;

		// Token: 0x04002A86 RID: 10886
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Abstract_Virtual_String_0;

		// Token: 0x04002A87 RID: 10887
		private static readonly IntPtr NativeMethodInfoPtr_Translate_Public_Abstract_Virtual_New_IdentityReference_Type_0;

		// Token: 0x04002A88 RID: 10888
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_IdentityReference_IdentityReference_0;

		// Token: 0x04002A89 RID: 10889
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_IdentityReference_IdentityReference_0;
	}
}

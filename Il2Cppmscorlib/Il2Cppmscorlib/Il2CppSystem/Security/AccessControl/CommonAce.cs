using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Security.Principal;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x020003FF RID: 1023
	public sealed class CommonAce : QualifiedAce
	{
		// Token: 0x060031DE RID: 12766 RVA: 0x00117E0C File Offset: 0x0011600C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1317265, RefRangeEnd = 1317266, XrefRangeStart = 1317248, XrefRangeEnd = 1317265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CommonAce(AceFlags flags, AceQualifier qualifier, int accessMask, SecurityIdentifier sid, bool isCallback, Il2CppStructArray<byte> opaque)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommonAce>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref qualifier;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref accessMask;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sid);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isCallback;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(opaque);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAce.NativeMethodInfoPtr__ctor_Public_Void_AceFlags_AceQualifier_Int32_SecurityIdentifier_Boolean_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031DF RID: 12767 RVA: 0x00117ED4 File Offset: 0x001160D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1317280, RefRangeEnd = 1317281, XrefRangeStart = 1317266, XrefRangeEnd = 1317280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CommonAce(Il2CppStructArray<byte> binaryForm, int offset)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommonAce>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binaryForm);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAce.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x060031E0 RID: 12768 RVA: 0x00117F4C File Offset: 0x0011614C
		public unsafe override int BinaryLength
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAce.NativeMethodInfoPtr_get_BinaryLength_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060031E1 RID: 12769 RVA: 0x00117F9C File Offset: 0x0011619C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317281, XrefRangeEnd = 1317284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void GetBinaryForm(Il2CppStructArray<byte> binaryForm, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binaryForm);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAce.NativeMethodInfoPtr_GetBinaryForm_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031E2 RID: 12770 RVA: 0x00118008 File Offset: 0x00116208
		[CallerCount(0)]
		public unsafe static AceType ConvertType(AceQualifier qualifier, bool isCallback)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref qualifier;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isCallback;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAce.NativeMethodInfoPtr_ConvertType_Private_Static_AceType_AceQualifier_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060031E3 RID: 12771 RVA: 0x00118070 File Offset: 0x00116270
		// Note: this type is marked as 'beforefieldinit'.
		static CommonAce()
		{
			Il2CppClassPointerStore<CommonAce>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.AccessControl", "CommonAce");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CommonAce>.NativeClassPtr);
			CommonAce.NativeMethodInfoPtr__ctor_Public_Void_AceFlags_AceQualifier_Int32_SecurityIdentifier_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAce>.NativeClassPtr, 100670310);
			CommonAce.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAce>.NativeClassPtr, 100670311);
			CommonAce.NativeMethodInfoPtr_get_BinaryLength_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAce>.NativeClassPtr, 100670312);
			CommonAce.NativeMethodInfoPtr_GetBinaryForm_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAce>.NativeClassPtr, 100670313);
			CommonAce.NativeMethodInfoPtr_ConvertType_Private_Static_AceType_AceQualifier_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAce>.NativeClassPtr, 100670314);
		}

		// Token: 0x060031E4 RID: 12772 RVA: 0x00118104 File Offset: 0x00116304
		public CommonAce(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002BD6 RID: 11222
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AceFlags_AceQualifier_Int32_SecurityIdentifier_Boolean_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002BD7 RID: 11223
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002BD8 RID: 11224
		private static readonly IntPtr NativeMethodInfoPtr_get_BinaryLength_Public_Virtual_get_Int32_0;

		// Token: 0x04002BD9 RID: 11225
		private static readonly IntPtr NativeMethodInfoPtr_GetBinaryForm_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002BDA RID: 11226
		private static readonly IntPtr NativeMethodInfoPtr_ConvertType_Private_Static_AceType_AceQualifier_Boolean_0;
	}
}

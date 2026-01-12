using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Security.AccessControl;
using Il2CppSystem.Security.Principal;

namespace Il2CppSystem.IO.Pipes
{
	// Token: 0x0200036D RID: 877
	public sealed class PipeAccessRule : AccessRule
	{
		// Token: 0x06001D0A RID: 7434 RVA: 0x000A2E68 File Offset: 0x000A1068
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876776, XrefRangeEnd = 876778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PipeAccessRule(IdentityReference identity, PipeAccessRights rights, AccessControlType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PipeAccessRule>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(identity);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rights;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PipeAccessRule.NativeMethodInfoPtr__ctor_Public_Void_IdentityReference_PipeAccessRights_AccessControlType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D0B RID: 7435 RVA: 0x000A2EF0 File Offset: 0x000A10F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876778, XrefRangeEnd = 876779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PipeAccessRule(IdentityReference identity, int accessMask, bool isInherited, AccessControlType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PipeAccessRule>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(identity);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref accessMask;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isInherited;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PipeAccessRule.NativeMethodInfoPtr__ctor_Internal_Void_IdentityReference_Int32_Boolean_AccessControlType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D0C RID: 7436 RVA: 0x000A2F8C File Offset: 0x000A118C
		[CallerCount(0)]
		public unsafe static int AccessMaskFromRights(PipeAccessRights rights, AccessControlType controlType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rights;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref controlType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PipeAccessRule.NativeMethodInfoPtr_AccessMaskFromRights_Internal_Static_Int32_PipeAccessRights_AccessControlType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001D0D RID: 7437 RVA: 0x000A2FF4 File Offset: 0x000A11F4
		// Note: this type is marked as 'beforefieldinit'.
		static PipeAccessRule()
		{
			Il2CppClassPointerStore<PipeAccessRule>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.IO.Pipes", "PipeAccessRule");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PipeAccessRule>.NativeClassPtr);
			PipeAccessRule.NativeMethodInfoPtr__ctor_Public_Void_IdentityReference_PipeAccessRights_AccessControlType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PipeAccessRule>.NativeClassPtr, 100666899);
			PipeAccessRule.NativeMethodInfoPtr__ctor_Internal_Void_IdentityReference_Int32_Boolean_AccessControlType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PipeAccessRule>.NativeClassPtr, 100666900);
			PipeAccessRule.NativeMethodInfoPtr_AccessMaskFromRights_Internal_Static_Int32_PipeAccessRights_AccessControlType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PipeAccessRule>.NativeClassPtr, 100666901);
		}

		// Token: 0x06001D0E RID: 7438 RVA: 0x000A3060 File Offset: 0x000A1260
		public PipeAccessRule(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040013B0 RID: 5040
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IdentityReference_PipeAccessRights_AccessControlType_0;

		// Token: 0x040013B1 RID: 5041
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IdentityReference_Int32_Boolean_AccessControlType_0;

		// Token: 0x040013B2 RID: 5042
		private static readonly IntPtr NativeMethodInfoPtr_AccessMaskFromRights_Internal_Static_Int32_PipeAccessRights_AccessControlType_0;
	}
}

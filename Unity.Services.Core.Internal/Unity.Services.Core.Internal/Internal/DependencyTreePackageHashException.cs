using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Services.Core.Internal
{
	// Token: 0x0200002E RID: 46
	public class DependencyTreePackageHashException : HashException
	{
		// Token: 0x060000EB RID: 235 RVA: 0x000061C0 File Offset: 0x000043C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DependencyTreePackageHashException(int hash, string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DependencyTreePackageHashException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hash;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTreePackageHashException.NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00006238 File Offset: 0x00004438
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DependencyTreePackageHashException(int hash, string message, Exception inner)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DependencyTreePackageHashException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hash;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inner);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTreePackageHashException.NativeMethodInfoPtr__ctor_Public_Void_Int32_String_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000062C8 File Offset: 0x000044C8
		// Note: this type is marked as 'beforefieldinit'.
		static DependencyTreePackageHashException()
		{
			Il2CppClassPointerStore<DependencyTreePackageHashException>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "DependencyTreePackageHashException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DependencyTreePackageHashException>.NativeClassPtr);
			DependencyTreePackageHashException.NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTreePackageHashException>.NativeClassPtr, 100663383);
			DependencyTreePackageHashException.NativeMethodInfoPtr__ctor_Public_Void_Int32_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTreePackageHashException>.NativeClassPtr, 100663384);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00006320 File Offset: 0x00004520
		public DependencyTreePackageHashException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_String_Exception_0;
	}
}

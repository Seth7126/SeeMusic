using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Unity.Services.Core.Internal
{
	// Token: 0x0200002F RID: 47
	public class DependencyTreeComponentHashException : HashException
	{
		// Token: 0x060000EF RID: 239 RVA: 0x0000632C File Offset: 0x0000452C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DependencyTreeComponentHashException(int hash, string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DependencyTreeComponentHashException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hash;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTreeComponentHashException.NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x000063A1 File Offset: 0x000045A1
		// Note: this type is marked as 'beforefieldinit'.
		static DependencyTreeComponentHashException()
		{
			Il2CppClassPointerStore<DependencyTreeComponentHashException>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "DependencyTreeComponentHashException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DependencyTreeComponentHashException>.NativeClassPtr);
			DependencyTreeComponentHashException.NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTreeComponentHashException>.NativeClassPtr, 100663385);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00006320 File Offset: 0x00004520
		public DependencyTreeComponentHashException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0;
	}
}

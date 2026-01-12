using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Unity.Services.Core
{
	// Token: 0x02000006 RID: 6
	public class UnityProjectNotLinkedException : ServicesInitializationException
	{
		// Token: 0x06000017 RID: 23 RVA: 0x00002690 File Offset: 0x00000890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityProjectNotLinkedException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityProjectNotLinkedException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityProjectNotLinkedException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000026F2 File Offset: 0x000008F2
		// Note: this type is marked as 'beforefieldinit'.
		static UnityProjectNotLinkedException()
		{
			Il2CppClassPointerStore<UnityProjectNotLinkedException>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.dll", "Unity.Services.Core", "UnityProjectNotLinkedException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityProjectNotLinkedException>.NativeClassPtr);
			UnityProjectNotLinkedException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityProjectNotLinkedException>.NativeClassPtr, 100663307);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x0000272B File Offset: 0x0000092B
		public UnityProjectNotLinkedException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}

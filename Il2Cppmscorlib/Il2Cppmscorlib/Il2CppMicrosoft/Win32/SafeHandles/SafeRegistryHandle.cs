using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMicrosoft.Win32.SafeHandles
{
	// Token: 0x02000087 RID: 135
	public sealed class SafeRegistryHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06000538 RID: 1336 RVA: 0x0001DE94 File Offset: 0x0001C094
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192708, XrefRangeEnd = 1192709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ReleaseHandle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeRegistryHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0001DEE4 File Offset: 0x0001C0E4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1192702, RefRangeEnd = 1192707, XrefRangeStart = 1192702, XrefRangeEnd = 1192707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SafeRegistryHandle()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SafeRegistryHandle>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeRegistryHandle.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0001DF30 File Offset: 0x0001C130
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1192712, RefRangeEnd = 1192723, XrefRangeStart = 1192709, XrefRangeEnd = 1192712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SafeRegistryHandle(IntPtr preexistingHandle, bool ownsHandle)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SafeRegistryHandle>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref preexistingHandle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ownsHandle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeRegistryHandle.NativeMethodInfoPtr__ctor_Public_Void_IntPtr_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0001DFA0 File Offset: 0x0001C1A0
		// Note: this type is marked as 'beforefieldinit'.
		static SafeRegistryHandle()
		{
			Il2CppClassPointerStore<SafeRegistryHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Microsoft.Win32.SafeHandles", "SafeRegistryHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SafeRegistryHandle>.NativeClassPtr);
			SafeRegistryHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeRegistryHandle>.NativeClassPtr, 100663910);
			SafeRegistryHandle.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeRegistryHandle>.NativeClassPtr, 100663911);
			SafeRegistryHandle.NativeMethodInfoPtr__ctor_Public_Void_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeRegistryHandle>.NativeClassPtr, 100663912);
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0001DE88 File Offset: 0x0001C088
		public SafeRegistryHandle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000543 RID: 1347
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0;

		// Token: 0x04000544 RID: 1348
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000545 RID: 1349
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IntPtr_Boolean_0;
	}
}

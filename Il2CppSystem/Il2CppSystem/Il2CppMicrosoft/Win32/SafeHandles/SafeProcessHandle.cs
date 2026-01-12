using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.Win32.SafeHandles
{
	// Token: 0x020000A9 RID: 169
	public sealed class SafeProcessHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060006A9 RID: 1705 RVA: 0x00023A6C File Offset: 0x00021C6C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 566645, RefRangeEnd = 566648, XrefRangeStart = 566644, XrefRangeEnd = 566645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SafeProcessHandle(IntPtr existingHandle, bool ownsHandle)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SafeProcessHandle>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref existingHandle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ownsHandle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeProcessHandle.NativeMethodInfoPtr__ctor_Public_Void_IntPtr_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x00023ADC File Offset: 0x00021CDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566648, XrefRangeEnd = 566660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ReleaseHandle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeProcessHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x00023B2C File Offset: 0x00021D2C
		// Note: this type is marked as 'beforefieldinit'.
		static SafeProcessHandle()
		{
			Il2CppClassPointerStore<SafeProcessHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Microsoft.Win32.SafeHandles", "SafeProcessHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SafeProcessHandle>.NativeClassPtr);
			SafeProcessHandle.NativeFieldInfoPtr_InvalidHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeProcessHandle>.NativeClassPtr, "InvalidHandle");
			SafeProcessHandle.NativeMethodInfoPtr__ctor_Public_Void_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeProcessHandle>.NativeClassPtr, 100664129);
			SafeProcessHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeProcessHandle>.NativeClassPtr, 100664130);
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x00023B98 File Offset: 0x00021D98
		public SafeProcessHandle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x00023BA4 File Offset: 0x00021DA4
		// (set) Token: 0x060006AE RID: 1710 RVA: 0x00023BCF File Offset: 0x00021DCF
		public unsafe static SafeProcessHandle InvalidHandle
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SafeProcessHandle.NativeFieldInfoPtr_InvalidHandle, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SafeProcessHandle>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SafeProcessHandle.NativeFieldInfoPtr_InvalidHandle, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000511 RID: 1297
		private static readonly IntPtr NativeFieldInfoPtr_InvalidHandle;

		// Token: 0x04000512 RID: 1298
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IntPtr_Boolean_0;

		// Token: 0x04000513 RID: 1299
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0;
	}
}

using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.Win32.SafeHandles;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x02000528 RID: 1320
	public class SafeBuffer : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x0600415B RID: 16731 RVA: 0x0016318C File Offset: 0x0016138C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1334184, RefRangeEnd = 1334188, XrefRangeStart = 1334174, XrefRangeEnd = 1334184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AcquirePointer(ref byte* pointer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pointer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeBuffer.NativeMethodInfoPtr_AcquirePointer_Public_Void_byref_ptr_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600415C RID: 16732 RVA: 0x001631E4 File Offset: 0x001613E4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1334214, RefRangeEnd = 1334222, XrefRangeStart = 1334188, XrefRangeEnd = 1334214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleasePointer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeBuffer.NativeMethodInfoPtr_ReleasePointer_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600415D RID: 16733 RVA: 0x00163228 File Offset: 0x00161428
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1334228, RefRangeEnd = 1334229, XrefRangeStart = 1334222, XrefRangeEnd = 1334228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static InvalidOperationException NotInitialized()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeBuffer.NativeMethodInfoPtr_NotInitialized_Private_Static_InvalidOperationException_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<InvalidOperationException>(intPtr3) : null;
		}

		// Token: 0x0600415E RID: 16734 RVA: 0x00163270 File Offset: 0x00161470
		// Note: this type is marked as 'beforefieldinit'.
		static SafeBuffer()
		{
			Il2CppClassPointerStore<SafeBuffer>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "SafeBuffer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SafeBuffer>.NativeClassPtr);
			SafeBuffer.NativeFieldInfoPtr_Uninitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeBuffer>.NativeClassPtr, "Uninitialized");
			SafeBuffer.NativeFieldInfoPtr__numBytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeBuffer>.NativeClassPtr, "_numBytes");
			SafeBuffer.NativeMethodInfoPtr_AcquirePointer_Public_Void_byref_ptr_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeBuffer>.NativeClassPtr, 100672020);
			SafeBuffer.NativeMethodInfoPtr_ReleasePointer_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeBuffer>.NativeClassPtr, 100672021);
			SafeBuffer.NativeMethodInfoPtr_NotInitialized_Private_Static_InvalidOperationException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeBuffer>.NativeClassPtr, 100672022);
		}

		// Token: 0x0600415F RID: 16735 RVA: 0x0001DE88 File Offset: 0x0001C088
		public SafeBuffer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x06004160 RID: 16736 RVA: 0x00163304 File Offset: 0x00161504
		// (set) Token: 0x06004161 RID: 16737 RVA: 0x00163322 File Offset: 0x00161522
		public unsafe static UIntPtr Uninitialized
		{
			get
			{
				UIntPtr uintPtr;
				IL2CPP.il2cpp_field_static_get_value(SafeBuffer.NativeFieldInfoPtr_Uninitialized, (void*)(&uintPtr));
				return uintPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SafeBuffer.NativeFieldInfoPtr_Uninitialized, (void*)(&value));
			}
		}

		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x06004162 RID: 16738 RVA: 0x00163334 File Offset: 0x00161534
		// (set) Token: 0x06004163 RID: 16739 RVA: 0x0016335C File Offset: 0x0016155C
		public unsafe UIntPtr _numBytes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeBuffer.NativeFieldInfoPtr__numBytes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeBuffer.NativeFieldInfoPtr__numBytes)) = value;
			}
		}

		// Token: 0x040036B7 RID: 14007
		private static readonly IntPtr NativeFieldInfoPtr_Uninitialized;

		// Token: 0x040036B8 RID: 14008
		private static readonly IntPtr NativeFieldInfoPtr__numBytes;

		// Token: 0x040036B9 RID: 14009
		private static readonly IntPtr NativeMethodInfoPtr_AcquirePointer_Public_Void_byref_ptr_Byte_0;

		// Token: 0x040036BA RID: 14010
		private static readonly IntPtr NativeMethodInfoPtr_ReleasePointer_Public_Void_0;

		// Token: 0x040036BB RID: 14011
		private static readonly IntPtr NativeMethodInfoPtr_NotInitialized_Private_Static_InvalidOperationException_0;
	}
}

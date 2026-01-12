using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMono
{
	// Token: 0x02000047 RID: 71
	[StructLayout(2)]
	public struct SafeGPtrArrayHandle
	{
		// Token: 0x0600011F RID: 287 RVA: 0x00008C88 File Offset: 0x00006E88
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1187103, RefRangeEnd = 1187117, XrefRangeStart = 1187103, XrefRangeEnd = 1187117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeGPtrArrayHandle.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00008CBC File Offset: 0x00006EBC
		public unsafe int Length
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1187083, RefRangeEnd = 1187090, XrefRangeStart = 1187083, XrefRangeEnd = 1187090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeGPtrArrayHandle.NativeMethodInfoPtr_get_Length_Internal_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000021 RID: 33
		public unsafe IntPtr this[int i]
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 1187091, RefRangeEnd = 1187099, XrefRangeStart = 1187091, XrefRangeEnd = 1187099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeGPtrArrayHandle.NativeMethodInfoPtr_get_Item_Internal_get_IntPtr_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00008D54 File Offset: 0x00006F54
		// Note: this type is marked as 'beforefieldinit'.
		static SafeGPtrArrayHandle()
		{
			Il2CppClassPointerStore<SafeGPtrArrayHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono", "SafeGPtrArrayHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SafeGPtrArrayHandle>.NativeClassPtr);
			SafeGPtrArrayHandle.NativeFieldInfoPtr_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeGPtrArrayHandle>.NativeClassPtr, "handle");
			SafeGPtrArrayHandle.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeGPtrArrayHandle>.NativeClassPtr, 100663430);
			SafeGPtrArrayHandle.NativeMethodInfoPtr_get_Length_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeGPtrArrayHandle>.NativeClassPtr, 100663431);
			SafeGPtrArrayHandle.NativeMethodInfoPtr_get_Item_Internal_get_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeGPtrArrayHandle>.NativeClassPtr, 100663432);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00008DD4 File Offset: 0x00006FD4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SafeGPtrArrayHandle>.NativeClassPtr, ref this));
		}

		// Token: 0x04000231 RID: 561
		private static readonly IntPtr NativeFieldInfoPtr_handle;

		// Token: 0x04000232 RID: 562
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000233 RID: 563
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Internal_get_Int32_0;

		// Token: 0x04000234 RID: 564
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Internal_get_IntPtr_Int32_0;

		// Token: 0x04000235 RID: 565
		[FieldOffset(0)]
		public RuntimeGPtrArrayHandle handle;
	}
}

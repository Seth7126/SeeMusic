using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000299 RID: 665
	public sealed class IOCompletionCallback : MulticastDelegate
	{
		// Token: 0x06002083 RID: 8323 RVA: 0x000BE12C File Offset: 0x000BC32C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1295260, RefRangeEnd = 1295261, XrefRangeStart = 1295254, XrefRangeEnd = 1295260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IOCompletionCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IOCompletionCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOCompletionCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002084 RID: 8324 RVA: 0x000BE1A4 File Offset: 0x000BC3A4
		[CallerCount(0)]
		public unsafe void Invoke(uint errorCode, uint numBytes, NativeOverlapped* pOVERLAP)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref errorCode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numBytes;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pOVERLAP);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOCompletionCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_UInt32_UInt32_ptr_NativeOverlapped_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002085 RID: 8325 RVA: 0x000BE224 File Offset: 0x000BC424
		// Note: this type is marked as 'beforefieldinit'.
		static IOCompletionCallback()
		{
			Il2CppClassPointerStore<IOCompletionCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "IOCompletionCallback");
			IOCompletionCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOCompletionCallback>.NativeClassPtr, 100668198);
			IOCompletionCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_UInt32_UInt32_ptr_NativeOverlapped_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOCompletionCallback>.NativeClassPtr, 100668199);
		}

		// Token: 0x06002086 RID: 8326 RVA: 0x00005EF1 File Offset: 0x000040F1
		public IOCompletionCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001EF6 RID: 7926
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04001EF7 RID: 7927
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_UInt32_UInt32_ptr_NativeOverlapped_0;
	}
}

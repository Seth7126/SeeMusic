using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020000D1 RID: 209
	public sealed class IOAsyncCallback : MulticastDelegate
	{
		// Token: 0x060008EF RID: 2287 RVA: 0x0002F2F0 File Offset: 0x0002D4F0
		[CallerCount(292)]
		[CachedScanResults(RefRangeStart = 52781, RefRangeEnd = 53073, XrefRangeStart = 52781, XrefRangeEnd = 53073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IOAsyncCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IOAsyncCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOAsyncCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x0002F368 File Offset: 0x0002D568
		[CallerCount(0)]
		public unsafe void Invoke(IOAsyncResult ioares)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ioares);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOAsyncCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IOAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x0002F3C4 File Offset: 0x0002D5C4
		// Note: this type is marked as 'beforefieldinit'.
		static IOAsyncCallback()
		{
			Il2CppClassPointerStore<IOAsyncCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System", "IOAsyncCallback");
			IOAsyncCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOAsyncCallback>.NativeClassPtr, 100664388);
			IOAsyncCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IOAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOAsyncCallback>.NativeClassPtr, 100664389);
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x00003A93 File Offset: 0x00001C93
		public IOAsyncCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x0002F412 File Offset: 0x0002D612
		public static implicit operator IOAsyncCallback(Action<IOAsyncResult> A_0)
		{
			return DelegateSupport.ConvertDelegate<IOAsyncCallback>(A_0);
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x0002F41A File Offset: 0x0002D61A
		public static IOAsyncCallback operator +(IOAsyncCallback A_0, IOAsyncCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<IOAsyncCallback>();
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x0002F428 File Offset: 0x0002D628
		public static IOAsyncCallback operator -(IOAsyncCallback A_0, IOAsyncCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<IOAsyncCallback>();
			}
			return delegate2;
		}

		// Token: 0x04000752 RID: 1874
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000753 RID: 1875
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IOAsyncResult_0;
	}
}

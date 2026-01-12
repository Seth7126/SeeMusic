using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x020001E4 RID: 484
	public sealed class BindIPEndPoint : MulticastDelegate
	{
		// Token: 0x06001BAE RID: 7086 RVA: 0x0008D7D4 File Offset: 0x0008B9D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596098, XrefRangeEnd = 596110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BindIPEndPoint(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BindIPEndPoint>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindIPEndPoint.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BAF RID: 7087 RVA: 0x0008D84C File Offset: 0x0008BA4C
		[CallerCount(0)]
		public unsafe IPEndPoint Invoke(ServicePoint servicePoint, IPEndPoint remoteEndPoint, int retryCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(servicePoint);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(remoteEndPoint);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref retryCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindIPEndPoint.NativeMethodInfoPtr_Invoke_Public_Virtual_New_IPEndPoint_ServicePoint_IPEndPoint_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPEndPoint>(intPtr3) : null;
		}

		// Token: 0x06001BB0 RID: 7088 RVA: 0x0008D8E4 File Offset: 0x0008BAE4
		// Note: this type is marked as 'beforefieldinit'.
		static BindIPEndPoint()
		{
			Il2CppClassPointerStore<BindIPEndPoint>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "BindIPEndPoint");
			BindIPEndPoint.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindIPEndPoint>.NativeClassPtr, 100666826);
			BindIPEndPoint.NativeMethodInfoPtr_Invoke_Public_Virtual_New_IPEndPoint_ServicePoint_IPEndPoint_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindIPEndPoint>.NativeClassPtr, 100666827);
		}

		// Token: 0x06001BB1 RID: 7089 RVA: 0x00003A93 File Offset: 0x00001C93
		public BindIPEndPoint(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001BB2 RID: 7090 RVA: 0x0008D932 File Offset: 0x0008BB32
		public static implicit operator BindIPEndPoint(Func<ServicePoint, IPEndPoint, int, IPEndPoint> A_0)
		{
			return DelegateSupport.ConvertDelegate<BindIPEndPoint>(A_0);
		}

		// Token: 0x06001BB3 RID: 7091 RVA: 0x0008D93A File Offset: 0x0008BB3A
		public static BindIPEndPoint operator +(BindIPEndPoint A_0, BindIPEndPoint A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<BindIPEndPoint>();
		}

		// Token: 0x06001BB4 RID: 7092 RVA: 0x0008D948 File Offset: 0x0008BB48
		public static BindIPEndPoint operator -(BindIPEndPoint A_0, BindIPEndPoint A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<BindIPEndPoint>();
			}
			return delegate2;
		}

		// Token: 0x040016A9 RID: 5801
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040016AA RID: 5802
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_IPEndPoint_ServicePoint_IPEndPoint_Int32_0;
	}
}

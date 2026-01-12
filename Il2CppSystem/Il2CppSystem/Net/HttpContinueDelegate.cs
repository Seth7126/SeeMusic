using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x0200019F RID: 415
	public sealed class HttpContinueDelegate : MulticastDelegate
	{
		// Token: 0x060017EF RID: 6127 RVA: 0x0007B56C File Offset: 0x0007976C
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 592022, RefRangeEnd = 592038, XrefRangeStart = 592016, XrefRangeEnd = 592022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpContinueDelegate(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpContinueDelegate>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContinueDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017F0 RID: 6128 RVA: 0x0007B5E4 File Offset: 0x000797E4
		[CallerCount(0)]
		public unsafe void Invoke(int StatusCode, WebHeaderCollection httpHeaders)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref StatusCode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(httpHeaders);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContinueDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_WebHeaderCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017F1 RID: 6129 RVA: 0x0007B650 File Offset: 0x00079850
		// Note: this type is marked as 'beforefieldinit'.
		static HttpContinueDelegate()
		{
			Il2CppClassPointerStore<HttpContinueDelegate>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "HttpContinueDelegate");
			HttpContinueDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContinueDelegate>.NativeClassPtr, 100666385);
			HttpContinueDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_WebHeaderCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContinueDelegate>.NativeClassPtr, 100666386);
		}

		// Token: 0x060017F2 RID: 6130 RVA: 0x00003A93 File Offset: 0x00001C93
		public HttpContinueDelegate(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x0007B69E File Offset: 0x0007989E
		public static implicit operator HttpContinueDelegate(Action<int, WebHeaderCollection> A_0)
		{
			return DelegateSupport.ConvertDelegate<HttpContinueDelegate>(A_0);
		}

		// Token: 0x060017F4 RID: 6132 RVA: 0x0007B6A6 File Offset: 0x000798A6
		public static HttpContinueDelegate operator +(HttpContinueDelegate A_0, HttpContinueDelegate A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<HttpContinueDelegate>();
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x0007B6B4 File Offset: 0x000798B4
		public static HttpContinueDelegate operator -(HttpContinueDelegate A_0, HttpContinueDelegate A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<HttpContinueDelegate>();
			}
			return delegate2;
		}

		// Token: 0x040013D8 RID: 5080
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040013D9 RID: 5081
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_WebHeaderCollection_0;
	}
}

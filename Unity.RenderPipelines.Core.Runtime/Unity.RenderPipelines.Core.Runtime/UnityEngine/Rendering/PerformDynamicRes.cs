using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020000A5 RID: 165
	public sealed class PerformDynamicRes : MulticastDelegate
	{
		// Token: 0x060007FF RID: 2047 RVA: 0x00026694 File Offset: 0x00024894
		[CallerCount(47)]
		[CachedScanResults(RefRangeStart = 928640, RefRangeEnd = 928687, XrefRangeStart = 928634, XrefRangeEnd = 928640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PerformDynamicRes(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PerformDynamicRes>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformDynamicRes.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x0002670C File Offset: 0x0002490C
		[CallerCount(0)]
		public unsafe float Invoke()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformDynamicRes.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x0002675C File Offset: 0x0002495C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginInvoke(AsyncCallback callback, Object @object)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformDynamicRes.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x000267E4 File Offset: 0x000249E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928687, XrefRangeEnd = 928689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float EndInvoke(IAsyncResult result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformDynamicRes.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Single_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x0002684C File Offset: 0x00024A4C
		// Note: this type is marked as 'beforefieldinit'.
		static PerformDynamicRes()
		{
			Il2CppClassPointerStore<PerformDynamicRes>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "PerformDynamicRes");
			PerformDynamicRes.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformDynamicRes>.NativeClassPtr, 100664075);
			PerformDynamicRes.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformDynamicRes>.NativeClassPtr, 100664076);
			PerformDynamicRes.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformDynamicRes>.NativeClassPtr, 100664077);
			PerformDynamicRes.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Single_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformDynamicRes>.NativeClassPtr, 100664078);
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x00010B99 File Offset: 0x0000ED99
		public PerformDynamicRes(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x000268C2 File Offset: 0x00024AC2
		public static implicit operator PerformDynamicRes(Func<float> A_0)
		{
			return DelegateSupport.ConvertDelegate<PerformDynamicRes>(A_0);
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x000268CA File Offset: 0x00024ACA
		public static PerformDynamicRes operator +(PerformDynamicRes A_0, PerformDynamicRes A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<PerformDynamicRes>();
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x000268D8 File Offset: 0x00024AD8
		public static PerformDynamicRes operator -(PerformDynamicRes A_0, PerformDynamicRes A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<PerformDynamicRes>();
			}
			return delegate2;
		}

		// Token: 0x040005BB RID: 1467
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040005BC RID: 1468
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Single_0;

		// Token: 0x040005BD RID: 1469
		private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0;

		// Token: 0x040005BE RID: 1470
		private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Single_IAsyncResult_0;
	}
}

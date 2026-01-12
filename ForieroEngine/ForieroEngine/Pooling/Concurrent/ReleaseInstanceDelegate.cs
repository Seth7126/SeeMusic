using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace ForieroEngine.Pooling.Concurrent
{
	// Token: 0x020000AA RID: 170
	public sealed class ReleaseInstanceDelegate : MulticastDelegate
	{
		// Token: 0x060004DA RID: 1242 RVA: 0x00017950 File Offset: 0x00015B50
		[CallerCount(211)]
		[CachedScanResults(RefRangeStart = 517554, RefRangeEnd = 517765, XrefRangeStart = 517554, XrefRangeEnd = 517765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReleaseInstanceDelegate(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReleaseInstanceDelegate>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReleaseInstanceDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x000179C8 File Offset: 0x00015BC8
		[CallerCount(0)]
		public unsafe void Invoke(IRecyclable @object)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReleaseInstanceDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IRecyclable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00017A24 File Offset: 0x00015C24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 20733, RefRangeEnd = 20734, XrefRangeStart = 20733, XrefRangeEnd = 20734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginInvoke(IRecyclable @object, AsyncCallback callback, Object __object)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(__object);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReleaseInstanceDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IRecyclable_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00017AC4 File Offset: 0x00015CC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndInvoke(IAsyncResult result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReleaseInstanceDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00017B20 File Offset: 0x00015D20
		// Note: this type is marked as 'beforefieldinit'.
		static ReleaseInstanceDelegate()
		{
			Il2CppClassPointerStore<ReleaseInstanceDelegate>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.Pooling.Concurrent", "ReleaseInstanceDelegate");
			ReleaseInstanceDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReleaseInstanceDelegate>.NativeClassPtr, 100663770);
			ReleaseInstanceDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IRecyclable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReleaseInstanceDelegate>.NativeClassPtr, 100663771);
			ReleaseInstanceDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IRecyclable_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReleaseInstanceDelegate>.NativeClassPtr, 100663772);
			ReleaseInstanceDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReleaseInstanceDelegate>.NativeClassPtr, 100663773);
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x0000A399 File Offset: 0x00008599
		public ReleaseInstanceDelegate(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00017B96 File Offset: 0x00015D96
		public static implicit operator ReleaseInstanceDelegate(Action<IRecyclable> A_0)
		{
			return DelegateSupport.ConvertDelegate<ReleaseInstanceDelegate>(A_0);
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00017B9E File Offset: 0x00015D9E
		public static ReleaseInstanceDelegate operator +(ReleaseInstanceDelegate A_0, ReleaseInstanceDelegate A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<ReleaseInstanceDelegate>();
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00017BAC File Offset: 0x00015DAC
		public static ReleaseInstanceDelegate operator -(ReleaseInstanceDelegate A_0, ReleaseInstanceDelegate A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<ReleaseInstanceDelegate>();
			}
			return delegate2;
		}

		// Token: 0x04000349 RID: 841
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x0400034A RID: 842
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IRecyclable_0;

		// Token: 0x0400034B RID: 843
		private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IRecyclable_AsyncCallback_Object_0;

		// Token: 0x0400034C RID: 844
		private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
	}
}

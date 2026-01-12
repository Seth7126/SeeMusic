using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace CodeStage.AntiCheat.Genuine.CodeHash
{
	// Token: 0x02000031 RID: 49
	public sealed class HashGeneratorResultHandler : MulticastDelegate
	{
		// Token: 0x0600045C RID: 1116 RVA: 0x0001B230 File Offset: 0x00019430
		[CallerCount(75)]
		[CachedScanResults(RefRangeStart = 325589, RefRangeEnd = 325664, XrefRangeStart = 325589, XrefRangeEnd = 325664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HashGeneratorResultHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HashGeneratorResultHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashGeneratorResultHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0001B2A8 File Offset: 0x000194A8
		[CallerCount(0)]
		public unsafe void Invoke(HashGeneratorResult result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashGeneratorResultHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_HashGeneratorResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0001B304 File Offset: 0x00019504
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 20733, RefRangeEnd = 20734, XrefRangeStart = 20733, XrefRangeEnd = 20734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginInvoke(HashGeneratorResult result, AsyncCallback callback, Object @object)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashGeneratorResultHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_HashGeneratorResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x0001B3A4 File Offset: 0x000195A4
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashGeneratorResultHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0001B400 File Offset: 0x00019600
		// Note: this type is marked as 'beforefieldinit'.
		static HashGeneratorResultHandler()
		{
			Il2CppClassPointerStore<HashGeneratorResultHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Genuine.CodeHash", "HashGeneratorResultHandler");
			HashGeneratorResultHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashGeneratorResultHandler>.NativeClassPtr, 100664165);
			HashGeneratorResultHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_HashGeneratorResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashGeneratorResultHandler>.NativeClassPtr, 100664166);
			HashGeneratorResultHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_HashGeneratorResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashGeneratorResultHandler>.NativeClassPtr, 100664167);
			HashGeneratorResultHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashGeneratorResultHandler>.NativeClassPtr, 100664168);
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x0001B476 File Offset: 0x00019676
		public HashGeneratorResultHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x0001B47F File Offset: 0x0001967F
		public static implicit operator HashGeneratorResultHandler(Action<HashGeneratorResult> A_0)
		{
			return DelegateSupport.ConvertDelegate<HashGeneratorResultHandler>(A_0);
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0001B487 File Offset: 0x00019687
		public static HashGeneratorResultHandler operator +(HashGeneratorResultHandler A_0, HashGeneratorResultHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<HashGeneratorResultHandler>();
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0001B495 File Offset: 0x00019695
		public static HashGeneratorResultHandler operator -(HashGeneratorResultHandler A_0, HashGeneratorResultHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<HashGeneratorResultHandler>();
			}
			return delegate2;
		}

		// Token: 0x040004AF RID: 1199
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040004B0 RID: 1200
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_HashGeneratorResult_0;

		// Token: 0x040004B1 RID: 1201
		private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_HashGeneratorResult_AsyncCallback_Object_0;

		// Token: 0x040004B2 RID: 1202
		private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
	}
}

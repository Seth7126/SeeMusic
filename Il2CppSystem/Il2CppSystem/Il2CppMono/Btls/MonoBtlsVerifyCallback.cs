using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Btls
{
	// Token: 0x0200007C RID: 124
	public sealed class MonoBtlsVerifyCallback : MulticastDelegate
	{
		// Token: 0x060004BB RID: 1211 RVA: 0x00019468 File Offset: 0x00017668
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 564054, RefRangeEnd = 564075, XrefRangeStart = 564042, XrefRangeEnd = 564054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsVerifyCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsVerifyCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsVerifyCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x000194E0 File Offset: 0x000176E0
		[CallerCount(0)]
		public unsafe int Invoke(MonoBtlsX509StoreCtx ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsVerifyCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_MonoBtlsX509StoreCtx_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00019548 File Offset: 0x00017748
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsVerifyCallback()
		{
			Il2CppClassPointerStore<MonoBtlsVerifyCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsVerifyCallback");
			MonoBtlsVerifyCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsVerifyCallback>.NativeClassPtr, 100663820);
			MonoBtlsVerifyCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_MonoBtlsX509StoreCtx_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsVerifyCallback>.NativeClassPtr, 100663821);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00003A93 File Offset: 0x00001C93
		public MonoBtlsVerifyCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00019596 File Offset: 0x00017796
		public static implicit operator MonoBtlsVerifyCallback(Func<MonoBtlsX509StoreCtx, int> A_0)
		{
			return DelegateSupport.ConvertDelegate<MonoBtlsVerifyCallback>(A_0);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0001959E File Offset: 0x0001779E
		public static MonoBtlsVerifyCallback operator +(MonoBtlsVerifyCallback A_0, MonoBtlsVerifyCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<MonoBtlsVerifyCallback>();
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x000195AC File Offset: 0x000177AC
		public static MonoBtlsVerifyCallback operator -(MonoBtlsVerifyCallback A_0, MonoBtlsVerifyCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<MonoBtlsVerifyCallback>();
			}
			return delegate2;
		}

		// Token: 0x04000332 RID: 818
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000333 RID: 819
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_MonoBtlsX509StoreCtx_0;
	}
}

using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace Il2CppMono.Btls
{
	// Token: 0x0200007D RID: 125
	public sealed class MonoBtlsSelectCallback : MulticastDelegate
	{
		// Token: 0x060004C2 RID: 1218 RVA: 0x000195C0 File Offset: 0x000177C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564082, RefRangeEnd = 564083, XrefRangeStart = 564075, XrefRangeEnd = 564082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsSelectCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsSelectCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSelectCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00019638 File Offset: 0x00017838
		[CallerCount(0)]
		public unsafe int Invoke(Il2CppStringArray acceptableIssuers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(acceptableIssuers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSelectCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x000196A0 File Offset: 0x000178A0
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsSelectCallback()
		{
			Il2CppClassPointerStore<MonoBtlsSelectCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsSelectCallback");
			MonoBtlsSelectCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSelectCallback>.NativeClassPtr, 100663822);
			MonoBtlsSelectCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSelectCallback>.NativeClassPtr, 100663823);
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00003A93 File Offset: 0x00001C93
		public MonoBtlsSelectCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x000196EE File Offset: 0x000178EE
		public static implicit operator MonoBtlsSelectCallback(Func<Il2CppStringArray, int> A_0)
		{
			return DelegateSupport.ConvertDelegate<MonoBtlsSelectCallback>(A_0);
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x000196F6 File Offset: 0x000178F6
		public static MonoBtlsSelectCallback operator +(MonoBtlsSelectCallback A_0, MonoBtlsSelectCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<MonoBtlsSelectCallback>();
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00019704 File Offset: 0x00017904
		public static MonoBtlsSelectCallback operator -(MonoBtlsSelectCallback A_0, MonoBtlsSelectCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<MonoBtlsSelectCallback>();
			}
			return delegate2;
		}

		// Token: 0x04000334 RID: 820
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000335 RID: 821
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_Il2CppStringArray_0;
	}
}

using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Btls
{
	// Token: 0x0200007E RID: 126
	public sealed class MonoBtlsServerNameCallback : MulticastDelegate
	{
		// Token: 0x060004C9 RID: 1225 RVA: 0x00019718 File Offset: 0x00017918
		[CallerCount(34)]
		[CachedScanResults(RefRangeStart = 564089, RefRangeEnd = 564123, XrefRangeStart = 564083, XrefRangeEnd = 564089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsServerNameCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsServerNameCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsServerNameCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00019790 File Offset: 0x00017990
		[CallerCount(0)]
		public unsafe int Invoke()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsServerNameCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x000197E0 File Offset: 0x000179E0
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsServerNameCallback()
		{
			Il2CppClassPointerStore<MonoBtlsServerNameCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsServerNameCallback");
			MonoBtlsServerNameCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsServerNameCallback>.NativeClassPtr, 100663824);
			MonoBtlsServerNameCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsServerNameCallback>.NativeClassPtr, 100663825);
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00003A93 File Offset: 0x00001C93
		public MonoBtlsServerNameCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0001982E File Offset: 0x00017A2E
		public static implicit operator MonoBtlsServerNameCallback(Func<int> A_0)
		{
			return DelegateSupport.ConvertDelegate<MonoBtlsServerNameCallback>(A_0);
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00019836 File Offset: 0x00017A36
		public static MonoBtlsServerNameCallback operator +(MonoBtlsServerNameCallback A_0, MonoBtlsServerNameCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<MonoBtlsServerNameCallback>();
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00019844 File Offset: 0x00017A44
		public static MonoBtlsServerNameCallback operator -(MonoBtlsServerNameCallback A_0, MonoBtlsServerNameCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<MonoBtlsServerNameCallback>();
			}
			return delegate2;
		}

		// Token: 0x04000336 RID: 822
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000337 RID: 823
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_0;
	}
}

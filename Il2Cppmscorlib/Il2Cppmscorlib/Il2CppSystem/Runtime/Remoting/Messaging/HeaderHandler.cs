using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Messaging
{
	// Token: 0x02000491 RID: 1169
	public sealed class HeaderHandler : MulticastDelegate
	{
		// Token: 0x06003895 RID: 14485 RVA: 0x0013991C File Offset: 0x00137B1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 890079, RefRangeEnd = 890080, XrefRangeStart = 890079, XrefRangeEnd = 890080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HeaderHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HeaderHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HeaderHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003896 RID: 14486 RVA: 0x00139994 File Offset: 0x00137B94
		[CallerCount(0)]
		public unsafe Object Invoke(Il2CppReferenceArray<Header> headers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(headers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HeaderHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_Il2CppReferenceArray_1_Header_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003897 RID: 14487 RVA: 0x00139A04 File Offset: 0x00137C04
		// Note: this type is marked as 'beforefieldinit'.
		static HeaderHandler()
		{
			Il2CppClassPointerStore<HeaderHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Messaging", "HeaderHandler");
			HeaderHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderHandler>.NativeClassPtr, 100671157);
			HeaderHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_Il2CppReferenceArray_1_Header_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderHandler>.NativeClassPtr, 100671158);
		}

		// Token: 0x06003898 RID: 14488 RVA: 0x00005EF1 File Offset: 0x000040F1
		public HeaderHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06003899 RID: 14489 RVA: 0x00139A52 File Offset: 0x00137C52
		public static implicit operator HeaderHandler(Func<Il2CppReferenceArray<Header>, Object> A_0)
		{
			return DelegateSupport.ConvertDelegate<HeaderHandler>(A_0);
		}

		// Token: 0x0600389A RID: 14490 RVA: 0x00139A5A File Offset: 0x00137C5A
		public static HeaderHandler operator +(HeaderHandler A_0, HeaderHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<HeaderHandler>();
		}

		// Token: 0x0600389B RID: 14491 RVA: 0x00139A68 File Offset: 0x00137C68
		public static HeaderHandler operator -(HeaderHandler A_0, HeaderHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<HeaderHandler>();
			}
			return delegate2;
		}

		// Token: 0x04003084 RID: 12420
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04003085 RID: 12421
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_Il2CppReferenceArray_1_Header_0;
	}
}

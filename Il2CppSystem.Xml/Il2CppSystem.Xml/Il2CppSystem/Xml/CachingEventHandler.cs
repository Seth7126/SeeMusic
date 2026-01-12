using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml
{
	// Token: 0x02000089 RID: 137
	public sealed class CachingEventHandler : MulticastDelegate
	{
		// Token: 0x06000C9B RID: 3227 RVA: 0x00046E10 File Offset: 0x00045010
		[CallerCount(75)]
		[CachedScanResults(RefRangeStart = 325589, RefRangeEnd = 325664, XrefRangeStart = 325589, XrefRangeEnd = 325664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CachingEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CachingEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachingEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x00046E88 File Offset: 0x00045088
		[CallerCount(0)]
		public unsafe void Invoke(XsdCachingReader cachingReader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cachingReader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachingEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XsdCachingReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x00046EE4 File Offset: 0x000450E4
		// Note: this type is marked as 'beforefieldinit'.
		static CachingEventHandler()
		{
			Il2CppClassPointerStore<CachingEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "CachingEventHandler");
			CachingEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachingEventHandler>.NativeClassPtr, 100665087);
			CachingEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XsdCachingReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachingEventHandler>.NativeClassPtr, 100665088);
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x000116F2 File Offset: 0x0000F8F2
		public CachingEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x00046F32 File Offset: 0x00045132
		public static implicit operator CachingEventHandler(Action<XsdCachingReader> A_0)
		{
			return DelegateSupport.ConvertDelegate<CachingEventHandler>(A_0);
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x00046F3A File Offset: 0x0004513A
		public static CachingEventHandler operator +(CachingEventHandler A_0, CachingEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<CachingEventHandler>();
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x00046F48 File Offset: 0x00045148
		public static CachingEventHandler operator -(CachingEventHandler A_0, CachingEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<CachingEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x04000AE2 RID: 2786
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000AE3 RID: 2787
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XsdCachingReader_0;
	}
}

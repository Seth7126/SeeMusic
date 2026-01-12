using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net.Cache
{
	// Token: 0x02000244 RID: 580
	public class RequestCachingSectionInternal : Object
	{
		// Token: 0x060022EF RID: 8943 RVA: 0x000AD778 File Offset: 0x000AB978
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 602312, RefRangeEnd = 602313, XrefRangeStart = 602311, XrefRangeEnd = 602312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RequestCachingSectionInternal()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RequestCachingSectionInternal>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RequestCachingSectionInternal.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060022F0 RID: 8944 RVA: 0x000AD7C4 File Offset: 0x000AB9C4
		// Note: this type is marked as 'beforefieldinit'.
		static RequestCachingSectionInternal()
		{
			Il2CppClassPointerStore<RequestCachingSectionInternal>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Cache", "RequestCachingSectionInternal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RequestCachingSectionInternal>.NativeClassPtr);
			RequestCachingSectionInternal.NativeFieldInfoPtr_DisableAllCaching = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RequestCachingSectionInternal>.NativeClassPtr, "DisableAllCaching");
			RequestCachingSectionInternal.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RequestCachingSectionInternal>.NativeClassPtr, 100667421);
		}

		// Token: 0x060022F1 RID: 8945 RVA: 0x0000257C File Offset: 0x0000077C
		public RequestCachingSectionInternal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x060022F2 RID: 8946 RVA: 0x000AD81C File Offset: 0x000ABA1C
		// (set) Token: 0x060022F3 RID: 8947 RVA: 0x000AD844 File Offset: 0x000ABA44
		public unsafe bool DisableAllCaching
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RequestCachingSectionInternal.NativeFieldInfoPtr_DisableAllCaching);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RequestCachingSectionInternal.NativeFieldInfoPtr_DisableAllCaching)) = value;
			}
		}

		// Token: 0x04001B31 RID: 6961
		private static readonly IntPtr NativeFieldInfoPtr_DisableAllCaching;

		// Token: 0x04001B32 RID: 6962
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}

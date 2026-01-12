using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Networking
{
	// Token: 0x02000005 RID: 5
	public class UnityWebRequestAsyncOperation : AsyncOperation
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000060 RID: 96 RVA: 0x000036E0 File Offset: 0x000018E0
		// (set) Token: 0x06000061 RID: 97 RVA: 0x00003738 File Offset: 0x00001938
		public unsafe UnityWebRequest webRequest
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequestAsyncOperation.NativeMethodInfoPtr_get_webRequest_Public_get_UnityWebRequest_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequestAsyncOperation.NativeMethodInfoPtr_set_webRequest_Internal_set_Void_UnityWebRequest_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003794 File Offset: 0x00001994
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityWebRequestAsyncOperation()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityWebRequestAsyncOperation>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequestAsyncOperation.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000037E0 File Offset: 0x000019E0
		// Note: this type is marked as 'beforefieldinit'.
		static UnityWebRequestAsyncOperation()
		{
			Il2CppClassPointerStore<UnityWebRequestAsyncOperation>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UnityWebRequestModule.dll", "UnityEngine.Networking", "UnityWebRequestAsyncOperation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityWebRequestAsyncOperation>.NativeClassPtr);
			UnityWebRequestAsyncOperation.NativeFieldInfoPtr_field_Private_UnityWebRequest_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityWebRequestAsyncOperation>.NativeClassPtr, "<webRequest>k__BackingField");
			UnityWebRequestAsyncOperation.NativeMethodInfoPtr_get_webRequest_Public_get_UnityWebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequestAsyncOperation>.NativeClassPtr, 100663321);
			UnityWebRequestAsyncOperation.NativeMethodInfoPtr_set_webRequest_Internal_set_Void_UnityWebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequestAsyncOperation>.NativeClassPtr, 100663322);
			UnityWebRequestAsyncOperation.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequestAsyncOperation>.NativeClassPtr, 100663323);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003860 File Offset: 0x00001A60
		public UnityWebRequestAsyncOperation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000065 RID: 101 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x06000066 RID: 102 RVA: 0x000038A0 File Offset: 0x00001AA0
		public unsafe UnityWebRequest field_Private_UnityWebRequest_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityWebRequestAsyncOperation.NativeFieldInfoPtr_field_Private_UnityWebRequest_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityWebRequestAsyncOperation.NativeFieldInfoPtr_field_Private_UnityWebRequest_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_UnityWebRequest_0;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeMethodInfoPtr_get_webRequest_Public_get_UnityWebRequest_0;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeMethodInfoPtr_set_webRequest_Internal_set_Void_UnityWebRequest_0;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}

using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200003C RID: 60
	public class IMediaCache : Il2CppObjectBase
	{
		// Token: 0x060005D4 RID: 1492 RVA: 0x0001E9E4 File Offset: 0x0001CBE4
		[CallerCount(0)]
		public unsafe virtual bool IsMediaCachingSupported()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaCache.NativeMethodInfoPtr_IsMediaCachingSupported_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x0001EA40 File Offset: 0x0001CC40
		[CallerCount(0)]
		public unsafe virtual void AddMediaToCache(string url, string headers = null, MediaCachingOptions options = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(headers);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaCache.NativeMethodInfoPtr_AddMediaToCache_Public_Abstract_Virtual_New_Void_String_String_MediaCachingOptions_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x0001EAD4 File Offset: 0x0001CCD4
		[CallerCount(0)]
		public unsafe virtual void CancelDownloadOfMediaToCache(string url)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaCache.NativeMethodInfoPtr_CancelDownloadOfMediaToCache_Public_Abstract_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x0001EB38 File Offset: 0x0001CD38
		[CallerCount(0)]
		public unsafe virtual void PauseDownloadOfMediaToCache(string url)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaCache.NativeMethodInfoPtr_PauseDownloadOfMediaToCache_Public_Abstract_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x0001EB9C File Offset: 0x0001CD9C
		[CallerCount(0)]
		public unsafe virtual void ResumeDownloadOfMediaToCache(string url)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaCache.NativeMethodInfoPtr_ResumeDownloadOfMediaToCache_Public_Abstract_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x0001EC00 File Offset: 0x0001CE00
		[CallerCount(0)]
		public unsafe virtual void RemoveMediaFromCache(string url)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaCache.NativeMethodInfoPtr_RemoveMediaFromCache_Public_Abstract_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0001EC64 File Offset: 0x0001CE64
		[CallerCount(0)]
		public unsafe virtual CachedMediaStatus GetCachedMediaStatus(string url, ref float progress)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &progress;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaCache.NativeMethodInfoPtr_GetCachedMediaStatus_Public_Abstract_Virtual_New_CachedMediaStatus_String_byref_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0001ECEC File Offset: 0x0001CEEC
		// Note: this type is marked as 'beforefieldinit'.
		static IMediaCache()
		{
			Il2CppClassPointerStore<IMediaCache>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "IMediaCache");
			IMediaCache.NativeMethodInfoPtr_IsMediaCachingSupported_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaCache>.NativeClassPtr, 100664042);
			IMediaCache.NativeMethodInfoPtr_AddMediaToCache_Public_Abstract_Virtual_New_Void_String_String_MediaCachingOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaCache>.NativeClassPtr, 100664043);
			IMediaCache.NativeMethodInfoPtr_CancelDownloadOfMediaToCache_Public_Abstract_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaCache>.NativeClassPtr, 100664044);
			IMediaCache.NativeMethodInfoPtr_PauseDownloadOfMediaToCache_Public_Abstract_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaCache>.NativeClassPtr, 100664045);
			IMediaCache.NativeMethodInfoPtr_ResumeDownloadOfMediaToCache_Public_Abstract_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaCache>.NativeClassPtr, 100664046);
			IMediaCache.NativeMethodInfoPtr_RemoveMediaFromCache_Public_Abstract_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaCache>.NativeClassPtr, 100664047);
			IMediaCache.NativeMethodInfoPtr_GetCachedMediaStatus_Public_Abstract_Virtual_New_CachedMediaStatus_String_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaCache>.NativeClassPtr, 100664048);
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x0001BE46 File Offset: 0x0001A046
		public IMediaCache(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004D0 RID: 1232
		private static readonly IntPtr NativeMethodInfoPtr_IsMediaCachingSupported_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040004D1 RID: 1233
		private static readonly IntPtr NativeMethodInfoPtr_AddMediaToCache_Public_Abstract_Virtual_New_Void_String_String_MediaCachingOptions_0;

		// Token: 0x040004D2 RID: 1234
		private static readonly IntPtr NativeMethodInfoPtr_CancelDownloadOfMediaToCache_Public_Abstract_Virtual_New_Void_String_0;

		// Token: 0x040004D3 RID: 1235
		private static readonly IntPtr NativeMethodInfoPtr_PauseDownloadOfMediaToCache_Public_Abstract_Virtual_New_Void_String_0;

		// Token: 0x040004D4 RID: 1236
		private static readonly IntPtr NativeMethodInfoPtr_ResumeDownloadOfMediaToCache_Public_Abstract_Virtual_New_Void_String_0;

		// Token: 0x040004D5 RID: 1237
		private static readonly IntPtr NativeMethodInfoPtr_RemoveMediaFromCache_Public_Abstract_Virtual_New_Void_String_0;

		// Token: 0x040004D6 RID: 1238
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedMediaStatus_Public_Abstract_Virtual_New_CachedMediaStatus_String_byref_Single_0;
	}
}

using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	// Token: 0x0200080B RID: 2059
	public static class AsyncGPUReadback : Object
	{
		// Token: 0x06002A13 RID: 10771 RVA: 0x00085E78 File Offset: 0x00084078
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840896, XrefRangeEnd = 840912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateFormat(Texture src, UnityEngine.Experimental.Rendering.GraphicsFormat dstformat)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstformat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadback.NativeMethodInfoPtr_ValidateFormat_Internal_Static_Void_Texture_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A14 RID: 10772 RVA: 0x00085ED8 File Offset: 0x000840D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 840916, RefRangeEnd = 840917, XrefRangeStart = 840912, XrefRangeEnd = 840916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AsyncGPUReadbackRequest Request(Texture src, int mipIndex = 0, Action<AsyncGPUReadbackRequest> callback = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadback.NativeMethodInfoPtr_Request_Public_Static_AsyncGPUReadbackRequest_Texture_Int32_Action_1_AsyncGPUReadbackRequest_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002A15 RID: 10773 RVA: 0x00085F5C File Offset: 0x0008415C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 840942, RefRangeEnd = 840946, XrefRangeStart = 840917, XrefRangeEnd = 840942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AsyncGPUReadbackRequest Request(Texture src, int mipIndex, TextureFormat dstFormat, Action<AsyncGPUReadbackRequest> callback = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstFormat;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadback.NativeMethodInfoPtr_Request_Public_Static_AsyncGPUReadbackRequest_Texture_Int32_TextureFormat_Action_1_AsyncGPUReadbackRequest_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002A16 RID: 10774 RVA: 0x00085FF4 File Offset: 0x000841F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840946, XrefRangeEnd = 840966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AsyncGPUReadbackRequest Request(Texture src, int mipIndex, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstFormat;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadback.NativeMethodInfoPtr_Request_Public_Static_AsyncGPUReadbackRequest_Texture_Int32_GraphicsFormat_Action_1_AsyncGPUReadbackRequest_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002A17 RID: 10775 RVA: 0x0008608C File Offset: 0x0008428C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840966, XrefRangeEnd = 840968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AsyncGPUReadbackRequest Request_Internal_Texture_1(Texture src, int mipIndex, AsyncRequestNativeArrayData* data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadback.NativeMethodInfoPtr_Request_Internal_Texture_1_Private_Static_AsyncGPUReadbackRequest_Texture_Int32_ptr_AsyncRequestNativeArrayData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002A18 RID: 10776 RVA: 0x00086110 File Offset: 0x00084310
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840968, XrefRangeEnd = 840970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AsyncGPUReadbackRequest Request_Internal_Texture_2(Texture src, int mipIndex, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, AsyncRequestNativeArrayData* data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstFormat;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadback.NativeMethodInfoPtr_Request_Internal_Texture_2_Private_Static_AsyncGPUReadbackRequest_Texture_Int32_GraphicsFormat_ptr_AsyncRequestNativeArrayData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002A19 RID: 10777 RVA: 0x000861A8 File Offset: 0x000843A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840970, XrefRangeEnd = 840972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Request_Internal_Texture_1_Injected(Texture src, int mipIndex, AsyncRequestNativeArrayData* data, out AsyncGPUReadbackRequest ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadback.NativeMethodInfoPtr_Request_Internal_Texture_1_Injected_Private_Static_Void_Texture_Int32_ptr_AsyncRequestNativeArrayData_byref_AsyncGPUReadbackRequest_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A1A RID: 10778 RVA: 0x00086234 File Offset: 0x00084434
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840972, XrefRangeEnd = 840974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Request_Internal_Texture_2_Injected(Texture src, int mipIndex, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, AsyncRequestNativeArrayData* data, out AsyncGPUReadbackRequest ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstFormat;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadback.NativeMethodInfoPtr_Request_Internal_Texture_2_Injected_Private_Static_Void_Texture_Int32_GraphicsFormat_ptr_AsyncRequestNativeArrayData_byref_AsyncGPUReadbackRequest_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A1B RID: 10779 RVA: 0x000862D0 File Offset: 0x000844D0
		// Note: this type is marked as 'beforefieldinit'.
		static AsyncGPUReadback()
		{
			Il2CppClassPointerStore<AsyncGPUReadback>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "AsyncGPUReadback");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncGPUReadback>.NativeClassPtr);
			AsyncGPUReadback.NativeMethodInfoPtr_ValidateFormat_Internal_Static_Void_Texture_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadback>.NativeClassPtr, 100666361);
			AsyncGPUReadback.NativeMethodInfoPtr_Request_Public_Static_AsyncGPUReadbackRequest_Texture_Int32_Action_1_AsyncGPUReadbackRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadback>.NativeClassPtr, 100666362);
			AsyncGPUReadback.NativeMethodInfoPtr_Request_Public_Static_AsyncGPUReadbackRequest_Texture_Int32_TextureFormat_Action_1_AsyncGPUReadbackRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadback>.NativeClassPtr, 100666363);
			AsyncGPUReadback.NativeMethodInfoPtr_Request_Public_Static_AsyncGPUReadbackRequest_Texture_Int32_GraphicsFormat_Action_1_AsyncGPUReadbackRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadback>.NativeClassPtr, 100666364);
			AsyncGPUReadback.NativeMethodInfoPtr_Request_Internal_Texture_1_Private_Static_AsyncGPUReadbackRequest_Texture_Int32_ptr_AsyncRequestNativeArrayData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadback>.NativeClassPtr, 100666365);
			AsyncGPUReadback.NativeMethodInfoPtr_Request_Internal_Texture_2_Private_Static_AsyncGPUReadbackRequest_Texture_Int32_GraphicsFormat_ptr_AsyncRequestNativeArrayData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadback>.NativeClassPtr, 100666366);
			AsyncGPUReadback.NativeMethodInfoPtr_Request_Internal_Texture_1_Injected_Private_Static_Void_Texture_Int32_ptr_AsyncRequestNativeArrayData_byref_AsyncGPUReadbackRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadback>.NativeClassPtr, 100666367);
			AsyncGPUReadback.NativeMethodInfoPtr_Request_Internal_Texture_2_Injected_Private_Static_Void_Texture_Int32_GraphicsFormat_ptr_AsyncRequestNativeArrayData_byref_AsyncGPUReadbackRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadback>.NativeClassPtr, 100666368);
			AsyncGPUReadback.WaitAllRequestsDelegateField = IL2CPP.ResolveICall<AsyncGPUReadback.WaitAllRequestsDelegate>("UnityEngine.Rendering.AsyncGPUReadback::WaitAllRequests");
			AsyncGPUReadback.Request_Internal_ComputeBuffer_1_InjectedDelegateField = IL2CPP.ResolveICall<AsyncGPUReadback.Request_Internal_ComputeBuffer_1_InjectedDelegate>("UnityEngine.Rendering.AsyncGPUReadback::Request_Internal_ComputeBuffer_1_Injected");
			AsyncGPUReadback.Request_Internal_ComputeBuffer_2_InjectedDelegateField = IL2CPP.ResolveICall<AsyncGPUReadback.Request_Internal_ComputeBuffer_2_InjectedDelegate>("UnityEngine.Rendering.AsyncGPUReadback::Request_Internal_ComputeBuffer_2_Injected");
			AsyncGPUReadback.Request_Internal_GraphicsBuffer_1_InjectedDelegateField = IL2CPP.ResolveICall<AsyncGPUReadback.Request_Internal_GraphicsBuffer_1_InjectedDelegate>("UnityEngine.Rendering.AsyncGPUReadback::Request_Internal_GraphicsBuffer_1_Injected");
			AsyncGPUReadback.Request_Internal_GraphicsBuffer_2_InjectedDelegateField = IL2CPP.ResolveICall<AsyncGPUReadback.Request_Internal_GraphicsBuffer_2_InjectedDelegate>("UnityEngine.Rendering.AsyncGPUReadback::Request_Internal_GraphicsBuffer_2_Injected");
			AsyncGPUReadback.Request_Internal_Texture_3_InjectedDelegateField = IL2CPP.ResolveICall<AsyncGPUReadback.Request_Internal_Texture_3_InjectedDelegate>("UnityEngine.Rendering.AsyncGPUReadback::Request_Internal_Texture_3_Injected");
			AsyncGPUReadback.Request_Internal_Texture_4_InjectedDelegateField = IL2CPP.ResolveICall<AsyncGPUReadback.Request_Internal_Texture_4_InjectedDelegate>("UnityEngine.Rendering.AsyncGPUReadback::Request_Internal_Texture_4_Injected");
		}

		// Token: 0x06002A1C RID: 10780 RVA: 0x000039F2 File Offset: 0x00001BF2
		public AsyncGPUReadback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002A1D RID: 10781 RVA: 0x00086409 File Offset: 0x00084609
		public static void WaitAllRequests()
		{
			AsyncGPUReadback.WaitAllRequestsDelegateField();
		}

		// Token: 0x06002A1E RID: 10782 RVA: 0x00086418 File Offset: 0x00084618
		public static AsyncGPUReadbackRequest Request(ComputeBuffer src, [Optional] Action<AsyncGPUReadbackRequest> callback)
		{
			AsyncGPUReadbackRequest asyncGPUReadbackRequest = AsyncGPUReadback.Request_Internal_ComputeBuffer_1(src, null);
			asyncGPUReadbackRequest.SetScriptingCallback(callback);
			return asyncGPUReadbackRequest;
		}

		// Token: 0x06002A1F RID: 10783 RVA: 0x00086440 File Offset: 0x00084640
		public static AsyncGPUReadbackRequest Request(ComputeBuffer src, int size, int offset, [Optional] Action<AsyncGPUReadbackRequest> callback)
		{
			AsyncGPUReadbackRequest asyncGPUReadbackRequest = AsyncGPUReadback.Request_Internal_ComputeBuffer_2(src, size, offset, null);
			asyncGPUReadbackRequest.SetScriptingCallback(callback);
			return asyncGPUReadbackRequest;
		}

		// Token: 0x06002A20 RID: 10784 RVA: 0x00086468 File Offset: 0x00084668
		public static AsyncGPUReadbackRequest Request(GraphicsBuffer src, [Optional] Action<AsyncGPUReadbackRequest> callback)
		{
			AsyncGPUReadbackRequest asyncGPUReadbackRequest = AsyncGPUReadback.Request_Internal_GraphicsBuffer_1(src, null);
			asyncGPUReadbackRequest.SetScriptingCallback(callback);
			return asyncGPUReadbackRequest;
		}

		// Token: 0x06002A21 RID: 10785 RVA: 0x00086490 File Offset: 0x00084690
		public static AsyncGPUReadbackRequest Request(GraphicsBuffer src, int size, int offset, [Optional] Action<AsyncGPUReadbackRequest> callback)
		{
			AsyncGPUReadbackRequest asyncGPUReadbackRequest = AsyncGPUReadback.Request_Internal_GraphicsBuffer_2(src, size, offset, null);
			asyncGPUReadbackRequest.SetScriptingCallback(callback);
			return asyncGPUReadbackRequest;
		}

		// Token: 0x06002A22 RID: 10786 RVA: 0x000864B8 File Offset: 0x000846B8
		public static AsyncGPUReadbackRequest Request(Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, [Optional] Action<AsyncGPUReadbackRequest> callback)
		{
			AsyncGPUReadbackRequest asyncGPUReadbackRequest = AsyncGPUReadback.Request_Internal_Texture_3(src, mipIndex, x, width, y, height, z, depth, null);
			asyncGPUReadbackRequest.SetScriptingCallback(callback);
			return asyncGPUReadbackRequest;
		}

		// Token: 0x06002A23 RID: 10787 RVA: 0x000864EC File Offset: 0x000846EC
		public static AsyncGPUReadbackRequest Request(Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, TextureFormat dstFormat, [Optional] Action<AsyncGPUReadbackRequest> callback)
		{
			return AsyncGPUReadback.Request(src, mipIndex, x, width, y, height, z, depth, UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetGraphicsFormat(dstFormat, QualitySettings.activeColorSpace == ColorSpace.Linear), callback);
		}

		// Token: 0x06002A24 RID: 10788 RVA: 0x00086520 File Offset: 0x00084720
		public static AsyncGPUReadbackRequest Request(Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, [Optional] Action<AsyncGPUReadbackRequest> callback)
		{
			AsyncGPUReadback.ValidateFormat(src, dstFormat);
			AsyncGPUReadbackRequest asyncGPUReadbackRequest = AsyncGPUReadback.Request_Internal_Texture_4(src, mipIndex, x, width, y, height, z, depth, dstFormat, null);
			asyncGPUReadbackRequest.SetScriptingCallback(callback);
			return asyncGPUReadbackRequest;
		}

		// Token: 0x06002A25 RID: 10789 RVA: 0x0000386C File Offset: 0x00001A6C
		public static AsyncGPUReadbackRequest RequestIntoNativeArray<T>(ref Unity.Collections.NativeArray output, ComputeBuffer src, [Optional] Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002A26 RID: 10790 RVA: 0x0000386C File Offset: 0x00001A6C
		public static AsyncGPUReadbackRequest RequestIntoNativeArray<T>(ref Unity.Collections.NativeArray output, ComputeBuffer src, int size, int offset, [Optional] Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002A27 RID: 10791 RVA: 0x0000386C File Offset: 0x00001A6C
		public static AsyncGPUReadbackRequest RequestIntoNativeArray<T>(ref Unity.Collections.NativeArray output, GraphicsBuffer src, [Optional] Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002A28 RID: 10792 RVA: 0x0000386C File Offset: 0x00001A6C
		public static AsyncGPUReadbackRequest RequestIntoNativeArray<T>(ref Unity.Collections.NativeArray output, GraphicsBuffer src, int size, int offset, [Optional] Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002A29 RID: 10793 RVA: 0x0000386C File Offset: 0x00001A6C
		public static AsyncGPUReadbackRequest RequestIntoNativeArray<T>(ref Unity.Collections.NativeArray output, Texture src, [Optional] int mipIndex, [Optional] Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002A2A RID: 10794 RVA: 0x00086560 File Offset: 0x00084760
		public static AsyncGPUReadbackRequest RequestIntoNativeArray<T>(ref Unity.Collections.NativeArray output, Texture src, int mipIndex, TextureFormat dstFormat, [Optional] Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			return AsyncGPUReadback.RequestIntoNativeArray(ref output, src, mipIndex, UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetGraphicsFormat(dstFormat, QualitySettings.activeColorSpace == ColorSpace.Linear), callback);
		}

		// Token: 0x06002A2B RID: 10795 RVA: 0x0000386C File Offset: 0x00001A6C
		public static AsyncGPUReadbackRequest RequestIntoNativeArray<T>(ref Unity.Collections.NativeArray output, Texture src, int mipIndex, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, [Optional] Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002A2C RID: 10796 RVA: 0x0008658C File Offset: 0x0008478C
		public static AsyncGPUReadbackRequest RequestIntoNativeArray<T>(ref Unity.Collections.NativeArray output, Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, TextureFormat dstFormat, [Optional] Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			return AsyncGPUReadback.RequestIntoNativeArray(ref output, src, mipIndex, x, width, y, height, z, depth, UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetGraphicsFormat(dstFormat, QualitySettings.activeColorSpace == ColorSpace.Linear), callback);
		}

		// Token: 0x06002A2D RID: 10797 RVA: 0x0000386C File Offset: 0x00001A6C
		public static AsyncGPUReadbackRequest RequestIntoNativeArray<T>(ref Unity.Collections.NativeArray output, Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, [Optional] Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002A2E RID: 10798 RVA: 0x0000386C File Offset: 0x00001A6C
		public static AsyncGPUReadbackRequest RequestIntoNativeSlice<T>(ref Unity.Collections.NativeSlice output, ComputeBuffer src, [Optional] Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002A2F RID: 10799 RVA: 0x0000386C File Offset: 0x00001A6C
		public static AsyncGPUReadbackRequest RequestIntoNativeSlice<T>(ref Unity.Collections.NativeSlice output, ComputeBuffer src, int size, int offset, [Optional] Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002A30 RID: 10800 RVA: 0x0000386C File Offset: 0x00001A6C
		public static AsyncGPUReadbackRequest RequestIntoNativeSlice<T>(ref Unity.Collections.NativeSlice output, GraphicsBuffer src, [Optional] Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002A31 RID: 10801 RVA: 0x0000386C File Offset: 0x00001A6C
		public static AsyncGPUReadbackRequest RequestIntoNativeSlice<T>(ref Unity.Collections.NativeSlice output, GraphicsBuffer src, int size, int offset, [Optional] Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002A32 RID: 10802 RVA: 0x0000386C File Offset: 0x00001A6C
		public static AsyncGPUReadbackRequest RequestIntoNativeSlice<T>(ref Unity.Collections.NativeSlice output, Texture src, [Optional] int mipIndex, [Optional] Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002A33 RID: 10803 RVA: 0x000865C4 File Offset: 0x000847C4
		public static AsyncGPUReadbackRequest RequestIntoNativeSlice<T>(ref Unity.Collections.NativeSlice output, Texture src, int mipIndex, TextureFormat dstFormat, [Optional] Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			return AsyncGPUReadback.RequestIntoNativeSlice(ref output, src, mipIndex, UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetGraphicsFormat(dstFormat, QualitySettings.activeColorSpace == ColorSpace.Linear), callback);
		}

		// Token: 0x06002A34 RID: 10804 RVA: 0x0000386C File Offset: 0x00001A6C
		public static AsyncGPUReadbackRequest RequestIntoNativeSlice<T>(ref Unity.Collections.NativeSlice output, Texture src, int mipIndex, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, [Optional] Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002A35 RID: 10805 RVA: 0x000865F0 File Offset: 0x000847F0
		public static AsyncGPUReadbackRequest RequestIntoNativeSlice<T>(ref Unity.Collections.NativeSlice output, Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, TextureFormat dstFormat, [Optional] Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			return AsyncGPUReadback.RequestIntoNativeSlice(ref output, src, mipIndex, x, width, y, height, z, depth, UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetGraphicsFormat(dstFormat, QualitySettings.activeColorSpace == ColorSpace.Linear), callback);
		}

		// Token: 0x06002A36 RID: 10806 RVA: 0x0000386C File Offset: 0x00001A6C
		public static AsyncGPUReadbackRequest RequestIntoNativeSlice<T>(ref Unity.Collections.NativeSlice output, Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, [Optional] Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002A37 RID: 10807 RVA: 0x00086628 File Offset: 0x00084828
		public unsafe static AsyncGPUReadbackRequest Request_Internal_ComputeBuffer_1(ComputeBuffer buffer, AsyncRequestNativeArrayData* data)
		{
			AsyncGPUReadbackRequest asyncGPUReadbackRequest;
			AsyncGPUReadback.Request_Internal_ComputeBuffer_1_Injected(buffer, data, out asyncGPUReadbackRequest);
			return asyncGPUReadbackRequest;
		}

		// Token: 0x06002A38 RID: 10808 RVA: 0x00086640 File Offset: 0x00084840
		public unsafe static AsyncGPUReadbackRequest Request_Internal_ComputeBuffer_2(ComputeBuffer src, int size, int offset, AsyncRequestNativeArrayData* data)
		{
			AsyncGPUReadbackRequest asyncGPUReadbackRequest;
			AsyncGPUReadback.Request_Internal_ComputeBuffer_2_Injected(src, size, offset, data, out asyncGPUReadbackRequest);
			return asyncGPUReadbackRequest;
		}

		// Token: 0x06002A39 RID: 10809 RVA: 0x0008665C File Offset: 0x0008485C
		public unsafe static AsyncGPUReadbackRequest Request_Internal_GraphicsBuffer_1(GraphicsBuffer buffer, AsyncRequestNativeArrayData* data)
		{
			AsyncGPUReadbackRequest asyncGPUReadbackRequest;
			AsyncGPUReadback.Request_Internal_GraphicsBuffer_1_Injected(buffer, data, out asyncGPUReadbackRequest);
			return asyncGPUReadbackRequest;
		}

		// Token: 0x06002A3A RID: 10810 RVA: 0x00086674 File Offset: 0x00084874
		public unsafe static AsyncGPUReadbackRequest Request_Internal_GraphicsBuffer_2(GraphicsBuffer src, int size, int offset, AsyncRequestNativeArrayData* data)
		{
			AsyncGPUReadbackRequest asyncGPUReadbackRequest;
			AsyncGPUReadback.Request_Internal_GraphicsBuffer_2_Injected(src, size, offset, data, out asyncGPUReadbackRequest);
			return asyncGPUReadbackRequest;
		}

		// Token: 0x06002A3B RID: 10811 RVA: 0x00086690 File Offset: 0x00084890
		public unsafe static AsyncGPUReadbackRequest Request_Internal_Texture_3(Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, AsyncRequestNativeArrayData* data)
		{
			AsyncGPUReadbackRequest asyncGPUReadbackRequest;
			AsyncGPUReadback.Request_Internal_Texture_3_Injected(src, mipIndex, x, width, y, height, z, depth, data, out asyncGPUReadbackRequest);
			return asyncGPUReadbackRequest;
		}

		// Token: 0x06002A3C RID: 10812 RVA: 0x000866B4 File Offset: 0x000848B4
		public unsafe static AsyncGPUReadbackRequest Request_Internal_Texture_4(Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, AsyncRequestNativeArrayData* data)
		{
			AsyncGPUReadbackRequest asyncGPUReadbackRequest;
			AsyncGPUReadback.Request_Internal_Texture_4_Injected(src, mipIndex, x, width, y, height, z, depth, dstFormat, data, out asyncGPUReadbackRequest);
			return asyncGPUReadbackRequest;
		}

		// Token: 0x06002A3D RID: 10813 RVA: 0x000866D9 File Offset: 0x000848D9
		public unsafe static void Request_Internal_ComputeBuffer_1_Injected(ComputeBuffer buffer, AsyncRequestNativeArrayData* data, out AsyncGPUReadbackRequest ret)
		{
			AsyncGPUReadback.Request_Internal_ComputeBuffer_1_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(buffer), IL2CPP.Il2CppObjectBaseToPtr(data), out ret);
		}

		// Token: 0x06002A3E RID: 10814 RVA: 0x000866FB File Offset: 0x000848FB
		public unsafe static void Request_Internal_ComputeBuffer_2_Injected(ComputeBuffer src, int size, int offset, AsyncRequestNativeArrayData* data, out AsyncGPUReadbackRequest ret)
		{
			AsyncGPUReadback.Request_Internal_ComputeBuffer_2_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(src), size, offset, IL2CPP.Il2CppObjectBaseToPtr(data), out ret);
		}

		// Token: 0x06002A3F RID: 10815 RVA: 0x00086725 File Offset: 0x00084925
		public unsafe static void Request_Internal_GraphicsBuffer_1_Injected(GraphicsBuffer buffer, AsyncRequestNativeArrayData* data, out AsyncGPUReadbackRequest ret)
		{
			AsyncGPUReadback.Request_Internal_GraphicsBuffer_1_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(buffer), IL2CPP.Il2CppObjectBaseToPtr(data), out ret);
		}

		// Token: 0x06002A40 RID: 10816 RVA: 0x00086747 File Offset: 0x00084947
		public unsafe static void Request_Internal_GraphicsBuffer_2_Injected(GraphicsBuffer src, int size, int offset, AsyncRequestNativeArrayData* data, out AsyncGPUReadbackRequest ret)
		{
			AsyncGPUReadback.Request_Internal_GraphicsBuffer_2_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(src), size, offset, IL2CPP.Il2CppObjectBaseToPtr(data), out ret);
		}

		// Token: 0x06002A41 RID: 10817 RVA: 0x00086774 File Offset: 0x00084974
		public unsafe static void Request_Internal_Texture_3_Injected(Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, AsyncRequestNativeArrayData* data, out AsyncGPUReadbackRequest ret)
		{
			AsyncGPUReadback.Request_Internal_Texture_3_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(src), mipIndex, x, width, y, height, z, depth, IL2CPP.Il2CppObjectBaseToPtr(data), out ret);
		}

		// Token: 0x06002A42 RID: 10818 RVA: 0x000867C0 File Offset: 0x000849C0
		public unsafe static void Request_Internal_Texture_4_Injected(Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, AsyncRequestNativeArrayData* data, out AsyncGPUReadbackRequest ret)
		{
			AsyncGPUReadback.Request_Internal_Texture_4_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(src), mipIndex, x, width, y, height, z, depth, dstFormat, IL2CPP.Il2CppObjectBaseToPtr(data), out ret);
		}

		// Token: 0x040018B1 RID: 6321
		private static readonly IntPtr NativeMethodInfoPtr_ValidateFormat_Internal_Static_Void_Texture_GraphicsFormat_0;

		// Token: 0x040018B2 RID: 6322
		private static readonly IntPtr NativeMethodInfoPtr_Request_Public_Static_AsyncGPUReadbackRequest_Texture_Int32_Action_1_AsyncGPUReadbackRequest_0;

		// Token: 0x040018B3 RID: 6323
		private static readonly IntPtr NativeMethodInfoPtr_Request_Public_Static_AsyncGPUReadbackRequest_Texture_Int32_TextureFormat_Action_1_AsyncGPUReadbackRequest_0;

		// Token: 0x040018B4 RID: 6324
		private static readonly IntPtr NativeMethodInfoPtr_Request_Public_Static_AsyncGPUReadbackRequest_Texture_Int32_GraphicsFormat_Action_1_AsyncGPUReadbackRequest_0;

		// Token: 0x040018B5 RID: 6325
		private static readonly IntPtr NativeMethodInfoPtr_Request_Internal_Texture_1_Private_Static_AsyncGPUReadbackRequest_Texture_Int32_ptr_AsyncRequestNativeArrayData_0;

		// Token: 0x040018B6 RID: 6326
		private static readonly IntPtr NativeMethodInfoPtr_Request_Internal_Texture_2_Private_Static_AsyncGPUReadbackRequest_Texture_Int32_GraphicsFormat_ptr_AsyncRequestNativeArrayData_0;

		// Token: 0x040018B7 RID: 6327
		private static readonly IntPtr NativeMethodInfoPtr_Request_Internal_Texture_1_Injected_Private_Static_Void_Texture_Int32_ptr_AsyncRequestNativeArrayData_byref_AsyncGPUReadbackRequest_0;

		// Token: 0x040018B8 RID: 6328
		private static readonly IntPtr NativeMethodInfoPtr_Request_Internal_Texture_2_Injected_Private_Static_Void_Texture_Int32_GraphicsFormat_ptr_AsyncRequestNativeArrayData_byref_AsyncGPUReadbackRequest_0;

		// Token: 0x040018B9 RID: 6329
		private static readonly AsyncGPUReadback.WaitAllRequestsDelegate WaitAllRequestsDelegateField;

		// Token: 0x040018BA RID: 6330
		private static readonly AsyncGPUReadback.Request_Internal_ComputeBuffer_1_InjectedDelegate Request_Internal_ComputeBuffer_1_InjectedDelegateField;

		// Token: 0x040018BB RID: 6331
		private static readonly AsyncGPUReadback.Request_Internal_ComputeBuffer_2_InjectedDelegate Request_Internal_ComputeBuffer_2_InjectedDelegateField;

		// Token: 0x040018BC RID: 6332
		private static readonly AsyncGPUReadback.Request_Internal_GraphicsBuffer_1_InjectedDelegate Request_Internal_GraphicsBuffer_1_InjectedDelegateField;

		// Token: 0x040018BD RID: 6333
		private static readonly AsyncGPUReadback.Request_Internal_GraphicsBuffer_2_InjectedDelegate Request_Internal_GraphicsBuffer_2_InjectedDelegateField;

		// Token: 0x040018BE RID: 6334
		private static readonly AsyncGPUReadback.Request_Internal_Texture_3_InjectedDelegate Request_Internal_Texture_3_InjectedDelegateField;

		// Token: 0x040018BF RID: 6335
		private static readonly AsyncGPUReadback.Request_Internal_Texture_4_InjectedDelegate Request_Internal_Texture_4_InjectedDelegateField;

		// Token: 0x0200080C RID: 2060
		// (Invoke) Token: 0x06002A44 RID: 10820
		private delegate void WaitAllRequestsDelegate();

		// Token: 0x0200080D RID: 2061
		// (Invoke) Token: 0x06002A46 RID: 10822
		private delegate void Request_Internal_ComputeBuffer_1_InjectedDelegate(IntPtr buffer, IntPtr data, [Out] IntPtr ret);

		// Token: 0x0200080E RID: 2062
		// (Invoke) Token: 0x06002A48 RID: 10824
		private delegate void Request_Internal_ComputeBuffer_2_InjectedDelegate(IntPtr src, int size, int offset, IntPtr data, [Out] IntPtr ret);

		// Token: 0x0200080F RID: 2063
		// (Invoke) Token: 0x06002A4A RID: 10826
		private delegate void Request_Internal_GraphicsBuffer_1_InjectedDelegate(IntPtr buffer, IntPtr data, [Out] IntPtr ret);

		// Token: 0x02000810 RID: 2064
		// (Invoke) Token: 0x06002A4C RID: 10828
		private delegate void Request_Internal_GraphicsBuffer_2_InjectedDelegate(IntPtr src, int size, int offset, IntPtr data, [Out] IntPtr ret);

		// Token: 0x02000811 RID: 2065
		// (Invoke) Token: 0x06002A4E RID: 10830
		private delegate void Request_Internal_Texture_3_InjectedDelegate(IntPtr src, int mipIndex, int x, int width, int y, int height, int z, int depth, IntPtr data, [Out] IntPtr ret);

		// Token: 0x02000812 RID: 2066
		// (Invoke) Token: 0x06002A50 RID: 10832
		private delegate void Request_Internal_Texture_4_InjectedDelegate(IntPtr src, int mipIndex, int x, int width, int y, int height, int z, int depth, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, IntPtr data, [Out] IntPtr ret);
	}
}

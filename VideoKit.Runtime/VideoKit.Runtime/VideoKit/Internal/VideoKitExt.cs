using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Text;

namespace VideoKit.Internal
{
	// Token: 0x02000043 RID: 67
	public static class VideoKitExt : Object
	{
		// Token: 0x06000310 RID: 784 RVA: 0x00010274 File Offset: 0x0000E474
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1111105, RefRangeEnd = 1111106, XrefRangeStart = 1111103, XrefRangeEnd = 1111105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateTexutreInput(int width, int height, VideoKitExt.ReadbackHandler handler, out IntPtr input)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handler);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &input;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitExt.NativeMethodInfoPtr_CreateTexutreInput_Public_Static_Void_Int32_Int32_ReadbackHandler_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x000102F8 File Offset: 0x0000E4F8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CommitFrame(this IntPtr input, IntPtr texture, IntPtr context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref input;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref texture;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitExt.NativeMethodInfoPtr_CommitFrame_Public_Static_Void_IntPtr_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00010364 File Offset: 0x0000E564
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleaseTextureInput(this IntPtr input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref input;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitExt.NativeMethodInfoPtr_ReleaseTextureInput_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x000103AC File Offset: 0x0000E5AC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ConfigureAudioSession()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitExt.NativeMethodInfoPtr_ConfigureAudioSession_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000314 RID: 788 RVA: 0x000103E0 File Offset: 0x0000E5E0
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status WriteImage(Il2CppStructArray<byte> data, int size, StringBuilder path, int pathLen)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(path);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pathLen;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitExt.NativeMethodInfoPtr_WriteImage_Public_Static_Status_Il2CppStructArray_1_Byte_Int32_StringBuilder_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00010478 File Offset: 0x0000E678
		// Note: this type is marked as 'beforefieldinit'.
		static VideoKitExt()
		{
			Il2CppClassPointerStore<VideoKitExt>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Internal", "VideoKitExt");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitExt>.NativeClassPtr);
			VideoKitExt.NativeMethodInfoPtr_CreateTexutreInput_Public_Static_Void_Int32_Int32_ReadbackHandler_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitExt>.NativeClassPtr, 100663600);
			VideoKitExt.NativeMethodInfoPtr_CommitFrame_Public_Static_Void_IntPtr_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitExt>.NativeClassPtr, 100663601);
			VideoKitExt.NativeMethodInfoPtr_ReleaseTextureInput_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitExt>.NativeClassPtr, 100663602);
			VideoKitExt.NativeMethodInfoPtr_ConfigureAudioSession_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitExt>.NativeClassPtr, 100663603);
			VideoKitExt.NativeMethodInfoPtr_WriteImage_Public_Static_Status_Il2CppStructArray_1_Byte_Int32_StringBuilder_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitExt>.NativeClassPtr, 100663604);
		}

		// Token: 0x06000316 RID: 790 RVA: 0x000030C0 File Offset: 0x000012C0
		public VideoKitExt(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000273 RID: 627
		private static readonly IntPtr NativeMethodInfoPtr_CreateTexutreInput_Public_Static_Void_Int32_Int32_ReadbackHandler_byref_IntPtr_0;

		// Token: 0x04000274 RID: 628
		private static readonly IntPtr NativeMethodInfoPtr_CommitFrame_Public_Static_Void_IntPtr_IntPtr_IntPtr_0;

		// Token: 0x04000275 RID: 629
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseTextureInput_Public_Static_Void_IntPtr_0;

		// Token: 0x04000276 RID: 630
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureAudioSession_Public_Static_Void_0;

		// Token: 0x04000277 RID: 631
		private static readonly IntPtr NativeMethodInfoPtr_WriteImage_Public_Static_Status_Il2CppStructArray_1_Byte_Int32_StringBuilder_Int32_0;

		// Token: 0x02000044 RID: 68
		public sealed class ReadbackHandler : MulticastDelegate
		{
			// Token: 0x06000317 RID: 791 RVA: 0x0001050C File Offset: 0x0000E70C
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1110355, RefRangeEnd = 1110361, XrefRangeStart = 1110355, XrefRangeEnd = 1110361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ReadbackHandler(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitExt.ReadbackHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitExt.ReadbackHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000318 RID: 792 RVA: 0x00010584 File Offset: 0x0000E784
			[CallerCount(0)]
			public unsafe void Invoke(IntPtr context, IntPtr pixelBuffer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelBuffer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitExt.ReadbackHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000319 RID: 793 RVA: 0x000105EC File Offset: 0x0000E7EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111097, XrefRangeEnd = 1111103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(IntPtr context, IntPtr pixelBuffer, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelBuffer;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitExt.ReadbackHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x0600031A RID: 794 RVA: 0x00010698 File Offset: 0x0000E898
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitExt.ReadbackHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600031B RID: 795 RVA: 0x000106F4 File Offset: 0x0000E8F4
			// Note: this type is marked as 'beforefieldinit'.
			static ReadbackHandler()
			{
				Il2CppClassPointerStore<VideoKitExt.ReadbackHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKitExt>.NativeClassPtr, "ReadbackHandler");
				VideoKitExt.ReadbackHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitExt.ReadbackHandler>.NativeClassPtr, 100663605);
				VideoKitExt.ReadbackHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitExt.ReadbackHandler>.NativeClassPtr, 100663606);
				VideoKitExt.ReadbackHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitExt.ReadbackHandler>.NativeClassPtr, 100663607);
				VideoKitExt.ReadbackHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitExt.ReadbackHandler>.NativeClassPtr, 100663608);
			}

			// Token: 0x0600031C RID: 796 RVA: 0x0000E0D5 File Offset: 0x0000C2D5
			public ReadbackHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600031D RID: 797 RVA: 0x00010765 File Offset: 0x0000E965
			public static implicit operator VideoKitExt.ReadbackHandler(Action<IntPtr, IntPtr> A_0)
			{
				return DelegateSupport.ConvertDelegate<VideoKitExt.ReadbackHandler>(A_0);
			}

			// Token: 0x0600031E RID: 798 RVA: 0x0001076D File Offset: 0x0000E96D
			public static VideoKitExt.ReadbackHandler operator +(VideoKitExt.ReadbackHandler A_0, VideoKitExt.ReadbackHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<VideoKitExt.ReadbackHandler>();
			}

			// Token: 0x0600031F RID: 799 RVA: 0x0001077B File Offset: 0x0000E97B
			public static VideoKitExt.ReadbackHandler operator -(VideoKitExt.ReadbackHandler A_0, VideoKitExt.ReadbackHandler A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<VideoKitExt.ReadbackHandler>();
				}
				return delegate2;
			}

			// Token: 0x04000278 RID: 632
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000279 RID: 633
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_0;

			// Token: 0x0400027A RID: 634
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_AsyncCallback_Object_0;

			// Token: 0x0400027B RID: 635
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}
	}
}

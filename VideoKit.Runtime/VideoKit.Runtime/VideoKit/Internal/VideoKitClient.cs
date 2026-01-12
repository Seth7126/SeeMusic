using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Net.Http;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using UnityEngine.Networking;

namespace VideoKit.Internal
{
	// Token: 0x0200003F RID: 63
	public sealed class VideoKitClient : Object
	{
		// Token: 0x060002C4 RID: 708 RVA: 0x0000F0F4 File Offset: 0x0000D2F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110982, XrefRangeEnd = 1110987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VideoKitClient(string accessKey, string url = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitClient>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(accessKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(url);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitClient.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000F170 File Offset: 0x0000D370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110987, XrefRangeEnd = 1111001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<string> CreateBuildToken()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitClient.NativeMethodInfoPtr_CreateBuildToken_Public_Task_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000F1C8 File Offset: 0x0000D3C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1111060, RefRangeEnd = 1111061, XrefRangeStart = 1111001, XrefRangeEnd = 1111060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<string> CreateSessionToken(string buildToken, string bundleId, string platform)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(buildToken);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(bundleId);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(platform);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitClient.NativeMethodInfoPtr_CreateSessionToken_Public_Task_1_String_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x0000F268 File Offset: 0x0000D468
		public unsafe string buildUrl
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111061, XrefRangeEnd = 1111064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitClient.NativeMethodInfoPtr_get_buildUrl_Private_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x0000F2B4 File Offset: 0x0000D4B4
		public unsafe string sessionUrl
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111064, XrefRangeEnd = 1111067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitClient.NativeMethodInfoPtr_get_sessionUrl_Private_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000F300 File Offset: 0x0000D500
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111067, XrefRangeEnd = 1111082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<string> CreateSessionTokenDotNet(string payload)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(payload);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitClient.NativeMethodInfoPtr_CreateSessionTokenDotNet_Private_Task_1_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
			}
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000F370 File Offset: 0x0000D570
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111082, XrefRangeEnd = 1111097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<string> CreateSessionTokenUnity(string payload)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(payload);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitClient.NativeMethodInfoPtr_CreateSessionTokenUnity_Private_Task_1_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
			}
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0000F3E0 File Offset: 0x0000D5E0
		// Note: this type is marked as 'beforefieldinit'.
		static VideoKitClient()
		{
			Il2CppClassPointerStore<VideoKitClient>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Internal", "VideoKitClient");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitClient>.NativeClassPtr);
			VideoKitClient.NativeFieldInfoPtr_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient>.NativeClassPtr, "Version");
			VideoKitClient.NativeFieldInfoPtr_field_Public_Static_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient>.NativeClassPtr, "URL");
			VideoKitClient.NativeFieldInfoPtr_accessKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient>.NativeClassPtr, "accessKey");
			VideoKitClient.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient>.NativeClassPtr, "url");
			VideoKitClient.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitClient>.NativeClassPtr, 100663587);
			VideoKitClient.NativeMethodInfoPtr_CreateBuildToken_Public_Task_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitClient>.NativeClassPtr, 100663588);
			VideoKitClient.NativeMethodInfoPtr_CreateSessionToken_Public_Task_1_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitClient>.NativeClassPtr, 100663589);
			VideoKitClient.NativeMethodInfoPtr_get_buildUrl_Private_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitClient>.NativeClassPtr, 100663590);
			VideoKitClient.NativeMethodInfoPtr_get_sessionUrl_Private_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitClient>.NativeClassPtr, 100663591);
			VideoKitClient.NativeMethodInfoPtr_CreateSessionTokenDotNet_Private_Task_1_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitClient>.NativeClassPtr, 100663592);
			VideoKitClient.NativeMethodInfoPtr_CreateSessionTokenUnity_Private_Task_1_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitClient>.NativeClassPtr, 100663593);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x000030C0 File Offset: 0x000012C0
		public VideoKitClient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060002CD RID: 717 RVA: 0x0000F4EC File Offset: 0x0000D6EC
		// (set) Token: 0x060002CE RID: 718 RVA: 0x0000F50C File Offset: 0x0000D70C
		public unsafe static string Version
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoKitClient.NativeFieldInfoPtr_Version, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoKitClient.NativeFieldInfoPtr_Version, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060002CF RID: 719 RVA: 0x0000F524 File Offset: 0x0000D724
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x0000F544 File Offset: 0x0000D744
		public unsafe static string field_Public_Static_String_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoKitClient.NativeFieldInfoPtr_field_Public_Static_String_0, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoKitClient.NativeFieldInfoPtr_field_Public_Static_String_0, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x0000F55C File Offset: 0x0000D75C
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x0000F585 File Offset: 0x0000D785
		public unsafe string accessKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient.NativeFieldInfoPtr_accessKey);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient.NativeFieldInfoPtr_accessKey), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000F5AC File Offset: 0x0000D7AC
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x0000F5D5 File Offset: 0x0000D7D5
		public unsafe string url
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient.NativeFieldInfoPtr_url);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient.NativeFieldInfoPtr_url), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400024C RID: 588
		private static readonly IntPtr NativeFieldInfoPtr_Version;

		// Token: 0x0400024D RID: 589
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Static_String_0;

		// Token: 0x0400024E RID: 590
		private static readonly IntPtr NativeFieldInfoPtr_accessKey;

		// Token: 0x0400024F RID: 591
		private static readonly IntPtr NativeFieldInfoPtr_url;

		// Token: 0x04000250 RID: 592
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x04000251 RID: 593
		private static readonly IntPtr NativeMethodInfoPtr_CreateBuildToken_Public_Task_1_String_0;

		// Token: 0x04000252 RID: 594
		private static readonly IntPtr NativeMethodInfoPtr_CreateSessionToken_Public_Task_1_String_String_String_String_0;

		// Token: 0x04000253 RID: 595
		private static readonly IntPtr NativeMethodInfoPtr_get_buildUrl_Private_get_String_0;

		// Token: 0x04000254 RID: 596
		private static readonly IntPtr NativeMethodInfoPtr_get_sessionUrl_Private_get_String_0;

		// Token: 0x04000255 RID: 597
		private static readonly IntPtr NativeMethodInfoPtr_CreateSessionTokenDotNet_Private_Task_1_String_String_0;

		// Token: 0x04000256 RID: 598
		private static readonly IntPtr NativeMethodInfoPtr_CreateSessionTokenUnity_Private_Task_1_String_String_0;

		// Token: 0x02000040 RID: 64
		[ObfuscatedName("VideoKit.Internal.VideoKitClient/<CreateBuildToken>d__3")]
		public sealed class _CreateBuildToken_d__3 : ValueType
		{
			// Token: 0x060002D5 RID: 725 RVA: 0x0000F5FC File Offset: 0x0000D7FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110707, XrefRangeEnd = 1110787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitClient._CreateBuildToken_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002D6 RID: 726 RVA: 0x0000F644 File Offset: 0x0000D844
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110787, XrefRangeEnd = 1110793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitClient._CreateBuildToken_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002D7 RID: 727 RVA: 0x0000F6A4 File Offset: 0x0000D8A4
			// Note: this type is marked as 'beforefieldinit'.
			static _CreateBuildToken_d__3()
			{
				Il2CppClassPointerStore<VideoKitClient._CreateBuildToken_d__3>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKitClient>.NativeClassPtr, "<CreateBuildToken>d__3");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitClient._CreateBuildToken_d__3>.NativeClassPtr);
				VideoKitClient._CreateBuildToken_d__3.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateBuildToken_d__3>.NativeClassPtr, "<>1__state");
				VideoKitClient._CreateBuildToken_d__3.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateBuildToken_d__3>.NativeClassPtr, "<>t__builder");
				VideoKitClient._CreateBuildToken_d__3.NativeFieldInfoPtr_field_Public_VideoKitClient_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateBuildToken_d__3>.NativeClassPtr, "<>4__this");
				VideoKitClient._CreateBuildToken_d__3.NativeFieldInfoPtr__request_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateBuildToken_d__3>.NativeClassPtr, "<request>5__2");
				VideoKitClient._CreateBuildToken_d__3.NativeFieldInfoPtr__response_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateBuildToken_d__3>.NativeClassPtr, "<response>5__3");
				VideoKitClient._CreateBuildToken_d__3.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateBuildToken_d__3>.NativeClassPtr, "<>u__1");
				VideoKitClient._CreateBuildToken_d__3.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateBuildToken_d__3>.NativeClassPtr, "<>u__2");
				VideoKitClient._CreateBuildToken_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitClient._CreateBuildToken_d__3>.NativeClassPtr, 100663594);
				VideoKitClient._CreateBuildToken_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitClient._CreateBuildToken_d__3>.NativeClassPtr, 100663595);
			}

			// Token: 0x060002D8 RID: 728 RVA: 0x000033EF File Offset: 0x000015EF
			public _CreateBuildToken_d__3(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060002D9 RID: 729 RVA: 0x0000F783 File Offset: 0x0000D983
			public _CreateBuildToken_d__3()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitClient._CreateBuildToken_d__3>.NativeClassPtr))
			{
			}

			// Token: 0x170000B8 RID: 184
			// (get) Token: 0x060002DA RID: 730 RVA: 0x0000F798 File Offset: 0x0000D998
			// (set) Token: 0x060002DB RID: 731 RVA: 0x0000F7C0 File Offset: 0x0000D9C0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateBuildToken_d__3.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateBuildToken_d__3.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170000B9 RID: 185
			// (get) Token: 0x060002DC RID: 732 RVA: 0x0000F7E4 File Offset: 0x0000D9E4
			// (set) Token: 0x060002DD RID: 733 RVA: 0x0000F818 File Offset: 0x0000DA18
			public unsafe AsyncTaskMethodBuilder<string> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateBuildToken_d__3.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateBuildToken_d__3.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BA RID: 186
			// (get) Token: 0x060002DE RID: 734 RVA: 0x0000F840 File Offset: 0x0000DA40
			// (set) Token: 0x060002DF RID: 735 RVA: 0x0000F874 File Offset: 0x0000DA74
			public unsafe VideoKitClient field_Public_VideoKitClient_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateBuildToken_d__3.NativeFieldInfoPtr_field_Public_VideoKitClient_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitClient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateBuildToken_d__3.NativeFieldInfoPtr_field_Public_VideoKitClient_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BB RID: 187
			// (get) Token: 0x060002E0 RID: 736 RVA: 0x0000F89C File Offset: 0x0000DA9C
			// (set) Token: 0x060002E1 RID: 737 RVA: 0x0000F8D0 File Offset: 0x0000DAD0
			public unsafe HttpClient _request_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateBuildToken_d__3.NativeFieldInfoPtr__request_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpClient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateBuildToken_d__3.NativeFieldInfoPtr__request_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BC RID: 188
			// (get) Token: 0x060002E2 RID: 738 RVA: 0x0000F8F8 File Offset: 0x0000DAF8
			// (set) Token: 0x060002E3 RID: 739 RVA: 0x0000F92C File Offset: 0x0000DB2C
			public unsafe HttpResponseMessage _response_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateBuildToken_d__3.NativeFieldInfoPtr__response_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpResponseMessage>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateBuildToken_d__3.NativeFieldInfoPtr__response_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BD RID: 189
			// (get) Token: 0x060002E4 RID: 740 RVA: 0x0000F954 File Offset: 0x0000DB54
			// (set) Token: 0x060002E5 RID: 741 RVA: 0x0000F988 File Offset: 0x0000DB88
			public unsafe TaskAwaiter<HttpResponseMessage> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateBuildToken_d__3.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<HttpResponseMessage>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateBuildToken_d__3.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x060002E6 RID: 742 RVA: 0x0000F9B0 File Offset: 0x0000DBB0
			// (set) Token: 0x060002E7 RID: 743 RVA: 0x0000F9E4 File Offset: 0x0000DBE4
			public unsafe TaskAwaiter<string> __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateBuildToken_d__3.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateBuildToken_d__3.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000257 RID: 599
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000258 RID: 600
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000259 RID: 601
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoKitClient_0;

			// Token: 0x0400025A RID: 602
			private static readonly IntPtr NativeFieldInfoPtr__request_5__2;

			// Token: 0x0400025B RID: 603
			private static readonly IntPtr NativeFieldInfoPtr__response_5__3;

			// Token: 0x0400025C RID: 604
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400025D RID: 605
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x0400025E RID: 606
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400025F RID: 607
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000041 RID: 65
		[ObfuscatedName("VideoKit.Internal.VideoKitClient/<CreateSessionTokenDotNet>d__11")]
		public sealed class _CreateSessionTokenDotNet_d__11 : ValueType
		{
			// Token: 0x060002E8 RID: 744 RVA: 0x0000FA0C File Offset: 0x0000DC0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110793, XrefRangeEnd = 1110886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitClient._CreateSessionTokenDotNet_d__11.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002E9 RID: 745 RVA: 0x0000FA54 File Offset: 0x0000DC54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110886, XrefRangeEnd = 1110892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitClient._CreateSessionTokenDotNet_d__11.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002EA RID: 746 RVA: 0x0000FAB4 File Offset: 0x0000DCB4
			// Note: this type is marked as 'beforefieldinit'.
			static _CreateSessionTokenDotNet_d__11()
			{
				Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenDotNet_d__11>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKitClient>.NativeClassPtr, "<CreateSessionTokenDotNet>d__11");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenDotNet_d__11>.NativeClassPtr);
				VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenDotNet_d__11>.NativeClassPtr, "<>1__state");
				VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenDotNet_d__11>.NativeClassPtr, "<>t__builder");
				VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr_field_Public_VideoKitClient_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenDotNet_d__11>.NativeClassPtr, "<>4__this");
				VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr_payload = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenDotNet_d__11>.NativeClassPtr, "payload");
				VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr__client_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenDotNet_d__11>.NativeClassPtr, "<client>5__2");
				VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr__content_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenDotNet_d__11>.NativeClassPtr, "<content>5__3");
				VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr__response_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenDotNet_d__11>.NativeClassPtr, "<response>5__4");
				VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenDotNet_d__11>.NativeClassPtr, "<>u__1");
				VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenDotNet_d__11>.NativeClassPtr, "<>u__2");
				VideoKitClient._CreateSessionTokenDotNet_d__11.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenDotNet_d__11>.NativeClassPtr, 100663596);
				VideoKitClient._CreateSessionTokenDotNet_d__11.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenDotNet_d__11>.NativeClassPtr, 100663597);
			}

			// Token: 0x060002EB RID: 747 RVA: 0x000033EF File Offset: 0x000015EF
			public _CreateSessionTokenDotNet_d__11(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060002EC RID: 748 RVA: 0x0000FBBB File Offset: 0x0000DDBB
			public _CreateSessionTokenDotNet_d__11()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenDotNet_d__11>.NativeClassPtr))
			{
			}

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x060002ED RID: 749 RVA: 0x0000FBD0 File Offset: 0x0000DDD0
			// (set) Token: 0x060002EE RID: 750 RVA: 0x0000FBF8 File Offset: 0x0000DDF8
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x060002EF RID: 751 RVA: 0x0000FC1C File Offset: 0x0000DE1C
			// (set) Token: 0x060002F0 RID: 752 RVA: 0x0000FC50 File Offset: 0x0000DE50
			public unsafe AsyncTaskMethodBuilder<string> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C1 RID: 193
			// (get) Token: 0x060002F1 RID: 753 RVA: 0x0000FC78 File Offset: 0x0000DE78
			// (set) Token: 0x060002F2 RID: 754 RVA: 0x0000FCAC File Offset: 0x0000DEAC
			public unsafe VideoKitClient field_Public_VideoKitClient_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr_field_Public_VideoKitClient_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitClient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr_field_Public_VideoKitClient_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C2 RID: 194
			// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000FCD4 File Offset: 0x0000DED4
			// (set) Token: 0x060002F4 RID: 756 RVA: 0x0000FCFD File Offset: 0x0000DEFD
			public unsafe string payload
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr_payload);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr_payload), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000C3 RID: 195
			// (get) Token: 0x060002F5 RID: 757 RVA: 0x0000FD24 File Offset: 0x0000DF24
			// (set) Token: 0x060002F6 RID: 758 RVA: 0x0000FD58 File Offset: 0x0000DF58
			public unsafe HttpClient _client_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr__client_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpClient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr__client_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C4 RID: 196
			// (get) Token: 0x060002F7 RID: 759 RVA: 0x0000FD80 File Offset: 0x0000DF80
			// (set) Token: 0x060002F8 RID: 760 RVA: 0x0000FDB4 File Offset: 0x0000DFB4
			public unsafe StringContent _content_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr__content_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringContent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr__content_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C5 RID: 197
			// (get) Token: 0x060002F9 RID: 761 RVA: 0x0000FDDC File Offset: 0x0000DFDC
			// (set) Token: 0x060002FA RID: 762 RVA: 0x0000FE10 File Offset: 0x0000E010
			public unsafe HttpResponseMessage _response_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr__response_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpResponseMessage>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr__response_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C6 RID: 198
			// (get) Token: 0x060002FB RID: 763 RVA: 0x0000FE38 File Offset: 0x0000E038
			// (set) Token: 0x060002FC RID: 764 RVA: 0x0000FE6C File Offset: 0x0000E06C
			public unsafe TaskAwaiter<HttpResponseMessage> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<HttpResponseMessage>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C7 RID: 199
			// (get) Token: 0x060002FD RID: 765 RVA: 0x0000FE94 File Offset: 0x0000E094
			// (set) Token: 0x060002FE RID: 766 RVA: 0x0000FEC8 File Offset: 0x0000E0C8
			public unsafe TaskAwaiter<string> __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenDotNet_d__11.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000260 RID: 608
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000261 RID: 609
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000262 RID: 610
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoKitClient_0;

			// Token: 0x04000263 RID: 611
			private static readonly IntPtr NativeFieldInfoPtr_payload;

			// Token: 0x04000264 RID: 612
			private static readonly IntPtr NativeFieldInfoPtr__client_5__2;

			// Token: 0x04000265 RID: 613
			private static readonly IntPtr NativeFieldInfoPtr__content_5__3;

			// Token: 0x04000266 RID: 614
			private static readonly IntPtr NativeFieldInfoPtr__response_5__4;

			// Token: 0x04000267 RID: 615
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000268 RID: 616
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04000269 RID: 617
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400026A RID: 618
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000042 RID: 66
		[ObfuscatedName("VideoKit.Internal.VideoKitClient/<CreateSessionTokenUnity>d__12")]
		public sealed class _CreateSessionTokenUnity_d__12 : ValueType
		{
			// Token: 0x060002FF RID: 767 RVA: 0x0000FEF0 File Offset: 0x0000E0F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110892, XrefRangeEnd = 1110976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitClient._CreateSessionTokenUnity_d__12.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000300 RID: 768 RVA: 0x0000FF38 File Offset: 0x0000E138
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110976, XrefRangeEnd = 1110982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitClient._CreateSessionTokenUnity_d__12.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000301 RID: 769 RVA: 0x0000FF98 File Offset: 0x0000E198
			// Note: this type is marked as 'beforefieldinit'.
			static _CreateSessionTokenUnity_d__12()
			{
				Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenUnity_d__12>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKitClient>.NativeClassPtr, "<CreateSessionTokenUnity>d__12");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenUnity_d__12>.NativeClassPtr);
				VideoKitClient._CreateSessionTokenUnity_d__12.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenUnity_d__12>.NativeClassPtr, "<>1__state");
				VideoKitClient._CreateSessionTokenUnity_d__12.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenUnity_d__12>.NativeClassPtr, "<>t__builder");
				VideoKitClient._CreateSessionTokenUnity_d__12.NativeFieldInfoPtr_field_Public_VideoKitClient_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenUnity_d__12>.NativeClassPtr, "<>4__this");
				VideoKitClient._CreateSessionTokenUnity_d__12.NativeFieldInfoPtr_payload = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenUnity_d__12>.NativeClassPtr, "payload");
				VideoKitClient._CreateSessionTokenUnity_d__12.NativeFieldInfoPtr__request_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenUnity_d__12>.NativeClassPtr, "<request>5__2");
				VideoKitClient._CreateSessionTokenUnity_d__12.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenUnity_d__12>.NativeClassPtr, "<>u__1");
				VideoKitClient._CreateSessionTokenUnity_d__12.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenUnity_d__12>.NativeClassPtr, 100663598);
				VideoKitClient._CreateSessionTokenUnity_d__12.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenUnity_d__12>.NativeClassPtr, 100663599);
			}

			// Token: 0x06000302 RID: 770 RVA: 0x000033EF File Offset: 0x000015EF
			public _CreateSessionTokenUnity_d__12(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000303 RID: 771 RVA: 0x00010063 File Offset: 0x0000E263
			public _CreateSessionTokenUnity_d__12()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitClient._CreateSessionTokenUnity_d__12>.NativeClassPtr))
			{
			}

			// Token: 0x170000C8 RID: 200
			// (get) Token: 0x06000304 RID: 772 RVA: 0x00010078 File Offset: 0x0000E278
			// (set) Token: 0x06000305 RID: 773 RVA: 0x000100A0 File Offset: 0x0000E2A0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenUnity_d__12.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenUnity_d__12.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x06000306 RID: 774 RVA: 0x000100C4 File Offset: 0x0000E2C4
			// (set) Token: 0x06000307 RID: 775 RVA: 0x000100F8 File Offset: 0x0000E2F8
			public unsafe AsyncTaskMethodBuilder<string> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenUnity_d__12.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenUnity_d__12.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CA RID: 202
			// (get) Token: 0x06000308 RID: 776 RVA: 0x00010120 File Offset: 0x0000E320
			// (set) Token: 0x06000309 RID: 777 RVA: 0x00010154 File Offset: 0x0000E354
			public unsafe VideoKitClient field_Public_VideoKitClient_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenUnity_d__12.NativeFieldInfoPtr_field_Public_VideoKitClient_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitClient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenUnity_d__12.NativeFieldInfoPtr_field_Public_VideoKitClient_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CB RID: 203
			// (get) Token: 0x0600030A RID: 778 RVA: 0x0001017C File Offset: 0x0000E37C
			// (set) Token: 0x0600030B RID: 779 RVA: 0x000101A5 File Offset: 0x0000E3A5
			public unsafe string payload
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenUnity_d__12.NativeFieldInfoPtr_payload);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenUnity_d__12.NativeFieldInfoPtr_payload), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000CC RID: 204
			// (get) Token: 0x0600030C RID: 780 RVA: 0x000101CC File Offset: 0x0000E3CC
			// (set) Token: 0x0600030D RID: 781 RVA: 0x00010200 File Offset: 0x0000E400
			public unsafe UnityWebRequest _request_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenUnity_d__12.NativeFieldInfoPtr__request_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenUnity_d__12.NativeFieldInfoPtr__request_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CD RID: 205
			// (get) Token: 0x0600030E RID: 782 RVA: 0x00010228 File Offset: 0x0000E428
			// (set) Token: 0x0600030F RID: 783 RVA: 0x00010250 File Offset: 0x0000E450
			public unsafe YieldAwaitable.YieldAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenUnity_d__12.NativeFieldInfoPtr___u__1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitClient._CreateSessionTokenUnity_d__12.NativeFieldInfoPtr___u__1)) = value;
				}
			}

			// Token: 0x0400026B RID: 619
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400026C RID: 620
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400026D RID: 621
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoKitClient_0;

			// Token: 0x0400026E RID: 622
			private static readonly IntPtr NativeFieldInfoPtr_payload;

			// Token: 0x0400026F RID: 623
			private static readonly IntPtr NativeFieldInfoPtr__request_5__2;

			// Token: 0x04000270 RID: 624
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000271 RID: 625
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000272 RID: 626
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}

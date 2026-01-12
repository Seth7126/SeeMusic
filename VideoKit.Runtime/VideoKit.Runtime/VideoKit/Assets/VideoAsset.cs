using System;
using Function.Types;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using UnityEngine;

namespace VideoKit.Assets
{
	// Token: 0x0200009A RID: 154
	public sealed class VideoAsset : MediaAsset
	{
		// Token: 0x0600073D RID: 1853 RVA: 0x00022220 File Offset: 0x00020420
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Playback()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoAsset.NativeMethodInfoPtr_Playback_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x00022264 File Offset: 0x00020464
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Texture2D> CreateThumbnail(float time = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoAsset.NativeMethodInfoPtr_CreateThumbnail_Internal_Task_1_Texture2D_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Texture2D>>(intPtr3) : null;
			}
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x000222CC File Offset: 0x000204CC
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<VideoAsset> Trim(float start = 0f, float duration = -1f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoAsset.NativeMethodInfoPtr_Trim_Internal_Task_1_VideoAsset_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<VideoAsset>>(intPtr3) : null;
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x00022348 File Offset: 0x00020548
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<VideoAsset> Reverse()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoAsset.NativeMethodInfoPtr_Reverse_Internal_Task_1_VideoAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<VideoAsset>>(intPtr3) : null;
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x000223A0 File Offset: 0x000205A0
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<AudioAsset> ExtractAudio()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoAsset.NativeMethodInfoPtr_ExtractAudio_Internal_Task_1_AudioAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<AudioAsset>>(intPtr3) : null;
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x000223F8 File Offset: 0x000205F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114169, XrefRangeEnd = 1114183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task<Value> ToValue(int minUploadSize = 4096)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minUploadSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoAsset.NativeMethodInfoPtr_ToValue_Public_Virtual_Task_1_Value_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Value>>(intPtr3) : null;
			}
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00022460 File Offset: 0x00020660
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114183, XrefRangeEnd = 1114185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VideoAsset(string path, int width, int height, float frameRate, int sampleRate, int channelCount, float duration)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoAsset>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameRate;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoAsset.NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_Int32_Single_Int32_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00022534 File Offset: 0x00020734
		// Note: this type is marked as 'beforefieldinit'.
		static VideoAsset()
		{
			Il2CppClassPointerStore<VideoAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Assets", "VideoAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoAsset>.NativeClassPtr);
			VideoAsset.NativeFieldInfoPtr_width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoAsset>.NativeClassPtr, "width");
			VideoAsset.NativeFieldInfoPtr_height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoAsset>.NativeClassPtr, "height");
			VideoAsset.NativeFieldInfoPtr_frameRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoAsset>.NativeClassPtr, "frameRate");
			VideoAsset.NativeFieldInfoPtr_sampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoAsset>.NativeClassPtr, "sampleRate");
			VideoAsset.NativeFieldInfoPtr_channelCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoAsset>.NativeClassPtr, "channelCount");
			VideoAsset.NativeFieldInfoPtr_duration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoAsset>.NativeClassPtr, "duration");
			VideoAsset.NativeMethodInfoPtr_Playback_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoAsset>.NativeClassPtr, 100663979);
			VideoAsset.NativeMethodInfoPtr_CreateThumbnail_Internal_Task_1_Texture2D_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoAsset>.NativeClassPtr, 100663980);
			VideoAsset.NativeMethodInfoPtr_Trim_Internal_Task_1_VideoAsset_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoAsset>.NativeClassPtr, 100663981);
			VideoAsset.NativeMethodInfoPtr_Reverse_Internal_Task_1_VideoAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoAsset>.NativeClassPtr, 100663982);
			VideoAsset.NativeMethodInfoPtr_ExtractAudio_Internal_Task_1_AudioAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoAsset>.NativeClassPtr, 100663983);
			VideoAsset.NativeMethodInfoPtr_ToValue_Public_Virtual_Task_1_Value_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoAsset>.NativeClassPtr, 100663984);
			VideoAsset.NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_Int32_Single_Int32_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoAsset>.NativeClassPtr, 100663985);
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x0001EDFC File Offset: 0x0001CFFC
		public VideoAsset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x00022668 File Offset: 0x00020868
		// (set) Token: 0x06000747 RID: 1863 RVA: 0x00022690 File Offset: 0x00020890
		public unsafe int width
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset.NativeFieldInfoPtr_width);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset.NativeFieldInfoPtr_width)) = value;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x000226B4 File Offset: 0x000208B4
		// (set) Token: 0x06000749 RID: 1865 RVA: 0x000226DC File Offset: 0x000208DC
		public unsafe int height
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset.NativeFieldInfoPtr_height);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset.NativeFieldInfoPtr_height)) = value;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x00022700 File Offset: 0x00020900
		// (set) Token: 0x0600074B RID: 1867 RVA: 0x00022728 File Offset: 0x00020928
		public unsafe float frameRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset.NativeFieldInfoPtr_frameRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset.NativeFieldInfoPtr_frameRate)) = value;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x0002274C File Offset: 0x0002094C
		// (set) Token: 0x0600074D RID: 1869 RVA: 0x00022774 File Offset: 0x00020974
		public unsafe int sampleRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset.NativeFieldInfoPtr_sampleRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset.NativeFieldInfoPtr_sampleRate)) = value;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x00022798 File Offset: 0x00020998
		// (set) Token: 0x0600074F RID: 1871 RVA: 0x000227C0 File Offset: 0x000209C0
		public unsafe int channelCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset.NativeFieldInfoPtr_channelCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset.NativeFieldInfoPtr_channelCount)) = value;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000750 RID: 1872 RVA: 0x000227E4 File Offset: 0x000209E4
		// (set) Token: 0x06000751 RID: 1873 RVA: 0x0002280C File Offset: 0x00020A0C
		public unsafe float duration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset.NativeFieldInfoPtr_duration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset.NativeFieldInfoPtr_duration)) = value;
			}
		}

		// Token: 0x0400050B RID: 1291
		private static readonly IntPtr NativeFieldInfoPtr_width;

		// Token: 0x0400050C RID: 1292
		private static readonly IntPtr NativeFieldInfoPtr_height;

		// Token: 0x0400050D RID: 1293
		private static readonly IntPtr NativeFieldInfoPtr_frameRate;

		// Token: 0x0400050E RID: 1294
		private static readonly IntPtr NativeFieldInfoPtr_sampleRate;

		// Token: 0x0400050F RID: 1295
		private static readonly IntPtr NativeFieldInfoPtr_channelCount;

		// Token: 0x04000510 RID: 1296
		private static readonly IntPtr NativeFieldInfoPtr_duration;

		// Token: 0x04000511 RID: 1297
		private static readonly IntPtr NativeMethodInfoPtr_Playback_Public_Void_0;

		// Token: 0x04000512 RID: 1298
		private static readonly IntPtr NativeMethodInfoPtr_CreateThumbnail_Internal_Task_1_Texture2D_Single_0;

		// Token: 0x04000513 RID: 1299
		private static readonly IntPtr NativeMethodInfoPtr_Trim_Internal_Task_1_VideoAsset_Single_Single_0;

		// Token: 0x04000514 RID: 1300
		private static readonly IntPtr NativeMethodInfoPtr_Reverse_Internal_Task_1_VideoAsset_0;

		// Token: 0x04000515 RID: 1301
		private static readonly IntPtr NativeMethodInfoPtr_ExtractAudio_Internal_Task_1_AudioAsset_0;

		// Token: 0x04000516 RID: 1302
		private static readonly IntPtr NativeMethodInfoPtr_ToValue_Public_Virtual_Task_1_Value_Int32_0;

		// Token: 0x04000517 RID: 1303
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_Int32_Single_Int32_Int32_Single_0;

		// Token: 0x0200009B RID: 155
		[ObfuscatedName("VideoKit.Assets.VideoAsset/<ToValue>d__11")]
		public sealed class _ToValue_d__11 : ValueType
		{
			// Token: 0x06000752 RID: 1874 RVA: 0x00022830 File Offset: 0x00020A30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114129, XrefRangeEnd = 1114163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoAsset._ToValue_d__11.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000753 RID: 1875 RVA: 0x00022878 File Offset: 0x00020A78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114163, XrefRangeEnd = 1114169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoAsset._ToValue_d__11.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000754 RID: 1876 RVA: 0x000228D8 File Offset: 0x00020AD8
			// Note: this type is marked as 'beforefieldinit'.
			static _ToValue_d__11()
			{
				Il2CppClassPointerStore<VideoAsset._ToValue_d__11>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoAsset>.NativeClassPtr, "<ToValue>d__11");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoAsset._ToValue_d__11>.NativeClassPtr);
				VideoAsset._ToValue_d__11.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoAsset._ToValue_d__11>.NativeClassPtr, "<>1__state");
				VideoAsset._ToValue_d__11.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoAsset._ToValue_d__11>.NativeClassPtr, "<>t__builder");
				VideoAsset._ToValue_d__11.NativeFieldInfoPtr_field_Public_VideoAsset_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoAsset._ToValue_d__11>.NativeClassPtr, "<>4__this");
				VideoAsset._ToValue_d__11.NativeFieldInfoPtr_minUploadSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoAsset._ToValue_d__11>.NativeClassPtr, "minUploadSize");
				VideoAsset._ToValue_d__11.NativeFieldInfoPtr__stream_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoAsset._ToValue_d__11>.NativeClassPtr, "<stream>5__2");
				VideoAsset._ToValue_d__11.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoAsset._ToValue_d__11>.NativeClassPtr, "<>u__1");
				VideoAsset._ToValue_d__11.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoAsset._ToValue_d__11>.NativeClassPtr, 100663986);
				VideoAsset._ToValue_d__11.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoAsset._ToValue_d__11>.NativeClassPtr, 100663987);
			}

			// Token: 0x06000755 RID: 1877 RVA: 0x000033EF File Offset: 0x000015EF
			public _ToValue_d__11(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000756 RID: 1878 RVA: 0x000229A3 File Offset: 0x00020BA3
			public _ToValue_d__11()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoAsset._ToValue_d__11>.NativeClassPtr))
			{
			}

			// Token: 0x17000218 RID: 536
			// (get) Token: 0x06000757 RID: 1879 RVA: 0x000229B8 File Offset: 0x00020BB8
			// (set) Token: 0x06000758 RID: 1880 RVA: 0x000229E0 File Offset: 0x00020BE0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset._ToValue_d__11.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset._ToValue_d__11.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000219 RID: 537
			// (get) Token: 0x06000759 RID: 1881 RVA: 0x00022A04 File Offset: 0x00020C04
			// (set) Token: 0x0600075A RID: 1882 RVA: 0x00022A38 File Offset: 0x00020C38
			public unsafe AsyncTaskMethodBuilder<Value> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset._ToValue_d__11.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Value>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset._ToValue_d__11.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700021A RID: 538
			// (get) Token: 0x0600075B RID: 1883 RVA: 0x00022A60 File Offset: 0x00020C60
			// (set) Token: 0x0600075C RID: 1884 RVA: 0x00022A94 File Offset: 0x00020C94
			public unsafe VideoAsset field_Public_VideoAsset_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset._ToValue_d__11.NativeFieldInfoPtr_field_Public_VideoAsset_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset._ToValue_d__11.NativeFieldInfoPtr_field_Public_VideoAsset_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700021B RID: 539
			// (get) Token: 0x0600075D RID: 1885 RVA: 0x00022ABC File Offset: 0x00020CBC
			// (set) Token: 0x0600075E RID: 1886 RVA: 0x00022AE4 File Offset: 0x00020CE4
			public unsafe int minUploadSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset._ToValue_d__11.NativeFieldInfoPtr_minUploadSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset._ToValue_d__11.NativeFieldInfoPtr_minUploadSize)) = value;
				}
			}

			// Token: 0x1700021C RID: 540
			// (get) Token: 0x0600075F RID: 1887 RVA: 0x00022B08 File Offset: 0x00020D08
			// (set) Token: 0x06000760 RID: 1888 RVA: 0x00022B3C File Offset: 0x00020D3C
			public unsafe Stream _stream_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset._ToValue_d__11.NativeFieldInfoPtr__stream_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset._ToValue_d__11.NativeFieldInfoPtr__stream_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700021D RID: 541
			// (get) Token: 0x06000761 RID: 1889 RVA: 0x00022B64 File Offset: 0x00020D64
			// (set) Token: 0x06000762 RID: 1890 RVA: 0x00022B98 File Offset: 0x00020D98
			public unsafe TaskAwaiter<Value> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset._ToValue_d__11.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Value>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoAsset._ToValue_d__11.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000518 RID: 1304
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000519 RID: 1305
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400051A RID: 1306
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoAsset_0;

			// Token: 0x0400051B RID: 1307
			private static readonly IntPtr NativeFieldInfoPtr_minUploadSize;

			// Token: 0x0400051C RID: 1308
			private static readonly IntPtr NativeFieldInfoPtr__stream_5__2;

			// Token: 0x0400051D RID: 1309
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400051E RID: 1310
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400051F RID: 1311
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}

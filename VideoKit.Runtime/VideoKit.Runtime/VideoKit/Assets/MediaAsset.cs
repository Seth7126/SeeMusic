using System;
using Function.Types;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using UnityEngine;
using VideoKit.Internal;

namespace VideoKit.Assets
{
	// Token: 0x0200008D RID: 141
	public class MediaAsset : global::Il2CppSystem.Object
	{
		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x0001FED0 File Offset: 0x0001E0D0
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x0001FF1C File Offset: 0x0001E11C
		public unsafe string path
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaAsset.NativeMethodInfoPtr_get_path_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaAsset.NativeMethodInfoPtr_set_path_Protected_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0001FF78 File Offset: 0x0001E178
		[CallerCount(0)]
		public unsafe virtual Task<Value> ToValue(int minUploadSize = 4096)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minUploadSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaAsset.NativeMethodInfoPtr_ToValue_Public_Abstract_Virtual_New_Task_1_Value_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Value>>(intPtr3) : null;
			}
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x0001FFEC File Offset: 0x0001E1EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113704, XrefRangeEnd = 1113724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<string> Share(string message = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaAsset.NativeMethodInfoPtr_Share_Public_Virtual_New_Task_1_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
			}
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x00020064 File Offset: 0x0001E264
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113724, XrefRangeEnd = 1113744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<bool> SaveToCameraRoll(string album = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(album);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaAsset.NativeMethodInfoPtr_SaveToCameraRoll_Public_Virtual_New_Task_1_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<bool>>(intPtr3) : null;
			}
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x000200DC File Offset: 0x0001E2DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113744, XrefRangeEnd = 1113746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Delete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaAsset.NativeMethodInfoPtr_Delete_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x0002012C File Offset: 0x0001E32C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1113780, RefRangeEnd = 1113781, XrefRangeStart = 1113746, XrefRangeEnd = 1113780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<MediaAsset> FromFile(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaAsset.NativeMethodInfoPtr_FromFile_Public_Static_Task_1_MediaAsset_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<MediaAsset>>(intPtr3) : null;
			}
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x0002018C File Offset: 0x0001E38C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113781, XrefRangeEnd = 1113818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<ImageAsset> FromTexture(Texture2D texture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaAsset.NativeMethodInfoPtr_FromTexture_Public_Static_Task_1_ImageAsset_Texture2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ImageAsset>>(intPtr3) : null;
			}
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x000201EC File Offset: 0x0001E3EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113818, XrefRangeEnd = 1113830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TextAsset> FromText(string text)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaAsset.NativeMethodInfoPtr_FromText_Public_Static_Task_1_TextAsset_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TextAsset>>(intPtr3) : null;
			}
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x0002024C File Offset: 0x0001E44C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113830, XrefRangeEnd = 1113844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<AudioAsset> FromAudioClip(AudioClip clip)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaAsset.NativeMethodInfoPtr_FromAudioClip_Public_Static_Task_1_AudioAsset_AudioClip_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<AudioAsset>>(intPtr3) : null;
			}
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x000202AC File Offset: 0x0001E4AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113844, XrefRangeEnd = 1113864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<MediaAsset> FromCameraRoll<T>() where T : MediaAsset
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaAsset.MethodInfoStoreGeneric_FromCameraRoll_Public_Static_Task_1_MediaAsset_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<MediaAsset>>(intPtr3) : null;
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x000202F4 File Offset: 0x0001E4F4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1113869, RefRangeEnd = 1113873, XrefRangeStart = 1113864, XrefRangeEnd = 1113869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Stream OpenReadStream()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaAsset.NativeMethodInfoPtr_OpenReadStream_Protected_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x0002034C File Offset: 0x0001E54C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113873, XrefRangeEnd = 1113887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<MediaAsset> FromSequence(Il2CppStringArray paths)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(paths);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaAsset.NativeMethodInfoPtr_FromSequence_Private_Static_Task_1_MediaAsset_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<MediaAsset>>(intPtr3) : null;
			}
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x000203AC File Offset: 0x0001E5AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113887, XrefRangeEnd = 1113918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnLoad(IntPtr context, IntPtr rawPath, VideoKit.AssetType type, int width, int height, float frameRate, int sampleRate, int channelCount, float duration)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rawPath;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameRate;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaAsset.NativeMethodInfoPtr_OnLoad_Private_Static_Void_IntPtr_IntPtr_AssetType_Int32_Int32_Single_Int32_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x0002048C File Offset: 0x0001E68C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113918, XrefRangeEnd = 1113932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnShare(IntPtr context, IntPtr receiver)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref receiver;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaAsset.NativeMethodInfoPtr_OnShare_Private_Static_Void_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x000204E4 File Offset: 0x0001E6E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113932, XrefRangeEnd = 1113945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnSaveToCameraRoll(IntPtr context, IntPtr receiver)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref receiver;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaAsset.NativeMethodInfoPtr_OnSaveToCameraRoll_Private_Static_Void_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x0002053C File Offset: 0x0001E73C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113945, XrefRangeEnd = 1113965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.AssetType GetAssetType<T>() where T : MediaAsset
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaAsset.MethodInfoStoreGeneric_GetAssetType_Private_Static_AssetType_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00020580 File Offset: 0x0001E780
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MediaAsset()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaAsset.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x000205CC File Offset: 0x0001E7CC
		// Note: this type is marked as 'beforefieldinit'.
		static MediaAsset()
		{
			Il2CppClassPointerStore<MediaAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Assets", "MediaAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr);
			MediaAsset.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr, "<path>k__BackingField");
			MediaAsset.NativeMethodInfoPtr_get_path_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr, 100663936);
			MediaAsset.NativeMethodInfoPtr_set_path_Protected_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr, 100663937);
			MediaAsset.NativeMethodInfoPtr_ToValue_Public_Abstract_Virtual_New_Task_1_Value_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr, 100663938);
			MediaAsset.NativeMethodInfoPtr_Share_Public_Virtual_New_Task_1_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr, 100663939);
			MediaAsset.NativeMethodInfoPtr_SaveToCameraRoll_Public_Virtual_New_Task_1_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr, 100663940);
			MediaAsset.NativeMethodInfoPtr_Delete_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr, 100663941);
			MediaAsset.NativeMethodInfoPtr_FromFile_Public_Static_Task_1_MediaAsset_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr, 100663942);
			MediaAsset.NativeMethodInfoPtr_FromTexture_Public_Static_Task_1_ImageAsset_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr, 100663943);
			MediaAsset.NativeMethodInfoPtr_FromText_Public_Static_Task_1_TextAsset_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr, 100663944);
			MediaAsset.NativeMethodInfoPtr_FromAudioClip_Public_Static_Task_1_AudioAsset_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr, 100663945);
			MediaAsset.NativeMethodInfoPtr_FromCameraRoll_Public_Static_Task_1_MediaAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr, 100663946);
			MediaAsset.NativeMethodInfoPtr_OpenReadStream_Protected_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr, 100663947);
			MediaAsset.NativeMethodInfoPtr_FromSequence_Private_Static_Task_1_MediaAsset_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr, 100663948);
			MediaAsset.NativeMethodInfoPtr_OnLoad_Private_Static_Void_IntPtr_IntPtr_AssetType_Int32_Int32_Single_Int32_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr, 100663949);
			MediaAsset.NativeMethodInfoPtr_OnShare_Private_Static_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr, 100663950);
			MediaAsset.NativeMethodInfoPtr_OnSaveToCameraRoll_Private_Static_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr, 100663951);
			MediaAsset.NativeMethodInfoPtr_GetAssetType_Private_Static_AssetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr, 100663952);
			MediaAsset.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr, 100663953);
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x000030C0 File Offset: 0x000012C0
		public MediaAsset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x00020778 File Offset: 0x0001E978
		// (set) Token: 0x060006CD RID: 1741 RVA: 0x000207A1 File Offset: 0x0001E9A1
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040004BF RID: 1215
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040004C0 RID: 1216
		private static readonly IntPtr NativeMethodInfoPtr_get_path_Public_get_String_0;

		// Token: 0x040004C1 RID: 1217
		private static readonly IntPtr NativeMethodInfoPtr_set_path_Protected_set_Void_String_0;

		// Token: 0x040004C2 RID: 1218
		private static readonly IntPtr NativeMethodInfoPtr_ToValue_Public_Abstract_Virtual_New_Task_1_Value_Int32_0;

		// Token: 0x040004C3 RID: 1219
		private static readonly IntPtr NativeMethodInfoPtr_Share_Public_Virtual_New_Task_1_String_String_0;

		// Token: 0x040004C4 RID: 1220
		private static readonly IntPtr NativeMethodInfoPtr_SaveToCameraRoll_Public_Virtual_New_Task_1_Boolean_String_0;

		// Token: 0x040004C5 RID: 1221
		private static readonly IntPtr NativeMethodInfoPtr_Delete_Public_Virtual_New_Void_0;

		// Token: 0x040004C6 RID: 1222
		private static readonly IntPtr NativeMethodInfoPtr_FromFile_Public_Static_Task_1_MediaAsset_String_0;

		// Token: 0x040004C7 RID: 1223
		private static readonly IntPtr NativeMethodInfoPtr_FromTexture_Public_Static_Task_1_ImageAsset_Texture2D_0;

		// Token: 0x040004C8 RID: 1224
		private static readonly IntPtr NativeMethodInfoPtr_FromText_Public_Static_Task_1_TextAsset_String_0;

		// Token: 0x040004C9 RID: 1225
		private static readonly IntPtr NativeMethodInfoPtr_FromAudioClip_Public_Static_Task_1_AudioAsset_AudioClip_0;

		// Token: 0x040004CA RID: 1226
		private static readonly IntPtr NativeMethodInfoPtr_FromCameraRoll_Public_Static_Task_1_MediaAsset_0;

		// Token: 0x040004CB RID: 1227
		private static readonly IntPtr NativeMethodInfoPtr_OpenReadStream_Protected_Stream_0;

		// Token: 0x040004CC RID: 1228
		private static readonly IntPtr NativeMethodInfoPtr_FromSequence_Private_Static_Task_1_MediaAsset_Il2CppStringArray_0;

		// Token: 0x040004CD RID: 1229
		private static readonly IntPtr NativeMethodInfoPtr_OnLoad_Private_Static_Void_IntPtr_IntPtr_AssetType_Int32_Int32_Single_Int32_Int32_Single_0;

		// Token: 0x040004CE RID: 1230
		private static readonly IntPtr NativeMethodInfoPtr_OnShare_Private_Static_Void_IntPtr_IntPtr_0;

		// Token: 0x040004CF RID: 1231
		private static readonly IntPtr NativeMethodInfoPtr_OnSaveToCameraRoll_Private_Static_Void_IntPtr_IntPtr_0;

		// Token: 0x040004D0 RID: 1232
		private static readonly IntPtr NativeMethodInfoPtr_GetAssetType_Private_Static_AssetType_0;

		// Token: 0x040004D1 RID: 1233
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x0200008E RID: 142
		[ObfuscatedName("VideoKit.Assets.MediaAsset/<FromAudioClip>d__11")]
		public sealed class _FromAudioClip_d__11 : ValueType
		{
			// Token: 0x060006CE RID: 1742 RVA: 0x000207C8 File Offset: 0x0001E9C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113595, XrefRangeEnd = 1113647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaAsset._FromAudioClip_d__11.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006CF RID: 1743 RVA: 0x00020810 File Offset: 0x0001EA10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113647, XrefRangeEnd = 1113653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaAsset._FromAudioClip_d__11.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006D0 RID: 1744 RVA: 0x00020870 File Offset: 0x0001EA70
			// Note: this type is marked as 'beforefieldinit'.
			static _FromAudioClip_d__11()
			{
				Il2CppClassPointerStore<MediaAsset._FromAudioClip_d__11>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr, "<FromAudioClip>d__11");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaAsset._FromAudioClip_d__11>.NativeClassPtr);
				MediaAsset._FromAudioClip_d__11.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaAsset._FromAudioClip_d__11>.NativeClassPtr, "<>1__state");
				MediaAsset._FromAudioClip_d__11.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaAsset._FromAudioClip_d__11>.NativeClassPtr, "<>t__builder");
				MediaAsset._FromAudioClip_d__11.NativeFieldInfoPtr_clip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaAsset._FromAudioClip_d__11>.NativeClassPtr, "clip");
				MediaAsset._FromAudioClip_d__11.NativeFieldInfoPtr__sampleBuffer_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaAsset._FromAudioClip_d__11>.NativeClassPtr, "<sampleBuffer>5__2");
				MediaAsset._FromAudioClip_d__11.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaAsset._FromAudioClip_d__11>.NativeClassPtr, "<>u__1");
				MediaAsset._FromAudioClip_d__11.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaAsset._FromAudioClip_d__11>.NativeClassPtr, "<>u__2");
				MediaAsset._FromAudioClip_d__11.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset._FromAudioClip_d__11>.NativeClassPtr, 100663954);
				MediaAsset._FromAudioClip_d__11.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset._FromAudioClip_d__11>.NativeClassPtr, 100663955);
			}

			// Token: 0x060006D1 RID: 1745 RVA: 0x000033EF File Offset: 0x000015EF
			public _FromAudioClip_d__11(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060006D2 RID: 1746 RVA: 0x0002093B File Offset: 0x0001EB3B
			public _FromAudioClip_d__11()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaAsset._FromAudioClip_d__11>.NativeClassPtr))
			{
			}

			// Token: 0x170001F5 RID: 501
			// (get) Token: 0x060006D3 RID: 1747 RVA: 0x00020950 File Offset: 0x0001EB50
			// (set) Token: 0x060006D4 RID: 1748 RVA: 0x00020978 File Offset: 0x0001EB78
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromAudioClip_d__11.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromAudioClip_d__11.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170001F6 RID: 502
			// (get) Token: 0x060006D5 RID: 1749 RVA: 0x0002099C File Offset: 0x0001EB9C
			// (set) Token: 0x060006D6 RID: 1750 RVA: 0x000209D0 File Offset: 0x0001EBD0
			public unsafe AsyncTaskMethodBuilder<AudioAsset> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromAudioClip_d__11.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<AudioAsset>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromAudioClip_d__11.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001F7 RID: 503
			// (get) Token: 0x060006D7 RID: 1751 RVA: 0x000209F8 File Offset: 0x0001EBF8
			// (set) Token: 0x060006D8 RID: 1752 RVA: 0x00020A2C File Offset: 0x0001EC2C
			public unsafe AudioClip clip
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromAudioClip_d__11.NativeFieldInfoPtr_clip);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromAudioClip_d__11.NativeFieldInfoPtr_clip), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001F8 RID: 504
			// (get) Token: 0x060006D9 RID: 1753 RVA: 0x00020A54 File Offset: 0x0001EC54
			// (set) Token: 0x060006DA RID: 1754 RVA: 0x00020A88 File Offset: 0x0001EC88
			public unsafe Il2CppStructArray<float> _sampleBuffer_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromAudioClip_d__11.NativeFieldInfoPtr__sampleBuffer_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromAudioClip_d__11.NativeFieldInfoPtr__sampleBuffer_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001F9 RID: 505
			// (get) Token: 0x060006DB RID: 1755 RVA: 0x00020AB0 File Offset: 0x0001ECB0
			// (set) Token: 0x060006DC RID: 1756 RVA: 0x00020AE4 File Offset: 0x0001ECE4
			public unsafe TaskAwaiter<MediaRecorder> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromAudioClip_d__11.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<MediaRecorder>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromAudioClip_d__11.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001FA RID: 506
			// (get) Token: 0x060006DD RID: 1757 RVA: 0x00020B0C File Offset: 0x0001ED0C
			// (set) Token: 0x060006DE RID: 1758 RVA: 0x00020B40 File Offset: 0x0001ED40
			public unsafe TaskAwaiter<string> __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromAudioClip_d__11.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromAudioClip_d__11.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004D2 RID: 1234
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040004D3 RID: 1235
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040004D4 RID: 1236
			private static readonly IntPtr NativeFieldInfoPtr_clip;

			// Token: 0x040004D5 RID: 1237
			private static readonly IntPtr NativeFieldInfoPtr__sampleBuffer_5__2;

			// Token: 0x040004D6 RID: 1238
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040004D7 RID: 1239
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x040004D8 RID: 1240
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004D9 RID: 1241
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200008F RID: 143
		[ObfuscatedName("VideoKit.Assets.MediaAsset/<FromSequence>d__14")]
		public sealed class _FromSequence_d__14 : ValueType
		{
			// Token: 0x060006DF RID: 1759 RVA: 0x00020B68 File Offset: 0x0001ED68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113653, XrefRangeEnd = 1113698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaAsset._FromSequence_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006E0 RID: 1760 RVA: 0x00020BB0 File Offset: 0x0001EDB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113698, XrefRangeEnd = 1113704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaAsset._FromSequence_d__14.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006E1 RID: 1761 RVA: 0x00020C10 File Offset: 0x0001EE10
			// Note: this type is marked as 'beforefieldinit'.
			static _FromSequence_d__14()
			{
				Il2CppClassPointerStore<MediaAsset._FromSequence_d__14>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MediaAsset>.NativeClassPtr, "<FromSequence>d__14");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaAsset._FromSequence_d__14>.NativeClassPtr);
				MediaAsset._FromSequence_d__14.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaAsset._FromSequence_d__14>.NativeClassPtr, "<>1__state");
				MediaAsset._FromSequence_d__14.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaAsset._FromSequence_d__14>.NativeClassPtr, "<>t__builder");
				MediaAsset._FromSequence_d__14.NativeFieldInfoPtr_paths = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaAsset._FromSequence_d__14>.NativeClassPtr, "paths");
				MediaAsset._FromSequence_d__14.NativeFieldInfoPtr__path_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaAsset._FromSequence_d__14>.NativeClassPtr, "<path>5__2");
				MediaAsset._FromSequence_d__14.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaAsset._FromSequence_d__14>.NativeClassPtr, "<>u__1");
				MediaAsset._FromSequence_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset._FromSequence_d__14>.NativeClassPtr, 100663956);
				MediaAsset._FromSequence_d__14.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaAsset._FromSequence_d__14>.NativeClassPtr, 100663957);
			}

			// Token: 0x060006E2 RID: 1762 RVA: 0x000033EF File Offset: 0x000015EF
			public _FromSequence_d__14(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060006E3 RID: 1763 RVA: 0x00020CC7 File Offset: 0x0001EEC7
			public _FromSequence_d__14()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaAsset._FromSequence_d__14>.NativeClassPtr))
			{
			}

			// Token: 0x170001FB RID: 507
			// (get) Token: 0x060006E4 RID: 1764 RVA: 0x00020CDC File Offset: 0x0001EEDC
			// (set) Token: 0x060006E5 RID: 1765 RVA: 0x00020D04 File Offset: 0x0001EF04
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromSequence_d__14.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromSequence_d__14.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170001FC RID: 508
			// (get) Token: 0x060006E6 RID: 1766 RVA: 0x00020D28 File Offset: 0x0001EF28
			// (set) Token: 0x060006E7 RID: 1767 RVA: 0x00020D5C File Offset: 0x0001EF5C
			public unsafe AsyncTaskMethodBuilder<MediaAsset> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromSequence_d__14.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<MediaAsset>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromSequence_d__14.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001FD RID: 509
			// (get) Token: 0x060006E8 RID: 1768 RVA: 0x00020D84 File Offset: 0x0001EF84
			// (set) Token: 0x060006E9 RID: 1769 RVA: 0x00020DB8 File Offset: 0x0001EFB8
			public unsafe Il2CppStringArray paths
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromSequence_d__14.NativeFieldInfoPtr_paths);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromSequence_d__14.NativeFieldInfoPtr_paths), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001FE RID: 510
			// (get) Token: 0x060006EA RID: 1770 RVA: 0x00020DE0 File Offset: 0x0001EFE0
			// (set) Token: 0x060006EB RID: 1771 RVA: 0x00020E09 File Offset: 0x0001F009
			public unsafe string _path_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromSequence_d__14.NativeFieldInfoPtr__path_5__2);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromSequence_d__14.NativeFieldInfoPtr__path_5__2), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170001FF RID: 511
			// (get) Token: 0x060006EC RID: 1772 RVA: 0x00020E30 File Offset: 0x0001F030
			// (set) Token: 0x060006ED RID: 1773 RVA: 0x00020E64 File Offset: 0x0001F064
			public unsafe TaskAwaiter<Il2CppReferenceArray<MediaAsset>> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromSequence_d__14.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Il2CppReferenceArray<MediaAsset>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaAsset._FromSequence_d__14.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004DA RID: 1242
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040004DB RID: 1243
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040004DC RID: 1244
			private static readonly IntPtr NativeFieldInfoPtr_paths;

			// Token: 0x040004DD RID: 1245
			private static readonly IntPtr NativeFieldInfoPtr__path_5__2;

			// Token: 0x040004DE RID: 1246
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040004DF RID: 1247
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004E0 RID: 1248
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000090 RID: 144
		private sealed class MethodInfoStoreGeneric_FromCameraRoll_Public_Static_Task_1_MediaAsset_0<T>
		{
			// Token: 0x040004E1 RID: 1249
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MediaAsset.NativeMethodInfoPtr_FromCameraRoll_Public_Static_Task_1_MediaAsset_0, Il2CppClassPointerStore<MediaAsset>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000091 RID: 145
		private sealed class MethodInfoStoreGeneric_GetAssetType_Private_Static_AssetType_0<T>
		{
			// Token: 0x040004E2 RID: 1250
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MediaAsset.NativeMethodInfoPtr_GetAssetType_Private_Static_AssetType_0, Il2CppClassPointerStore<MediaAsset>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}

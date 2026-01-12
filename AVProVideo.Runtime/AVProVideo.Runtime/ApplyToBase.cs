using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200002B RID: 43
	public class ApplyToBase : MonoBehaviour
	{
		// Token: 0x1700019B RID: 411
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x00014FB0 File Offset: 0x000131B0
		// (set) Token: 0x0600042D RID: 1069 RVA: 0x00015008 File Offset: 0x00013208
		public unsafe MediaPlayer Player
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToBase.NativeMethodInfoPtr_get_Player_Public_get_MediaPlayer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaPlayer>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057964, XrefRangeEnd = 1057965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToBase.NativeMethodInfoPtr_set_Player_Public_set_Void_MediaPlayer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x00015064 File Offset: 0x00013264
		// (set) Token: 0x0600042F RID: 1071 RVA: 0x000150B4 File Offset: 0x000132B4
		public unsafe bool AutomaticStereoPacking
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToBase.NativeMethodInfoPtr_get_AutomaticStereoPacking_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToBase.NativeMethodInfoPtr_set_AutomaticStereoPacking_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x00015108 File Offset: 0x00013308
		// (set) Token: 0x06000431 RID: 1073 RVA: 0x00015158 File Offset: 0x00013358
		public unsafe StereoPacking OverrideStereoPacking
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToBase.NativeMethodInfoPtr_get_OverrideStereoPacking_Public_get_StereoPacking_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToBase.NativeMethodInfoPtr_set_OverrideStereoPacking_Public_set_Void_StereoPacking_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000432 RID: 1074 RVA: 0x000151AC File Offset: 0x000133AC
		// (set) Token: 0x06000433 RID: 1075 RVA: 0x000151FC File Offset: 0x000133FC
		public unsafe bool StereoRedGreenTint
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToBase.NativeMethodInfoPtr_get_StereoRedGreenTint_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToBase.NativeMethodInfoPtr_set_StereoRedGreenTint_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00015250 File Offset: 0x00013450
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057965, XrefRangeEnd = 1057966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToBase.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00015294 File Offset: 0x00013494
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1057991, RefRangeEnd = 1057994, XrefRangeStart = 1057966, XrefRangeEnd = 1057991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChangeMediaPlayer(MediaPlayer player, bool force = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(player);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref force;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToBase.NativeMethodInfoPtr_ChangeMediaPlayer_Private_Void_MediaPlayer_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00015300 File Offset: 0x00013500
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057994, XrefRangeEnd = 1057995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnMediaPlayerEvent(MediaPlayer mp, MediaPlayerEvent.EventType et, ErrorCode errorCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mp);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref et;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref errorCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToBase.NativeMethodInfoPtr_OnMediaPlayerEvent_Private_Void_MediaPlayer_EventType_ErrorCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00015380 File Offset: 0x00013580
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057995, XrefRangeEnd = 1057996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForceUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToBase.NativeMethodInfoPtr_ForceUpdate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x000153C4 File Offset: 0x000135C4
		[CallerCount(0)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToBase.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00015408 File Offset: 0x00013608
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057996, XrefRangeEnd = 1057997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ApplyToBase.NativeMethodInfoPtr_OnEnable_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00015458 File Offset: 0x00013658
		[CallerCount(0)]
		public unsafe virtual void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ApplyToBase.NativeMethodInfoPtr_OnDisable_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x000154A8 File Offset: 0x000136A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057997, XrefRangeEnd = 1057998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToBase.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x000154EC File Offset: 0x000136EC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SaveProperties()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ApplyToBase.NativeMethodInfoPtr_SaveProperties_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0001553C File Offset: 0x0001373C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RestoreProperties()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ApplyToBase.NativeMethodInfoPtr_RestoreProperties_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0001558C File Offset: 0x0001378C
		[CallerCount(0)]
		public unsafe virtual void Apply()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ApplyToBase.NativeMethodInfoPtr_Apply_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x000155DC File Offset: 0x000137DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ApplyToBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ApplyToBase.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00015628 File Offset: 0x00013828
		// Note: this type is marked as 'beforefieldinit'.
		static ApplyToBase()
		{
			Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "ApplyToBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr);
			ApplyToBase.NativeFieldInfoPtr__media = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, "_media");
			ApplyToBase.NativeFieldInfoPtr__automaticStereoPacking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, "_automaticStereoPacking");
			ApplyToBase.NativeFieldInfoPtr__overrideStereoPacking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, "_overrideStereoPacking");
			ApplyToBase.NativeFieldInfoPtr__stereoRedGreenTint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, "_stereoRedGreenTint");
			ApplyToBase.NativeFieldInfoPtr__isDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, "_isDirty");
			ApplyToBase.NativeMethodInfoPtr_get_Player_Public_get_MediaPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, 100663751);
			ApplyToBase.NativeMethodInfoPtr_set_Player_Public_set_Void_MediaPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, 100663752);
			ApplyToBase.NativeMethodInfoPtr_get_AutomaticStereoPacking_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, 100663753);
			ApplyToBase.NativeMethodInfoPtr_set_AutomaticStereoPacking_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, 100663754);
			ApplyToBase.NativeMethodInfoPtr_get_OverrideStereoPacking_Public_get_StereoPacking_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, 100663755);
			ApplyToBase.NativeMethodInfoPtr_set_OverrideStereoPacking_Public_set_Void_StereoPacking_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, 100663756);
			ApplyToBase.NativeMethodInfoPtr_get_StereoRedGreenTint_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, 100663757);
			ApplyToBase.NativeMethodInfoPtr_set_StereoRedGreenTint_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, 100663758);
			ApplyToBase.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, 100663759);
			ApplyToBase.NativeMethodInfoPtr_ChangeMediaPlayer_Private_Void_MediaPlayer_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, 100663760);
			ApplyToBase.NativeMethodInfoPtr_OnMediaPlayerEvent_Private_Void_MediaPlayer_EventType_ErrorCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, 100663761);
			ApplyToBase.NativeMethodInfoPtr_ForceUpdate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, 100663762);
			ApplyToBase.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, 100663763);
			ApplyToBase.NativeMethodInfoPtr_OnEnable_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, 100663764);
			ApplyToBase.NativeMethodInfoPtr_OnDisable_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, 100663765);
			ApplyToBase.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, 100663766);
			ApplyToBase.NativeMethodInfoPtr_SaveProperties_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, 100663767);
			ApplyToBase.NativeMethodInfoPtr_RestoreProperties_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, 100663768);
			ApplyToBase.NativeMethodInfoPtr_Apply_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, 100663769);
			ApplyToBase.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ApplyToBase>.NativeClassPtr, 100663770);
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x000041E8 File Offset: 0x000023E8
		public ApplyToBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x0001584C File Offset: 0x00013A4C
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x00015880 File Offset: 0x00013A80
		public unsafe MediaPlayer _media
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToBase.NativeFieldInfoPtr__media);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlayer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToBase.NativeFieldInfoPtr__media), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x000158A8 File Offset: 0x00013AA8
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x000158D0 File Offset: 0x00013AD0
		public unsafe bool _automaticStereoPacking
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToBase.NativeFieldInfoPtr__automaticStereoPacking);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToBase.NativeFieldInfoPtr__automaticStereoPacking)) = value;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x000158F4 File Offset: 0x00013AF4
		// (set) Token: 0x06000447 RID: 1095 RVA: 0x0001591C File Offset: 0x00013B1C
		public unsafe StereoPacking _overrideStereoPacking
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToBase.NativeFieldInfoPtr__overrideStereoPacking);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToBase.NativeFieldInfoPtr__overrideStereoPacking)) = value;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x00015940 File Offset: 0x00013B40
		// (set) Token: 0x06000449 RID: 1097 RVA: 0x00015968 File Offset: 0x00013B68
		public unsafe bool _stereoRedGreenTint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToBase.NativeFieldInfoPtr__stereoRedGreenTint);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToBase.NativeFieldInfoPtr__stereoRedGreenTint)) = value;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x0001598C File Offset: 0x00013B8C
		// (set) Token: 0x0600044B RID: 1099 RVA: 0x000159B4 File Offset: 0x00013BB4
		public unsafe bool _isDirty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToBase.NativeFieldInfoPtr__isDirty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ApplyToBase.NativeFieldInfoPtr__isDirty)) = value;
			}
		}

		// Token: 0x04000353 RID: 851
		private static readonly IntPtr NativeFieldInfoPtr__media;

		// Token: 0x04000354 RID: 852
		private static readonly IntPtr NativeFieldInfoPtr__automaticStereoPacking;

		// Token: 0x04000355 RID: 853
		private static readonly IntPtr NativeFieldInfoPtr__overrideStereoPacking;

		// Token: 0x04000356 RID: 854
		private static readonly IntPtr NativeFieldInfoPtr__stereoRedGreenTint;

		// Token: 0x04000357 RID: 855
		private static readonly IntPtr NativeFieldInfoPtr__isDirty;

		// Token: 0x04000358 RID: 856
		private static readonly IntPtr NativeMethodInfoPtr_get_Player_Public_get_MediaPlayer_0;

		// Token: 0x04000359 RID: 857
		private static readonly IntPtr NativeMethodInfoPtr_set_Player_Public_set_Void_MediaPlayer_0;

		// Token: 0x0400035A RID: 858
		private static readonly IntPtr NativeMethodInfoPtr_get_AutomaticStereoPacking_Public_get_Boolean_0;

		// Token: 0x0400035B RID: 859
		private static readonly IntPtr NativeMethodInfoPtr_set_AutomaticStereoPacking_Public_set_Void_Boolean_0;

		// Token: 0x0400035C RID: 860
		private static readonly IntPtr NativeMethodInfoPtr_get_OverrideStereoPacking_Public_get_StereoPacking_0;

		// Token: 0x0400035D RID: 861
		private static readonly IntPtr NativeMethodInfoPtr_set_OverrideStereoPacking_Public_set_Void_StereoPacking_0;

		// Token: 0x0400035E RID: 862
		private static readonly IntPtr NativeMethodInfoPtr_get_StereoRedGreenTint_Public_get_Boolean_0;

		// Token: 0x0400035F RID: 863
		private static readonly IntPtr NativeMethodInfoPtr_set_StereoRedGreenTint_Public_set_Void_Boolean_0;

		// Token: 0x04000360 RID: 864
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04000361 RID: 865
		private static readonly IntPtr NativeMethodInfoPtr_ChangeMediaPlayer_Private_Void_MediaPlayer_Boolean_0;

		// Token: 0x04000362 RID: 866
		private static readonly IntPtr NativeMethodInfoPtr_OnMediaPlayerEvent_Private_Void_MediaPlayer_EventType_ErrorCode_0;

		// Token: 0x04000363 RID: 867
		private static readonly IntPtr NativeMethodInfoPtr_ForceUpdate_Public_Void_0;

		// Token: 0x04000364 RID: 868
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04000365 RID: 869
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_New_Void_0;

		// Token: 0x04000366 RID: 870
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Protected_Virtual_New_Void_0;

		// Token: 0x04000367 RID: 871
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04000368 RID: 872
		private static readonly IntPtr NativeMethodInfoPtr_SaveProperties_Protected_Virtual_New_Void_0;

		// Token: 0x04000369 RID: 873
		private static readonly IntPtr NativeMethodInfoPtr_RestoreProperties_Protected_Virtual_New_Void_0;

		// Token: 0x0400036A RID: 874
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400036B RID: 875
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}

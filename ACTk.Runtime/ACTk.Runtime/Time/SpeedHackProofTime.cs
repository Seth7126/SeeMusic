using System;
using CodeStage.AntiCheat.Common;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine.SceneManagement;

namespace CodeStage.AntiCheat.Time
{
	// Token: 0x02000008 RID: 8
	public class SpeedHackProofTime : KeepAliveBehaviour<SpeedHackProofTime>
	{
		// Token: 0x06000043 RID: 67 RVA: 0x00003294 File Offset: 0x00001494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092364, XrefRangeEnd = 1092366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetComponentName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SpeedHackProofTime.NativeMethodInfoPtr_GetComponentName_Protected_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000032EC File Offset: 0x000014EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092366, XrefRangeEnd = 1092382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackProofTime.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003330 File Offset: 0x00001530
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092382, XrefRangeEnd = 1092388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Init()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackProofTime.NativeMethodInfoPtr_Init_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003364 File Offset: 0x00001564
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092388, XrefRangeEnd = 1092423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Dispose()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackProofTime.NativeMethodInfoPtr_Dispose_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00003398 File Offset: 0x00001598
		public unsafe static float time
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092423, XrefRangeEnd = 1092432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackProofTime.NativeMethodInfoPtr_get_time_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000048 RID: 72 RVA: 0x000033DC File Offset: 0x000015DC
		public unsafe static float unscaledTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092432, XrefRangeEnd = 1092441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackProofTime.NativeMethodInfoPtr_get_unscaledTime_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00003420 File Offset: 0x00001620
		public unsafe static float deltaTime
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1092450, RefRangeEnd = 1092451, XrefRangeStart = 1092441, XrefRangeEnd = 1092450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackProofTime.NativeMethodInfoPtr_get_deltaTime_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00003464 File Offset: 0x00001664
		public unsafe static float unscaledDeltaTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092451, XrefRangeEnd = 1092460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackProofTime.NativeMethodInfoPtr_get_unscaledDeltaTime_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000034A8 File Offset: 0x000016A8
		public unsafe static float realtimeSinceStartup
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092460, XrefRangeEnd = 1092469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackProofTime.NativeMethodInfoPtr_get_realtimeSinceStartup_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600004C RID: 76 RVA: 0x000034EC File Offset: 0x000016EC
		public unsafe static float timeSinceLevelLoad
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092469, XrefRangeEnd = 1092478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackProofTime.NativeMethodInfoPtr_get_timeSinceLevelLoad_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003530 File Offset: 0x00001730
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1092500, RefRangeEnd = 1092507, XrefRangeStart = 1092478, XrefRangeEnd = 1092500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InitInternal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackProofTime.NativeMethodInfoPtr_InitInternal_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003580 File Offset: 0x00001780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092507, XrefRangeEnd = 1092520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateTimeValuesFromUnityTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackProofTime.NativeMethodInfoPtr_UpdateTimeValuesFromUnityTime_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000035C4 File Offset: 0x000017C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092520, XrefRangeEnd = 1092529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateReliableTimeValues()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackProofTime.NativeMethodInfoPtr_UpdateReliableTimeValues_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003608 File Offset: 0x00001808
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092529, XrefRangeEnd = 1092536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSpeedHackDetected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackProofTime.NativeMethodInfoPtr_OnSpeedHackDetected_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000364C File Offset: 0x0000184C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092536, XrefRangeEnd = 1092541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SpeedHackProofTime.NativeMethodInfoPtr_OnSceneLoaded_Protected_Virtual_Void_Scene_LoadSceneMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000036C0 File Offset: 0x000018C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092541, XrefRangeEnd = 1092544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SpeedHackProofTime()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackProofTime.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000370C File Offset: 0x0000190C
		// Note: this type is marked as 'beforefieldinit'.
		static SpeedHackProofTime()
		{
			Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Time", "SpeedHackProofTime");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr);
			SpeedHackProofTime.NativeFieldInfoPtr_inited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, "inited");
			SpeedHackProofTime.NativeFieldInfoPtr_speedHackDetected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, "speedHackDetected");
			SpeedHackProofTime.NativeFieldInfoPtr_reliableTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, "reliableTime");
			SpeedHackProofTime.NativeFieldInfoPtr_reliableDeltaTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, "reliableDeltaTime");
			SpeedHackProofTime.NativeFieldInfoPtr_reliableUnscaledTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, "reliableUnscaledTime");
			SpeedHackProofTime.NativeFieldInfoPtr_reliableUnscaledDeltaTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, "reliableUnscaledDeltaTime");
			SpeedHackProofTime.NativeFieldInfoPtr_reliableRealtimeSinceStartup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, "reliableRealtimeSinceStartup");
			SpeedHackProofTime.NativeFieldInfoPtr_reliableTimeSinceLevelLoad = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, "reliableTimeSinceLevelLoad");
			SpeedHackProofTime.NativeFieldInfoPtr_warningShot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, "warningShot");
			SpeedHackProofTime.NativeFieldInfoPtr_currentReliableTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, "currentReliableTicks");
			SpeedHackProofTime.NativeFieldInfoPtr_lastFrameReliableTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, "lastFrameReliableTicks");
			SpeedHackProofTime.NativeFieldInfoPtr_reliableTicksDelta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, "reliableTicksDelta");
			SpeedHackProofTime.NativeMethodInfoPtr_GetComponentName_Protected_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, 100663335);
			SpeedHackProofTime.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, 100663336);
			SpeedHackProofTime.NativeMethodInfoPtr_Init_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, 100663337);
			SpeedHackProofTime.NativeMethodInfoPtr_Dispose_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, 100663338);
			SpeedHackProofTime.NativeMethodInfoPtr_get_time_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, 100663339);
			SpeedHackProofTime.NativeMethodInfoPtr_get_unscaledTime_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, 100663340);
			SpeedHackProofTime.NativeMethodInfoPtr_get_deltaTime_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, 100663341);
			SpeedHackProofTime.NativeMethodInfoPtr_get_unscaledDeltaTime_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, 100663342);
			SpeedHackProofTime.NativeMethodInfoPtr_get_realtimeSinceStartup_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, 100663343);
			SpeedHackProofTime.NativeMethodInfoPtr_get_timeSinceLevelLoad_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, 100663344);
			SpeedHackProofTime.NativeMethodInfoPtr_InitInternal_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, 100663345);
			SpeedHackProofTime.NativeMethodInfoPtr_UpdateTimeValuesFromUnityTime_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, 100663346);
			SpeedHackProofTime.NativeMethodInfoPtr_UpdateReliableTimeValues_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, 100663347);
			SpeedHackProofTime.NativeMethodInfoPtr_OnSpeedHackDetected_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, 100663348);
			SpeedHackProofTime.NativeMethodInfoPtr_OnSceneLoaded_Protected_Virtual_Void_Scene_LoadSceneMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, 100663349);
			SpeedHackProofTime.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackProofTime>.NativeClassPtr, 100663350);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000396C File Offset: 0x00001B6C
		public SpeedHackProofTime(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00003978 File Offset: 0x00001B78
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00003996 File Offset: 0x00001B96
		public unsafe static bool inited
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(SpeedHackProofTime.NativeFieldInfoPtr_inited, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SpeedHackProofTime.NativeFieldInfoPtr_inited, (void*)(&value));
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000057 RID: 87 RVA: 0x000039A8 File Offset: 0x00001BA8
		// (set) Token: 0x06000058 RID: 88 RVA: 0x000039C6 File Offset: 0x00001BC6
		public unsafe static bool speedHackDetected
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(SpeedHackProofTime.NativeFieldInfoPtr_speedHackDetected, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SpeedHackProofTime.NativeFieldInfoPtr_speedHackDetected, (void*)(&value));
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000059 RID: 89 RVA: 0x000039D8 File Offset: 0x00001BD8
		// (set) Token: 0x0600005A RID: 90 RVA: 0x000039F6 File Offset: 0x00001BF6
		public unsafe static float reliableTime
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(SpeedHackProofTime.NativeFieldInfoPtr_reliableTime, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SpeedHackProofTime.NativeFieldInfoPtr_reliableTime, (void*)(&value));
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00003A08 File Offset: 0x00001C08
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00003A26 File Offset: 0x00001C26
		public unsafe static float reliableDeltaTime
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(SpeedHackProofTime.NativeFieldInfoPtr_reliableDeltaTime, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SpeedHackProofTime.NativeFieldInfoPtr_reliableDeltaTime, (void*)(&value));
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00003A38 File Offset: 0x00001C38
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00003A56 File Offset: 0x00001C56
		public unsafe static float reliableUnscaledTime
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(SpeedHackProofTime.NativeFieldInfoPtr_reliableUnscaledTime, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SpeedHackProofTime.NativeFieldInfoPtr_reliableUnscaledTime, (void*)(&value));
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00003A68 File Offset: 0x00001C68
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00003A86 File Offset: 0x00001C86
		public unsafe static float reliableUnscaledDeltaTime
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(SpeedHackProofTime.NativeFieldInfoPtr_reliableUnscaledDeltaTime, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SpeedHackProofTime.NativeFieldInfoPtr_reliableUnscaledDeltaTime, (void*)(&value));
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00003A98 File Offset: 0x00001C98
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00003AB6 File Offset: 0x00001CB6
		public unsafe static float reliableRealtimeSinceStartup
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(SpeedHackProofTime.NativeFieldInfoPtr_reliableRealtimeSinceStartup, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SpeedHackProofTime.NativeFieldInfoPtr_reliableRealtimeSinceStartup, (void*)(&value));
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00003AC8 File Offset: 0x00001CC8
		// (set) Token: 0x06000064 RID: 100 RVA: 0x00003AE6 File Offset: 0x00001CE6
		public unsafe static float reliableTimeSinceLevelLoad
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(SpeedHackProofTime.NativeFieldInfoPtr_reliableTimeSinceLevelLoad, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SpeedHackProofTime.NativeFieldInfoPtr_reliableTimeSinceLevelLoad, (void*)(&value));
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00003AF8 File Offset: 0x00001CF8
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00003B16 File Offset: 0x00001D16
		public unsafe static bool warningShot
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(SpeedHackProofTime.NativeFieldInfoPtr_warningShot, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SpeedHackProofTime.NativeFieldInfoPtr_warningShot, (void*)(&value));
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00003B28 File Offset: 0x00001D28
		// (set) Token: 0x06000068 RID: 104 RVA: 0x00003B50 File Offset: 0x00001D50
		public unsafe long currentReliableTicks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackProofTime.NativeFieldInfoPtr_currentReliableTicks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackProofTime.NativeFieldInfoPtr_currentReliableTicks)) = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00003B74 File Offset: 0x00001D74
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00003B9C File Offset: 0x00001D9C
		public unsafe long lastFrameReliableTicks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackProofTime.NativeFieldInfoPtr_lastFrameReliableTicks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackProofTime.NativeFieldInfoPtr_lastFrameReliableTicks)) = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00003BC0 File Offset: 0x00001DC0
		// (set) Token: 0x0600006C RID: 108 RVA: 0x00003BE8 File Offset: 0x00001DE8
		public unsafe long reliableTicksDelta
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackProofTime.NativeFieldInfoPtr_reliableTicksDelta);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackProofTime.NativeFieldInfoPtr_reliableTicksDelta)) = value;
			}
		}

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeFieldInfoPtr_inited;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeFieldInfoPtr_speedHackDetected;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeFieldInfoPtr_reliableTime;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeFieldInfoPtr_reliableDeltaTime;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeFieldInfoPtr_reliableUnscaledTime;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeFieldInfoPtr_reliableUnscaledDeltaTime;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeFieldInfoPtr_reliableRealtimeSinceStartup;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeFieldInfoPtr_reliableTimeSinceLevelLoad;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeFieldInfoPtr_warningShot;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeFieldInfoPtr_currentReliableTicks;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeFieldInfoPtr_lastFrameReliableTicks;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeFieldInfoPtr_reliableTicksDelta;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeMethodInfoPtr_GetComponentName_Protected_Virtual_String_0;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Static_Void_0;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Static_Void_0;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeMethodInfoPtr_get_time_Public_Static_get_Single_0;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeMethodInfoPtr_get_unscaledTime_Public_Static_get_Single_0;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeMethodInfoPtr_get_deltaTime_Public_Static_get_Single_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeMethodInfoPtr_get_unscaledDeltaTime_Public_Static_get_Single_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeMethodInfoPtr_get_realtimeSinceStartup_Public_Static_get_Single_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_get_timeSinceLevelLoad_Public_Static_get_Single_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_InitInternal_Private_Boolean_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTimeValuesFromUnityTime_Private_Void_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_UpdateReliableTimeValues_Private_Void_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_OnSpeedHackDetected_Private_Void_0;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeMethodInfoPtr_OnSceneLoaded_Protected_Virtual_Void_Scene_LoadSceneMode_0;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}

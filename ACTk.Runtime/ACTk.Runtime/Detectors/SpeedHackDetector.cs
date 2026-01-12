using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace CodeStage.AntiCheat.Detectors
{
	// Token: 0x0200003A RID: 58
	public class SpeedHackDetector : ACTkDetectorBase<SpeedHackDetector>
	{
		// Token: 0x060004DC RID: 1244 RVA: 0x0001D5F8 File Offset: 0x0001B7F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098845, XrefRangeEnd = 1098848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SpeedHackDetector AddToSceneOrGetExisting()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackDetector.NativeMethodInfoPtr_AddToSceneOrGetExisting_Public_Static_SpeedHackDetector_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SpeedHackDetector>(intPtr3) : null;
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x0001D640 File Offset: 0x0001B840
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098848, XrefRangeEnd = 1098862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SpeedHackDetector StartDetection()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackDetector.NativeMethodInfoPtr_StartDetection_Public_Static_SpeedHackDetector_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SpeedHackDetector>(intPtr3) : null;
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0001D688 File Offset: 0x0001B888
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098862, XrefRangeEnd = 1098875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SpeedHackDetector StartDetection(Action callback)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackDetector.NativeMethodInfoPtr_StartDetection_Public_Static_SpeedHackDetector_Action_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SpeedHackDetector>(intPtr3) : null;
			}
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x0001D6E8 File Offset: 0x0001B8E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098875, XrefRangeEnd = 1098885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SpeedHackDetector StartDetection(Action callback, float interval)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref interval;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackDetector.NativeMethodInfoPtr_StartDetection_Public_Static_SpeedHackDetector_Action_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SpeedHackDetector>(intPtr3) : null;
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x0001D75C File Offset: 0x0001B95C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098885, XrefRangeEnd = 1098892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SpeedHackDetector StartDetection(Action callback, float interval, byte maxFalsePositives)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref interval;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxFalsePositives;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackDetector.NativeMethodInfoPtr_StartDetection_Public_Static_SpeedHackDetector_Action_Single_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SpeedHackDetector>(intPtr3) : null;
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x0001D7E0 File Offset: 0x0001B9E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098892, XrefRangeEnd = 1098896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SpeedHackDetector StartDetection(Action callback, float interval, byte maxFalsePositives, int coolDown)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref interval;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxFalsePositives;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref coolDown;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackDetector.NativeMethodInfoPtr_StartDetection_Public_Static_SpeedHackDetector_Action_Single_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SpeedHackDetector>(intPtr3) : null;
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x0001D878 File Offset: 0x0001BA78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098896, XrefRangeEnd = 1098907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void StopDetection()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackDetector.NativeMethodInfoPtr_StopDetection_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0001D8AC File Offset: 0x0001BAAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098907, XrefRangeEnd = 1098918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Dispose()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackDetector.NativeMethodInfoPtr_Dispose_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0001D8E0 File Offset: 0x0001BAE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098918, XrefRangeEnd = 1098921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SpeedHackDetector()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackDetector.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0001D92C File Offset: 0x0001BB2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098921, XrefRangeEnd = 1098924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnApplicationPause(bool pause)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pause;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackDetector.NativeMethodInfoPtr_OnApplicationPause_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0001D980 File Offset: 0x0001BB80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098924, XrefRangeEnd = 1098935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackDetector.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x0001D9C4 File Offset: 0x0001BBC4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1098967, RefRangeEnd = 1098972, XrefRangeStart = 1098935, XrefRangeEnd = 1098967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SpeedHackDetector StartDetectionInternal(Action callback, float checkInterval, byte falsePositives, int shotsTillCooldown)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkInterval;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref falsePositives;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shotsTillCooldown;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackDetector.NativeMethodInfoPtr_StartDetectionInternal_Private_SpeedHackDetector_Action_Single_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SpeedHackDetector>(intPtr3) : null;
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0001DA6C File Offset: 0x0001BC6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098972, XrefRangeEnd = 1098973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void StartDetectionAutomatically()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SpeedHackDetector.NativeMethodInfoPtr_StartDetectionAutomatically_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0001DABC File Offset: 0x0001BCBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098973, XrefRangeEnd = 1098975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetComponentName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SpeedHackDetector.NativeMethodInfoPtr_GetComponentName_Protected_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0001DB14 File Offset: 0x0001BD14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098975, XrefRangeEnd = 1098978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetLastTicks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpeedHackDetector.NativeMethodInfoPtr_ResetLastTicks_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0001DB58 File Offset: 0x0001BD58
		// Note: this type is marked as 'beforefieldinit'.
		static SpeedHackDetector()
		{
			Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Detectors", "SpeedHackDetector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr);
			SpeedHackDetector.NativeFieldInfoPtr_ComponentName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, "ComponentName");
			SpeedHackDetector.NativeFieldInfoPtr_FinalLogPrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, "FinalLogPrefix");
			SpeedHackDetector.NativeFieldInfoPtr_interval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, "interval");
			SpeedHackDetector.NativeFieldInfoPtr_threshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, "threshold");
			SpeedHackDetector.NativeFieldInfoPtr_maxFalsePositives = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, "maxFalsePositives");
			SpeedHackDetector.NativeFieldInfoPtr_coolDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, "coolDown");
			SpeedHackDetector.NativeFieldInfoPtr_currentFalsePositives = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, "currentFalsePositives");
			SpeedHackDetector.NativeFieldInfoPtr_currentCooldownShots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, "currentCooldownShots");
			SpeedHackDetector.NativeFieldInfoPtr_previousReliableTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, "previousReliableTicks");
			SpeedHackDetector.NativeFieldInfoPtr_previousVulnerableEnvironmentTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, "previousVulnerableEnvironmentTicks");
			SpeedHackDetector.NativeFieldInfoPtr_previousVulnerableRealtimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, "previousVulnerableRealtimeTicks");
			SpeedHackDetector.NativeMethodInfoPtr_AddToSceneOrGetExisting_Public_Static_SpeedHackDetector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, 100664227);
			SpeedHackDetector.NativeMethodInfoPtr_StartDetection_Public_Static_SpeedHackDetector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, 100664228);
			SpeedHackDetector.NativeMethodInfoPtr_StartDetection_Public_Static_SpeedHackDetector_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, 100664229);
			SpeedHackDetector.NativeMethodInfoPtr_StartDetection_Public_Static_SpeedHackDetector_Action_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, 100664230);
			SpeedHackDetector.NativeMethodInfoPtr_StartDetection_Public_Static_SpeedHackDetector_Action_Single_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, 100664231);
			SpeedHackDetector.NativeMethodInfoPtr_StartDetection_Public_Static_SpeedHackDetector_Action_Single_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, 100664232);
			SpeedHackDetector.NativeMethodInfoPtr_StopDetection_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, 100664233);
			SpeedHackDetector.NativeMethodInfoPtr_Dispose_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, 100664234);
			SpeedHackDetector.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, 100664235);
			SpeedHackDetector.NativeMethodInfoPtr_OnApplicationPause_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, 100664236);
			SpeedHackDetector.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, 100664237);
			SpeedHackDetector.NativeMethodInfoPtr_StartDetectionInternal_Private_SpeedHackDetector_Action_Single_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, 100664238);
			SpeedHackDetector.NativeMethodInfoPtr_StartDetectionAutomatically_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, 100664239);
			SpeedHackDetector.NativeMethodInfoPtr_GetComponentName_Protected_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, 100664240);
			SpeedHackDetector.NativeMethodInfoPtr_ResetLastTicks_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeedHackDetector>.NativeClassPtr, 100664241);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0001DD90 File Offset: 0x0001BF90
		public SpeedHackDetector(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x0001DD9C File Offset: 0x0001BF9C
		// (set) Token: 0x060004EE RID: 1262 RVA: 0x0001DDBC File Offset: 0x0001BFBC
		public unsafe static string ComponentName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SpeedHackDetector.NativeFieldInfoPtr_ComponentName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SpeedHackDetector.NativeFieldInfoPtr_ComponentName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x0001DDD4 File Offset: 0x0001BFD4
		// (set) Token: 0x060004F0 RID: 1264 RVA: 0x0001DDF4 File Offset: 0x0001BFF4
		public unsafe static string FinalLogPrefix
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SpeedHackDetector.NativeFieldInfoPtr_FinalLogPrefix, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SpeedHackDetector.NativeFieldInfoPtr_FinalLogPrefix, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x0001DE0C File Offset: 0x0001C00C
		// (set) Token: 0x060004F2 RID: 1266 RVA: 0x0001DE34 File Offset: 0x0001C034
		public unsafe float interval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackDetector.NativeFieldInfoPtr_interval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackDetector.NativeFieldInfoPtr_interval)) = value;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x0001DE58 File Offset: 0x0001C058
		// (set) Token: 0x060004F4 RID: 1268 RVA: 0x0001DE80 File Offset: 0x0001C080
		public unsafe float threshold
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackDetector.NativeFieldInfoPtr_threshold);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackDetector.NativeFieldInfoPtr_threshold)) = value;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x0001DEA4 File Offset: 0x0001C0A4
		// (set) Token: 0x060004F6 RID: 1270 RVA: 0x0001DECC File Offset: 0x0001C0CC
		public unsafe byte maxFalsePositives
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackDetector.NativeFieldInfoPtr_maxFalsePositives);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackDetector.NativeFieldInfoPtr_maxFalsePositives)) = value;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x0001DEF0 File Offset: 0x0001C0F0
		// (set) Token: 0x060004F8 RID: 1272 RVA: 0x0001DF18 File Offset: 0x0001C118
		public unsafe int coolDown
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackDetector.NativeFieldInfoPtr_coolDown);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackDetector.NativeFieldInfoPtr_coolDown)) = value;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x0001DF3C File Offset: 0x0001C13C
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x0001DF64 File Offset: 0x0001C164
		public unsafe byte currentFalsePositives
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackDetector.NativeFieldInfoPtr_currentFalsePositives);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackDetector.NativeFieldInfoPtr_currentFalsePositives)) = value;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x0001DF88 File Offset: 0x0001C188
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x0001DFB0 File Offset: 0x0001C1B0
		public unsafe int currentCooldownShots
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackDetector.NativeFieldInfoPtr_currentCooldownShots);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackDetector.NativeFieldInfoPtr_currentCooldownShots)) = value;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x0001DFD4 File Offset: 0x0001C1D4
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x0001DFFC File Offset: 0x0001C1FC
		public unsafe long previousReliableTicks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackDetector.NativeFieldInfoPtr_previousReliableTicks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackDetector.NativeFieldInfoPtr_previousReliableTicks)) = value;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x0001E020 File Offset: 0x0001C220
		// (set) Token: 0x06000500 RID: 1280 RVA: 0x0001E048 File Offset: 0x0001C248
		public unsafe long previousVulnerableEnvironmentTicks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackDetector.NativeFieldInfoPtr_previousVulnerableEnvironmentTicks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackDetector.NativeFieldInfoPtr_previousVulnerableEnvironmentTicks)) = value;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x0001E06C File Offset: 0x0001C26C
		// (set) Token: 0x06000502 RID: 1282 RVA: 0x0001E094 File Offset: 0x0001C294
		public unsafe long previousVulnerableRealtimeTicks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackDetector.NativeFieldInfoPtr_previousVulnerableRealtimeTicks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpeedHackDetector.NativeFieldInfoPtr_previousVulnerableRealtimeTicks)) = value;
			}
		}

		// Token: 0x04000502 RID: 1282
		private static readonly IntPtr NativeFieldInfoPtr_ComponentName;

		// Token: 0x04000503 RID: 1283
		private static readonly IntPtr NativeFieldInfoPtr_FinalLogPrefix;

		// Token: 0x04000504 RID: 1284
		private static readonly IntPtr NativeFieldInfoPtr_interval;

		// Token: 0x04000505 RID: 1285
		private static readonly IntPtr NativeFieldInfoPtr_threshold;

		// Token: 0x04000506 RID: 1286
		private static readonly IntPtr NativeFieldInfoPtr_maxFalsePositives;

		// Token: 0x04000507 RID: 1287
		private static readonly IntPtr NativeFieldInfoPtr_coolDown;

		// Token: 0x04000508 RID: 1288
		private static readonly IntPtr NativeFieldInfoPtr_currentFalsePositives;

		// Token: 0x04000509 RID: 1289
		private static readonly IntPtr NativeFieldInfoPtr_currentCooldownShots;

		// Token: 0x0400050A RID: 1290
		private static readonly IntPtr NativeFieldInfoPtr_previousReliableTicks;

		// Token: 0x0400050B RID: 1291
		private static readonly IntPtr NativeFieldInfoPtr_previousVulnerableEnvironmentTicks;

		// Token: 0x0400050C RID: 1292
		private static readonly IntPtr NativeFieldInfoPtr_previousVulnerableRealtimeTicks;

		// Token: 0x0400050D RID: 1293
		private static readonly IntPtr NativeMethodInfoPtr_AddToSceneOrGetExisting_Public_Static_SpeedHackDetector_0;

		// Token: 0x0400050E RID: 1294
		private static readonly IntPtr NativeMethodInfoPtr_StartDetection_Public_Static_SpeedHackDetector_0;

		// Token: 0x0400050F RID: 1295
		private static readonly IntPtr NativeMethodInfoPtr_StartDetection_Public_Static_SpeedHackDetector_Action_0;

		// Token: 0x04000510 RID: 1296
		private static readonly IntPtr NativeMethodInfoPtr_StartDetection_Public_Static_SpeedHackDetector_Action_Single_0;

		// Token: 0x04000511 RID: 1297
		private static readonly IntPtr NativeMethodInfoPtr_StartDetection_Public_Static_SpeedHackDetector_Action_Single_Byte_0;

		// Token: 0x04000512 RID: 1298
		private static readonly IntPtr NativeMethodInfoPtr_StartDetection_Public_Static_SpeedHackDetector_Action_Single_Byte_Int32_0;

		// Token: 0x04000513 RID: 1299
		private static readonly IntPtr NativeMethodInfoPtr_StopDetection_Public_Static_Void_0;

		// Token: 0x04000514 RID: 1300
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Static_Void_0;

		// Token: 0x04000515 RID: 1301
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000516 RID: 1302
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationPause_Private_Void_Boolean_0;

		// Token: 0x04000517 RID: 1303
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04000518 RID: 1304
		private static readonly IntPtr NativeMethodInfoPtr_StartDetectionInternal_Private_SpeedHackDetector_Action_Single_Byte_Int32_0;

		// Token: 0x04000519 RID: 1305
		private static readonly IntPtr NativeMethodInfoPtr_StartDetectionAutomatically_Protected_Virtual_Void_0;

		// Token: 0x0400051A RID: 1306
		private static readonly IntPtr NativeMethodInfoPtr_GetComponentName_Protected_Virtual_String_0;

		// Token: 0x0400051B RID: 1307
		private static readonly IntPtr NativeMethodInfoPtr_ResetLastTicks_Private_Void_0;
	}
}

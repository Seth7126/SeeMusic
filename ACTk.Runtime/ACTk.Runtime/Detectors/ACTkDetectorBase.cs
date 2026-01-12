using System;
using CodeStage.AntiCheat.Common;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Events;

namespace CodeStage.AntiCheat.Detectors
{
	// Token: 0x02000036 RID: 54
	public class ACTkDetectorBase<T> : KeepAliveBehaviour<T> where T : ACTkDetectorBase<T>
	{
		// Token: 0x06000485 RID: 1157 RVA: 0x0001BE88 File Offset: 0x0001A088
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1098562, RefRangeEnd = 1098566, XrefRangeStart = 1098558, XrefRangeEnd = 1098562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_CheatDetected(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ACTkDetectorBase<T>.NativeMethodInfoPtr_add_CheatDetected_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0001BEE4 File Offset: 0x0001A0E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1098570, RefRangeEnd = 1098571, XrefRangeStart = 1098566, XrefRangeEnd = 1098570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_CheatDetected(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ACTkDetectorBase<T>.NativeMethodInfoPtr_remove_CheatDetected_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x0001BF40 File Offset: 0x0001A140
		// (set) Token: 0x06000488 RID: 1160 RVA: 0x0001BF90 File Offset: 0x0001A190
		public unsafe bool IsCheatDetected
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ACTkDetectorBase<T>.NativeMethodInfoPtr_get_IsCheatDetected_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ACTkDetectorBase<T>.NativeMethodInfoPtr_set_IsCheatDetected_Protected_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x0001BFE4 File Offset: 0x0001A1E4
		public unsafe bool IsStarted
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ACTkDetectorBase<T>.NativeMethodInfoPtr_get_IsStarted_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x0001C034 File Offset: 0x0001A234
		public unsafe bool IsRunning
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ACTkDetectorBase<T>.NativeMethodInfoPtr_get_IsRunning_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0001C084 File Offset: 0x0001A284
		[CallerCount(0)]
		public unsafe override void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ACTkDetectorBase<T>.NativeMethodInfoPtr_Start_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0001C0D4 File Offset: 0x0001A2D4
		[CallerCount(0)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ACTkDetectorBase<T>.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0001C118 File Offset: 0x0001A318
		[CallerCount(0)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ACTkDetectorBase<T>.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0001C15C File Offset: 0x0001A35C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098571, XrefRangeEnd = 1098572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnApplicationQuit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ACTkDetectorBase<T>.NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0001C1A0 File Offset: 0x0001A3A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1098572, RefRangeEnd = 1098573, XrefRangeStart = 1098572, XrefRangeEnd = 1098572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ACTkDetectorBase<T>.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0001C1F0 File Offset: 0x0001A3F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098573, XrefRangeEnd = 1098575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnCheatingDetected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ACTkDetectorBase<T>.NativeMethodInfoPtr_OnCheatingDetected_Internal_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0001C240 File Offset: 0x0001A440
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1098575, RefRangeEnd = 1098576, XrefRangeStart = 1098575, XrefRangeEnd = 1098575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool DetectorHasCallbacks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ACTkDetectorBase<T>.NativeMethodInfoPtr_DetectorHasCallbacks_Protected_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0001C29C File Offset: 0x0001A49C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1098577, RefRangeEnd = 1098579, XrefRangeStart = 1098576, XrefRangeEnd = 1098577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void StopDetectionInternal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ACTkDetectorBase<T>.NativeMethodInfoPtr_StopDetectionInternal_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0001C2EC File Offset: 0x0001A4EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1098579, RefRangeEnd = 1098581, XrefRangeStart = 1098579, XrefRangeEnd = 1098579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void PauseDetector()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ACTkDetectorBase<T>.NativeMethodInfoPtr_PauseDetector_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0001C33C File Offset: 0x0001A53C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1098581, RefRangeEnd = 1098582, XrefRangeStart = 1098581, XrefRangeEnd = 1098581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool ResumeDetector()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ACTkDetectorBase<T>.NativeMethodInfoPtr_ResumeDetector_Protected_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0001C398 File Offset: 0x0001A598
		[CallerCount(0)]
		public unsafe virtual void StartDetectionAutomatically()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ACTkDetectorBase<T>.NativeMethodInfoPtr_StartDetectionAutomatically_Protected_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x0001C3E8 File Offset: 0x0001A5E8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1098582, RefRangeEnd = 1098587, XrefRangeStart = 1098582, XrefRangeEnd = 1098582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ACTkDetectorBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ACTkDetectorBase<T>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0001C434 File Offset: 0x0001A634
		// Note: this type is marked as 'beforefieldinit'.
		static ACTkDetectorBase()
		{
			Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Detectors", "ACTkDetectorBase`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr);
			ACTkDetectorBase<T>.NativeFieldInfoPtr_MenuPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, "MenuPath");
			ACTkDetectorBase<T>.NativeFieldInfoPtr_autoStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, "autoStart");
			ACTkDetectorBase<T>.NativeFieldInfoPtr_autoDispose = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, "autoDispose");
			ACTkDetectorBase<T>.NativeFieldInfoPtr_CheatDetected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, "CheatDetected");
			ACTkDetectorBase<T>.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, "<IsCheatDetected>k__BackingField");
			ACTkDetectorBase<T>.NativeFieldInfoPtr_detectionEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, "detectionEvent");
			ACTkDetectorBase<T>.NativeFieldInfoPtr_detectionEventHasListener = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, "detectionEventHasListener");
			ACTkDetectorBase<T>.NativeFieldInfoPtr_started = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, "started");
			ACTkDetectorBase<T>.NativeFieldInfoPtr_isRunning = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, "isRunning");
			ACTkDetectorBase<T>.NativeMethodInfoPtr_add_CheatDetected_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, 100664187);
			ACTkDetectorBase<T>.NativeMethodInfoPtr_remove_CheatDetected_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, 100664188);
			ACTkDetectorBase<T>.NativeMethodInfoPtr_get_IsCheatDetected_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, 100664189);
			ACTkDetectorBase<T>.NativeMethodInfoPtr_set_IsCheatDetected_Protected_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, 100664190);
			ACTkDetectorBase<T>.NativeMethodInfoPtr_get_IsStarted_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, 100664191);
			ACTkDetectorBase<T>.NativeMethodInfoPtr_get_IsRunning_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, 100664192);
			ACTkDetectorBase<T>.NativeMethodInfoPtr_Start_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, 100664193);
			ACTkDetectorBase<T>.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, 100664194);
			ACTkDetectorBase<T>.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, 100664195);
			ACTkDetectorBase<T>.NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, 100664196);
			ACTkDetectorBase<T>.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, 100664197);
			ACTkDetectorBase<T>.NativeMethodInfoPtr_OnCheatingDetected_Internal_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, 100664198);
			ACTkDetectorBase<T>.NativeMethodInfoPtr_DetectorHasCallbacks_Protected_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, 100664199);
			ACTkDetectorBase<T>.NativeMethodInfoPtr_StopDetectionInternal_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, 100664200);
			ACTkDetectorBase<T>.NativeMethodInfoPtr_PauseDetector_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, 100664201);
			ACTkDetectorBase<T>.NativeMethodInfoPtr_ResumeDetector_Protected_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, 100664202);
			ACTkDetectorBase<T>.NativeMethodInfoPtr_StartDetectionAutomatically_Protected_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, 100664203);
			ACTkDetectorBase<T>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ACTkDetectorBase<T>>.NativeClassPtr, 100664204);
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0001C6BB File Offset: 0x0001A8BB
		public ACTkDetectorBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x0001C6C4 File Offset: 0x0001A8C4
		// (set) Token: 0x0600049A RID: 1178 RVA: 0x0001C6E4 File Offset: 0x0001A8E4
		public unsafe static string MenuPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ACTkDetectorBase<T>.NativeFieldInfoPtr_MenuPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ACTkDetectorBase<T>.NativeFieldInfoPtr_MenuPath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x0001C6FC File Offset: 0x0001A8FC
		// (set) Token: 0x0600049C RID: 1180 RVA: 0x0001C724 File Offset: 0x0001A924
		public unsafe bool autoStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ACTkDetectorBase<T>.NativeFieldInfoPtr_autoStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ACTkDetectorBase<T>.NativeFieldInfoPtr_autoStart)) = value;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600049D RID: 1181 RVA: 0x0001C748 File Offset: 0x0001A948
		// (set) Token: 0x0600049E RID: 1182 RVA: 0x0001C770 File Offset: 0x0001A970
		public unsafe bool autoDispose
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ACTkDetectorBase<T>.NativeFieldInfoPtr_autoDispose);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ACTkDetectorBase<T>.NativeFieldInfoPtr_autoDispose)) = value;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x0001C794 File Offset: 0x0001A994
		// (set) Token: 0x060004A0 RID: 1184 RVA: 0x0001C7C8 File Offset: 0x0001A9C8
		public unsafe Action CheatDetected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ACTkDetectorBase<T>.NativeFieldInfoPtr_CheatDetected);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ACTkDetectorBase<T>.NativeFieldInfoPtr_CheatDetected), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x0001C7F0 File Offset: 0x0001A9F0
		// (set) Token: 0x060004A2 RID: 1186 RVA: 0x0001C818 File Offset: 0x0001AA18
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ACTkDetectorBase<T>.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ACTkDetectorBase<T>.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x0001C83C File Offset: 0x0001AA3C
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x0001C870 File Offset: 0x0001AA70
		public unsafe UnityEvent detectionEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ACTkDetectorBase<T>.NativeFieldInfoPtr_detectionEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ACTkDetectorBase<T>.NativeFieldInfoPtr_detectionEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x0001C898 File Offset: 0x0001AA98
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x0001C8C0 File Offset: 0x0001AAC0
		public unsafe bool detectionEventHasListener
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ACTkDetectorBase<T>.NativeFieldInfoPtr_detectionEventHasListener);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ACTkDetectorBase<T>.NativeFieldInfoPtr_detectionEventHasListener)) = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x0001C8E4 File Offset: 0x0001AAE4
		// (set) Token: 0x060004A8 RID: 1192 RVA: 0x0001C90C File Offset: 0x0001AB0C
		public unsafe bool started
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ACTkDetectorBase<T>.NativeFieldInfoPtr_started);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ACTkDetectorBase<T>.NativeFieldInfoPtr_started)) = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x0001C930 File Offset: 0x0001AB30
		// (set) Token: 0x060004AA RID: 1194 RVA: 0x0001C958 File Offset: 0x0001AB58
		public unsafe bool isRunning
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ACTkDetectorBase<T>.NativeFieldInfoPtr_isRunning);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ACTkDetectorBase<T>.NativeFieldInfoPtr_isRunning)) = value;
			}
		}

		// Token: 0x040004C8 RID: 1224
		private static readonly IntPtr NativeFieldInfoPtr_MenuPath;

		// Token: 0x040004C9 RID: 1225
		private static readonly IntPtr NativeFieldInfoPtr_autoStart;

		// Token: 0x040004CA RID: 1226
		private static readonly IntPtr NativeFieldInfoPtr_autoDispose;

		// Token: 0x040004CB RID: 1227
		private static readonly IntPtr NativeFieldInfoPtr_CheatDetected;

		// Token: 0x040004CC RID: 1228
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040004CD RID: 1229
		private static readonly IntPtr NativeFieldInfoPtr_detectionEvent;

		// Token: 0x040004CE RID: 1230
		private static readonly IntPtr NativeFieldInfoPtr_detectionEventHasListener;

		// Token: 0x040004CF RID: 1231
		private static readonly IntPtr NativeFieldInfoPtr_started;

		// Token: 0x040004D0 RID: 1232
		private static readonly IntPtr NativeFieldInfoPtr_isRunning;

		// Token: 0x040004D1 RID: 1233
		private static readonly IntPtr NativeMethodInfoPtr_add_CheatDetected_Public_add_Void_Action_0;

		// Token: 0x040004D2 RID: 1234
		private static readonly IntPtr NativeMethodInfoPtr_remove_CheatDetected_Public_rem_Void_Action_0;

		// Token: 0x040004D3 RID: 1235
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCheatDetected_Public_get_Boolean_0;

		// Token: 0x040004D4 RID: 1236
		private static readonly IntPtr NativeMethodInfoPtr_set_IsCheatDetected_Protected_set_Void_Boolean_0;

		// Token: 0x040004D5 RID: 1237
		private static readonly IntPtr NativeMethodInfoPtr_get_IsStarted_Public_get_Boolean_0;

		// Token: 0x040004D6 RID: 1238
		private static readonly IntPtr NativeMethodInfoPtr_get_IsRunning_Public_get_Boolean_0;

		// Token: 0x040004D7 RID: 1239
		private static readonly IntPtr NativeMethodInfoPtr_Start_Protected_Virtual_Void_0;

		// Token: 0x040004D8 RID: 1240
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x040004D9 RID: 1241
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x040004DA RID: 1242
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0;

		// Token: 0x040004DB RID: 1243
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0;

		// Token: 0x040004DC RID: 1244
		private static readonly IntPtr NativeMethodInfoPtr_OnCheatingDetected_Internal_Virtual_New_Void_0;

		// Token: 0x040004DD RID: 1245
		private static readonly IntPtr NativeMethodInfoPtr_DetectorHasCallbacks_Protected_Virtual_New_Boolean_0;

		// Token: 0x040004DE RID: 1246
		private static readonly IntPtr NativeMethodInfoPtr_StopDetectionInternal_Protected_Virtual_New_Void_0;

		// Token: 0x040004DF RID: 1247
		private static readonly IntPtr NativeMethodInfoPtr_PauseDetector_Protected_Virtual_New_Void_0;

		// Token: 0x040004E0 RID: 1248
		private static readonly IntPtr NativeMethodInfoPtr_ResumeDetector_Protected_Virtual_New_Boolean_0;

		// Token: 0x040004E1 RID: 1249
		private static readonly IntPtr NativeMethodInfoPtr_StartDetectionAutomatically_Protected_Abstract_Virtual_New_Void_0;

		// Token: 0x040004E2 RID: 1250
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}

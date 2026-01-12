using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine;

namespace CodeStage.AntiCheat.Detectors
{
	// Token: 0x02000049 RID: 73
	public class WallHackDetector : ACTkDetectorBase<WallHackDetector>
	{
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x000227B4 File Offset: 0x000209B4
		// (set) Token: 0x0600060A RID: 1546 RVA: 0x00022804 File Offset: 0x00020A04
		public unsafe bool CheckRigidbody
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_get_CheckRigidbody_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099644, XrefRangeEnd = 1099650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_set_CheckRigidbody_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x00022858 File Offset: 0x00020A58
		// (set) Token: 0x0600060C RID: 1548 RVA: 0x000228A8 File Offset: 0x00020AA8
		public unsafe bool CheckController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_get_CheckController_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099650, XrefRangeEnd = 1099656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_set_CheckController_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x000228FC File Offset: 0x00020AFC
		// (set) Token: 0x0600060E RID: 1550 RVA: 0x0002294C File Offset: 0x00020B4C
		public unsafe bool CheckWireframe
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_get_CheckWireframe_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099656, XrefRangeEnd = 1099662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_set_CheckWireframe_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x000229A0 File Offset: 0x00020BA0
		// (set) Token: 0x06000610 RID: 1552 RVA: 0x000229F0 File Offset: 0x00020BF0
		public unsafe bool CheckRaycast
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_get_CheckRaycast_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099662, XrefRangeEnd = 1099668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_set_CheckRaycast_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00022A44 File Offset: 0x00020C44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099668, XrefRangeEnd = 1099671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WallHackDetector AddToSceneOrGetExisting()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_AddToSceneOrGetExisting_Public_Static_WallHackDetector_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WallHackDetector>(intPtr3) : null;
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00022A8C File Offset: 0x00020C8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099671, XrefRangeEnd = 1099685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WallHackDetector StartDetection()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_StartDetection_Public_Static_WallHackDetector_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WallHackDetector>(intPtr3) : null;
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00022AD4 File Offset: 0x00020CD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099685, XrefRangeEnd = 1099695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WallHackDetector StartDetection(Action callback)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_StartDetection_Public_Static_WallHackDetector_Action_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WallHackDetector>(intPtr3) : null;
			}
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00022B34 File Offset: 0x00020D34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099695, XrefRangeEnd = 1099702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WallHackDetector StartDetection(Action callback, Vector3 spawnPosition)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref spawnPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_StartDetection_Public_Static_WallHackDetector_Action_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WallHackDetector>(intPtr3) : null;
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00022BA8 File Offset: 0x00020DA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099702, XrefRangeEnd = 1099706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WallHackDetector StartDetection(Action callback, Vector3 spawnPosition, byte maxFalsePositives)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref spawnPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxFalsePositives;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_StartDetection_Public_Static_WallHackDetector_Action_Vector3_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WallHackDetector>(intPtr3) : null;
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00022C2C File Offset: 0x00020E2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099706, XrefRangeEnd = 1099717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void StopDetection()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_StopDetection_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00022C60 File Offset: 0x00020E60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099717, XrefRangeEnd = 1099728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Dispose()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_Dispose_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00022C94 File Offset: 0x00020E94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099728, XrefRangeEnd = 1099741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WallHackDetector()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00022CE0 File Offset: 0x00020EE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099741, XrefRangeEnd = 1099764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WallHackDetector.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00022D30 File Offset: 0x00020F30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099764, XrefRangeEnd = 1099773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixedUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_FixedUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00022D74 File Offset: 0x00020F74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099773, XrefRangeEnd = 1099784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00022DB8 File Offset: 0x00020FB8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1099819, RefRangeEnd = 1099823, XrefRangeStart = 1099784, XrefRangeEnd = 1099819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WallHackDetector StartDetectionInternal(Action callback, Vector3 servicePosition, byte falsePositivesInRow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref servicePosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref falsePositivesInRow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_StartDetectionInternal_Private_WallHackDetector_Action_Vector3_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WallHackDetector>(intPtr3) : null;
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00022E4C File Offset: 0x0002104C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099823, XrefRangeEnd = 1099824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void StartDetectionAutomatically()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WallHackDetector.NativeMethodInfoPtr_StartDetectionAutomatically_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00022E9C File Offset: 0x0002109C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099824, XrefRangeEnd = 1099835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void PauseDetector()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WallHackDetector.NativeMethodInfoPtr_PauseDetector_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00022EEC File Offset: 0x000210EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099835, XrefRangeEnd = 1099842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ResumeDetector()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WallHackDetector.NativeMethodInfoPtr_ResumeDetector_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00022F48 File Offset: 0x00021148
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099842, XrefRangeEnd = 1099845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void StopDetectionInternal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WallHackDetector.NativeMethodInfoPtr_StopDetectionInternal_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00022F98 File Offset: 0x00021198
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099845, XrefRangeEnd = 1099847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetComponentName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WallHackDetector.NativeMethodInfoPtr_GetComponentName_Protected_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00022FF0 File Offset: 0x000211F0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1100127, RefRangeEnd = 1100135, XrefRangeStart = 1099847, XrefRangeEnd = 1100127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateServiceContainer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_UpdateServiceContainer_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00023034 File Offset: 0x00021234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1100135, XrefRangeEnd = 1100140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator InitDetector()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_InitDetector_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0002308C File Offset: 0x0002128C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1100191, RefRangeEnd = 1100193, XrefRangeStart = 1100140, XrefRangeEnd = 1100191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartRigidModule()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_StartRigidModule_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x000230D0 File Offset: 0x000212D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1100236, RefRangeEnd = 1100238, XrefRangeStart = 1100193, XrefRangeEnd = 1100236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartControllerModule()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_StartControllerModule_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00023114 File Offset: 0x00021314
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1100245, RefRangeEnd = 1100246, XrefRangeStart = 1100238, XrefRangeEnd = 1100245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartWireframeModule()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_StartWireframeModule_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00023158 File Offset: 0x00021358
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1100246, XrefRangeEnd = 1100256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ShootWireframeModule()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_ShootWireframeModule_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x0002319C File Offset: 0x0002139C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1100256, XrefRangeEnd = 1100261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator CaptureFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_CaptureFrame_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x000231F4 File Offset: 0x000213F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1100261, XrefRangeEnd = 1100268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ColorsDiffer(Color a, Color b)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_ColorsDiffer_Private_Boolean_Color_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x0002326C File Offset: 0x0002146C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1100275, RefRangeEnd = 1100276, XrefRangeStart = 1100268, XrefRangeEnd = 1100275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartRaycastModule()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_StartRaycastModule_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x000232B0 File Offset: 0x000214B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1100276, XrefRangeEnd = 1100284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ShootRaycastModule()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_ShootRaycastModule_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x000232F4 File Offset: 0x000214F4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1100295, RefRangeEnd = 1100299, XrefRangeStart = 1100284, XrefRangeEnd = 1100295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopRigidModule()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_StopRigidModule_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x00023338 File Offset: 0x00021538
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1100306, RefRangeEnd = 1100310, XrefRangeStart = 1100299, XrefRangeEnd = 1100306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopControllerModule()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_StopControllerModule_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0002337C File Offset: 0x0002157C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1100313, RefRangeEnd = 1100314, XrefRangeStart = 1100310, XrefRangeEnd = 1100313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopWireframeModule()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_StopWireframeModule_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x000233C0 File Offset: 0x000215C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1100317, RefRangeEnd = 1100318, XrefRangeStart = 1100314, XrefRangeEnd = 1100317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopRaycastModule()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_StopRaycastModule_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x00023404 File Offset: 0x00021604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1100318, XrefRangeEnd = 1100340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitRigidModule()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_InitRigidModule_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x00023448 File Offset: 0x00021648
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1100340, XrefRangeEnd = 1100361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitControllerModule()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_InitControllerModule_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0002348C File Offset: 0x0002168C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1100361, XrefRangeEnd = 1100370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UninitRigidModule()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_UninitRigidModule_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x000234D0 File Offset: 0x000216D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1100370, XrefRangeEnd = 1100379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UninitControllerModule()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_UninitControllerModule_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00023514 File Offset: 0x00021714
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1100379, RefRangeEnd = 1100381, XrefRangeStart = 1100379, XrefRangeEnd = 1100379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Detect()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_Detect_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00023564 File Offset: 0x00021764
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1100384, RefRangeEnd = 1100385, XrefRangeStart = 1100381, XrefRangeEnd = 1100384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color32 GenerateColor()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_GenerateColor_Private_Static_Color32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x000235A8 File Offset: 0x000217A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1100385, XrefRangeEnd = 1100392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ColorsSimilar(Color32 c1, Color32 c2, int tolerance)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tolerance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector.NativeMethodInfoPtr_ColorsSimilar_Private_Static_Boolean_Color32_Color32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00023624 File Offset: 0x00021824
		// Note: this type is marked as 'beforefieldinit'.
		static WallHackDetector()
		{
			Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Detectors", "WallHackDetector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr);
			WallHackDetector.NativeFieldInfoPtr_ComponentName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "ComponentName");
			WallHackDetector.NativeFieldInfoPtr_FinalLogPrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "FinalLogPrefix");
			WallHackDetector.NativeFieldInfoPtr_WireframeShaderName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "WireframeShaderName");
			WallHackDetector.NativeFieldInfoPtr_ServiceContainerName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "ServiceContainerName");
			WallHackDetector.NativeFieldInfoPtr_ShaderTextureSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "ShaderTextureSize");
			WallHackDetector.NativeFieldInfoPtr_RenderTextureSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "RenderTextureSize");
			WallHackDetector.NativeFieldInfoPtr_ColorsDifferenceThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "ColorsDifferenceThreshold");
			WallHackDetector.NativeFieldInfoPtr_rigidPlayerVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "rigidPlayerVelocity");
			WallHackDetector.NativeFieldInfoPtr_waitForEndOfFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "waitForEndOfFrame");
			WallHackDetector.NativeFieldInfoPtr_checkRigidbody = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "checkRigidbody");
			WallHackDetector.NativeFieldInfoPtr_checkController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "checkController");
			WallHackDetector.NativeFieldInfoPtr_checkWireframe = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "checkWireframe");
			WallHackDetector.NativeFieldInfoPtr_checkRaycast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "checkRaycast");
			WallHackDetector.NativeFieldInfoPtr_wireframeDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "wireframeDelay");
			WallHackDetector.NativeFieldInfoPtr_raycastDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "raycastDelay");
			WallHackDetector.NativeFieldInfoPtr_spawnPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "spawnPosition");
			WallHackDetector.NativeFieldInfoPtr_maxFalsePositives = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "maxFalsePositives");
			WallHackDetector.NativeFieldInfoPtr_serviceContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "serviceContainer");
			WallHackDetector.NativeFieldInfoPtr_solidWall = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "solidWall");
			WallHackDetector.NativeFieldInfoPtr_thinWall = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "thinWall");
			WallHackDetector.NativeFieldInfoPtr_wfCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "wfCamera");
			WallHackDetector.NativeFieldInfoPtr_foregroundRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "foregroundRenderer");
			WallHackDetector.NativeFieldInfoPtr_backgroundRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "backgroundRenderer");
			WallHackDetector.NativeFieldInfoPtr_wfColor1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "wfColor1");
			WallHackDetector.NativeFieldInfoPtr_wfColor2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "wfColor2");
			WallHackDetector.NativeFieldInfoPtr_wfShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "wfShader");
			WallHackDetector.NativeFieldInfoPtr_wfMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "wfMaterial");
			WallHackDetector.NativeFieldInfoPtr_shaderTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "shaderTexture");
			WallHackDetector.NativeFieldInfoPtr_targetTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "targetTexture");
			WallHackDetector.NativeFieldInfoPtr_renderTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "renderTexture");
			WallHackDetector.NativeFieldInfoPtr_whLayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "whLayer");
			WallHackDetector.NativeFieldInfoPtr_raycastMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "raycastMask");
			WallHackDetector.NativeFieldInfoPtr_rigidPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "rigidPlayer");
			WallHackDetector.NativeFieldInfoPtr_charControllerPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "charControllerPlayer");
			WallHackDetector.NativeFieldInfoPtr_charControllerVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "charControllerVelocity");
			WallHackDetector.NativeFieldInfoPtr_rigidbodyDetections = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "rigidbodyDetections");
			WallHackDetector.NativeFieldInfoPtr_controllerDetections = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "controllerDetections");
			WallHackDetector.NativeFieldInfoPtr_wireframeDetections = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "wireframeDetections");
			WallHackDetector.NativeFieldInfoPtr_raycastDetections = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "raycastDetections");
			WallHackDetector.NativeFieldInfoPtr_wireframeDetected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "wireframeDetected");
			WallHackDetector.NativeFieldInfoPtr_rayHits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "rayHits");
			WallHackDetector.NativeMethodInfoPtr_get_CheckRigidbody_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664339);
			WallHackDetector.NativeMethodInfoPtr_set_CheckRigidbody_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664340);
			WallHackDetector.NativeMethodInfoPtr_get_CheckController_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664341);
			WallHackDetector.NativeMethodInfoPtr_set_CheckController_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664342);
			WallHackDetector.NativeMethodInfoPtr_get_CheckWireframe_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664343);
			WallHackDetector.NativeMethodInfoPtr_set_CheckWireframe_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664344);
			WallHackDetector.NativeMethodInfoPtr_get_CheckRaycast_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664345);
			WallHackDetector.NativeMethodInfoPtr_set_CheckRaycast_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664346);
			WallHackDetector.NativeMethodInfoPtr_AddToSceneOrGetExisting_Public_Static_WallHackDetector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664347);
			WallHackDetector.NativeMethodInfoPtr_StartDetection_Public_Static_WallHackDetector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664348);
			WallHackDetector.NativeMethodInfoPtr_StartDetection_Public_Static_WallHackDetector_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664349);
			WallHackDetector.NativeMethodInfoPtr_StartDetection_Public_Static_WallHackDetector_Action_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664350);
			WallHackDetector.NativeMethodInfoPtr_StartDetection_Public_Static_WallHackDetector_Action_Vector3_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664351);
			WallHackDetector.NativeMethodInfoPtr_StopDetection_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664352);
			WallHackDetector.NativeMethodInfoPtr_Dispose_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664353);
			WallHackDetector.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664354);
			WallHackDetector.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664355);
			WallHackDetector.NativeMethodInfoPtr_FixedUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664356);
			WallHackDetector.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664357);
			WallHackDetector.NativeMethodInfoPtr_StartDetectionInternal_Private_WallHackDetector_Action_Vector3_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664358);
			WallHackDetector.NativeMethodInfoPtr_StartDetectionAutomatically_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664359);
			WallHackDetector.NativeMethodInfoPtr_PauseDetector_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664360);
			WallHackDetector.NativeMethodInfoPtr_ResumeDetector_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664361);
			WallHackDetector.NativeMethodInfoPtr_StopDetectionInternal_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664362);
			WallHackDetector.NativeMethodInfoPtr_GetComponentName_Protected_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664363);
			WallHackDetector.NativeMethodInfoPtr_UpdateServiceContainer_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664364);
			WallHackDetector.NativeMethodInfoPtr_InitDetector_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664365);
			WallHackDetector.NativeMethodInfoPtr_StartRigidModule_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664366);
			WallHackDetector.NativeMethodInfoPtr_StartControllerModule_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664367);
			WallHackDetector.NativeMethodInfoPtr_StartWireframeModule_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664368);
			WallHackDetector.NativeMethodInfoPtr_ShootWireframeModule_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664369);
			WallHackDetector.NativeMethodInfoPtr_CaptureFrame_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664370);
			WallHackDetector.NativeMethodInfoPtr_ColorsDiffer_Private_Boolean_Color_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664371);
			WallHackDetector.NativeMethodInfoPtr_StartRaycastModule_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664372);
			WallHackDetector.NativeMethodInfoPtr_ShootRaycastModule_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664373);
			WallHackDetector.NativeMethodInfoPtr_StopRigidModule_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664374);
			WallHackDetector.NativeMethodInfoPtr_StopControllerModule_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664375);
			WallHackDetector.NativeMethodInfoPtr_StopWireframeModule_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664376);
			WallHackDetector.NativeMethodInfoPtr_StopRaycastModule_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664377);
			WallHackDetector.NativeMethodInfoPtr_InitRigidModule_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664378);
			WallHackDetector.NativeMethodInfoPtr_InitControllerModule_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664379);
			WallHackDetector.NativeMethodInfoPtr_UninitRigidModule_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664380);
			WallHackDetector.NativeMethodInfoPtr_UninitControllerModule_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664381);
			WallHackDetector.NativeMethodInfoPtr_Detect_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664382);
			WallHackDetector.NativeMethodInfoPtr_GenerateColor_Private_Static_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664383);
			WallHackDetector.NativeMethodInfoPtr_ColorsSimilar_Private_Static_Boolean_Color32_Color32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, 100664384);
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00023D20 File Offset: 0x00021F20
		public WallHackDetector(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x00023D2C File Offset: 0x00021F2C
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x00023D4C File Offset: 0x00021F4C
		public unsafe static string ComponentName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WallHackDetector.NativeFieldInfoPtr_ComponentName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WallHackDetector.NativeFieldInfoPtr_ComponentName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x00023D64 File Offset: 0x00021F64
		// (set) Token: 0x0600063C RID: 1596 RVA: 0x00023D84 File Offset: 0x00021F84
		public unsafe static string FinalLogPrefix
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WallHackDetector.NativeFieldInfoPtr_FinalLogPrefix, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WallHackDetector.NativeFieldInfoPtr_FinalLogPrefix, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x00023D9C File Offset: 0x00021F9C
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x00023DBC File Offset: 0x00021FBC
		public unsafe static string WireframeShaderName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WallHackDetector.NativeFieldInfoPtr_WireframeShaderName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WallHackDetector.NativeFieldInfoPtr_WireframeShaderName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x00023DD4 File Offset: 0x00021FD4
		// (set) Token: 0x06000640 RID: 1600 RVA: 0x00023DF4 File Offset: 0x00021FF4
		public unsafe static string ServiceContainerName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WallHackDetector.NativeFieldInfoPtr_ServiceContainerName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WallHackDetector.NativeFieldInfoPtr_ServiceContainerName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x00023E0C File Offset: 0x0002200C
		// (set) Token: 0x06000642 RID: 1602 RVA: 0x00023E2A File Offset: 0x0002202A
		public unsafe static int ShaderTextureSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(WallHackDetector.NativeFieldInfoPtr_ShaderTextureSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WallHackDetector.NativeFieldInfoPtr_ShaderTextureSize, (void*)(&value));
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x00023E3C File Offset: 0x0002203C
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x00023E5A File Offset: 0x0002205A
		public unsafe static int RenderTextureSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(WallHackDetector.NativeFieldInfoPtr_RenderTextureSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WallHackDetector.NativeFieldInfoPtr_RenderTextureSize, (void*)(&value));
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x00023E6C File Offset: 0x0002206C
		// (set) Token: 0x06000646 RID: 1606 RVA: 0x00023E8A File Offset: 0x0002208A
		public unsafe static int ColorsDifferenceThreshold
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(WallHackDetector.NativeFieldInfoPtr_ColorsDifferenceThreshold, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WallHackDetector.NativeFieldInfoPtr_ColorsDifferenceThreshold, (void*)(&value));
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x00023E9C File Offset: 0x0002209C
		// (set) Token: 0x06000648 RID: 1608 RVA: 0x00023EC4 File Offset: 0x000220C4
		public unsafe Vector3 rigidPlayerVelocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_rigidPlayerVelocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_rigidPlayerVelocity)) = value;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x00023EE8 File Offset: 0x000220E8
		// (set) Token: 0x0600064A RID: 1610 RVA: 0x00023F1C File Offset: 0x0002211C
		public unsafe WaitForEndOfFrame waitForEndOfFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_waitForEndOfFrame);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WaitForEndOfFrame>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_waitForEndOfFrame), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x00023F44 File Offset: 0x00022144
		// (set) Token: 0x0600064C RID: 1612 RVA: 0x00023F6C File Offset: 0x0002216C
		public unsafe bool checkRigidbody
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_checkRigidbody);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_checkRigidbody)) = value;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x00023F90 File Offset: 0x00022190
		// (set) Token: 0x0600064E RID: 1614 RVA: 0x00023FB8 File Offset: 0x000221B8
		public unsafe bool checkController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_checkController);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_checkController)) = value;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x00023FDC File Offset: 0x000221DC
		// (set) Token: 0x06000650 RID: 1616 RVA: 0x00024004 File Offset: 0x00022204
		public unsafe bool checkWireframe
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_checkWireframe);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_checkWireframe)) = value;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x00024028 File Offset: 0x00022228
		// (set) Token: 0x06000652 RID: 1618 RVA: 0x00024050 File Offset: 0x00022250
		public unsafe bool checkRaycast
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_checkRaycast);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_checkRaycast)) = value;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x00024074 File Offset: 0x00022274
		// (set) Token: 0x06000654 RID: 1620 RVA: 0x0002409C File Offset: 0x0002229C
		public unsafe int wireframeDelay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_wireframeDelay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_wireframeDelay)) = value;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x000240C0 File Offset: 0x000222C0
		// (set) Token: 0x06000656 RID: 1622 RVA: 0x000240E8 File Offset: 0x000222E8
		public unsafe int raycastDelay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_raycastDelay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_raycastDelay)) = value;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x0002410C File Offset: 0x0002230C
		// (set) Token: 0x06000658 RID: 1624 RVA: 0x00024134 File Offset: 0x00022334
		public unsafe Vector3 spawnPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_spawnPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_spawnPosition)) = value;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x00024158 File Offset: 0x00022358
		// (set) Token: 0x0600065A RID: 1626 RVA: 0x00024180 File Offset: 0x00022380
		public unsafe byte maxFalsePositives
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_maxFalsePositives);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_maxFalsePositives)) = value;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x000241A4 File Offset: 0x000223A4
		// (set) Token: 0x0600065C RID: 1628 RVA: 0x000241D8 File Offset: 0x000223D8
		public unsafe GameObject serviceContainer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_serviceContainer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_serviceContainer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x00024200 File Offset: 0x00022400
		// (set) Token: 0x0600065E RID: 1630 RVA: 0x00024234 File Offset: 0x00022434
		public unsafe GameObject solidWall
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_solidWall);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_solidWall), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x0002425C File Offset: 0x0002245C
		// (set) Token: 0x06000660 RID: 1632 RVA: 0x00024290 File Offset: 0x00022490
		public unsafe GameObject thinWall
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_thinWall);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_thinWall), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000661 RID: 1633 RVA: 0x000242B8 File Offset: 0x000224B8
		// (set) Token: 0x06000662 RID: 1634 RVA: 0x000242EC File Offset: 0x000224EC
		public unsafe Camera wfCamera
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_wfCamera);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_wfCamera), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x00024314 File Offset: 0x00022514
		// (set) Token: 0x06000664 RID: 1636 RVA: 0x00024348 File Offset: 0x00022548
		public unsafe MeshRenderer foregroundRenderer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_foregroundRenderer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshRenderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_foregroundRenderer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x00024370 File Offset: 0x00022570
		// (set) Token: 0x06000666 RID: 1638 RVA: 0x000243A4 File Offset: 0x000225A4
		public unsafe MeshRenderer backgroundRenderer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_backgroundRenderer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshRenderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_backgroundRenderer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x000243CC File Offset: 0x000225CC
		// (set) Token: 0x06000668 RID: 1640 RVA: 0x000243F4 File Offset: 0x000225F4
		public unsafe Color wfColor1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_wfColor1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_wfColor1)) = value;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x00024418 File Offset: 0x00022618
		// (set) Token: 0x0600066A RID: 1642 RVA: 0x00024440 File Offset: 0x00022640
		public unsafe Color wfColor2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_wfColor2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_wfColor2)) = value;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x00024464 File Offset: 0x00022664
		// (set) Token: 0x0600066C RID: 1644 RVA: 0x00024498 File Offset: 0x00022698
		public unsafe Shader wfShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_wfShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_wfShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x000244C0 File Offset: 0x000226C0
		// (set) Token: 0x0600066E RID: 1646 RVA: 0x000244F4 File Offset: 0x000226F4
		public unsafe Material wfMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_wfMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_wfMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x0002451C File Offset: 0x0002271C
		// (set) Token: 0x06000670 RID: 1648 RVA: 0x00024550 File Offset: 0x00022750
		public unsafe Texture2D shaderTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_shaderTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_shaderTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x00024578 File Offset: 0x00022778
		// (set) Token: 0x06000672 RID: 1650 RVA: 0x000245AC File Offset: 0x000227AC
		public unsafe Texture2D targetTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_targetTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_targetTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x000245D4 File Offset: 0x000227D4
		// (set) Token: 0x06000674 RID: 1652 RVA: 0x00024608 File Offset: 0x00022808
		public unsafe RenderTexture renderTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_renderTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_renderTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x00024630 File Offset: 0x00022830
		// (set) Token: 0x06000676 RID: 1654 RVA: 0x00024658 File Offset: 0x00022858
		public unsafe int whLayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_whLayer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_whLayer)) = value;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x0002467C File Offset: 0x0002287C
		// (set) Token: 0x06000678 RID: 1656 RVA: 0x000246A4 File Offset: 0x000228A4
		public unsafe int raycastMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_raycastMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_raycastMask)) = value;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x000246C8 File Offset: 0x000228C8
		// (set) Token: 0x0600067A RID: 1658 RVA: 0x000246FC File Offset: 0x000228FC
		public unsafe Rigidbody rigidPlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_rigidPlayer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Rigidbody>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_rigidPlayer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x00024724 File Offset: 0x00022924
		// (set) Token: 0x0600067C RID: 1660 RVA: 0x00024758 File Offset: 0x00022958
		public unsafe CharacterController charControllerPlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_charControllerPlayer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CharacterController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_charControllerPlayer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x00024780 File Offset: 0x00022980
		// (set) Token: 0x0600067E RID: 1662 RVA: 0x000247A8 File Offset: 0x000229A8
		public unsafe float charControllerVelocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_charControllerVelocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_charControllerVelocity)) = value;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x000247CC File Offset: 0x000229CC
		// (set) Token: 0x06000680 RID: 1664 RVA: 0x000247F4 File Offset: 0x000229F4
		public unsafe byte rigidbodyDetections
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_rigidbodyDetections);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_rigidbodyDetections)) = value;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x00024818 File Offset: 0x00022A18
		// (set) Token: 0x06000682 RID: 1666 RVA: 0x00024840 File Offset: 0x00022A40
		public unsafe byte controllerDetections
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_controllerDetections);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_controllerDetections)) = value;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x00024864 File Offset: 0x00022A64
		// (set) Token: 0x06000684 RID: 1668 RVA: 0x0002488C File Offset: 0x00022A8C
		public unsafe byte wireframeDetections
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_wireframeDetections);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_wireframeDetections)) = value;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x000248B0 File Offset: 0x00022AB0
		// (set) Token: 0x06000686 RID: 1670 RVA: 0x000248D8 File Offset: 0x00022AD8
		public unsafe byte raycastDetections
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_raycastDetections);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_raycastDetections)) = value;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x000248FC File Offset: 0x00022AFC
		// (set) Token: 0x06000688 RID: 1672 RVA: 0x00024924 File Offset: 0x00022B24
		public unsafe bool wireframeDetected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_wireframeDetected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_wireframeDetected)) = value;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x00024948 File Offset: 0x00022B48
		// (set) Token: 0x0600068A RID: 1674 RVA: 0x0002497C File Offset: 0x00022B7C
		public unsafe Il2CppStructArray<RaycastHit> rayHits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_rayHits);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector.NativeFieldInfoPtr_rayHits), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040005CF RID: 1487
		private static readonly IntPtr NativeFieldInfoPtr_ComponentName;

		// Token: 0x040005D0 RID: 1488
		private static readonly IntPtr NativeFieldInfoPtr_FinalLogPrefix;

		// Token: 0x040005D1 RID: 1489
		private static readonly IntPtr NativeFieldInfoPtr_WireframeShaderName;

		// Token: 0x040005D2 RID: 1490
		private static readonly IntPtr NativeFieldInfoPtr_ServiceContainerName;

		// Token: 0x040005D3 RID: 1491
		private static readonly IntPtr NativeFieldInfoPtr_ShaderTextureSize;

		// Token: 0x040005D4 RID: 1492
		private static readonly IntPtr NativeFieldInfoPtr_RenderTextureSize;

		// Token: 0x040005D5 RID: 1493
		private static readonly IntPtr NativeFieldInfoPtr_ColorsDifferenceThreshold;

		// Token: 0x040005D6 RID: 1494
		private static readonly IntPtr NativeFieldInfoPtr_rigidPlayerVelocity;

		// Token: 0x040005D7 RID: 1495
		private static readonly IntPtr NativeFieldInfoPtr_waitForEndOfFrame;

		// Token: 0x040005D8 RID: 1496
		private static readonly IntPtr NativeFieldInfoPtr_checkRigidbody;

		// Token: 0x040005D9 RID: 1497
		private static readonly IntPtr NativeFieldInfoPtr_checkController;

		// Token: 0x040005DA RID: 1498
		private static readonly IntPtr NativeFieldInfoPtr_checkWireframe;

		// Token: 0x040005DB RID: 1499
		private static readonly IntPtr NativeFieldInfoPtr_checkRaycast;

		// Token: 0x040005DC RID: 1500
		private static readonly IntPtr NativeFieldInfoPtr_wireframeDelay;

		// Token: 0x040005DD RID: 1501
		private static readonly IntPtr NativeFieldInfoPtr_raycastDelay;

		// Token: 0x040005DE RID: 1502
		private static readonly IntPtr NativeFieldInfoPtr_spawnPosition;

		// Token: 0x040005DF RID: 1503
		private static readonly IntPtr NativeFieldInfoPtr_maxFalsePositives;

		// Token: 0x040005E0 RID: 1504
		private static readonly IntPtr NativeFieldInfoPtr_serviceContainer;

		// Token: 0x040005E1 RID: 1505
		private static readonly IntPtr NativeFieldInfoPtr_solidWall;

		// Token: 0x040005E2 RID: 1506
		private static readonly IntPtr NativeFieldInfoPtr_thinWall;

		// Token: 0x040005E3 RID: 1507
		private static readonly IntPtr NativeFieldInfoPtr_wfCamera;

		// Token: 0x040005E4 RID: 1508
		private static readonly IntPtr NativeFieldInfoPtr_foregroundRenderer;

		// Token: 0x040005E5 RID: 1509
		private static readonly IntPtr NativeFieldInfoPtr_backgroundRenderer;

		// Token: 0x040005E6 RID: 1510
		private static readonly IntPtr NativeFieldInfoPtr_wfColor1;

		// Token: 0x040005E7 RID: 1511
		private static readonly IntPtr NativeFieldInfoPtr_wfColor2;

		// Token: 0x040005E8 RID: 1512
		private static readonly IntPtr NativeFieldInfoPtr_wfShader;

		// Token: 0x040005E9 RID: 1513
		private static readonly IntPtr NativeFieldInfoPtr_wfMaterial;

		// Token: 0x040005EA RID: 1514
		private static readonly IntPtr NativeFieldInfoPtr_shaderTexture;

		// Token: 0x040005EB RID: 1515
		private static readonly IntPtr NativeFieldInfoPtr_targetTexture;

		// Token: 0x040005EC RID: 1516
		private static readonly IntPtr NativeFieldInfoPtr_renderTexture;

		// Token: 0x040005ED RID: 1517
		private static readonly IntPtr NativeFieldInfoPtr_whLayer;

		// Token: 0x040005EE RID: 1518
		private static readonly IntPtr NativeFieldInfoPtr_raycastMask;

		// Token: 0x040005EF RID: 1519
		private static readonly IntPtr NativeFieldInfoPtr_rigidPlayer;

		// Token: 0x040005F0 RID: 1520
		private static readonly IntPtr NativeFieldInfoPtr_charControllerPlayer;

		// Token: 0x040005F1 RID: 1521
		private static readonly IntPtr NativeFieldInfoPtr_charControllerVelocity;

		// Token: 0x040005F2 RID: 1522
		private static readonly IntPtr NativeFieldInfoPtr_rigidbodyDetections;

		// Token: 0x040005F3 RID: 1523
		private static readonly IntPtr NativeFieldInfoPtr_controllerDetections;

		// Token: 0x040005F4 RID: 1524
		private static readonly IntPtr NativeFieldInfoPtr_wireframeDetections;

		// Token: 0x040005F5 RID: 1525
		private static readonly IntPtr NativeFieldInfoPtr_raycastDetections;

		// Token: 0x040005F6 RID: 1526
		private static readonly IntPtr NativeFieldInfoPtr_wireframeDetected;

		// Token: 0x040005F7 RID: 1527
		private static readonly IntPtr NativeFieldInfoPtr_rayHits;

		// Token: 0x040005F8 RID: 1528
		private static readonly IntPtr NativeMethodInfoPtr_get_CheckRigidbody_Public_get_Boolean_0;

		// Token: 0x040005F9 RID: 1529
		private static readonly IntPtr NativeMethodInfoPtr_set_CheckRigidbody_Public_set_Void_Boolean_0;

		// Token: 0x040005FA RID: 1530
		private static readonly IntPtr NativeMethodInfoPtr_get_CheckController_Public_get_Boolean_0;

		// Token: 0x040005FB RID: 1531
		private static readonly IntPtr NativeMethodInfoPtr_set_CheckController_Public_set_Void_Boolean_0;

		// Token: 0x040005FC RID: 1532
		private static readonly IntPtr NativeMethodInfoPtr_get_CheckWireframe_Public_get_Boolean_0;

		// Token: 0x040005FD RID: 1533
		private static readonly IntPtr NativeMethodInfoPtr_set_CheckWireframe_Public_set_Void_Boolean_0;

		// Token: 0x040005FE RID: 1534
		private static readonly IntPtr NativeMethodInfoPtr_get_CheckRaycast_Public_get_Boolean_0;

		// Token: 0x040005FF RID: 1535
		private static readonly IntPtr NativeMethodInfoPtr_set_CheckRaycast_Public_set_Void_Boolean_0;

		// Token: 0x04000600 RID: 1536
		private static readonly IntPtr NativeMethodInfoPtr_AddToSceneOrGetExisting_Public_Static_WallHackDetector_0;

		// Token: 0x04000601 RID: 1537
		private static readonly IntPtr NativeMethodInfoPtr_StartDetection_Public_Static_WallHackDetector_0;

		// Token: 0x04000602 RID: 1538
		private static readonly IntPtr NativeMethodInfoPtr_StartDetection_Public_Static_WallHackDetector_Action_0;

		// Token: 0x04000603 RID: 1539
		private static readonly IntPtr NativeMethodInfoPtr_StartDetection_Public_Static_WallHackDetector_Action_Vector3_0;

		// Token: 0x04000604 RID: 1540
		private static readonly IntPtr NativeMethodInfoPtr_StartDetection_Public_Static_WallHackDetector_Action_Vector3_Byte_0;

		// Token: 0x04000605 RID: 1541
		private static readonly IntPtr NativeMethodInfoPtr_StopDetection_Public_Static_Void_0;

		// Token: 0x04000606 RID: 1542
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Static_Void_0;

		// Token: 0x04000607 RID: 1543
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000608 RID: 1544
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0;

		// Token: 0x04000609 RID: 1545
		private static readonly IntPtr NativeMethodInfoPtr_FixedUpdate_Private_Void_0;

		// Token: 0x0400060A RID: 1546
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400060B RID: 1547
		private static readonly IntPtr NativeMethodInfoPtr_StartDetectionInternal_Private_WallHackDetector_Action_Vector3_Byte_0;

		// Token: 0x0400060C RID: 1548
		private static readonly IntPtr NativeMethodInfoPtr_StartDetectionAutomatically_Protected_Virtual_Void_0;

		// Token: 0x0400060D RID: 1549
		private static readonly IntPtr NativeMethodInfoPtr_PauseDetector_Protected_Virtual_Void_0;

		// Token: 0x0400060E RID: 1550
		private static readonly IntPtr NativeMethodInfoPtr_ResumeDetector_Protected_Virtual_Boolean_0;

		// Token: 0x0400060F RID: 1551
		private static readonly IntPtr NativeMethodInfoPtr_StopDetectionInternal_Protected_Virtual_Void_0;

		// Token: 0x04000610 RID: 1552
		private static readonly IntPtr NativeMethodInfoPtr_GetComponentName_Protected_Virtual_String_0;

		// Token: 0x04000611 RID: 1553
		private static readonly IntPtr NativeMethodInfoPtr_UpdateServiceContainer_Private_Void_0;

		// Token: 0x04000612 RID: 1554
		private static readonly IntPtr NativeMethodInfoPtr_InitDetector_Private_IEnumerator_0;

		// Token: 0x04000613 RID: 1555
		private static readonly IntPtr NativeMethodInfoPtr_StartRigidModule_Private_Void_0;

		// Token: 0x04000614 RID: 1556
		private static readonly IntPtr NativeMethodInfoPtr_StartControllerModule_Private_Void_0;

		// Token: 0x04000615 RID: 1557
		private static readonly IntPtr NativeMethodInfoPtr_StartWireframeModule_Private_Void_0;

		// Token: 0x04000616 RID: 1558
		private static readonly IntPtr NativeMethodInfoPtr_ShootWireframeModule_Private_Void_0;

		// Token: 0x04000617 RID: 1559
		private static readonly IntPtr NativeMethodInfoPtr_CaptureFrame_Private_IEnumerator_0;

		// Token: 0x04000618 RID: 1560
		private static readonly IntPtr NativeMethodInfoPtr_ColorsDiffer_Private_Boolean_Color_Color_0;

		// Token: 0x04000619 RID: 1561
		private static readonly IntPtr NativeMethodInfoPtr_StartRaycastModule_Private_Void_0;

		// Token: 0x0400061A RID: 1562
		private static readonly IntPtr NativeMethodInfoPtr_ShootRaycastModule_Private_Void_0;

		// Token: 0x0400061B RID: 1563
		private static readonly IntPtr NativeMethodInfoPtr_StopRigidModule_Private_Void_0;

		// Token: 0x0400061C RID: 1564
		private static readonly IntPtr NativeMethodInfoPtr_StopControllerModule_Private_Void_0;

		// Token: 0x0400061D RID: 1565
		private static readonly IntPtr NativeMethodInfoPtr_StopWireframeModule_Private_Void_0;

		// Token: 0x0400061E RID: 1566
		private static readonly IntPtr NativeMethodInfoPtr_StopRaycastModule_Private_Void_0;

		// Token: 0x0400061F RID: 1567
		private static readonly IntPtr NativeMethodInfoPtr_InitRigidModule_Private_Void_0;

		// Token: 0x04000620 RID: 1568
		private static readonly IntPtr NativeMethodInfoPtr_InitControllerModule_Private_Void_0;

		// Token: 0x04000621 RID: 1569
		private static readonly IntPtr NativeMethodInfoPtr_UninitRigidModule_Private_Void_0;

		// Token: 0x04000622 RID: 1570
		private static readonly IntPtr NativeMethodInfoPtr_UninitControllerModule_Private_Void_0;

		// Token: 0x04000623 RID: 1571
		private static readonly IntPtr NativeMethodInfoPtr_Detect_Private_Boolean_0;

		// Token: 0x04000624 RID: 1572
		private static readonly IntPtr NativeMethodInfoPtr_GenerateColor_Private_Static_Color32_0;

		// Token: 0x04000625 RID: 1573
		private static readonly IntPtr NativeMethodInfoPtr_ColorsSimilar_Private_Static_Boolean_Color32_Color32_Int32_0;

		// Token: 0x0200004A RID: 74
		[ObfuscatedName("CodeStage.AntiCheat.Detectors.WallHackDetector/<InitDetector>d__71")]
		public sealed class _InitDetector_d__71 : global::Il2CppSystem.Object
		{
			// Token: 0x0600068B RID: 1675 RVA: 0x000249A4 File Offset: 0x00022BA4
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _InitDetector_d__71(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WallHackDetector._InitDetector_d__71>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector._InitDetector_d__71.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600068C RID: 1676 RVA: 0x00024A04 File Offset: 0x00022C04
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector._InitDetector_d__71.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600068D RID: 1677 RVA: 0x00024A48 File Offset: 0x00022C48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099618, XrefRangeEnd = 1099619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector._InitDetector_d__71.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000128 RID: 296
			// (get) Token: 0x0600068E RID: 1678 RVA: 0x00024A98 File Offset: 0x00022C98
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector._InitDetector_d__71.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600068F RID: 1679 RVA: 0x00024AF0 File Offset: 0x00022CF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099619, XrefRangeEnd = 1099625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector._InitDetector_d__71.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000129 RID: 297
			// (get) Token: 0x06000690 RID: 1680 RVA: 0x00024B34 File Offset: 0x00022D34
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector._InitDetector_d__71.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000691 RID: 1681 RVA: 0x00024B8C File Offset: 0x00022D8C
			// Note: this type is marked as 'beforefieldinit'.
			static _InitDetector_d__71()
			{
				Il2CppClassPointerStore<WallHackDetector._InitDetector_d__71>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "<InitDetector>d__71");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WallHackDetector._InitDetector_d__71>.NativeClassPtr);
				WallHackDetector._InitDetector_d__71.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector._InitDetector_d__71>.NativeClassPtr, "<>1__state");
				WallHackDetector._InitDetector_d__71.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector._InitDetector_d__71>.NativeClassPtr, "<>2__current");
				WallHackDetector._InitDetector_d__71.NativeFieldInfoPtr_field_Public_WallHackDetector_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector._InitDetector_d__71>.NativeClassPtr, "<>4__this");
				WallHackDetector._InitDetector_d__71.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector._InitDetector_d__71>.NativeClassPtr, 100664385);
				WallHackDetector._InitDetector_d__71.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector._InitDetector_d__71>.NativeClassPtr, 100664386);
				WallHackDetector._InitDetector_d__71.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector._InitDetector_d__71>.NativeClassPtr, 100664387);
				WallHackDetector._InitDetector_d__71.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector._InitDetector_d__71>.NativeClassPtr, 100664388);
				WallHackDetector._InitDetector_d__71.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector._InitDetector_d__71>.NativeClassPtr, 100664389);
				WallHackDetector._InitDetector_d__71.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector._InitDetector_d__71>.NativeClassPtr, 100664390);
			}

			// Token: 0x06000692 RID: 1682 RVA: 0x0000222C File Offset: 0x0000042C
			public _InitDetector_d__71(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000125 RID: 293
			// (get) Token: 0x06000693 RID: 1683 RVA: 0x00024C6C File Offset: 0x00022E6C
			// (set) Token: 0x06000694 RID: 1684 RVA: 0x00024C94 File Offset: 0x00022E94
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector._InitDetector_d__71.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector._InitDetector_d__71.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000126 RID: 294
			// (get) Token: 0x06000695 RID: 1685 RVA: 0x00024CB8 File Offset: 0x00022EB8
			// (set) Token: 0x06000696 RID: 1686 RVA: 0x00024CEC File Offset: 0x00022EEC
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector._InitDetector_d__71.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector._InitDetector_d__71.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000127 RID: 295
			// (get) Token: 0x06000697 RID: 1687 RVA: 0x00024D14 File Offset: 0x00022F14
			// (set) Token: 0x06000698 RID: 1688 RVA: 0x00024D48 File Offset: 0x00022F48
			public unsafe WallHackDetector field_Public_WallHackDetector_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector._InitDetector_d__71.NativeFieldInfoPtr_field_Public_WallHackDetector_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WallHackDetector>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector._InitDetector_d__71.NativeFieldInfoPtr_field_Public_WallHackDetector_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000626 RID: 1574
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000627 RID: 1575
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04000628 RID: 1576
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WallHackDetector_0;

			// Token: 0x04000629 RID: 1577
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400062A RID: 1578
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400062B RID: 1579
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400062C RID: 1580
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400062D RID: 1581
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400062E RID: 1582
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x0200004B RID: 75
		[ObfuscatedName("CodeStage.AntiCheat.Detectors.WallHackDetector/<CaptureFrame>d__76")]
		public sealed class _CaptureFrame_d__76 : global::Il2CppSystem.Object
		{
			// Token: 0x06000699 RID: 1689 RVA: 0x00024D70 File Offset: 0x00022F70
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _CaptureFrame_d__76(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WallHackDetector._CaptureFrame_d__76>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector._CaptureFrame_d__76.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600069A RID: 1690 RVA: 0x00024DD0 File Offset: 0x00022FD0
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector._CaptureFrame_d__76.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600069B RID: 1691 RVA: 0x00024E14 File Offset: 0x00023014
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099625, XrefRangeEnd = 1099638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector._CaptureFrame_d__76.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700012E RID: 302
			// (get) Token: 0x0600069C RID: 1692 RVA: 0x00024E64 File Offset: 0x00023064
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector._CaptureFrame_d__76.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600069D RID: 1693 RVA: 0x00024EBC File Offset: 0x000230BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099638, XrefRangeEnd = 1099644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector._CaptureFrame_d__76.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700012F RID: 303
			// (get) Token: 0x0600069E RID: 1694 RVA: 0x00024F00 File Offset: 0x00023100
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WallHackDetector._CaptureFrame_d__76.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600069F RID: 1695 RVA: 0x00024F58 File Offset: 0x00023158
			// Note: this type is marked as 'beforefieldinit'.
			static _CaptureFrame_d__76()
			{
				Il2CppClassPointerStore<WallHackDetector._CaptureFrame_d__76>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WallHackDetector>.NativeClassPtr, "<CaptureFrame>d__76");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WallHackDetector._CaptureFrame_d__76>.NativeClassPtr);
				WallHackDetector._CaptureFrame_d__76.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector._CaptureFrame_d__76>.NativeClassPtr, "<>1__state");
				WallHackDetector._CaptureFrame_d__76.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector._CaptureFrame_d__76>.NativeClassPtr, "<>2__current");
				WallHackDetector._CaptureFrame_d__76.NativeFieldInfoPtr_field_Public_WallHackDetector_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector._CaptureFrame_d__76>.NativeClassPtr, "<>4__this");
				WallHackDetector._CaptureFrame_d__76.NativeFieldInfoPtr__previousActive_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WallHackDetector._CaptureFrame_d__76>.NativeClassPtr, "<previousActive>5__2");
				WallHackDetector._CaptureFrame_d__76.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector._CaptureFrame_d__76>.NativeClassPtr, 100664391);
				WallHackDetector._CaptureFrame_d__76.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector._CaptureFrame_d__76>.NativeClassPtr, 100664392);
				WallHackDetector._CaptureFrame_d__76.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector._CaptureFrame_d__76>.NativeClassPtr, 100664393);
				WallHackDetector._CaptureFrame_d__76.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector._CaptureFrame_d__76>.NativeClassPtr, 100664394);
				WallHackDetector._CaptureFrame_d__76.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector._CaptureFrame_d__76>.NativeClassPtr, 100664395);
				WallHackDetector._CaptureFrame_d__76.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WallHackDetector._CaptureFrame_d__76>.NativeClassPtr, 100664396);
			}

			// Token: 0x060006A0 RID: 1696 RVA: 0x0000222C File Offset: 0x0000042C
			public _CaptureFrame_d__76(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700012A RID: 298
			// (get) Token: 0x060006A1 RID: 1697 RVA: 0x0002504C File Offset: 0x0002324C
			// (set) Token: 0x060006A2 RID: 1698 RVA: 0x00025074 File Offset: 0x00023274
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector._CaptureFrame_d__76.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector._CaptureFrame_d__76.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700012B RID: 299
			// (get) Token: 0x060006A3 RID: 1699 RVA: 0x00025098 File Offset: 0x00023298
			// (set) Token: 0x060006A4 RID: 1700 RVA: 0x000250CC File Offset: 0x000232CC
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector._CaptureFrame_d__76.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector._CaptureFrame_d__76.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700012C RID: 300
			// (get) Token: 0x060006A5 RID: 1701 RVA: 0x000250F4 File Offset: 0x000232F4
			// (set) Token: 0x060006A6 RID: 1702 RVA: 0x00025128 File Offset: 0x00023328
			public unsafe WallHackDetector field_Public_WallHackDetector_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector._CaptureFrame_d__76.NativeFieldInfoPtr_field_Public_WallHackDetector_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WallHackDetector>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector._CaptureFrame_d__76.NativeFieldInfoPtr_field_Public_WallHackDetector_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700012D RID: 301
			// (get) Token: 0x060006A7 RID: 1703 RVA: 0x00025150 File Offset: 0x00023350
			// (set) Token: 0x060006A8 RID: 1704 RVA: 0x00025184 File Offset: 0x00023384
			public unsafe RenderTexture _previousActive_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector._CaptureFrame_d__76.NativeFieldInfoPtr__previousActive_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WallHackDetector._CaptureFrame_d__76.NativeFieldInfoPtr__previousActive_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400062F RID: 1583
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000630 RID: 1584
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04000631 RID: 1585
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WallHackDetector_0;

			// Token: 0x04000632 RID: 1586
			private static readonly IntPtr NativeFieldInfoPtr__previousActive_5__2;

			// Token: 0x04000633 RID: 1587
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000634 RID: 1588
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000635 RID: 1589
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000636 RID: 1590
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000637 RID: 1591
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000638 RID: 1592
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}

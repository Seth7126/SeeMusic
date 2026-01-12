using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Playables;

namespace UnityEngine
{
	// Token: 0x02000034 RID: 52
	public class Animator : Behaviour
	{
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00004240 File Offset: 0x00002440
		public unsafe bool isHuman
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1165443, RefRangeEnd = 1165445, XrefRangeStart = 1165441, XrefRangeEnd = 1165443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Animator.NativeMethodInfoPtr_get_isHuman_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00004290 File Offset: 0x00002490
		public unsafe bool hasRootMotion
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1165445, XrefRangeEnd = 1165447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Animator.NativeMethodInfoPtr_get_hasRootMotion_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000042E0 File Offset: 0x000024E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1165449, RefRangeEnd = 1165450, XrefRangeStart = 1165447, XrefRangeEnd = 1165449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTrigger(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Animator.NativeMethodInfoPtr_SetTrigger_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000433C File Offset: 0x0000253C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1165452, RefRangeEnd = 1165457, XrefRangeStart = 1165450, XrefRangeEnd = 1165452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetTrigger(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Animator.NativeMethodInfoPtr_ResetTrigger_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00004398 File Offset: 0x00002598
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1165457, XrefRangeEnd = 1165459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetAnimatorStateInfo(int layerIndex, StateInfoIndex stateInfoIndex, out AnimatorStateInfo info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref layerIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateInfoIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &info;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Animator.NativeMethodInfoPtr_GetAnimatorStateInfo_Private_Void_Int32_StateInfoIndex_byref_AnimatorStateInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00004414 File Offset: 0x00002614
		[CallerCount(120)]
		[CachedScanResults(RefRangeStart = 1165461, RefRangeEnd = 1165581, XrefRangeStart = 1165459, XrefRangeEnd = 1165461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AnimatorStateInfo GetCurrentAnimatorStateInfo(int layerIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref layerIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Animator.NativeMethodInfoPtr_GetCurrentAnimatorStateInfo_Public_AnimatorStateInfo_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00005DBE File Offset: 0x00003FBE
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x00004478 File Offset: 0x00002678
		public unsafe float speed
		{
			get
			{
				return Animator.get_speedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 1165583, RefRangeEnd = 1165610, XrefRangeStart = 1165581, XrefRangeEnd = 1165583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Animator.NativeMethodInfoPtr_set_speed_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x000044CC File Offset: 0x000026CC
		[CallerCount(1171)]
		[CachedScanResults(RefRangeStart = 1165614, RefRangeEnd = 1166785, XrefRangeStart = 1165610, XrefRangeEnd = 1165614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Play(string stateName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stateName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Animator.NativeMethodInfoPtr_Play_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00004528 File Offset: 0x00002728
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1166789, RefRangeEnd = 1166797, XrefRangeStart = 1166785, XrefRangeEnd = 1166789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Play(string stateName, int layer, float normalizedTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stateName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layer;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref normalizedTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Animator.NativeMethodInfoPtr_Play_Public_Void_String_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x000045A8 File Offset: 0x000027A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1166797, XrefRangeEnd = 1166799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Play(int stateNameHash, int layer, float normalizedTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref stateNameHash;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layer;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref normalizedTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Animator.NativeMethodInfoPtr_Play_Public_Void_Int32_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00004624 File Offset: 0x00002824
		[CallerCount(51)]
		[CachedScanResults(RefRangeStart = 1166801, RefRangeEnd = 1166852, XrefRangeStart = 1166799, XrefRangeEnd = 1166801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopPlayback()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Animator.NativeMethodInfoPtr_StopPlayback_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00004668 File Offset: 0x00002868
		// (set) Token: 0x060001AF RID: 431 RVA: 0x00006390 File Offset: 0x00004590
		public unsafe RuntimeAnimatorController runtimeAnimatorController
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1166854, RefRangeEnd = 1166855, XrefRangeStart = 1166852, XrefRangeEnd = 1166854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Animator.NativeMethodInfoPtr_get_runtimeAnimatorController_Public_get_RuntimeAnimatorController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeAnimatorController>(intPtr3) : null;
			}
			set
			{
				Animator.set_runtimeAnimatorControllerDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000FC RID: 252 RVA: 0x000046C0 File Offset: 0x000028C0
		public unsafe bool hasBoundPlayables
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1166857, RefRangeEnd = 1166858, XrefRangeStart = 1166855, XrefRangeEnd = 1166857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Animator.NativeMethodInfoPtr_get_hasBoundPlayables_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00004710 File Offset: 0x00002910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1166858, XrefRangeEnd = 1166860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int StringToHash(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Animator.NativeMethodInfoPtr_StringToHash_Public_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000FE RID: 254 RVA: 0x00004768 File Offset: 0x00002968
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x000063D7 File Offset: 0x000045D7
		public unsafe Avatar avatar
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1166862, RefRangeEnd = 1166864, XrefRangeStart = 1166860, XrefRangeEnd = 1166862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Animator.NativeMethodInfoPtr_get_avatar_Public_get_Avatar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Avatar>(intPtr3) : null;
			}
			set
			{
				Animator.set_avatarDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060000FF RID: 255 RVA: 0x000047C0 File Offset: 0x000029C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1165449, RefRangeEnd = 1165450, XrefRangeStart = 1165449, XrefRangeEnd = 1165450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTriggerString(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Animator.NativeMethodInfoPtr_SetTriggerString_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000481C File Offset: 0x00002A1C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1165452, RefRangeEnd = 1165457, XrefRangeStart = 1165452, XrefRangeEnd = 1165457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetTriggerString(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Animator.NativeMethodInfoPtr_ResetTriggerString_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00004878 File Offset: 0x00002A78
		// Note: this type is marked as 'beforefieldinit'.
		static Animator()
		{
			Il2CppClassPointerStore<Animator>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine", "Animator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Animator>.NativeClassPtr);
			Animator.NativeMethodInfoPtr_get_isHuman_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Animator>.NativeClassPtr, 100663326);
			Animator.NativeMethodInfoPtr_get_hasRootMotion_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Animator>.NativeClassPtr, 100663327);
			Animator.NativeMethodInfoPtr_SetTrigger_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Animator>.NativeClassPtr, 100663328);
			Animator.NativeMethodInfoPtr_ResetTrigger_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Animator>.NativeClassPtr, 100663329);
			Animator.NativeMethodInfoPtr_GetAnimatorStateInfo_Private_Void_Int32_StateInfoIndex_byref_AnimatorStateInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Animator>.NativeClassPtr, 100663330);
			Animator.NativeMethodInfoPtr_GetCurrentAnimatorStateInfo_Public_AnimatorStateInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Animator>.NativeClassPtr, 100663331);
			Animator.NativeMethodInfoPtr_set_speed_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Animator>.NativeClassPtr, 100663332);
			Animator.NativeMethodInfoPtr_Play_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Animator>.NativeClassPtr, 100663333);
			Animator.NativeMethodInfoPtr_Play_Public_Void_String_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Animator>.NativeClassPtr, 100663334);
			Animator.NativeMethodInfoPtr_Play_Public_Void_Int32_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Animator>.NativeClassPtr, 100663335);
			Animator.NativeMethodInfoPtr_StopPlayback_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Animator>.NativeClassPtr, 100663336);
			Animator.NativeMethodInfoPtr_get_runtimeAnimatorController_Public_get_RuntimeAnimatorController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Animator>.NativeClassPtr, 100663337);
			Animator.NativeMethodInfoPtr_get_hasBoundPlayables_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Animator>.NativeClassPtr, 100663338);
			Animator.NativeMethodInfoPtr_StringToHash_Public_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Animator>.NativeClassPtr, 100663339);
			Animator.NativeMethodInfoPtr_get_avatar_Public_get_Avatar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Animator>.NativeClassPtr, 100663340);
			Animator.NativeMethodInfoPtr_SetTriggerString_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Animator>.NativeClassPtr, 100663341);
			Animator.NativeMethodInfoPtr_ResetTriggerString_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Animator>.NativeClassPtr, 100663342);
			Animator.get_isOptimizableDelegateField = IL2CPP.ResolveICall<Animator.get_isOptimizableDelegate>("UnityEngine.Animator::get_isOptimizable");
			Animator.get_isRootPositionOrRotationControlledByCurvesDelegateField = IL2CPP.ResolveICall<Animator.get_isRootPositionOrRotationControlledByCurvesDelegate>("UnityEngine.Animator::get_isRootPositionOrRotationControlledByCurves");
			Animator.get_humanScaleDelegateField = IL2CPP.ResolveICall<Animator.get_humanScaleDelegate>("UnityEngine.Animator::get_humanScale");
			Animator.get_isInitializedDelegateField = IL2CPP.ResolveICall<Animator.get_isInitializedDelegate>("UnityEngine.Animator::get_isInitialized");
			Animator.get_applyRootMotionDelegateField = IL2CPP.ResolveICall<Animator.get_applyRootMotionDelegate>("UnityEngine.Animator::get_applyRootMotion");
			Animator.set_applyRootMotionDelegateField = IL2CPP.ResolveICall<Animator.set_applyRootMotionDelegate>("UnityEngine.Animator::set_applyRootMotion");
			Animator.get_linearVelocityBlendingDelegateField = IL2CPP.ResolveICall<Animator.get_linearVelocityBlendingDelegate>("UnityEngine.Animator::get_linearVelocityBlending");
			Animator.set_linearVelocityBlendingDelegateField = IL2CPP.ResolveICall<Animator.set_linearVelocityBlendingDelegate>("UnityEngine.Animator::set_linearVelocityBlending");
			Animator.get_updateModeDelegateField = IL2CPP.ResolveICall<Animator.get_updateModeDelegate>("UnityEngine.Animator::get_updateMode");
			Animator.set_updateModeDelegateField = IL2CPP.ResolveICall<Animator.set_updateModeDelegate>("UnityEngine.Animator::set_updateMode");
			Animator.get_hasTransformHierarchyDelegateField = IL2CPP.ResolveICall<Animator.get_hasTransformHierarchyDelegate>("UnityEngine.Animator::get_hasTransformHierarchy");
			Animator.get_allowConstantClipSamplingOptimizationDelegateField = IL2CPP.ResolveICall<Animator.get_allowConstantClipSamplingOptimizationDelegate>("UnityEngine.Animator::get_allowConstantClipSamplingOptimization");
			Animator.set_allowConstantClipSamplingOptimizationDelegateField = IL2CPP.ResolveICall<Animator.set_allowConstantClipSamplingOptimizationDelegate>("UnityEngine.Animator::set_allowConstantClipSamplingOptimization");
			Animator.get_gravityWeightDelegateField = IL2CPP.ResolveICall<Animator.get_gravityWeightDelegate>("UnityEngine.Animator::get_gravityWeight");
			Animator.GetGoalWeightPositionDelegateField = IL2CPP.ResolveICall<Animator.GetGoalWeightPositionDelegate>("UnityEngine.Animator::GetGoalWeightPosition");
			Animator.SetGoalWeightPositionDelegateField = IL2CPP.ResolveICall<Animator.SetGoalWeightPositionDelegate>("UnityEngine.Animator::SetGoalWeightPosition");
			Animator.GetGoalWeightRotationDelegateField = IL2CPP.ResolveICall<Animator.GetGoalWeightRotationDelegate>("UnityEngine.Animator::GetGoalWeightRotation");
			Animator.SetGoalWeightRotationDelegateField = IL2CPP.ResolveICall<Animator.SetGoalWeightRotationDelegate>("UnityEngine.Animator::SetGoalWeightRotation");
			Animator.GetHintWeightPositionDelegateField = IL2CPP.ResolveICall<Animator.GetHintWeightPositionDelegate>("UnityEngine.Animator::GetHintWeightPosition");
			Animator.SetHintWeightPositionDelegateField = IL2CPP.ResolveICall<Animator.SetHintWeightPositionDelegate>("UnityEngine.Animator::SetHintWeightPosition");
			Animator.SetLookAtWeightInternalDelegateField = IL2CPP.ResolveICall<Animator.SetLookAtWeightInternalDelegate>("UnityEngine.Animator::SetLookAtWeightInternal");
			Animator.GetBehaviourDelegateField = IL2CPP.ResolveICall<Animator.GetBehaviourDelegate>("UnityEngine.Animator::GetBehaviour");
			Animator.InternalGetBehavioursDelegateField = IL2CPP.ResolveICall<Animator.InternalGetBehavioursDelegate>("UnityEngine.Animator::InternalGetBehaviours");
			Animator.InternalGetBehavioursByKeyDelegateField = IL2CPP.ResolveICall<Animator.InternalGetBehavioursByKeyDelegate>("UnityEngine.Animator::InternalGetBehavioursByKey");
			Animator.get_stabilizeFeetDelegateField = IL2CPP.ResolveICall<Animator.get_stabilizeFeetDelegate>("UnityEngine.Animator::get_stabilizeFeet");
			Animator.set_stabilizeFeetDelegateField = IL2CPP.ResolveICall<Animator.set_stabilizeFeetDelegate>("UnityEngine.Animator::set_stabilizeFeet");
			Animator.get_layerCountDelegateField = IL2CPP.ResolveICall<Animator.get_layerCountDelegate>("UnityEngine.Animator::get_layerCount");
			Animator.GetLayerNameDelegateField = IL2CPP.ResolveICall<Animator.GetLayerNameDelegate>("UnityEngine.Animator::GetLayerName");
			Animator.GetLayerIndexDelegateField = IL2CPP.ResolveICall<Animator.GetLayerIndexDelegate>("UnityEngine.Animator::GetLayerIndex");
			Animator.GetLayerWeightDelegateField = IL2CPP.ResolveICall<Animator.GetLayerWeightDelegate>("UnityEngine.Animator::GetLayerWeight");
			Animator.SetLayerWeightDelegateField = IL2CPP.ResolveICall<Animator.SetLayerWeightDelegate>("UnityEngine.Animator::SetLayerWeight");
			Animator.GetAnimatorTransitionInfoDelegateField = IL2CPP.ResolveICall<Animator.GetAnimatorTransitionInfoDelegate>("UnityEngine.Animator::GetAnimatorTransitionInfo");
			Animator.GetAnimatorClipInfoCountDelegateField = IL2CPP.ResolveICall<Animator.GetAnimatorClipInfoCountDelegate>("UnityEngine.Animator::GetAnimatorClipInfoCount");
			Animator.GetCurrentAnimatorClipInfoDelegateField = IL2CPP.ResolveICall<Animator.GetCurrentAnimatorClipInfoDelegate>("UnityEngine.Animator::GetCurrentAnimatorClipInfo");
			Animator.GetNextAnimatorClipInfoDelegateField = IL2CPP.ResolveICall<Animator.GetNextAnimatorClipInfoDelegate>("UnityEngine.Animator::GetNextAnimatorClipInfo");
			Animator.GetAnimatorClipInfoInternalDelegateField = IL2CPP.ResolveICall<Animator.GetAnimatorClipInfoInternalDelegate>("UnityEngine.Animator::GetAnimatorClipInfoInternal");
			Animator.IsInTransitionDelegateField = IL2CPP.ResolveICall<Animator.IsInTransitionDelegate>("UnityEngine.Animator::IsInTransition");
			Animator.get_parametersDelegateField = IL2CPP.ResolveICall<Animator.get_parametersDelegate>("UnityEngine.Animator::get_parameters");
			Animator.get_parameterCountDelegateField = IL2CPP.ResolveICall<Animator.get_parameterCountDelegate>("UnityEngine.Animator::get_parameterCount");
			Animator.GetParameterInternalDelegateField = IL2CPP.ResolveICall<Animator.GetParameterInternalDelegate>("UnityEngine.Animator::GetParameterInternal");
			Animator.get_feetPivotActiveDelegateField = IL2CPP.ResolveICall<Animator.get_feetPivotActiveDelegate>("UnityEngine.Animator::get_feetPivotActive");
			Animator.set_feetPivotActiveDelegateField = IL2CPP.ResolveICall<Animator.set_feetPivotActiveDelegate>("UnityEngine.Animator::set_feetPivotActive");
			Animator.get_pivotWeightDelegateField = IL2CPP.ResolveICall<Animator.get_pivotWeightDelegate>("UnityEngine.Animator::get_pivotWeight");
			Animator.InterruptMatchTargetDelegateField = IL2CPP.ResolveICall<Animator.InterruptMatchTargetDelegate>("UnityEngine.Animator::InterruptMatchTarget");
			Animator.get_isMatchingTargetDelegateField = IL2CPP.ResolveICall<Animator.get_isMatchingTargetDelegate>("UnityEngine.Animator::get_isMatchingTarget");
			Animator.get_speedDelegateField = IL2CPP.ResolveICall<Animator.get_speedDelegate>("UnityEngine.Animator::get_speed");
			Animator.CrossFadeInFixedTimeDelegateField = IL2CPP.ResolveICall<Animator.CrossFadeInFixedTimeDelegate>("UnityEngine.Animator::CrossFadeInFixedTime");
			Animator.WriteDefaultValuesDelegateField = IL2CPP.ResolveICall<Animator.WriteDefaultValuesDelegate>("UnityEngine.Animator::WriteDefaultValues");
			Animator.CrossFadeDelegateField = IL2CPP.ResolveICall<Animator.CrossFadeDelegate>("UnityEngine.Animator::CrossFade");
			Animator.PlayInFixedTimeDelegateField = IL2CPP.ResolveICall<Animator.PlayInFixedTimeDelegate>("UnityEngine.Animator::PlayInFixedTime");
			Animator.SetTargetDelegateField = IL2CPP.ResolveICall<Animator.SetTargetDelegate>("UnityEngine.Animator::SetTarget");
			Animator.IsBoneTransformDelegateField = IL2CPP.ResolveICall<Animator.IsBoneTransformDelegate>("UnityEngine.Animator::IsBoneTransform");
			Animator.get_avatarRootDelegateField = IL2CPP.ResolveICall<Animator.get_avatarRootDelegate>("UnityEngine.Animator::get_avatarRoot");
			Animator.GetBoneTransformInternalDelegateField = IL2CPP.ResolveICall<Animator.GetBoneTransformInternalDelegate>("UnityEngine.Animator::GetBoneTransformInternal");
			Animator.get_cullingModeDelegateField = IL2CPP.ResolveICall<Animator.get_cullingModeDelegate>("UnityEngine.Animator::get_cullingMode");
			Animator.set_cullingModeDelegateField = IL2CPP.ResolveICall<Animator.set_cullingModeDelegate>("UnityEngine.Animator::set_cullingMode");
			Animator.StartPlaybackDelegateField = IL2CPP.ResolveICall<Animator.StartPlaybackDelegate>("UnityEngine.Animator::StartPlayback");
			Animator.get_playbackTimeDelegateField = IL2CPP.ResolveICall<Animator.get_playbackTimeDelegate>("UnityEngine.Animator::get_playbackTime");
			Animator.set_playbackTimeDelegateField = IL2CPP.ResolveICall<Animator.set_playbackTimeDelegate>("UnityEngine.Animator::set_playbackTime");
			Animator.StartRecordingDelegateField = IL2CPP.ResolveICall<Animator.StartRecordingDelegate>("UnityEngine.Animator::StartRecording");
			Animator.StopRecordingDelegateField = IL2CPP.ResolveICall<Animator.StopRecordingDelegate>("UnityEngine.Animator::StopRecording");
			Animator.GetRecorderStartTimeDelegateField = IL2CPP.ResolveICall<Animator.GetRecorderStartTimeDelegate>("UnityEngine.Animator::GetRecorderStartTime");
			Animator.GetRecorderStopTimeDelegateField = IL2CPP.ResolveICall<Animator.GetRecorderStopTimeDelegate>("UnityEngine.Animator::GetRecorderStopTime");
			Animator.get_recorderModeDelegateField = IL2CPP.ResolveICall<Animator.get_recorderModeDelegate>("UnityEngine.Animator::get_recorderMode");
			Animator.set_runtimeAnimatorControllerDelegateField = IL2CPP.ResolveICall<Animator.set_runtimeAnimatorControllerDelegate>("UnityEngine.Animator::set_runtimeAnimatorController");
			Animator.ClearInternalControllerPlayableDelegateField = IL2CPP.ResolveICall<Animator.ClearInternalControllerPlayableDelegate>("UnityEngine.Animator::ClearInternalControllerPlayable");
			Animator.HasStateDelegateField = IL2CPP.ResolveICall<Animator.HasStateDelegate>("UnityEngine.Animator::HasState");
			Animator.set_avatarDelegateField = IL2CPP.ResolveICall<Animator.set_avatarDelegate>("UnityEngine.Animator::set_avatar");
			Animator.GetStatsDelegateField = IL2CPP.ResolveICall<Animator.GetStatsDelegate>("UnityEngine.Animator::GetStats");
			Animator.GetCurrentGraphDelegateField = IL2CPP.ResolveICall<Animator.GetCurrentGraphDelegate>("UnityEngine.Animator::GetCurrentGraph");
			Animator.IsInIKPassDelegateField = IL2CPP.ResolveICall<Animator.IsInIKPassDelegate>("UnityEngine.Animator::IsInIKPass");
			Animator.SetFloatStringDelegateField = IL2CPP.ResolveICall<Animator.SetFloatStringDelegate>("UnityEngine.Animator::SetFloatString");
			Animator.SetFloatIDDelegateField = IL2CPP.ResolveICall<Animator.SetFloatIDDelegate>("UnityEngine.Animator::SetFloatID");
			Animator.GetFloatStringDelegateField = IL2CPP.ResolveICall<Animator.GetFloatStringDelegate>("UnityEngine.Animator::GetFloatString");
			Animator.GetFloatIDDelegateField = IL2CPP.ResolveICall<Animator.GetFloatIDDelegate>("UnityEngine.Animator::GetFloatID");
			Animator.SetBoolStringDelegateField = IL2CPP.ResolveICall<Animator.SetBoolStringDelegate>("UnityEngine.Animator::SetBoolString");
			Animator.SetBoolIDDelegateField = IL2CPP.ResolveICall<Animator.SetBoolIDDelegate>("UnityEngine.Animator::SetBoolID");
			Animator.GetBoolStringDelegateField = IL2CPP.ResolveICall<Animator.GetBoolStringDelegate>("UnityEngine.Animator::GetBoolString");
			Animator.GetBoolIDDelegateField = IL2CPP.ResolveICall<Animator.GetBoolIDDelegate>("UnityEngine.Animator::GetBoolID");
			Animator.SetIntegerStringDelegateField = IL2CPP.ResolveICall<Animator.SetIntegerStringDelegate>("UnityEngine.Animator::SetIntegerString");
			Animator.SetIntegerIDDelegateField = IL2CPP.ResolveICall<Animator.SetIntegerIDDelegate>("UnityEngine.Animator::SetIntegerID");
			Animator.GetIntegerStringDelegateField = IL2CPP.ResolveICall<Animator.GetIntegerStringDelegate>("UnityEngine.Animator::GetIntegerString");
			Animator.GetIntegerIDDelegateField = IL2CPP.ResolveICall<Animator.GetIntegerIDDelegate>("UnityEngine.Animator::GetIntegerID");
			Animator.SetTriggerIDDelegateField = IL2CPP.ResolveICall<Animator.SetTriggerIDDelegate>("UnityEngine.Animator::SetTriggerID");
			Animator.ResetTriggerIDDelegateField = IL2CPP.ResolveICall<Animator.ResetTriggerIDDelegate>("UnityEngine.Animator::ResetTriggerID");
			Animator.IsParameterControlledByCurveStringDelegateField = IL2CPP.ResolveICall<Animator.IsParameterControlledByCurveStringDelegate>("UnityEngine.Animator::IsParameterControlledByCurveString");
			Animator.IsParameterControlledByCurveIDDelegateField = IL2CPP.ResolveICall<Animator.IsParameterControlledByCurveIDDelegate>("UnityEngine.Animator::IsParameterControlledByCurveID");
			Animator.SetFloatStringDampDelegateField = IL2CPP.ResolveICall<Animator.SetFloatStringDampDelegate>("UnityEngine.Animator::SetFloatStringDamp");
			Animator.SetFloatIDDampDelegateField = IL2CPP.ResolveICall<Animator.SetFloatIDDampDelegate>("UnityEngine.Animator::SetFloatIDDamp");
			Animator.get_layersAffectMassCenterDelegateField = IL2CPP.ResolveICall<Animator.get_layersAffectMassCenterDelegate>("UnityEngine.Animator::get_layersAffectMassCenter");
			Animator.set_layersAffectMassCenterDelegateField = IL2CPP.ResolveICall<Animator.set_layersAffectMassCenterDelegate>("UnityEngine.Animator::set_layersAffectMassCenter");
			Animator.get_leftFeetBottomHeightDelegateField = IL2CPP.ResolveICall<Animator.get_leftFeetBottomHeightDelegate>("UnityEngine.Animator::get_leftFeetBottomHeight");
			Animator.get_rightFeetBottomHeightDelegateField = IL2CPP.ResolveICall<Animator.get_rightFeetBottomHeightDelegate>("UnityEngine.Animator::get_rightFeetBottomHeight");
			Animator.get_supportsOnAnimatorMoveDelegateField = IL2CPP.ResolveICall<Animator.get_supportsOnAnimatorMoveDelegate>("UnityEngine.Animator::get_supportsOnAnimatorMove");
			Animator.OnUpdateModeChangedDelegateField = IL2CPP.ResolveICall<Animator.OnUpdateModeChangedDelegate>("UnityEngine.Animator::OnUpdateModeChanged");
			Animator.OnCullingModeChangedDelegateField = IL2CPP.ResolveICall<Animator.OnCullingModeChangedDelegate>("UnityEngine.Animator::OnCullingModeChanged");
			Animator.WriteDefaultPoseDelegateField = IL2CPP.ResolveICall<Animator.WriteDefaultPoseDelegate>("UnityEngine.Animator::WriteDefaultPose");
			Animator.UpdateDelegateField = IL2CPP.ResolveICall<Animator.UpdateDelegate>("UnityEngine.Animator::Update");
			Animator.RebindDelegateField = IL2CPP.ResolveICall<Animator.RebindDelegate>("UnityEngine.Animator::Rebind");
			Animator.ApplyBuiltinRootMotionDelegateField = IL2CPP.ResolveICall<Animator.ApplyBuiltinRootMotionDelegate>("UnityEngine.Animator::ApplyBuiltinRootMotion");
			Animator.EvaluateControllerDelegateField = IL2CPP.ResolveICall<Animator.EvaluateControllerDelegate>("UnityEngine.Animator::EvaluateController");
			Animator.GetAnimatorStateNameDelegateField = IL2CPP.ResolveICall<Animator.GetAnimatorStateNameDelegate>("UnityEngine.Animator::GetAnimatorStateName");
			Animator.ResolveHashDelegateField = IL2CPP.ResolveICall<Animator.ResolveHashDelegate>("UnityEngine.Animator::ResolveHash");
			Animator.get_logWarningsDelegateField = IL2CPP.ResolveICall<Animator.get_logWarningsDelegate>("UnityEngine.Animator::get_logWarnings");
			Animator.set_logWarningsDelegateField = IL2CPP.ResolveICall<Animator.set_logWarningsDelegate>("UnityEngine.Animator::set_logWarnings");
			Animator.get_fireEventsDelegateField = IL2CPP.ResolveICall<Animator.get_fireEventsDelegate>("UnityEngine.Animator::get_fireEvents");
			Animator.set_fireEventsDelegateField = IL2CPP.ResolveICall<Animator.set_fireEventsDelegate>("UnityEngine.Animator::set_fireEvents");
			Animator.get_keepAnimatorStateOnDisableDelegateField = IL2CPP.ResolveICall<Animator.get_keepAnimatorStateOnDisableDelegate>("UnityEngine.Animator::get_keepAnimatorStateOnDisable");
			Animator.set_keepAnimatorStateOnDisableDelegateField = IL2CPP.ResolveICall<Animator.set_keepAnimatorStateOnDisableDelegate>("UnityEngine.Animator::set_keepAnimatorStateOnDisable");
			Animator.get_writeDefaultValuesOnDisableDelegateField = IL2CPP.ResolveICall<Animator.get_writeDefaultValuesOnDisableDelegate>("UnityEngine.Animator::get_writeDefaultValuesOnDisable");
			Animator.set_writeDefaultValuesOnDisableDelegateField = IL2CPP.ResolveICall<Animator.set_writeDefaultValuesOnDisableDelegate>("UnityEngine.Animator::set_writeDefaultValuesOnDisable");
			Animator.get_deltaPosition_InjectedDelegateField = IL2CPP.ResolveICall<Animator.get_deltaPosition_InjectedDelegate>("UnityEngine.Animator::get_deltaPosition_Injected");
			Animator.get_deltaRotation_InjectedDelegateField = IL2CPP.ResolveICall<Animator.get_deltaRotation_InjectedDelegate>("UnityEngine.Animator::get_deltaRotation_Injected");
			Animator.get_velocity_InjectedDelegateField = IL2CPP.ResolveICall<Animator.get_velocity_InjectedDelegate>("UnityEngine.Animator::get_velocity_Injected");
			Animator.get_angularVelocity_InjectedDelegateField = IL2CPP.ResolveICall<Animator.get_angularVelocity_InjectedDelegate>("UnityEngine.Animator::get_angularVelocity_Injected");
			Animator.get_rootPosition_InjectedDelegateField = IL2CPP.ResolveICall<Animator.get_rootPosition_InjectedDelegate>("UnityEngine.Animator::get_rootPosition_Injected");
			Animator.set_rootPosition_InjectedDelegateField = IL2CPP.ResolveICall<Animator.set_rootPosition_InjectedDelegate>("UnityEngine.Animator::set_rootPosition_Injected");
			Animator.get_rootRotation_InjectedDelegateField = IL2CPP.ResolveICall<Animator.get_rootRotation_InjectedDelegate>("UnityEngine.Animator::get_rootRotation_Injected");
			Animator.set_rootRotation_InjectedDelegateField = IL2CPP.ResolveICall<Animator.set_rootRotation_InjectedDelegate>("UnityEngine.Animator::set_rootRotation_Injected");
			Animator.get_bodyPositionInternal_InjectedDelegateField = IL2CPP.ResolveICall<Animator.get_bodyPositionInternal_InjectedDelegate>("UnityEngine.Animator::get_bodyPositionInternal_Injected");
			Animator.set_bodyPositionInternal_InjectedDelegateField = IL2CPP.ResolveICall<Animator.set_bodyPositionInternal_InjectedDelegate>("UnityEngine.Animator::set_bodyPositionInternal_Injected");
			Animator.get_bodyRotationInternal_InjectedDelegateField = IL2CPP.ResolveICall<Animator.get_bodyRotationInternal_InjectedDelegate>("UnityEngine.Animator::get_bodyRotationInternal_Injected");
			Animator.set_bodyRotationInternal_InjectedDelegateField = IL2CPP.ResolveICall<Animator.set_bodyRotationInternal_InjectedDelegate>("UnityEngine.Animator::set_bodyRotationInternal_Injected");
			Animator.GetGoalPosition_InjectedDelegateField = IL2CPP.ResolveICall<Animator.GetGoalPosition_InjectedDelegate>("UnityEngine.Animator::GetGoalPosition_Injected");
			Animator.SetGoalPosition_InjectedDelegateField = IL2CPP.ResolveICall<Animator.SetGoalPosition_InjectedDelegate>("UnityEngine.Animator::SetGoalPosition_Injected");
			Animator.GetGoalRotation_InjectedDelegateField = IL2CPP.ResolveICall<Animator.GetGoalRotation_InjectedDelegate>("UnityEngine.Animator::GetGoalRotation_Injected");
			Animator.SetGoalRotation_InjectedDelegateField = IL2CPP.ResolveICall<Animator.SetGoalRotation_InjectedDelegate>("UnityEngine.Animator::SetGoalRotation_Injected");
			Animator.GetHintPosition_InjectedDelegateField = IL2CPP.ResolveICall<Animator.GetHintPosition_InjectedDelegate>("UnityEngine.Animator::GetHintPosition_Injected");
			Animator.SetHintPosition_InjectedDelegateField = IL2CPP.ResolveICall<Animator.SetHintPosition_InjectedDelegate>("UnityEngine.Animator::SetHintPosition_Injected");
			Animator.SetLookAtPositionInternal_InjectedDelegateField = IL2CPP.ResolveICall<Animator.SetLookAtPositionInternal_InjectedDelegate>("UnityEngine.Animator::SetLookAtPositionInternal_Injected");
			Animator.SetBoneLocalRotationInternal_InjectedDelegateField = IL2CPP.ResolveICall<Animator.SetBoneLocalRotationInternal_InjectedDelegate>("UnityEngine.Animator::SetBoneLocalRotationInternal_Injected");
			Animator.get_pivotPosition_InjectedDelegateField = IL2CPP.ResolveICall<Animator.get_pivotPosition_InjectedDelegate>("UnityEngine.Animator::get_pivotPosition_Injected");
			Animator.MatchTarget_InjectedDelegateField = IL2CPP.ResolveICall<Animator.MatchTarget_InjectedDelegate>("UnityEngine.Animator::MatchTarget_Injected");
			Animator.get_targetPosition_InjectedDelegateField = IL2CPP.ResolveICall<Animator.get_targetPosition_InjectedDelegate>("UnityEngine.Animator::get_targetPosition_Injected");
			Animator.get_targetRotation_InjectedDelegateField = IL2CPP.ResolveICall<Animator.get_targetRotation_InjectedDelegate>("UnityEngine.Animator::get_targetRotation_Injected");
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000051E5 File Offset: 0x000033E5
		public Animator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000103 RID: 259 RVA: 0x000051EE File Offset: 0x000033EE
		public bool isOptimizable
		{
			get
			{
				return Animator.get_isOptimizableDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00005200 File Offset: 0x00003400
		public bool isRootPositionOrRotationControlledByCurves
		{
			get
			{
				return Animator.get_isRootPositionOrRotationControlledByCurvesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00005212 File Offset: 0x00003412
		public float humanScale
		{
			get
			{
				return Animator.get_humanScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00005224 File Offset: 0x00003424
		public bool isInitialized
		{
			get
			{
				return Animator.get_isInitializedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00005238 File Offset: 0x00003438
		public float GetFloat(string name)
		{
			return this.GetFloatString(name);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00005254 File Offset: 0x00003454
		public float GetFloat(int id)
		{
			return this.GetFloatID(id);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000526D File Offset: 0x0000346D
		public void SetFloat(string name, float value)
		{
			this.SetFloatString(name, value);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00005279 File Offset: 0x00003479
		public void SetFloat(string name, float value, float dampTime, float deltaTime)
		{
			this.SetFloatStringDamp(name, value, dampTime, deltaTime);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00005288 File Offset: 0x00003488
		public void SetFloat(int id, float value)
		{
			this.SetFloatID(id, value);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00005294 File Offset: 0x00003494
		public void SetFloat(int id, float value, float dampTime, float deltaTime)
		{
			this.SetFloatIDDamp(id, value, dampTime, deltaTime);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000052A4 File Offset: 0x000034A4
		public bool GetBool(string name)
		{
			return this.GetBoolString(name);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x000052C0 File Offset: 0x000034C0
		public bool GetBool(int id)
		{
			return this.GetBoolID(id);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000052D9 File Offset: 0x000034D9
		public void SetBool(string name, bool value)
		{
			this.SetBoolString(name, value);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000052E5 File Offset: 0x000034E5
		public void SetBool(int id, bool value)
		{
			this.SetBoolID(id, value);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000052F4 File Offset: 0x000034F4
		public int GetInteger(string name)
		{
			return this.GetIntegerString(name);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00005310 File Offset: 0x00003510
		public int GetInteger(int id)
		{
			return this.GetIntegerID(id);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00005329 File Offset: 0x00003529
		public void SetInteger(string name, int value)
		{
			this.SetIntegerString(name, value);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00005335 File Offset: 0x00003535
		public void SetInteger(int id, int value)
		{
			this.SetIntegerID(id, value);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00005341 File Offset: 0x00003541
		public void SetTrigger(int id)
		{
			this.SetTriggerID(id);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0000534C File Offset: 0x0000354C
		public void ResetTrigger(int id)
		{
			this.ResetTriggerID(id);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00005358 File Offset: 0x00003558
		public bool IsParameterControlledByCurve(string name)
		{
			return this.IsParameterControlledByCurveString(name);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00005374 File Offset: 0x00003574
		public bool IsParameterControlledByCurve(int id)
		{
			return this.IsParameterControlledByCurveID(id);
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00005390 File Offset: 0x00003590
		public Vector3 deltaPosition
		{
			get
			{
				Vector3 vector;
				this.get_deltaPosition_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600011A RID: 282 RVA: 0x000053A8 File Offset: 0x000035A8
		public Quaternion deltaRotation
		{
			get
			{
				Quaternion quaternion;
				this.get_deltaRotation_Injected(out quaternion);
				return quaternion;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600011B RID: 283 RVA: 0x000053C0 File Offset: 0x000035C0
		public Vector3 velocity
		{
			get
			{
				Vector3 vector;
				this.get_velocity_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600011C RID: 284 RVA: 0x000053D8 File Offset: 0x000035D8
		public Vector3 angularVelocity
		{
			get
			{
				Vector3 vector;
				this.get_angularVelocity_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600011D RID: 285 RVA: 0x000053F0 File Offset: 0x000035F0
		// (set) Token: 0x0600011E RID: 286 RVA: 0x00005406 File Offset: 0x00003606
		public Vector3 rootPosition
		{
			get
			{
				Vector3 vector;
				this.get_rootPosition_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_rootPosition_Injected(ref value);
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00005410 File Offset: 0x00003610
		// (set) Token: 0x06000120 RID: 288 RVA: 0x00005426 File Offset: 0x00003626
		public Quaternion rootRotation
		{
			get
			{
				Quaternion quaternion;
				this.get_rootRotation_Injected(out quaternion);
				return quaternion;
			}
			set
			{
				this.set_rootRotation_Injected(ref value);
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00005430 File Offset: 0x00003630
		// (set) Token: 0x06000122 RID: 290 RVA: 0x00005442 File Offset: 0x00003642
		public bool applyRootMotion
		{
			get
			{
				return Animator.get_applyRootMotionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Animator.set_applyRootMotionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00005458 File Offset: 0x00003658
		// (set) Token: 0x06000124 RID: 292 RVA: 0x0000546A File Offset: 0x0000366A
		public bool linearVelocityBlending
		{
			get
			{
				return Animator.get_linearVelocityBlendingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Animator.set_linearVelocityBlendingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00005480 File Offset: 0x00003680
		// (set) Token: 0x06000126 RID: 294 RVA: 0x0000549B File Offset: 0x0000369B
		public bool animatePhysics
		{
			get
			{
				return this.updateMode == AnimatorUpdateMode.AnimatePhysics;
			}
			set
			{
				this.updateMode = (value ? AnimatorUpdateMode.AnimatePhysics : AnimatorUpdateMode.Normal);
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000127 RID: 295 RVA: 0x000054AC File Offset: 0x000036AC
		// (set) Token: 0x06000128 RID: 296 RVA: 0x000054BE File Offset: 0x000036BE
		public AnimatorUpdateMode updateMode
		{
			get
			{
				return Animator.get_updateModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Animator.set_updateModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000129 RID: 297 RVA: 0x000054D4 File Offset: 0x000036D4
		public bool hasTransformHierarchy
		{
			get
			{
				return Animator.get_hasTransformHierarchyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600012A RID: 298 RVA: 0x000054E6 File Offset: 0x000036E6
		// (set) Token: 0x0600012B RID: 299 RVA: 0x000054F8 File Offset: 0x000036F8
		public bool allowConstantClipSamplingOptimization
		{
			get
			{
				return Animator.get_allowConstantClipSamplingOptimizationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Animator.set_allowConstantClipSamplingOptimizationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600012C RID: 300 RVA: 0x0000550E File Offset: 0x0000370E
		public float gravityWeight
		{
			get
			{
				return Animator.get_gravityWeightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00005520 File Offset: 0x00003720
		// (set) Token: 0x0600012E RID: 302 RVA: 0x0000553F File Offset: 0x0000373F
		public Vector3 bodyPosition
		{
			get
			{
				this.CheckIfInIKPass();
				return this.bodyPositionInternal;
			}
			set
			{
				this.CheckIfInIKPass();
				this.bodyPositionInternal = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00005554 File Offset: 0x00003754
		// (set) Token: 0x06000130 RID: 304 RVA: 0x0000556A File Offset: 0x0000376A
		public Vector3 bodyPositionInternal
		{
			get
			{
				Vector3 vector;
				this.get_bodyPositionInternal_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_bodyPositionInternal_Injected(ref value);
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00005574 File Offset: 0x00003774
		// (set) Token: 0x06000132 RID: 306 RVA: 0x00005593 File Offset: 0x00003793
		public Quaternion bodyRotation
		{
			get
			{
				this.CheckIfInIKPass();
				return this.bodyRotationInternal;
			}
			set
			{
				this.CheckIfInIKPass();
				this.bodyRotationInternal = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000133 RID: 307 RVA: 0x000055A8 File Offset: 0x000037A8
		// (set) Token: 0x06000134 RID: 308 RVA: 0x000055BE File Offset: 0x000037BE
		public Quaternion bodyRotationInternal
		{
			get
			{
				Quaternion quaternion;
				this.get_bodyRotationInternal_Injected(out quaternion);
				return quaternion;
			}
			set
			{
				this.set_bodyRotationInternal_Injected(ref value);
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000055C8 File Offset: 0x000037C8
		public Vector3 GetIKPosition(AvatarIKGoal goal)
		{
			this.CheckIfInIKPass();
			return this.GetGoalPosition(goal);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000055E8 File Offset: 0x000037E8
		public Vector3 GetGoalPosition(AvatarIKGoal goal)
		{
			Vector3 vector;
			this.GetGoalPosition_Injected(goal, out vector);
			return vector;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x000055FF File Offset: 0x000037FF
		public void SetIKPosition(AvatarIKGoal goal, Vector3 goalPosition)
		{
			this.CheckIfInIKPass();
			this.SetGoalPosition(goal, goalPosition);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00005612 File Offset: 0x00003812
		public void SetGoalPosition(AvatarIKGoal goal, Vector3 goalPosition)
		{
			this.SetGoalPosition_Injected(goal, ref goalPosition);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00005620 File Offset: 0x00003820
		public Quaternion GetIKRotation(AvatarIKGoal goal)
		{
			this.CheckIfInIKPass();
			return this.GetGoalRotation(goal);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00005640 File Offset: 0x00003840
		public Quaternion GetGoalRotation(AvatarIKGoal goal)
		{
			Quaternion quaternion;
			this.GetGoalRotation_Injected(goal, out quaternion);
			return quaternion;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00005657 File Offset: 0x00003857
		public void SetIKRotation(AvatarIKGoal goal, Quaternion goalRotation)
		{
			this.CheckIfInIKPass();
			this.SetGoalRotation(goal, goalRotation);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000566A File Offset: 0x0000386A
		public void SetGoalRotation(AvatarIKGoal goal, Quaternion goalRotation)
		{
			this.SetGoalRotation_Injected(goal, ref goalRotation);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00005678 File Offset: 0x00003878
		public float GetIKPositionWeight(AvatarIKGoal goal)
		{
			this.CheckIfInIKPass();
			return this.GetGoalWeightPosition(goal);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00005698 File Offset: 0x00003898
		public float GetGoalWeightPosition(AvatarIKGoal goal)
		{
			return Animator.GetGoalWeightPositionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), goal);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x000056AE File Offset: 0x000038AE
		public void SetIKPositionWeight(AvatarIKGoal goal, float value)
		{
			this.CheckIfInIKPass();
			this.SetGoalWeightPosition(goal, value);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000056C1 File Offset: 0x000038C1
		public void SetGoalWeightPosition(AvatarIKGoal goal, float value)
		{
			Animator.SetGoalWeightPositionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), goal, value);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000056DC File Offset: 0x000038DC
		public float GetIKRotationWeight(AvatarIKGoal goal)
		{
			this.CheckIfInIKPass();
			return this.GetGoalWeightRotation(goal);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x000056FC File Offset: 0x000038FC
		public float GetGoalWeightRotation(AvatarIKGoal goal)
		{
			return Animator.GetGoalWeightRotationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), goal);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00005712 File Offset: 0x00003912
		public void SetIKRotationWeight(AvatarIKGoal goal, float value)
		{
			this.CheckIfInIKPass();
			this.SetGoalWeightRotation(goal, value);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00005725 File Offset: 0x00003925
		public void SetGoalWeightRotation(AvatarIKGoal goal, float value)
		{
			Animator.SetGoalWeightRotationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), goal, value);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00005740 File Offset: 0x00003940
		public Vector3 GetIKHintPosition(AvatarIKHint hint)
		{
			this.CheckIfInIKPass();
			return this.GetHintPosition(hint);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00005760 File Offset: 0x00003960
		public Vector3 GetHintPosition(AvatarIKHint hint)
		{
			Vector3 vector;
			this.GetHintPosition_Injected(hint, out vector);
			return vector;
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00005777 File Offset: 0x00003977
		public void SetIKHintPosition(AvatarIKHint hint, Vector3 hintPosition)
		{
			this.CheckIfInIKPass();
			this.SetHintPosition(hint, hintPosition);
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000578A File Offset: 0x0000398A
		public void SetHintPosition(AvatarIKHint hint, Vector3 hintPosition)
		{
			this.SetHintPosition_Injected(hint, ref hintPosition);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00005798 File Offset: 0x00003998
		public float GetIKHintPositionWeight(AvatarIKHint hint)
		{
			this.CheckIfInIKPass();
			return this.GetHintWeightPosition(hint);
		}

		// Token: 0x0600014A RID: 330 RVA: 0x000057B8 File Offset: 0x000039B8
		public float GetHintWeightPosition(AvatarIKHint hint)
		{
			return Animator.GetHintWeightPositionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), hint);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x000057CE File Offset: 0x000039CE
		public void SetIKHintPositionWeight(AvatarIKHint hint, float value)
		{
			this.CheckIfInIKPass();
			this.SetHintWeightPosition(hint, value);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x000057E1 File Offset: 0x000039E1
		public void SetHintWeightPosition(AvatarIKHint hint, float value)
		{
			Animator.SetHintWeightPositionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), hint, value);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x000057FB File Offset: 0x000039FB
		public void SetLookAtPosition(Vector3 lookAtPosition)
		{
			this.CheckIfInIKPass();
			this.SetLookAtPositionInternal(lookAtPosition);
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000580D File Offset: 0x00003A0D
		public void SetLookAtPositionInternal(Vector3 lookAtPosition)
		{
			this.SetLookAtPositionInternal_Injected(ref lookAtPosition);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00005817 File Offset: 0x00003A17
		public void SetLookAtWeight(float weight)
		{
			this.CheckIfInIKPass();
			this.SetLookAtWeightInternal(weight, 0f, 1f, 0f, 0.5f);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000583D File Offset: 0x00003A3D
		public void SetLookAtWeight(float weight, float bodyWeight)
		{
			this.CheckIfInIKPass();
			this.SetLookAtWeightInternal(weight, bodyWeight, 1f, 0f, 0.5f);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000585F File Offset: 0x00003A5F
		public void SetLookAtWeight(float weight, float bodyWeight, float headWeight)
		{
			this.CheckIfInIKPass();
			this.SetLookAtWeightInternal(weight, bodyWeight, headWeight, 0f, 0.5f);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000587D File Offset: 0x00003A7D
		public void SetLookAtWeight(float weight, float bodyWeight, float headWeight, float eyesWeight)
		{
			this.CheckIfInIKPass();
			this.SetLookAtWeightInternal(weight, bodyWeight, headWeight, eyesWeight, 0.5f);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00005898 File Offset: 0x00003A98
		public void SetLookAtWeight(float weight, float bodyWeight, float headWeight, float eyesWeight, float clampWeight)
		{
			this.CheckIfInIKPass();
			this.SetLookAtWeightInternal(weight, bodyWeight, headWeight, eyesWeight, clampWeight);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x000058B0 File Offset: 0x00003AB0
		public void SetLookAtWeightInternal(float weight, float bodyWeight, float headWeight, float eyesWeight, float clampWeight)
		{
			Animator.SetLookAtWeightInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), weight, bodyWeight, headWeight, eyesWeight, clampWeight);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x000058D6 File Offset: 0x00003AD6
		public void SetBoneLocalRotation(HumanBodyBones humanBoneId, Quaternion rotation)
		{
			this.CheckIfInIKPass();
			this.SetBoneLocalRotationInternal(HumanTrait.GetBoneIndexFromMono((int)humanBoneId), rotation);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x000058EE File Offset: 0x00003AEE
		public void SetBoneLocalRotationInternal(int humanBoneId, Quaternion rotation)
		{
			this.SetBoneLocalRotationInternal_Injected(humanBoneId, ref rotation);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x000058FC File Offset: 0x00003AFC
		public ScriptableObject GetBehaviour(Type type)
		{
			IntPtr intPtr = Animator.GetBehaviourDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(type));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptableObject>(intPtr2) : null;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0000593C File Offset: 0x00003B3C
		public Il2CppReferenceArray<ScriptableObject> InternalGetBehaviours(Type type)
		{
			IntPtr intPtr = Animator.InternalGetBehavioursDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(type));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ScriptableObject>>(intPtr2) : null;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000597C File Offset: 0x00003B7C
		public Il2CppReferenceArray<StateMachineBehaviour> GetBehaviours(int fullPathHash, int layerIndex)
		{
			return this.InternalGetBehavioursByKey(fullPathHash, layerIndex, Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<StateMachineBehaviour>())).TryCast<Il2CppReferenceArray<StateMachineBehaviour>>();
		}

		// Token: 0x0600015A RID: 346 RVA: 0x000059A8 File Offset: 0x00003BA8
		public Il2CppReferenceArray<ScriptableObject> InternalGetBehavioursByKey(int fullPathHash, int layerIndex, Type type)
		{
			IntPtr intPtr = Animator.InternalGetBehavioursByKeyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), fullPathHash, layerIndex, IL2CPP.Il2CppObjectBaseToPtr(type));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ScriptableObject>>(intPtr2) : null;
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600015B RID: 347 RVA: 0x000059EE File Offset: 0x00003BEE
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00005A00 File Offset: 0x00003C00
		public bool stabilizeFeet
		{
			get
			{
				return Animator.get_stabilizeFeetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Animator.set_stabilizeFeetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00005A16 File Offset: 0x00003C16
		public int layerCount
		{
			get
			{
				return Animator.get_layerCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00005A28 File Offset: 0x00003C28
		public string GetLayerName(int layerIndex)
		{
			IntPtr intPtr = Animator.GetLayerNameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), layerIndex);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00005A56 File Offset: 0x00003C56
		public int GetLayerIndex(string layerName)
		{
			return Animator.GetLayerIndexDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(layerName));
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00005A71 File Offset: 0x00003C71
		public float GetLayerWeight(int layerIndex)
		{
			return Animator.GetLayerWeightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), layerIndex);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00005A87 File Offset: 0x00003C87
		public void SetLayerWeight(int layerIndex, float weight)
		{
			Animator.SetLayerWeightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), layerIndex, weight);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00005AA4 File Offset: 0x00003CA4
		public AnimatorStateInfo GetNextAnimatorStateInfo(int layerIndex)
		{
			AnimatorStateInfo animatorStateInfo;
			this.GetAnimatorStateInfo(layerIndex, StateInfoIndex.NextState, out animatorStateInfo);
			return animatorStateInfo;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00005AC2 File Offset: 0x00003CC2
		public void GetAnimatorTransitionInfo(int layerIndex, out AnimatorTransitionInfo info)
		{
			Animator.GetAnimatorTransitionInfoDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), layerIndex, out info);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00005ADC File Offset: 0x00003CDC
		public AnimatorTransitionInfo GetAnimatorTransitionInfo(int layerIndex)
		{
			AnimatorTransitionInfo animatorTransitionInfo;
			this.GetAnimatorTransitionInfo(layerIndex, out animatorTransitionInfo);
			return animatorTransitionInfo;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00005AF9 File Offset: 0x00003CF9
		public int GetAnimatorClipInfoCount(int layerIndex, bool current)
		{
			return Animator.GetAnimatorClipInfoCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), layerIndex, current);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00005B14 File Offset: 0x00003D14
		public int GetCurrentAnimatorClipInfoCount(int layerIndex)
		{
			return this.GetAnimatorClipInfoCount(layerIndex, true);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00005B30 File Offset: 0x00003D30
		public int GetNextAnimatorClipInfoCount(int layerIndex)
		{
			return this.GetAnimatorClipInfoCount(layerIndex, false);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00005B4C File Offset: 0x00003D4C
		public Il2CppStructArray<AnimatorClipInfo> GetCurrentAnimatorClipInfo(int layerIndex)
		{
			IntPtr intPtr = Animator.GetCurrentAnimatorClipInfoDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), layerIndex);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<AnimatorClipInfo>>(intPtr2) : null;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00005B88 File Offset: 0x00003D88
		public Il2CppStructArray<AnimatorClipInfo> GetNextAnimatorClipInfo(int layerIndex)
		{
			IntPtr intPtr = Animator.GetNextAnimatorClipInfoDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), layerIndex);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<AnimatorClipInfo>>(intPtr2) : null;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00005BC4 File Offset: 0x00003DC4
		public void GetCurrentAnimatorClipInfo(int layerIndex, List<AnimatorClipInfo> clips)
		{
			bool flag = clips == null;
			if (flag)
			{
				throw new ArgumentNullException("clips");
			}
			this.GetAnimatorClipInfoInternal(layerIndex, true, clips);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00005BEF File Offset: 0x00003DEF
		public void GetAnimatorClipInfoInternal(int layerIndex, bool isCurrent, Object clips)
		{
			Animator.GetAnimatorClipInfoInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), layerIndex, isCurrent, IL2CPP.Il2CppObjectBaseToPtr(clips));
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00005C14 File Offset: 0x00003E14
		public void GetNextAnimatorClipInfo(int layerIndex, List<AnimatorClipInfo> clips)
		{
			bool flag = clips == null;
			if (flag)
			{
				throw new ArgumentNullException("clips");
			}
			this.GetAnimatorClipInfoInternal(layerIndex, false, clips);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00005C3F File Offset: 0x00003E3F
		public bool IsInTransition(int layerIndex)
		{
			return Animator.IsInTransitionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), layerIndex);
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00005C58 File Offset: 0x00003E58
		public Il2CppReferenceArray<AnimatorControllerParameter> parameters
		{
			get
			{
				IntPtr intPtr = Animator.get_parametersDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AnimatorControllerParameter>>(intPtr2) : null;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600016F RID: 367 RVA: 0x00005C8D File Offset: 0x00003E8D
		public int parameterCount
		{
			get
			{
				return Animator.get_parameterCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00005CA0 File Offset: 0x00003EA0
		public AnimatorControllerParameter GetParameterInternal(int index)
		{
			IntPtr intPtr = Animator.GetParameterInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimatorControllerParameter>(intPtr2) : null;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00005CD9 File Offset: 0x00003ED9
		public AnimatorControllerParameter GetParameter(int index)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00005CE6 File Offset: 0x00003EE6
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00005CF8 File Offset: 0x00003EF8
		public float feetPivotActive
		{
			get
			{
				return Animator.get_feetPivotActiveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Animator.set_feetPivotActiveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00005D0E File Offset: 0x00003F0E
		public float pivotWeight
		{
			get
			{
				return Animator.get_pivotWeightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000175 RID: 373 RVA: 0x00005D20 File Offset: 0x00003F20
		public Vector3 pivotPosition
		{
			get
			{
				Vector3 vector;
				this.get_pivotPosition_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00005D36 File Offset: 0x00003F36
		public void MatchTarget(Vector3 matchPosition, Quaternion matchRotation, int targetBodyPart, MatchTargetWeightMask weightMask, float startNormalizedTime, float targetNormalizedTime, bool completeMatch)
		{
			this.MatchTarget_Injected(ref matchPosition, ref matchRotation, targetBodyPart, ref weightMask, startNormalizedTime, targetNormalizedTime, completeMatch);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00005D4B File Offset: 0x00003F4B
		public void MatchTarget(Vector3 matchPosition, Quaternion matchRotation, AvatarTarget targetBodyPart, MatchTargetWeightMask weightMask, float startNormalizedTime)
		{
			this.MatchTarget(matchPosition, matchRotation, (int)targetBodyPart, weightMask, startNormalizedTime, 1f, true);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00005D62 File Offset: 0x00003F62
		public void MatchTarget(Vector3 matchPosition, Quaternion matchRotation, AvatarTarget targetBodyPart, MatchTargetWeightMask weightMask, float startNormalizedTime, float targetNormalizedTime)
		{
			this.MatchTarget(matchPosition, matchRotation, (int)targetBodyPart, weightMask, startNormalizedTime, targetNormalizedTime, true);
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00005D76 File Offset: 0x00003F76
		public void MatchTarget(Vector3 matchPosition, Quaternion matchRotation, AvatarTarget targetBodyPart, MatchTargetWeightMask weightMask, float startNormalizedTime, float targetNormalizedTime, bool completeMatch)
		{
			this.MatchTarget(matchPosition, matchRotation, (int)targetBodyPart, weightMask, startNormalizedTime, targetNormalizedTime, completeMatch);
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00005D8B File Offset: 0x00003F8B
		public void InterruptMatchTarget()
		{
			this.InterruptMatchTarget(true);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00005D96 File Offset: 0x00003F96
		public void InterruptMatchTarget(bool completeMatch)
		{
			Animator.InterruptMatchTargetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), completeMatch);
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00005DAC File Offset: 0x00003FAC
		public bool isMatchingTarget
		{
			get
			{
				return Animator.get_isMatchingTargetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00005DD0 File Offset: 0x00003FD0
		public void ForceStateNormalizedTime(float normalizedTime)
		{
			this.Play(0, 0, normalizedTime);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00005DE0 File Offset: 0x00003FE0
		public void CrossFadeInFixedTime(string stateName, float fixedTransitionDuration)
		{
			float num = 0f;
			float num2 = 0f;
			int num3 = -1;
			this.CrossFadeInFixedTime(Animator.StringToHash(stateName), fixedTransitionDuration, num3, num2, num);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00005E10 File Offset: 0x00004010
		public void CrossFadeInFixedTime(string stateName, float fixedTransitionDuration, int layer)
		{
			float num = 0f;
			float num2 = 0f;
			this.CrossFadeInFixedTime(Animator.StringToHash(stateName), fixedTransitionDuration, layer, num2, num);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00005E3C File Offset: 0x0000403C
		public void CrossFadeInFixedTime(string stateName, float fixedTransitionDuration, int layer, float fixedTimeOffset)
		{
			float num = 0f;
			this.CrossFadeInFixedTime(Animator.StringToHash(stateName), fixedTransitionDuration, layer, fixedTimeOffset, num);
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00005E62 File Offset: 0x00004062
		public void CrossFadeInFixedTime(string stateName, float fixedTransitionDuration, int layer, float fixedTimeOffset, float normalizedTransitionTime)
		{
			this.CrossFadeInFixedTime(Animator.StringToHash(stateName), fixedTransitionDuration, layer, fixedTimeOffset, normalizedTransitionTime);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00005E78 File Offset: 0x00004078
		public void CrossFadeInFixedTime(int stateHashName, float fixedTransitionDuration, int layer, float fixedTimeOffset)
		{
			float num = 0f;
			this.CrossFadeInFixedTime(stateHashName, fixedTransitionDuration, layer, fixedTimeOffset, num);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00005E9C File Offset: 0x0000409C
		public void CrossFadeInFixedTime(int stateHashName, float fixedTransitionDuration, int layer)
		{
			float num = 0f;
			float num2 = 0f;
			this.CrossFadeInFixedTime(stateHashName, fixedTransitionDuration, layer, num2, num);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00005EC4 File Offset: 0x000040C4
		public void CrossFadeInFixedTime(int stateHashName, float fixedTransitionDuration)
		{
			float num = 0f;
			float num2 = 0f;
			int num3 = -1;
			this.CrossFadeInFixedTime(stateHashName, fixedTransitionDuration, num3, num2, num);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00005EEC File Offset: 0x000040EC
		public void CrossFadeInFixedTime(int stateHashName, float fixedTransitionDuration, int layer, float fixedTimeOffset, float normalizedTransitionTime)
		{
			Animator.CrossFadeInFixedTimeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), stateHashName, fixedTransitionDuration, layer, fixedTimeOffset, normalizedTransitionTime);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00005F12 File Offset: 0x00004112
		public void WriteDefaultValues()
		{
			Animator.WriteDefaultValuesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00005F24 File Offset: 0x00004124
		public void CrossFade(string stateName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset)
		{
			float num = 0f;
			this.CrossFade(stateName, normalizedTransitionDuration, layer, normalizedTimeOffset, num);
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00005F48 File Offset: 0x00004148
		public void CrossFade(string stateName, float normalizedTransitionDuration, int layer)
		{
			float num = 0f;
			float negativeInfinity = float.NegativeInfinity;
			this.CrossFade(stateName, normalizedTransitionDuration, layer, negativeInfinity, num);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00005F70 File Offset: 0x00004170
		public void CrossFade(string stateName, float normalizedTransitionDuration)
		{
			float num = 0f;
			float negativeInfinity = float.NegativeInfinity;
			int num2 = -1;
			this.CrossFade(stateName, normalizedTransitionDuration, num2, negativeInfinity, num);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00005F98 File Offset: 0x00004198
		public void CrossFade(string stateName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset, float normalizedTransitionTime)
		{
			this.CrossFade(Animator.StringToHash(stateName), normalizedTransitionDuration, layer, normalizedTimeOffset, normalizedTransitionTime);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00005FAE File Offset: 0x000041AE
		public void CrossFade(int stateHashName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset, float normalizedTransitionTime)
		{
			Animator.CrossFadeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), stateHashName, normalizedTransitionDuration, layer, normalizedTimeOffset, normalizedTransitionTime);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00005FD4 File Offset: 0x000041D4
		public void CrossFade(int stateHashName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset)
		{
			float num = 0f;
			this.CrossFade(stateHashName, normalizedTransitionDuration, layer, normalizedTimeOffset, num);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00005FF8 File Offset: 0x000041F8
		public void CrossFade(int stateHashName, float normalizedTransitionDuration, int layer)
		{
			float num = 0f;
			float negativeInfinity = float.NegativeInfinity;
			this.CrossFade(stateHashName, normalizedTransitionDuration, layer, negativeInfinity, num);
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00006020 File Offset: 0x00004220
		public void CrossFade(int stateHashName, float normalizedTransitionDuration)
		{
			float num = 0f;
			float negativeInfinity = float.NegativeInfinity;
			int num2 = -1;
			this.CrossFade(stateHashName, normalizedTransitionDuration, num2, negativeInfinity, num);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00006048 File Offset: 0x00004248
		public void PlayInFixedTime(string stateName, int layer)
		{
			float negativeInfinity = float.NegativeInfinity;
			this.PlayInFixedTime(stateName, layer, negativeInfinity);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00006068 File Offset: 0x00004268
		public void PlayInFixedTime(string stateName)
		{
			float negativeInfinity = float.NegativeInfinity;
			int num = -1;
			this.PlayInFixedTime(stateName, num, negativeInfinity);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00006088 File Offset: 0x00004288
		public void PlayInFixedTime(string stateName, int layer, float fixedTime)
		{
			this.PlayInFixedTime(Animator.StringToHash(stateName), layer, fixedTime);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000609A File Offset: 0x0000429A
		public void PlayInFixedTime(int stateNameHash, int layer, float fixedTime)
		{
			Animator.PlayInFixedTimeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), stateNameHash, layer, fixedTime);
		}

		// Token: 0x06000194 RID: 404 RVA: 0x000060B8 File Offset: 0x000042B8
		public void PlayInFixedTime(int stateNameHash, int layer)
		{
			float negativeInfinity = float.NegativeInfinity;
			this.PlayInFixedTime(stateNameHash, layer, negativeInfinity);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x000060D8 File Offset: 0x000042D8
		public void PlayInFixedTime(int stateNameHash)
		{
			float negativeInfinity = float.NegativeInfinity;
			int num = -1;
			this.PlayInFixedTime(stateNameHash, num, negativeInfinity);
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000060F8 File Offset: 0x000042F8
		public void Play(string stateName, int layer)
		{
			float negativeInfinity = float.NegativeInfinity;
			this.Play(stateName, layer, negativeInfinity);
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00006118 File Offset: 0x00004318
		public void Play(int stateNameHash, int layer)
		{
			float negativeInfinity = float.NegativeInfinity;
			this.Play(stateNameHash, layer, negativeInfinity);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00006138 File Offset: 0x00004338
		public void Play(int stateNameHash)
		{
			float negativeInfinity = float.NegativeInfinity;
			int num = -1;
			this.Play(stateNameHash, num, negativeInfinity);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00006158 File Offset: 0x00004358
		public void SetTarget(AvatarTarget targetIndex, float targetNormalizedTime)
		{
			Animator.SetTargetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), targetIndex, targetNormalizedTime);
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00006174 File Offset: 0x00004374
		public Vector3 targetPosition
		{
			get
			{
				Vector3 vector;
				this.get_targetPosition_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600019B RID: 411 RVA: 0x0000618C File Offset: 0x0000438C
		public Quaternion targetRotation
		{
			get
			{
				Quaternion quaternion;
				this.get_targetRotation_Injected(out quaternion);
				return quaternion;
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x000061A4 File Offset: 0x000043A4
		public bool IsControlled(Transform transform)
		{
			return false;
		}

		// Token: 0x0600019D RID: 413 RVA: 0x000061B7 File Offset: 0x000043B7
		public bool IsBoneTransform(Transform transform)
		{
			return Animator.IsBoneTransformDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(transform));
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600019E RID: 414 RVA: 0x000061D4 File Offset: 0x000043D4
		public Transform avatarRoot
		{
			get
			{
				IntPtr intPtr = Animator.get_avatarRootDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000620C File Offset: 0x0000440C
		public Transform GetBoneTransform(HumanBodyBones humanBoneId)
		{
			bool flag = humanBoneId < HumanBodyBones.Hips || humanBoneId >= HumanBodyBones.LastBone;
			if (flag)
			{
				throw new IndexOutOfRangeException("humanBoneId must be between 0 and " + HumanBodyBones.LastBone.ToString());
			}
			return this.GetBoneTransformInternal(HumanTrait.GetBoneIndexFromMono((int)humanBoneId));
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00006260 File Offset: 0x00004460
		public Transform GetBoneTransformInternal(int humanBoneId)
		{
			IntPtr intPtr = Animator.GetBoneTransformInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), humanBoneId);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00006299 File Offset: 0x00004499
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x000062AB File Offset: 0x000044AB
		public AnimatorCullingMode cullingMode
		{
			get
			{
				return Animator.get_cullingModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Animator.set_cullingModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x000062C1 File Offset: 0x000044C1
		public void StartPlayback()
		{
			Animator.StartPlaybackDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x000062D3 File Offset: 0x000044D3
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x000062E5 File Offset: 0x000044E5
		public float playbackTime
		{
			get
			{
				return Animator.get_playbackTimeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Animator.set_playbackTimeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x000062FB File Offset: 0x000044FB
		public void StartRecording(int frameCount)
		{
			Animator.StartRecordingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), frameCount);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00006311 File Offset: 0x00004511
		public void StopRecording()
		{
			Animator.StopRecordingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00006324 File Offset: 0x00004524
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x0000633C File Offset: 0x0000453C
		public float recorderStartTime
		{
			get
			{
				return this.GetRecorderStartTime();
			}
			set
			{
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000633F File Offset: 0x0000453F
		public float GetRecorderStartTime()
		{
			return Animator.GetRecorderStartTimeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00006354 File Offset: 0x00004554
		// (set) Token: 0x060001AC RID: 428 RVA: 0x0000633C File Offset: 0x0000453C
		public float recorderStopTime
		{
			get
			{
				return this.GetRecorderStopTime();
			}
			set
			{
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000636C File Offset: 0x0000456C
		public float GetRecorderStopTime()
		{
			return Animator.GetRecorderStopTimeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001AE RID: 430 RVA: 0x0000637E File Offset: 0x0000457E
		public AnimatorRecorderMode recorderMode
		{
			get
			{
				return Animator.get_recorderModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x000063AB File Offset: 0x000045AB
		public void ClearInternalControllerPlayable()
		{
			Animator.ClearInternalControllerPlayableDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x000063BD File Offset: 0x000045BD
		public bool HasState(int layerIndex, int stateID)
		{
			return Animator.HasStateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), layerIndex, stateID);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x000063F4 File Offset: 0x000045F4
		public string GetStats()
		{
			IntPtr intPtr = Animator.GetStatsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00006420 File Offset: 0x00004620
		public PlayableGraph playableGraph
		{
			get
			{
				PlayableGraph playableGraph = default(PlayableGraph);
				this.GetCurrentGraph(ref playableGraph);
				return playableGraph;
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00006444 File Offset: 0x00004644
		public void GetCurrentGraph(ref PlayableGraph graph)
		{
			Animator.GetCurrentGraphDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref graph);
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000645C File Offset: 0x0000465C
		public void CheckIfInIKPass()
		{
			bool flag = this.logWarnings && !this.IsInIKPass();
			if (flag)
			{
				Debug.LogWarning("Setting and getting Body Position/Rotation, IK Goals, Lookat and BoneLocalRotation should only be done in OnAnimatorIK or OnStateIK");
			}
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000648D File Offset: 0x0000468D
		public bool IsInIKPass()
		{
			return Animator.IsInIKPassDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000649F File Offset: 0x0000469F
		public void SetFloatString(string name, float value)
		{
			Animator.SetFloatStringDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name), value);
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x000064BE File Offset: 0x000046BE
		public void SetFloatID(int id, float value)
		{
			Animator.SetFloatIDDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), id, value);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x000064D8 File Offset: 0x000046D8
		public float GetFloatString(string name)
		{
			return Animator.GetFloatStringDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x060001BB RID: 443 RVA: 0x000064F3 File Offset: 0x000046F3
		public float GetFloatID(int id)
		{
			return Animator.GetFloatIDDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), id);
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00006509 File Offset: 0x00004709
		public void SetBoolString(string name, bool value)
		{
			Animator.SetBoolStringDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name), value);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00006528 File Offset: 0x00004728
		public void SetBoolID(int id, bool value)
		{
			Animator.SetBoolIDDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), id, value);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00006542 File Offset: 0x00004742
		public bool GetBoolString(string name)
		{
			return Animator.GetBoolStringDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000655D File Offset: 0x0000475D
		public bool GetBoolID(int id)
		{
			return Animator.GetBoolIDDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), id);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00006573 File Offset: 0x00004773
		public void SetIntegerString(string name, int value)
		{
			Animator.SetIntegerStringDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name), value);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00006592 File Offset: 0x00004792
		public void SetIntegerID(int id, int value)
		{
			Animator.SetIntegerIDDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), id, value);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x000065AC File Offset: 0x000047AC
		public int GetIntegerString(string name)
		{
			return Animator.GetIntegerStringDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x000065C7 File Offset: 0x000047C7
		public int GetIntegerID(int id)
		{
			return Animator.GetIntegerIDDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), id);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x000065DD File Offset: 0x000047DD
		public void SetTriggerID(int id)
		{
			Animator.SetTriggerIDDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), id);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x000065F3 File Offset: 0x000047F3
		public void ResetTriggerID(int id)
		{
			Animator.ResetTriggerIDDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), id);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00006609 File Offset: 0x00004809
		public bool IsParameterControlledByCurveString(string name)
		{
			return Animator.IsParameterControlledByCurveStringDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00006624 File Offset: 0x00004824
		public bool IsParameterControlledByCurveID(int id)
		{
			return Animator.IsParameterControlledByCurveIDDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), id);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000663A File Offset: 0x0000483A
		public void SetFloatStringDamp(string name, float value, float dampTime, float deltaTime)
		{
			Animator.SetFloatStringDampDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name), value, dampTime, deltaTime);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00006661 File Offset: 0x00004861
		public void SetFloatIDDamp(int id, float value, float dampTime, float deltaTime)
		{
			Animator.SetFloatIDDampDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), id, value, dampTime, deltaTime);
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00006683 File Offset: 0x00004883
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00006695 File Offset: 0x00004895
		public bool layersAffectMassCenter
		{
			get
			{
				return Animator.get_layersAffectMassCenterDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Animator.set_layersAffectMassCenterDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001CC RID: 460 RVA: 0x000066AB File Offset: 0x000048AB
		public float leftFeetBottomHeight
		{
			get
			{
				return Animator.get_leftFeetBottomHeightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001CD RID: 461 RVA: 0x000066BD File Offset: 0x000048BD
		public float rightFeetBottomHeight
		{
			get
			{
				return Animator.get_rightFeetBottomHeightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001CE RID: 462 RVA: 0x000066CF File Offset: 0x000048CF
		public bool supportsOnAnimatorMove
		{
			get
			{
				return Animator.get_supportsOnAnimatorMoveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x000066E1 File Offset: 0x000048E1
		public void OnUpdateModeChanged()
		{
			Animator.OnUpdateModeChangedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x000066F3 File Offset: 0x000048F3
		public void OnCullingModeChanged()
		{
			Animator.OnCullingModeChangedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00006705 File Offset: 0x00004905
		public void WriteDefaultPose()
		{
			Animator.WriteDefaultPoseDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00006717 File Offset: 0x00004917
		public void Update(float deltaTime)
		{
			Animator.UpdateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), deltaTime);
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000672D File Offset: 0x0000492D
		public void Rebind()
		{
			this.Rebind(true);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00006738 File Offset: 0x00004938
		public void Rebind(bool writeDefaultValues)
		{
			Animator.RebindDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), writeDefaultValues);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000674E File Offset: 0x0000494E
		public void ApplyBuiltinRootMotion()
		{
			Animator.ApplyBuiltinRootMotionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00006760 File Offset: 0x00004960
		public void EvaluateController()
		{
			this.EvaluateController(0f);
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000676F File Offset: 0x0000496F
		public void EvaluateController(float deltaTime)
		{
			Animator.EvaluateControllerDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), deltaTime);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00006788 File Offset: 0x00004988
		public string GetCurrentStateName(int layerIndex)
		{
			return this.GetAnimatorStateName(layerIndex, true);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x000067A4 File Offset: 0x000049A4
		public string GetNextStateName(int layerIndex)
		{
			return this.GetAnimatorStateName(layerIndex, false);
		}

		// Token: 0x060001DA RID: 474 RVA: 0x000067C0 File Offset: 0x000049C0
		public string GetAnimatorStateName(int layerIndex, bool current)
		{
			IntPtr intPtr = Animator.GetAnimatorStateNameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), layerIndex, current);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001DB RID: 475 RVA: 0x000067F4 File Offset: 0x000049F4
		public string ResolveHash(int hash)
		{
			IntPtr intPtr = Animator.ResolveHashDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), hash);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001DC RID: 476 RVA: 0x00006822 File Offset: 0x00004A22
		// (set) Token: 0x060001DD RID: 477 RVA: 0x00006834 File Offset: 0x00004A34
		public bool logWarnings
		{
			get
			{
				return Animator.get_logWarningsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Animator.set_logWarningsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001DE RID: 478 RVA: 0x0000684A File Offset: 0x00004A4A
		// (set) Token: 0x060001DF RID: 479 RVA: 0x0000685C File Offset: 0x00004A5C
		public bool fireEvents
		{
			get
			{
				return Animator.get_fireEventsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Animator.set_fireEventsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x00006874 File Offset: 0x00004A74
		// (set) Token: 0x060001E1 RID: 481 RVA: 0x0000688C File Offset: 0x00004A8C
		public bool keepAnimatorControllerStateOnDisable
		{
			get
			{
				return this.keepAnimatorStateOnDisable;
			}
			set
			{
				this.keepAnimatorStateOnDisable = value;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x00006897 File Offset: 0x00004A97
		// (set) Token: 0x060001E3 RID: 483 RVA: 0x000068A9 File Offset: 0x00004AA9
		public bool keepAnimatorStateOnDisable
		{
			get
			{
				return Animator.get_keepAnimatorStateOnDisableDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Animator.set_keepAnimatorStateOnDisableDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x000068BF File Offset: 0x00004ABF
		// (set) Token: 0x060001E5 RID: 485 RVA: 0x000068D1 File Offset: 0x00004AD1
		public bool writeDefaultValuesOnDisable
		{
			get
			{
				return Animator.get_writeDefaultValuesOnDisableDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Animator.set_writeDefaultValuesOnDisableDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x000068E8 File Offset: 0x00004AE8
		public Vector3 GetVector(string name)
		{
			return Vector3.zero;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00006900 File Offset: 0x00004B00
		public Vector3 GetVector(int id)
		{
			return Vector3.zero;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000633C File Offset: 0x0000453C
		public void SetVector(string name, Vector3 value)
		{
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000633C File Offset: 0x0000453C
		public void SetVector(int id, Vector3 value)
		{
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00006918 File Offset: 0x00004B18
		public Quaternion GetQuaternion(string name)
		{
			return Quaternion.identity;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00006930 File Offset: 0x00004B30
		public Quaternion GetQuaternion(int id)
		{
			return Quaternion.identity;
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000633C File Offset: 0x0000453C
		public void SetQuaternion(string name, Quaternion value)
		{
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000633C File Offset: 0x0000453C
		public void SetQuaternion(int id, Quaternion value)
		{
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00006947 File Offset: 0x00004B47
		public void get_deltaPosition_Injected(out Vector3 ret)
		{
			Animator.get_deltaPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000695D File Offset: 0x00004B5D
		public void get_deltaRotation_Injected(out Quaternion ret)
		{
			Animator.get_deltaRotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00006973 File Offset: 0x00004B73
		public void get_velocity_Injected(out Vector3 ret)
		{
			Animator.get_velocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00006989 File Offset: 0x00004B89
		public void get_angularVelocity_Injected(out Vector3 ret)
		{
			Animator.get_angularVelocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000699F File Offset: 0x00004B9F
		public void get_rootPosition_Injected(out Vector3 ret)
		{
			Animator.get_rootPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x000069B5 File Offset: 0x00004BB5
		public void set_rootPosition_Injected(ref Vector3 value)
		{
			Animator.set_rootPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x000069CB File Offset: 0x00004BCB
		public void get_rootRotation_Injected(out Quaternion ret)
		{
			Animator.get_rootRotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x000069E1 File Offset: 0x00004BE1
		public void set_rootRotation_Injected(ref Quaternion value)
		{
			Animator.set_rootRotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x000069F7 File Offset: 0x00004BF7
		public void get_bodyPositionInternal_Injected(out Vector3 ret)
		{
			Animator.get_bodyPositionInternal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00006A0D File Offset: 0x00004C0D
		public void set_bodyPositionInternal_Injected(ref Vector3 value)
		{
			Animator.set_bodyPositionInternal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00006A23 File Offset: 0x00004C23
		public void get_bodyRotationInternal_Injected(out Quaternion ret)
		{
			Animator.get_bodyRotationInternal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00006A39 File Offset: 0x00004C39
		public void set_bodyRotationInternal_Injected(ref Quaternion value)
		{
			Animator.set_bodyRotationInternal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00006A4F File Offset: 0x00004C4F
		public void GetGoalPosition_Injected(AvatarIKGoal goal, out Vector3 ret)
		{
			Animator.GetGoalPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), goal, out ret);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00006A69 File Offset: 0x00004C69
		public void SetGoalPosition_Injected(AvatarIKGoal goal, ref Vector3 goalPosition)
		{
			Animator.SetGoalPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), goal, ref goalPosition);
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00006A83 File Offset: 0x00004C83
		public void GetGoalRotation_Injected(AvatarIKGoal goal, out Quaternion ret)
		{
			Animator.GetGoalRotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), goal, out ret);
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00006A9D File Offset: 0x00004C9D
		public void SetGoalRotation_Injected(AvatarIKGoal goal, ref Quaternion goalRotation)
		{
			Animator.SetGoalRotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), goal, ref goalRotation);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00006AB7 File Offset: 0x00004CB7
		public void GetHintPosition_Injected(AvatarIKHint hint, out Vector3 ret)
		{
			Animator.GetHintPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), hint, out ret);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00006AD1 File Offset: 0x00004CD1
		public void SetHintPosition_Injected(AvatarIKHint hint, ref Vector3 hintPosition)
		{
			Animator.SetHintPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), hint, ref hintPosition);
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00006AEB File Offset: 0x00004CEB
		public void SetLookAtPositionInternal_Injected(ref Vector3 lookAtPosition)
		{
			Animator.SetLookAtPositionInternal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref lookAtPosition);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00006B01 File Offset: 0x00004D01
		public void SetBoneLocalRotationInternal_Injected(int humanBoneId, ref Quaternion rotation)
		{
			Animator.SetBoneLocalRotationInternal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), humanBoneId, ref rotation);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00006B1B File Offset: 0x00004D1B
		public void get_pivotPosition_Injected(out Vector3 ret)
		{
			Animator.get_pivotPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00006B34 File Offset: 0x00004D34
		public void MatchTarget_Injected(ref Vector3 matchPosition, ref Quaternion matchRotation, int targetBodyPart, ref MatchTargetWeightMask weightMask, float startNormalizedTime, float targetNormalizedTime, bool completeMatch)
		{
			Animator.MatchTarget_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref matchPosition, ref matchRotation, targetBodyPart, ref weightMask, startNormalizedTime, targetNormalizedTime, completeMatch);
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00006B6D File Offset: 0x00004D6D
		public void get_targetPosition_Injected(out Vector3 ret)
		{
			Animator.get_targetPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00006B83 File Offset: 0x00004D83
		public void get_targetRotation_Injected(out Quaternion ret)
		{
			Animator.get_targetRotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_get_isHuman_Public_get_Boolean_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_get_hasRootMotion_Public_get_Boolean_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_SetTrigger_Public_Void_String_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_ResetTrigger_Public_Void_String_0;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeMethodInfoPtr_GetAnimatorStateInfo_Private_Void_Int32_StateInfoIndex_byref_AnimatorStateInfo_0;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentAnimatorStateInfo_Public_AnimatorStateInfo_Int32_0;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeMethodInfoPtr_set_speed_Public_set_Void_Single_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Void_String_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Void_String_Int32_Single_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Void_Int32_Int32_Single_0;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeMethodInfoPtr_StopPlayback_Public_Void_0;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeMethodInfoPtr_get_runtimeAnimatorController_Public_get_RuntimeAnimatorController_0;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr_get_hasBoundPlayables_Public_get_Boolean_0;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeMethodInfoPtr_StringToHash_Public_Static_Int32_String_0;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeMethodInfoPtr_get_avatar_Public_get_Avatar_0;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeMethodInfoPtr_SetTriggerString_Private_Void_String_0;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeMethodInfoPtr_ResetTriggerString_Private_Void_String_0;

		// Token: 0x04000091 RID: 145
		private static readonly Animator.get_isOptimizableDelegate get_isOptimizableDelegateField;

		// Token: 0x04000092 RID: 146
		private static readonly Animator.get_isRootPositionOrRotationControlledByCurvesDelegate get_isRootPositionOrRotationControlledByCurvesDelegateField;

		// Token: 0x04000093 RID: 147
		private static readonly Animator.get_humanScaleDelegate get_humanScaleDelegateField;

		// Token: 0x04000094 RID: 148
		private static readonly Animator.get_isInitializedDelegate get_isInitializedDelegateField;

		// Token: 0x04000095 RID: 149
		private static readonly Animator.get_applyRootMotionDelegate get_applyRootMotionDelegateField;

		// Token: 0x04000096 RID: 150
		private static readonly Animator.set_applyRootMotionDelegate set_applyRootMotionDelegateField;

		// Token: 0x04000097 RID: 151
		private static readonly Animator.get_linearVelocityBlendingDelegate get_linearVelocityBlendingDelegateField;

		// Token: 0x04000098 RID: 152
		private static readonly Animator.set_linearVelocityBlendingDelegate set_linearVelocityBlendingDelegateField;

		// Token: 0x04000099 RID: 153
		private static readonly Animator.get_updateModeDelegate get_updateModeDelegateField;

		// Token: 0x0400009A RID: 154
		private static readonly Animator.set_updateModeDelegate set_updateModeDelegateField;

		// Token: 0x0400009B RID: 155
		private static readonly Animator.get_hasTransformHierarchyDelegate get_hasTransformHierarchyDelegateField;

		// Token: 0x0400009C RID: 156
		private static readonly Animator.get_allowConstantClipSamplingOptimizationDelegate get_allowConstantClipSamplingOptimizationDelegateField;

		// Token: 0x0400009D RID: 157
		private static readonly Animator.set_allowConstantClipSamplingOptimizationDelegate set_allowConstantClipSamplingOptimizationDelegateField;

		// Token: 0x0400009E RID: 158
		private static readonly Animator.get_gravityWeightDelegate get_gravityWeightDelegateField;

		// Token: 0x0400009F RID: 159
		private static readonly Animator.GetGoalWeightPositionDelegate GetGoalWeightPositionDelegateField;

		// Token: 0x040000A0 RID: 160
		private static readonly Animator.SetGoalWeightPositionDelegate SetGoalWeightPositionDelegateField;

		// Token: 0x040000A1 RID: 161
		private static readonly Animator.GetGoalWeightRotationDelegate GetGoalWeightRotationDelegateField;

		// Token: 0x040000A2 RID: 162
		private static readonly Animator.SetGoalWeightRotationDelegate SetGoalWeightRotationDelegateField;

		// Token: 0x040000A3 RID: 163
		private static readonly Animator.GetHintWeightPositionDelegate GetHintWeightPositionDelegateField;

		// Token: 0x040000A4 RID: 164
		private static readonly Animator.SetHintWeightPositionDelegate SetHintWeightPositionDelegateField;

		// Token: 0x040000A5 RID: 165
		private static readonly Animator.SetLookAtWeightInternalDelegate SetLookAtWeightInternalDelegateField;

		// Token: 0x040000A6 RID: 166
		private static readonly Animator.GetBehaviourDelegate GetBehaviourDelegateField;

		// Token: 0x040000A7 RID: 167
		private static readonly Animator.InternalGetBehavioursDelegate InternalGetBehavioursDelegateField;

		// Token: 0x040000A8 RID: 168
		private static readonly Animator.InternalGetBehavioursByKeyDelegate InternalGetBehavioursByKeyDelegateField;

		// Token: 0x040000A9 RID: 169
		private static readonly Animator.get_stabilizeFeetDelegate get_stabilizeFeetDelegateField;

		// Token: 0x040000AA RID: 170
		private static readonly Animator.set_stabilizeFeetDelegate set_stabilizeFeetDelegateField;

		// Token: 0x040000AB RID: 171
		private static readonly Animator.get_layerCountDelegate get_layerCountDelegateField;

		// Token: 0x040000AC RID: 172
		private static readonly Animator.GetLayerNameDelegate GetLayerNameDelegateField;

		// Token: 0x040000AD RID: 173
		private static readonly Animator.GetLayerIndexDelegate GetLayerIndexDelegateField;

		// Token: 0x040000AE RID: 174
		private static readonly Animator.GetLayerWeightDelegate GetLayerWeightDelegateField;

		// Token: 0x040000AF RID: 175
		private static readonly Animator.SetLayerWeightDelegate SetLayerWeightDelegateField;

		// Token: 0x040000B0 RID: 176
		private static readonly Animator.GetAnimatorTransitionInfoDelegate GetAnimatorTransitionInfoDelegateField;

		// Token: 0x040000B1 RID: 177
		private static readonly Animator.GetAnimatorClipInfoCountDelegate GetAnimatorClipInfoCountDelegateField;

		// Token: 0x040000B2 RID: 178
		private static readonly Animator.GetCurrentAnimatorClipInfoDelegate GetCurrentAnimatorClipInfoDelegateField;

		// Token: 0x040000B3 RID: 179
		private static readonly Animator.GetNextAnimatorClipInfoDelegate GetNextAnimatorClipInfoDelegateField;

		// Token: 0x040000B4 RID: 180
		private static readonly Animator.GetAnimatorClipInfoInternalDelegate GetAnimatorClipInfoInternalDelegateField;

		// Token: 0x040000B5 RID: 181
		private static readonly Animator.IsInTransitionDelegate IsInTransitionDelegateField;

		// Token: 0x040000B6 RID: 182
		private static readonly Animator.get_parametersDelegate get_parametersDelegateField;

		// Token: 0x040000B7 RID: 183
		private static readonly Animator.get_parameterCountDelegate get_parameterCountDelegateField;

		// Token: 0x040000B8 RID: 184
		private static readonly Animator.GetParameterInternalDelegate GetParameterInternalDelegateField;

		// Token: 0x040000B9 RID: 185
		private static readonly Animator.get_feetPivotActiveDelegate get_feetPivotActiveDelegateField;

		// Token: 0x040000BA RID: 186
		private static readonly Animator.set_feetPivotActiveDelegate set_feetPivotActiveDelegateField;

		// Token: 0x040000BB RID: 187
		private static readonly Animator.get_pivotWeightDelegate get_pivotWeightDelegateField;

		// Token: 0x040000BC RID: 188
		private static readonly Animator.InterruptMatchTargetDelegate InterruptMatchTargetDelegateField;

		// Token: 0x040000BD RID: 189
		private static readonly Animator.get_isMatchingTargetDelegate get_isMatchingTargetDelegateField;

		// Token: 0x040000BE RID: 190
		private static readonly Animator.get_speedDelegate get_speedDelegateField;

		// Token: 0x040000BF RID: 191
		private static readonly Animator.CrossFadeInFixedTimeDelegate CrossFadeInFixedTimeDelegateField;

		// Token: 0x040000C0 RID: 192
		private static readonly Animator.WriteDefaultValuesDelegate WriteDefaultValuesDelegateField;

		// Token: 0x040000C1 RID: 193
		private static readonly Animator.CrossFadeDelegate CrossFadeDelegateField;

		// Token: 0x040000C2 RID: 194
		private static readonly Animator.PlayInFixedTimeDelegate PlayInFixedTimeDelegateField;

		// Token: 0x040000C3 RID: 195
		private static readonly Animator.SetTargetDelegate SetTargetDelegateField;

		// Token: 0x040000C4 RID: 196
		private static readonly Animator.IsBoneTransformDelegate IsBoneTransformDelegateField;

		// Token: 0x040000C5 RID: 197
		private static readonly Animator.get_avatarRootDelegate get_avatarRootDelegateField;

		// Token: 0x040000C6 RID: 198
		private static readonly Animator.GetBoneTransformInternalDelegate GetBoneTransformInternalDelegateField;

		// Token: 0x040000C7 RID: 199
		private static readonly Animator.get_cullingModeDelegate get_cullingModeDelegateField;

		// Token: 0x040000C8 RID: 200
		private static readonly Animator.set_cullingModeDelegate set_cullingModeDelegateField;

		// Token: 0x040000C9 RID: 201
		private static readonly Animator.StartPlaybackDelegate StartPlaybackDelegateField;

		// Token: 0x040000CA RID: 202
		private static readonly Animator.get_playbackTimeDelegate get_playbackTimeDelegateField;

		// Token: 0x040000CB RID: 203
		private static readonly Animator.set_playbackTimeDelegate set_playbackTimeDelegateField;

		// Token: 0x040000CC RID: 204
		private static readonly Animator.StartRecordingDelegate StartRecordingDelegateField;

		// Token: 0x040000CD RID: 205
		private static readonly Animator.StopRecordingDelegate StopRecordingDelegateField;

		// Token: 0x040000CE RID: 206
		private static readonly Animator.GetRecorderStartTimeDelegate GetRecorderStartTimeDelegateField;

		// Token: 0x040000CF RID: 207
		private static readonly Animator.GetRecorderStopTimeDelegate GetRecorderStopTimeDelegateField;

		// Token: 0x040000D0 RID: 208
		private static readonly Animator.get_recorderModeDelegate get_recorderModeDelegateField;

		// Token: 0x040000D1 RID: 209
		private static readonly Animator.set_runtimeAnimatorControllerDelegate set_runtimeAnimatorControllerDelegateField;

		// Token: 0x040000D2 RID: 210
		private static readonly Animator.ClearInternalControllerPlayableDelegate ClearInternalControllerPlayableDelegateField;

		// Token: 0x040000D3 RID: 211
		private static readonly Animator.HasStateDelegate HasStateDelegateField;

		// Token: 0x040000D4 RID: 212
		private static readonly Animator.set_avatarDelegate set_avatarDelegateField;

		// Token: 0x040000D5 RID: 213
		private static readonly Animator.GetStatsDelegate GetStatsDelegateField;

		// Token: 0x040000D6 RID: 214
		private static readonly Animator.GetCurrentGraphDelegate GetCurrentGraphDelegateField;

		// Token: 0x040000D7 RID: 215
		private static readonly Animator.IsInIKPassDelegate IsInIKPassDelegateField;

		// Token: 0x040000D8 RID: 216
		private static readonly Animator.SetFloatStringDelegate SetFloatStringDelegateField;

		// Token: 0x040000D9 RID: 217
		private static readonly Animator.SetFloatIDDelegate SetFloatIDDelegateField;

		// Token: 0x040000DA RID: 218
		private static readonly Animator.GetFloatStringDelegate GetFloatStringDelegateField;

		// Token: 0x040000DB RID: 219
		private static readonly Animator.GetFloatIDDelegate GetFloatIDDelegateField;

		// Token: 0x040000DC RID: 220
		private static readonly Animator.SetBoolStringDelegate SetBoolStringDelegateField;

		// Token: 0x040000DD RID: 221
		private static readonly Animator.SetBoolIDDelegate SetBoolIDDelegateField;

		// Token: 0x040000DE RID: 222
		private static readonly Animator.GetBoolStringDelegate GetBoolStringDelegateField;

		// Token: 0x040000DF RID: 223
		private static readonly Animator.GetBoolIDDelegate GetBoolIDDelegateField;

		// Token: 0x040000E0 RID: 224
		private static readonly Animator.SetIntegerStringDelegate SetIntegerStringDelegateField;

		// Token: 0x040000E1 RID: 225
		private static readonly Animator.SetIntegerIDDelegate SetIntegerIDDelegateField;

		// Token: 0x040000E2 RID: 226
		private static readonly Animator.GetIntegerStringDelegate GetIntegerStringDelegateField;

		// Token: 0x040000E3 RID: 227
		private static readonly Animator.GetIntegerIDDelegate GetIntegerIDDelegateField;

		// Token: 0x040000E4 RID: 228
		private static readonly Animator.SetTriggerIDDelegate SetTriggerIDDelegateField;

		// Token: 0x040000E5 RID: 229
		private static readonly Animator.ResetTriggerIDDelegate ResetTriggerIDDelegateField;

		// Token: 0x040000E6 RID: 230
		private static readonly Animator.IsParameterControlledByCurveStringDelegate IsParameterControlledByCurveStringDelegateField;

		// Token: 0x040000E7 RID: 231
		private static readonly Animator.IsParameterControlledByCurveIDDelegate IsParameterControlledByCurveIDDelegateField;

		// Token: 0x040000E8 RID: 232
		private static readonly Animator.SetFloatStringDampDelegate SetFloatStringDampDelegateField;

		// Token: 0x040000E9 RID: 233
		private static readonly Animator.SetFloatIDDampDelegate SetFloatIDDampDelegateField;

		// Token: 0x040000EA RID: 234
		private static readonly Animator.get_layersAffectMassCenterDelegate get_layersAffectMassCenterDelegateField;

		// Token: 0x040000EB RID: 235
		private static readonly Animator.set_layersAffectMassCenterDelegate set_layersAffectMassCenterDelegateField;

		// Token: 0x040000EC RID: 236
		private static readonly Animator.get_leftFeetBottomHeightDelegate get_leftFeetBottomHeightDelegateField;

		// Token: 0x040000ED RID: 237
		private static readonly Animator.get_rightFeetBottomHeightDelegate get_rightFeetBottomHeightDelegateField;

		// Token: 0x040000EE RID: 238
		private static readonly Animator.get_supportsOnAnimatorMoveDelegate get_supportsOnAnimatorMoveDelegateField;

		// Token: 0x040000EF RID: 239
		private static readonly Animator.OnUpdateModeChangedDelegate OnUpdateModeChangedDelegateField;

		// Token: 0x040000F0 RID: 240
		private static readonly Animator.OnCullingModeChangedDelegate OnCullingModeChangedDelegateField;

		// Token: 0x040000F1 RID: 241
		private static readonly Animator.WriteDefaultPoseDelegate WriteDefaultPoseDelegateField;

		// Token: 0x040000F2 RID: 242
		private static readonly Animator.UpdateDelegate UpdateDelegateField;

		// Token: 0x040000F3 RID: 243
		private static readonly Animator.RebindDelegate RebindDelegateField;

		// Token: 0x040000F4 RID: 244
		private static readonly Animator.ApplyBuiltinRootMotionDelegate ApplyBuiltinRootMotionDelegateField;

		// Token: 0x040000F5 RID: 245
		private static readonly Animator.EvaluateControllerDelegate EvaluateControllerDelegateField;

		// Token: 0x040000F6 RID: 246
		private static readonly Animator.GetAnimatorStateNameDelegate GetAnimatorStateNameDelegateField;

		// Token: 0x040000F7 RID: 247
		private static readonly Animator.ResolveHashDelegate ResolveHashDelegateField;

		// Token: 0x040000F8 RID: 248
		private static readonly Animator.get_logWarningsDelegate get_logWarningsDelegateField;

		// Token: 0x040000F9 RID: 249
		private static readonly Animator.set_logWarningsDelegate set_logWarningsDelegateField;

		// Token: 0x040000FA RID: 250
		private static readonly Animator.get_fireEventsDelegate get_fireEventsDelegateField;

		// Token: 0x040000FB RID: 251
		private static readonly Animator.set_fireEventsDelegate set_fireEventsDelegateField;

		// Token: 0x040000FC RID: 252
		private static readonly Animator.get_keepAnimatorStateOnDisableDelegate get_keepAnimatorStateOnDisableDelegateField;

		// Token: 0x040000FD RID: 253
		private static readonly Animator.set_keepAnimatorStateOnDisableDelegate set_keepAnimatorStateOnDisableDelegateField;

		// Token: 0x040000FE RID: 254
		private static readonly Animator.get_writeDefaultValuesOnDisableDelegate get_writeDefaultValuesOnDisableDelegateField;

		// Token: 0x040000FF RID: 255
		private static readonly Animator.set_writeDefaultValuesOnDisableDelegate set_writeDefaultValuesOnDisableDelegateField;

		// Token: 0x04000100 RID: 256
		private static readonly Animator.get_deltaPosition_InjectedDelegate get_deltaPosition_InjectedDelegateField;

		// Token: 0x04000101 RID: 257
		private static readonly Animator.get_deltaRotation_InjectedDelegate get_deltaRotation_InjectedDelegateField;

		// Token: 0x04000102 RID: 258
		private static readonly Animator.get_velocity_InjectedDelegate get_velocity_InjectedDelegateField;

		// Token: 0x04000103 RID: 259
		private static readonly Animator.get_angularVelocity_InjectedDelegate get_angularVelocity_InjectedDelegateField;

		// Token: 0x04000104 RID: 260
		private static readonly Animator.get_rootPosition_InjectedDelegate get_rootPosition_InjectedDelegateField;

		// Token: 0x04000105 RID: 261
		private static readonly Animator.set_rootPosition_InjectedDelegate set_rootPosition_InjectedDelegateField;

		// Token: 0x04000106 RID: 262
		private static readonly Animator.get_rootRotation_InjectedDelegate get_rootRotation_InjectedDelegateField;

		// Token: 0x04000107 RID: 263
		private static readonly Animator.set_rootRotation_InjectedDelegate set_rootRotation_InjectedDelegateField;

		// Token: 0x04000108 RID: 264
		private static readonly Animator.get_bodyPositionInternal_InjectedDelegate get_bodyPositionInternal_InjectedDelegateField;

		// Token: 0x04000109 RID: 265
		private static readonly Animator.set_bodyPositionInternal_InjectedDelegate set_bodyPositionInternal_InjectedDelegateField;

		// Token: 0x0400010A RID: 266
		private static readonly Animator.get_bodyRotationInternal_InjectedDelegate get_bodyRotationInternal_InjectedDelegateField;

		// Token: 0x0400010B RID: 267
		private static readonly Animator.set_bodyRotationInternal_InjectedDelegate set_bodyRotationInternal_InjectedDelegateField;

		// Token: 0x0400010C RID: 268
		private static readonly Animator.GetGoalPosition_InjectedDelegate GetGoalPosition_InjectedDelegateField;

		// Token: 0x0400010D RID: 269
		private static readonly Animator.SetGoalPosition_InjectedDelegate SetGoalPosition_InjectedDelegateField;

		// Token: 0x0400010E RID: 270
		private static readonly Animator.GetGoalRotation_InjectedDelegate GetGoalRotation_InjectedDelegateField;

		// Token: 0x0400010F RID: 271
		private static readonly Animator.SetGoalRotation_InjectedDelegate SetGoalRotation_InjectedDelegateField;

		// Token: 0x04000110 RID: 272
		private static readonly Animator.GetHintPosition_InjectedDelegate GetHintPosition_InjectedDelegateField;

		// Token: 0x04000111 RID: 273
		private static readonly Animator.SetHintPosition_InjectedDelegate SetHintPosition_InjectedDelegateField;

		// Token: 0x04000112 RID: 274
		private static readonly Animator.SetLookAtPositionInternal_InjectedDelegate SetLookAtPositionInternal_InjectedDelegateField;

		// Token: 0x04000113 RID: 275
		private static readonly Animator.SetBoneLocalRotationInternal_InjectedDelegate SetBoneLocalRotationInternal_InjectedDelegateField;

		// Token: 0x04000114 RID: 276
		private static readonly Animator.get_pivotPosition_InjectedDelegate get_pivotPosition_InjectedDelegateField;

		// Token: 0x04000115 RID: 277
		private static readonly Animator.MatchTarget_InjectedDelegate MatchTarget_InjectedDelegateField;

		// Token: 0x04000116 RID: 278
		private static readonly Animator.get_targetPosition_InjectedDelegate get_targetPosition_InjectedDelegateField;

		// Token: 0x04000117 RID: 279
		private static readonly Animator.get_targetRotation_InjectedDelegate get_targetRotation_InjectedDelegateField;

		// Token: 0x02000035 RID: 53
		// (Invoke) Token: 0x06000207 RID: 519
		private delegate bool get_isOptimizableDelegate(IntPtr @this);

		// Token: 0x02000036 RID: 54
		// (Invoke) Token: 0x06000209 RID: 521
		private delegate bool get_isRootPositionOrRotationControlledByCurvesDelegate(IntPtr @this);

		// Token: 0x02000037 RID: 55
		// (Invoke) Token: 0x0600020B RID: 523
		private delegate float get_humanScaleDelegate(IntPtr @this);

		// Token: 0x02000038 RID: 56
		// (Invoke) Token: 0x0600020D RID: 525
		private delegate bool get_isInitializedDelegate(IntPtr @this);

		// Token: 0x02000039 RID: 57
		// (Invoke) Token: 0x0600020F RID: 527
		private delegate bool get_applyRootMotionDelegate(IntPtr @this);

		// Token: 0x0200003A RID: 58
		// (Invoke) Token: 0x06000211 RID: 529
		private delegate void set_applyRootMotionDelegate(IntPtr @this, bool value);

		// Token: 0x0200003B RID: 59
		// (Invoke) Token: 0x06000213 RID: 531
		private delegate bool get_linearVelocityBlendingDelegate(IntPtr @this);

		// Token: 0x0200003C RID: 60
		// (Invoke) Token: 0x06000215 RID: 533
		private delegate void set_linearVelocityBlendingDelegate(IntPtr @this, bool value);

		// Token: 0x0200003D RID: 61
		// (Invoke) Token: 0x06000217 RID: 535
		private delegate AnimatorUpdateMode get_updateModeDelegate(IntPtr @this);

		// Token: 0x0200003E RID: 62
		// (Invoke) Token: 0x06000219 RID: 537
		private delegate void set_updateModeDelegate(IntPtr @this, AnimatorUpdateMode value);

		// Token: 0x0200003F RID: 63
		// (Invoke) Token: 0x0600021B RID: 539
		private delegate bool get_hasTransformHierarchyDelegate(IntPtr @this);

		// Token: 0x02000040 RID: 64
		// (Invoke) Token: 0x0600021D RID: 541
		private delegate bool get_allowConstantClipSamplingOptimizationDelegate(IntPtr @this);

		// Token: 0x02000041 RID: 65
		// (Invoke) Token: 0x0600021F RID: 543
		private delegate void set_allowConstantClipSamplingOptimizationDelegate(IntPtr @this, bool value);

		// Token: 0x02000042 RID: 66
		// (Invoke) Token: 0x06000221 RID: 545
		private delegate float get_gravityWeightDelegate(IntPtr @this);

		// Token: 0x02000043 RID: 67
		// (Invoke) Token: 0x06000223 RID: 547
		private delegate float GetGoalWeightPositionDelegate(IntPtr @this, AvatarIKGoal goal);

		// Token: 0x02000044 RID: 68
		// (Invoke) Token: 0x06000225 RID: 549
		private delegate void SetGoalWeightPositionDelegate(IntPtr @this, AvatarIKGoal goal, float value);

		// Token: 0x02000045 RID: 69
		// (Invoke) Token: 0x06000227 RID: 551
		private delegate float GetGoalWeightRotationDelegate(IntPtr @this, AvatarIKGoal goal);

		// Token: 0x02000046 RID: 70
		// (Invoke) Token: 0x06000229 RID: 553
		private delegate void SetGoalWeightRotationDelegate(IntPtr @this, AvatarIKGoal goal, float value);

		// Token: 0x02000047 RID: 71
		// (Invoke) Token: 0x0600022B RID: 555
		private delegate float GetHintWeightPositionDelegate(IntPtr @this, AvatarIKHint hint);

		// Token: 0x02000048 RID: 72
		// (Invoke) Token: 0x0600022D RID: 557
		private delegate void SetHintWeightPositionDelegate(IntPtr @this, AvatarIKHint hint, float value);

		// Token: 0x02000049 RID: 73
		// (Invoke) Token: 0x0600022F RID: 559
		private delegate void SetLookAtWeightInternalDelegate(IntPtr @this, float weight, float bodyWeight, float headWeight, float eyesWeight, float clampWeight);

		// Token: 0x0200004A RID: 74
		// (Invoke) Token: 0x06000231 RID: 561
		private delegate IntPtr GetBehaviourDelegate(IntPtr @this, IntPtr type);

		// Token: 0x0200004B RID: 75
		// (Invoke) Token: 0x06000233 RID: 563
		private delegate IntPtr InternalGetBehavioursDelegate(IntPtr @this, IntPtr type);

		// Token: 0x0200004C RID: 76
		// (Invoke) Token: 0x06000235 RID: 565
		private delegate IntPtr InternalGetBehavioursByKeyDelegate(IntPtr @this, int fullPathHash, int layerIndex, IntPtr type);

		// Token: 0x0200004D RID: 77
		// (Invoke) Token: 0x06000237 RID: 567
		private delegate bool get_stabilizeFeetDelegate(IntPtr @this);

		// Token: 0x0200004E RID: 78
		// (Invoke) Token: 0x06000239 RID: 569
		private delegate void set_stabilizeFeetDelegate(IntPtr @this, bool value);

		// Token: 0x0200004F RID: 79
		// (Invoke) Token: 0x0600023B RID: 571
		private delegate int get_layerCountDelegate(IntPtr @this);

		// Token: 0x02000050 RID: 80
		// (Invoke) Token: 0x0600023D RID: 573
		private delegate IntPtr GetLayerNameDelegate(IntPtr @this, int layerIndex);

		// Token: 0x02000051 RID: 81
		// (Invoke) Token: 0x0600023F RID: 575
		private delegate int GetLayerIndexDelegate(IntPtr @this, IntPtr layerName);

		// Token: 0x02000052 RID: 82
		// (Invoke) Token: 0x06000241 RID: 577
		private delegate float GetLayerWeightDelegate(IntPtr @this, int layerIndex);

		// Token: 0x02000053 RID: 83
		// (Invoke) Token: 0x06000243 RID: 579
		private delegate void SetLayerWeightDelegate(IntPtr @this, int layerIndex, float weight);

		// Token: 0x02000054 RID: 84
		// (Invoke) Token: 0x06000245 RID: 581
		private delegate void GetAnimatorTransitionInfoDelegate(IntPtr @this, int layerIndex, [Out] IntPtr info);

		// Token: 0x02000055 RID: 85
		// (Invoke) Token: 0x06000247 RID: 583
		private delegate int GetAnimatorClipInfoCountDelegate(IntPtr @this, int layerIndex, bool current);

		// Token: 0x02000056 RID: 86
		// (Invoke) Token: 0x06000249 RID: 585
		private delegate IntPtr GetCurrentAnimatorClipInfoDelegate(IntPtr @this, int layerIndex);

		// Token: 0x02000057 RID: 87
		// (Invoke) Token: 0x0600024B RID: 587
		private delegate IntPtr GetNextAnimatorClipInfoDelegate(IntPtr @this, int layerIndex);

		// Token: 0x02000058 RID: 88
		// (Invoke) Token: 0x0600024D RID: 589
		private delegate void GetAnimatorClipInfoInternalDelegate(IntPtr @this, int layerIndex, bool isCurrent, IntPtr clips);

		// Token: 0x02000059 RID: 89
		// (Invoke) Token: 0x0600024F RID: 591
		private delegate bool IsInTransitionDelegate(IntPtr @this, int layerIndex);

		// Token: 0x0200005A RID: 90
		// (Invoke) Token: 0x06000251 RID: 593
		private delegate IntPtr get_parametersDelegate(IntPtr @this);

		// Token: 0x0200005B RID: 91
		// (Invoke) Token: 0x06000253 RID: 595
		private delegate int get_parameterCountDelegate(IntPtr @this);

		// Token: 0x0200005C RID: 92
		// (Invoke) Token: 0x06000255 RID: 597
		private delegate IntPtr GetParameterInternalDelegate(IntPtr @this, int index);

		// Token: 0x0200005D RID: 93
		// (Invoke) Token: 0x06000257 RID: 599
		private delegate float get_feetPivotActiveDelegate(IntPtr @this);

		// Token: 0x0200005E RID: 94
		// (Invoke) Token: 0x06000259 RID: 601
		private delegate void set_feetPivotActiveDelegate(IntPtr @this, float value);

		// Token: 0x0200005F RID: 95
		// (Invoke) Token: 0x0600025B RID: 603
		private delegate float get_pivotWeightDelegate(IntPtr @this);

		// Token: 0x02000060 RID: 96
		// (Invoke) Token: 0x0600025D RID: 605
		private delegate void InterruptMatchTargetDelegate(IntPtr @this, bool completeMatch);

		// Token: 0x02000061 RID: 97
		// (Invoke) Token: 0x0600025F RID: 607
		private delegate bool get_isMatchingTargetDelegate(IntPtr @this);

		// Token: 0x02000062 RID: 98
		// (Invoke) Token: 0x06000261 RID: 609
		private delegate float get_speedDelegate(IntPtr @this);

		// Token: 0x02000063 RID: 99
		// (Invoke) Token: 0x06000263 RID: 611
		private delegate void CrossFadeInFixedTimeDelegate(IntPtr @this, int stateHashName, float fixedTransitionDuration, int layer, float fixedTimeOffset, float normalizedTransitionTime);

		// Token: 0x02000064 RID: 100
		// (Invoke) Token: 0x06000265 RID: 613
		private delegate void WriteDefaultValuesDelegate(IntPtr @this);

		// Token: 0x02000065 RID: 101
		// (Invoke) Token: 0x06000267 RID: 615
		private delegate void CrossFadeDelegate(IntPtr @this, int stateHashName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset, float normalizedTransitionTime);

		// Token: 0x02000066 RID: 102
		// (Invoke) Token: 0x06000269 RID: 617
		private delegate void PlayInFixedTimeDelegate(IntPtr @this, int stateNameHash, int layer, float fixedTime);

		// Token: 0x02000067 RID: 103
		// (Invoke) Token: 0x0600026B RID: 619
		private delegate void SetTargetDelegate(IntPtr @this, AvatarTarget targetIndex, float targetNormalizedTime);

		// Token: 0x02000068 RID: 104
		// (Invoke) Token: 0x0600026D RID: 621
		private delegate bool IsBoneTransformDelegate(IntPtr @this, IntPtr transform);

		// Token: 0x02000069 RID: 105
		// (Invoke) Token: 0x0600026F RID: 623
		private delegate IntPtr get_avatarRootDelegate(IntPtr @this);

		// Token: 0x0200006A RID: 106
		// (Invoke) Token: 0x06000271 RID: 625
		private delegate IntPtr GetBoneTransformInternalDelegate(IntPtr @this, int humanBoneId);

		// Token: 0x0200006B RID: 107
		// (Invoke) Token: 0x06000273 RID: 627
		private delegate AnimatorCullingMode get_cullingModeDelegate(IntPtr @this);

		// Token: 0x0200006C RID: 108
		// (Invoke) Token: 0x06000275 RID: 629
		private delegate void set_cullingModeDelegate(IntPtr @this, AnimatorCullingMode value);

		// Token: 0x0200006D RID: 109
		// (Invoke) Token: 0x06000277 RID: 631
		private delegate void StartPlaybackDelegate(IntPtr @this);

		// Token: 0x0200006E RID: 110
		// (Invoke) Token: 0x06000279 RID: 633
		private delegate float get_playbackTimeDelegate(IntPtr @this);

		// Token: 0x0200006F RID: 111
		// (Invoke) Token: 0x0600027B RID: 635
		private delegate void set_playbackTimeDelegate(IntPtr @this, float value);

		// Token: 0x02000070 RID: 112
		// (Invoke) Token: 0x0600027D RID: 637
		private delegate void StartRecordingDelegate(IntPtr @this, int frameCount);

		// Token: 0x02000071 RID: 113
		// (Invoke) Token: 0x0600027F RID: 639
		private delegate void StopRecordingDelegate(IntPtr @this);

		// Token: 0x02000072 RID: 114
		// (Invoke) Token: 0x06000281 RID: 641
		private delegate float GetRecorderStartTimeDelegate(IntPtr @this);

		// Token: 0x02000073 RID: 115
		// (Invoke) Token: 0x06000283 RID: 643
		private delegate float GetRecorderStopTimeDelegate(IntPtr @this);

		// Token: 0x02000074 RID: 116
		// (Invoke) Token: 0x06000285 RID: 645
		private delegate AnimatorRecorderMode get_recorderModeDelegate(IntPtr @this);

		// Token: 0x02000075 RID: 117
		// (Invoke) Token: 0x06000287 RID: 647
		private delegate void set_runtimeAnimatorControllerDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000076 RID: 118
		// (Invoke) Token: 0x06000289 RID: 649
		private delegate void ClearInternalControllerPlayableDelegate(IntPtr @this);

		// Token: 0x02000077 RID: 119
		// (Invoke) Token: 0x0600028B RID: 651
		private delegate bool HasStateDelegate(IntPtr @this, int layerIndex, int stateID);

		// Token: 0x02000078 RID: 120
		// (Invoke) Token: 0x0600028D RID: 653
		private delegate void set_avatarDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000079 RID: 121
		// (Invoke) Token: 0x0600028F RID: 655
		private delegate IntPtr GetStatsDelegate(IntPtr @this);

		// Token: 0x0200007A RID: 122
		// (Invoke) Token: 0x06000291 RID: 657
		private delegate void GetCurrentGraphDelegate(IntPtr @this, IntPtr graph);

		// Token: 0x0200007B RID: 123
		// (Invoke) Token: 0x06000293 RID: 659
		private delegate bool IsInIKPassDelegate(IntPtr @this);

		// Token: 0x0200007C RID: 124
		// (Invoke) Token: 0x06000295 RID: 661
		private delegate void SetFloatStringDelegate(IntPtr @this, IntPtr name, float value);

		// Token: 0x0200007D RID: 125
		// (Invoke) Token: 0x06000297 RID: 663
		private delegate void SetFloatIDDelegate(IntPtr @this, int id, float value);

		// Token: 0x0200007E RID: 126
		// (Invoke) Token: 0x06000299 RID: 665
		private delegate float GetFloatStringDelegate(IntPtr @this, IntPtr name);

		// Token: 0x0200007F RID: 127
		// (Invoke) Token: 0x0600029B RID: 667
		private delegate float GetFloatIDDelegate(IntPtr @this, int id);

		// Token: 0x02000080 RID: 128
		// (Invoke) Token: 0x0600029D RID: 669
		private delegate void SetBoolStringDelegate(IntPtr @this, IntPtr name, bool value);

		// Token: 0x02000081 RID: 129
		// (Invoke) Token: 0x0600029F RID: 671
		private delegate void SetBoolIDDelegate(IntPtr @this, int id, bool value);

		// Token: 0x02000082 RID: 130
		// (Invoke) Token: 0x060002A1 RID: 673
		private delegate bool GetBoolStringDelegate(IntPtr @this, IntPtr name);

		// Token: 0x02000083 RID: 131
		// (Invoke) Token: 0x060002A3 RID: 675
		private delegate bool GetBoolIDDelegate(IntPtr @this, int id);

		// Token: 0x02000084 RID: 132
		// (Invoke) Token: 0x060002A5 RID: 677
		private delegate void SetIntegerStringDelegate(IntPtr @this, IntPtr name, int value);

		// Token: 0x02000085 RID: 133
		// (Invoke) Token: 0x060002A7 RID: 679
		private delegate void SetIntegerIDDelegate(IntPtr @this, int id, int value);

		// Token: 0x02000086 RID: 134
		// (Invoke) Token: 0x060002A9 RID: 681
		private delegate int GetIntegerStringDelegate(IntPtr @this, IntPtr name);

		// Token: 0x02000087 RID: 135
		// (Invoke) Token: 0x060002AB RID: 683
		private delegate int GetIntegerIDDelegate(IntPtr @this, int id);

		// Token: 0x02000088 RID: 136
		// (Invoke) Token: 0x060002AD RID: 685
		private delegate void SetTriggerIDDelegate(IntPtr @this, int id);

		// Token: 0x02000089 RID: 137
		// (Invoke) Token: 0x060002AF RID: 687
		private delegate void ResetTriggerIDDelegate(IntPtr @this, int id);

		// Token: 0x0200008A RID: 138
		// (Invoke) Token: 0x060002B1 RID: 689
		private delegate bool IsParameterControlledByCurveStringDelegate(IntPtr @this, IntPtr name);

		// Token: 0x0200008B RID: 139
		// (Invoke) Token: 0x060002B3 RID: 691
		private delegate bool IsParameterControlledByCurveIDDelegate(IntPtr @this, int id);

		// Token: 0x0200008C RID: 140
		// (Invoke) Token: 0x060002B5 RID: 693
		private delegate void SetFloatStringDampDelegate(IntPtr @this, IntPtr name, float value, float dampTime, float deltaTime);

		// Token: 0x0200008D RID: 141
		// (Invoke) Token: 0x060002B7 RID: 695
		private delegate void SetFloatIDDampDelegate(IntPtr @this, int id, float value, float dampTime, float deltaTime);

		// Token: 0x0200008E RID: 142
		// (Invoke) Token: 0x060002B9 RID: 697
		private delegate bool get_layersAffectMassCenterDelegate(IntPtr @this);

		// Token: 0x0200008F RID: 143
		// (Invoke) Token: 0x060002BB RID: 699
		private delegate void set_layersAffectMassCenterDelegate(IntPtr @this, bool value);

		// Token: 0x02000090 RID: 144
		// (Invoke) Token: 0x060002BD RID: 701
		private delegate float get_leftFeetBottomHeightDelegate(IntPtr @this);

		// Token: 0x02000091 RID: 145
		// (Invoke) Token: 0x060002BF RID: 703
		private delegate float get_rightFeetBottomHeightDelegate(IntPtr @this);

		// Token: 0x02000092 RID: 146
		// (Invoke) Token: 0x060002C1 RID: 705
		private delegate bool get_supportsOnAnimatorMoveDelegate(IntPtr @this);

		// Token: 0x02000093 RID: 147
		// (Invoke) Token: 0x060002C3 RID: 707
		private delegate void OnUpdateModeChangedDelegate(IntPtr @this);

		// Token: 0x02000094 RID: 148
		// (Invoke) Token: 0x060002C5 RID: 709
		private delegate void OnCullingModeChangedDelegate(IntPtr @this);

		// Token: 0x02000095 RID: 149
		// (Invoke) Token: 0x060002C7 RID: 711
		private delegate void WriteDefaultPoseDelegate(IntPtr @this);

		// Token: 0x02000096 RID: 150
		// (Invoke) Token: 0x060002C9 RID: 713
		private delegate void UpdateDelegate(IntPtr @this, float deltaTime);

		// Token: 0x02000097 RID: 151
		// (Invoke) Token: 0x060002CB RID: 715
		private delegate void RebindDelegate(IntPtr @this, bool writeDefaultValues);

		// Token: 0x02000098 RID: 152
		// (Invoke) Token: 0x060002CD RID: 717
		private delegate void ApplyBuiltinRootMotionDelegate(IntPtr @this);

		// Token: 0x02000099 RID: 153
		// (Invoke) Token: 0x060002CF RID: 719
		private delegate void EvaluateControllerDelegate(IntPtr @this, float deltaTime);

		// Token: 0x0200009A RID: 154
		// (Invoke) Token: 0x060002D1 RID: 721
		private delegate IntPtr GetAnimatorStateNameDelegate(IntPtr @this, int layerIndex, bool current);

		// Token: 0x0200009B RID: 155
		// (Invoke) Token: 0x060002D3 RID: 723
		private delegate IntPtr ResolveHashDelegate(IntPtr @this, int hash);

		// Token: 0x0200009C RID: 156
		// (Invoke) Token: 0x060002D5 RID: 725
		private delegate bool get_logWarningsDelegate(IntPtr @this);

		// Token: 0x0200009D RID: 157
		// (Invoke) Token: 0x060002D7 RID: 727
		private delegate void set_logWarningsDelegate(IntPtr @this, bool value);

		// Token: 0x0200009E RID: 158
		// (Invoke) Token: 0x060002D9 RID: 729
		private delegate bool get_fireEventsDelegate(IntPtr @this);

		// Token: 0x0200009F RID: 159
		// (Invoke) Token: 0x060002DB RID: 731
		private delegate void set_fireEventsDelegate(IntPtr @this, bool value);

		// Token: 0x020000A0 RID: 160
		// (Invoke) Token: 0x060002DD RID: 733
		private delegate bool get_keepAnimatorStateOnDisableDelegate(IntPtr @this);

		// Token: 0x020000A1 RID: 161
		// (Invoke) Token: 0x060002DF RID: 735
		private delegate void set_keepAnimatorStateOnDisableDelegate(IntPtr @this, bool value);

		// Token: 0x020000A2 RID: 162
		// (Invoke) Token: 0x060002E1 RID: 737
		private delegate bool get_writeDefaultValuesOnDisableDelegate(IntPtr @this);

		// Token: 0x020000A3 RID: 163
		// (Invoke) Token: 0x060002E3 RID: 739
		private delegate void set_writeDefaultValuesOnDisableDelegate(IntPtr @this, bool value);

		// Token: 0x020000A4 RID: 164
		// (Invoke) Token: 0x060002E5 RID: 741
		private delegate void get_deltaPosition_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000A5 RID: 165
		// (Invoke) Token: 0x060002E7 RID: 743
		private delegate void get_deltaRotation_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000A6 RID: 166
		// (Invoke) Token: 0x060002E9 RID: 745
		private delegate void get_velocity_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000A7 RID: 167
		// (Invoke) Token: 0x060002EB RID: 747
		private delegate void get_angularVelocity_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000A8 RID: 168
		// (Invoke) Token: 0x060002ED RID: 749
		private delegate void get_rootPosition_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000A9 RID: 169
		// (Invoke) Token: 0x060002EF RID: 751
		private delegate void set_rootPosition_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000AA RID: 170
		// (Invoke) Token: 0x060002F1 RID: 753
		private delegate void get_rootRotation_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000AB RID: 171
		// (Invoke) Token: 0x060002F3 RID: 755
		private delegate void set_rootRotation_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000AC RID: 172
		// (Invoke) Token: 0x060002F5 RID: 757
		private delegate void get_bodyPositionInternal_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000AD RID: 173
		// (Invoke) Token: 0x060002F7 RID: 759
		private delegate void set_bodyPositionInternal_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000AE RID: 174
		// (Invoke) Token: 0x060002F9 RID: 761
		private delegate void get_bodyRotationInternal_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000AF RID: 175
		// (Invoke) Token: 0x060002FB RID: 763
		private delegate void set_bodyRotationInternal_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000B0 RID: 176
		// (Invoke) Token: 0x060002FD RID: 765
		private delegate void GetGoalPosition_InjectedDelegate(IntPtr @this, AvatarIKGoal goal, [Out] IntPtr ret);

		// Token: 0x020000B1 RID: 177
		// (Invoke) Token: 0x060002FF RID: 767
		private delegate void SetGoalPosition_InjectedDelegate(IntPtr @this, AvatarIKGoal goal, IntPtr goalPosition);

		// Token: 0x020000B2 RID: 178
		// (Invoke) Token: 0x06000301 RID: 769
		private delegate void GetGoalRotation_InjectedDelegate(IntPtr @this, AvatarIKGoal goal, [Out] IntPtr ret);

		// Token: 0x020000B3 RID: 179
		// (Invoke) Token: 0x06000303 RID: 771
		private delegate void SetGoalRotation_InjectedDelegate(IntPtr @this, AvatarIKGoal goal, IntPtr goalRotation);

		// Token: 0x020000B4 RID: 180
		// (Invoke) Token: 0x06000305 RID: 773
		private delegate void GetHintPosition_InjectedDelegate(IntPtr @this, AvatarIKHint hint, [Out] IntPtr ret);

		// Token: 0x020000B5 RID: 181
		// (Invoke) Token: 0x06000307 RID: 775
		private delegate void SetHintPosition_InjectedDelegate(IntPtr @this, AvatarIKHint hint, IntPtr hintPosition);

		// Token: 0x020000B6 RID: 182
		// (Invoke) Token: 0x06000309 RID: 777
		private delegate void SetLookAtPositionInternal_InjectedDelegate(IntPtr @this, IntPtr lookAtPosition);

		// Token: 0x020000B7 RID: 183
		// (Invoke) Token: 0x0600030B RID: 779
		private delegate void SetBoneLocalRotationInternal_InjectedDelegate(IntPtr @this, int humanBoneId, IntPtr rotation);

		// Token: 0x020000B8 RID: 184
		// (Invoke) Token: 0x0600030D RID: 781
		private delegate void get_pivotPosition_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000B9 RID: 185
		// (Invoke) Token: 0x0600030F RID: 783
		private delegate void MatchTarget_InjectedDelegate(IntPtr @this, IntPtr matchPosition, IntPtr matchRotation, int targetBodyPart, IntPtr weightMask, float startNormalizedTime, float targetNormalizedTime, bool completeMatch);

		// Token: 0x020000BA RID: 186
		// (Invoke) Token: 0x06000311 RID: 785
		private delegate void get_targetPosition_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000BB RID: 187
		// (Invoke) Token: 0x06000313 RID: 787
		private delegate void get_targetRotation_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);
	}
}

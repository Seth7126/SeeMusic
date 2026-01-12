using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Playables;

namespace UnityEngine.Animations
{
	// Token: 0x02000152 RID: 338
	[StructLayout(2)]
	public struct AnimatorControllerPlayable
	{
		// Token: 0x06000641 RID: 1601 RVA: 0x0000D020 File Offset: 0x0000B220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167583, XrefRangeEnd = 1167591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AnimatorControllerPlayable(PlayableHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorControllerPlayable.NativeMethodInfoPtr__ctor_Internal_Void_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x0000D068 File Offset: 0x0000B268
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 845293, RefRangeEnd = 845331, XrefRangeStart = 845293, XrefRangeEnd = 845331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayableHandle GetHandle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorControllerPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x0000D0AC File Offset: 0x0000B2AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1167603, RefRangeEnd = 1167604, XrefRangeStart = 1167591, XrefRangeEnd = 1167603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetHandle(PlayableHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorControllerPlayable.NativeMethodInfoPtr_SetHandle_Public_Void_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x0000D0F4 File Offset: 0x0000B2F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167604, XrefRangeEnd = 1167611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(AnimatorControllerPlayable other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorControllerPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AnimatorControllerPlayable_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0000D148 File Offset: 0x0000B348
		// Note: this type is marked as 'beforefieldinit'.
		static AnimatorControllerPlayable()
		{
			Il2CppClassPointerStore<AnimatorControllerPlayable>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine.Animations", "AnimatorControllerPlayable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimatorControllerPlayable>.NativeClassPtr);
			AnimatorControllerPlayable.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorControllerPlayable>.NativeClassPtr, "m_Handle");
			AnimatorControllerPlayable.NativeFieldInfoPtr_m_NullPlayable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorControllerPlayable>.NativeClassPtr, "m_NullPlayable");
			AnimatorControllerPlayable.NativeMethodInfoPtr__ctor_Internal_Void_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorControllerPlayable>.NativeClassPtr, 100663446);
			AnimatorControllerPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorControllerPlayable>.NativeClassPtr, 100663447);
			AnimatorControllerPlayable.NativeMethodInfoPtr_SetHandle_Public_Void_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorControllerPlayable>.NativeClassPtr, 100663448);
			AnimatorControllerPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AnimatorControllerPlayable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorControllerPlayable>.NativeClassPtr, 100663449);
			AnimatorControllerPlayable.GetAnimatorClipInfoInternalDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.GetAnimatorClipInfoInternalDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::GetAnimatorClipInfoInternal");
			AnimatorControllerPlayable.GetAnimatorControllerInternalDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.GetAnimatorControllerInternalDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::GetAnimatorControllerInternal");
			AnimatorControllerPlayable.GetLayerCountInternalDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.GetLayerCountInternalDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::GetLayerCountInternal");
			AnimatorControllerPlayable.GetLayerNameInternalDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.GetLayerNameInternalDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::GetLayerNameInternal");
			AnimatorControllerPlayable.GetLayerIndexInternalDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.GetLayerIndexInternalDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::GetLayerIndexInternal");
			AnimatorControllerPlayable.GetLayerWeightInternalDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.GetLayerWeightInternalDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::GetLayerWeightInternal");
			AnimatorControllerPlayable.SetLayerWeightInternalDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.SetLayerWeightInternalDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::SetLayerWeightInternal");
			AnimatorControllerPlayable.GetCurrentAnimatorClipInfoInternalDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.GetCurrentAnimatorClipInfoInternalDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::GetCurrentAnimatorClipInfoInternal");
			AnimatorControllerPlayable.GetAnimatorClipInfoCountInternalDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.GetAnimatorClipInfoCountInternalDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::GetAnimatorClipInfoCountInternal");
			AnimatorControllerPlayable.GetNextAnimatorClipInfoInternalDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.GetNextAnimatorClipInfoInternalDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::GetNextAnimatorClipInfoInternal");
			AnimatorControllerPlayable.ResolveHashInternalDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.ResolveHashInternalDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::ResolveHashInternal");
			AnimatorControllerPlayable.IsInTransitionInternalDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.IsInTransitionInternalDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::IsInTransitionInternal");
			AnimatorControllerPlayable.GetParametersArrayInternalDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.GetParametersArrayInternalDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::GetParametersArrayInternal");
			AnimatorControllerPlayable.GetParameterInternalDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.GetParameterInternalDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::GetParameterInternal");
			AnimatorControllerPlayable.GetParameterCountInternalDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.GetParameterCountInternalDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::GetParameterCountInternal");
			AnimatorControllerPlayable.StringToHashDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.StringToHashDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::StringToHash");
			AnimatorControllerPlayable.CrossFadeInFixedTimeInternalDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.CrossFadeInFixedTimeInternalDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::CrossFadeInFixedTimeInternal");
			AnimatorControllerPlayable.CrossFadeInternalDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.CrossFadeInternalDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::CrossFadeInternal");
			AnimatorControllerPlayable.PlayInFixedTimeInternalDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.PlayInFixedTimeInternalDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::PlayInFixedTimeInternal");
			AnimatorControllerPlayable.PlayInternalDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.PlayInternalDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::PlayInternal");
			AnimatorControllerPlayable.HasStateInternalDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.HasStateInternalDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::HasStateInternal");
			AnimatorControllerPlayable.SetFloatStringDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.SetFloatStringDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::SetFloatString");
			AnimatorControllerPlayable.SetFloatIDDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.SetFloatIDDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::SetFloatID");
			AnimatorControllerPlayable.GetFloatStringDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.GetFloatStringDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::GetFloatString");
			AnimatorControllerPlayable.GetFloatIDDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.GetFloatIDDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::GetFloatID");
			AnimatorControllerPlayable.SetBoolStringDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.SetBoolStringDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::SetBoolString");
			AnimatorControllerPlayable.SetBoolIDDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.SetBoolIDDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::SetBoolID");
			AnimatorControllerPlayable.GetBoolStringDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.GetBoolStringDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::GetBoolString");
			AnimatorControllerPlayable.GetBoolIDDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.GetBoolIDDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::GetBoolID");
			AnimatorControllerPlayable.SetIntegerStringDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.SetIntegerStringDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::SetIntegerString");
			AnimatorControllerPlayable.SetIntegerIDDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.SetIntegerIDDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::SetIntegerID");
			AnimatorControllerPlayable.GetIntegerStringDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.GetIntegerStringDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::GetIntegerString");
			AnimatorControllerPlayable.GetIntegerIDDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.GetIntegerIDDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::GetIntegerID");
			AnimatorControllerPlayable.SetTriggerStringDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.SetTriggerStringDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::SetTriggerString");
			AnimatorControllerPlayable.SetTriggerIDDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.SetTriggerIDDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::SetTriggerID");
			AnimatorControllerPlayable.ResetTriggerStringDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.ResetTriggerStringDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::ResetTriggerString");
			AnimatorControllerPlayable.ResetTriggerIDDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.ResetTriggerIDDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::ResetTriggerID");
			AnimatorControllerPlayable.IsParameterControlledByCurveStringDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.IsParameterControlledByCurveStringDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::IsParameterControlledByCurveString");
			AnimatorControllerPlayable.IsParameterControlledByCurveIDDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.IsParameterControlledByCurveIDDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::IsParameterControlledByCurveID");
			AnimatorControllerPlayable.CreateHandleInternal_InjectedDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.CreateHandleInternal_InjectedDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::CreateHandleInternal_Injected");
			AnimatorControllerPlayable.GetCurrentAnimatorStateInfoInternal_InjectedDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.GetCurrentAnimatorStateInfoInternal_InjectedDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::GetCurrentAnimatorStateInfoInternal_Injected");
			AnimatorControllerPlayable.GetNextAnimatorStateInfoInternal_InjectedDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.GetNextAnimatorStateInfoInternal_InjectedDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::GetNextAnimatorStateInfoInternal_Injected");
			AnimatorControllerPlayable.GetAnimatorTransitionInfoInternal_InjectedDelegateField = IL2CPP.ResolveICall<AnimatorControllerPlayable.GetAnimatorTransitionInfoInternal_InjectedDelegate>("UnityEngine.Animations.AnimatorControllerPlayable::GetAnimatorTransitionInfoInternal_Injected");
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0000D475 File Offset: 0x0000B675
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AnimatorControllerPlayable>.NativeClassPtr, ref this));
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x0000D488 File Offset: 0x0000B688
		// (set) Token: 0x06000648 RID: 1608 RVA: 0x0000D4A6 File Offset: 0x0000B6A6
		public unsafe static AnimatorControllerPlayable m_NullPlayable
		{
			get
			{
				AnimatorControllerPlayable animatorControllerPlayable;
				IL2CPP.il2cpp_field_static_get_value(AnimatorControllerPlayable.NativeFieldInfoPtr_m_NullPlayable, (void*)(&animatorControllerPlayable));
				return animatorControllerPlayable;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AnimatorControllerPlayable.NativeFieldInfoPtr_m_NullPlayable, (void*)(&value));
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x0000D4B8 File Offset: 0x0000B6B8
		public static AnimatorControllerPlayable Null
		{
			get
			{
				return AnimatorControllerPlayable.m_NullPlayable;
			}
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0000D4D0 File Offset: 0x0000B6D0
		public static AnimatorControllerPlayable Create(PlayableGraph graph, RuntimeAnimatorController controller)
		{
			PlayableHandle playableHandle = AnimatorControllerPlayable.CreateHandle(graph, controller);
			return new AnimatorControllerPlayable(playableHandle);
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0000D4F0 File Offset: 0x0000B6F0
		public static PlayableHandle CreateHandle(PlayableGraph graph, RuntimeAnimatorController controller)
		{
			PlayableHandle @null = PlayableHandle.Null;
			bool flag = !AnimatorControllerPlayable.CreateHandleInternal(graph, controller, ref @null);
			PlayableHandle playableHandle;
			if (flag)
			{
				playableHandle = PlayableHandle.Null;
			}
			else
			{
				playableHandle = @null;
			}
			return playableHandle;
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0000D524 File Offset: 0x0000B724
		public static implicit operator Playable(AnimatorControllerPlayable playable)
		{
			return new Playable(playable.GetHandle());
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0000D544 File Offset: 0x0000B744
		public static explicit operator AnimatorControllerPlayable(Playable playable)
		{
			return new AnimatorControllerPlayable(playable.GetHandle());
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0000D564 File Offset: 0x0000B764
		public float GetFloat(string name)
		{
			return AnimatorControllerPlayable.GetFloatString(ref this.m_Handle, name);
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0000D584 File Offset: 0x0000B784
		public float GetFloat(int id)
		{
			return AnimatorControllerPlayable.GetFloatID(ref this.m_Handle, id);
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0000D5A2 File Offset: 0x0000B7A2
		public void SetFloat(string name, float value)
		{
			AnimatorControllerPlayable.SetFloatString(ref this.m_Handle, name, value);
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0000D5B3 File Offset: 0x0000B7B3
		public void SetFloat(int id, float value)
		{
			AnimatorControllerPlayable.SetFloatID(ref this.m_Handle, id, value);
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0000D5C4 File Offset: 0x0000B7C4
		public bool GetBool(string name)
		{
			return AnimatorControllerPlayable.GetBoolString(ref this.m_Handle, name);
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x0000D5E4 File Offset: 0x0000B7E4
		public bool GetBool(int id)
		{
			return AnimatorControllerPlayable.GetBoolID(ref this.m_Handle, id);
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x0000D602 File Offset: 0x0000B802
		public void SetBool(string name, bool value)
		{
			AnimatorControllerPlayable.SetBoolString(ref this.m_Handle, name, value);
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0000D613 File Offset: 0x0000B813
		public void SetBool(int id, bool value)
		{
			AnimatorControllerPlayable.SetBoolID(ref this.m_Handle, id, value);
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x0000D624 File Offset: 0x0000B824
		public int GetInteger(string name)
		{
			return AnimatorControllerPlayable.GetIntegerString(ref this.m_Handle, name);
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x0000D644 File Offset: 0x0000B844
		public int GetInteger(int id)
		{
			return AnimatorControllerPlayable.GetIntegerID(ref this.m_Handle, id);
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x0000D662 File Offset: 0x0000B862
		public void SetInteger(string name, int value)
		{
			AnimatorControllerPlayable.SetIntegerString(ref this.m_Handle, name, value);
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x0000D673 File Offset: 0x0000B873
		public void SetInteger(int id, int value)
		{
			AnimatorControllerPlayable.SetIntegerID(ref this.m_Handle, id, value);
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x0000D684 File Offset: 0x0000B884
		public void SetTrigger(string name)
		{
			AnimatorControllerPlayable.SetTriggerString(ref this.m_Handle, name);
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x0000D694 File Offset: 0x0000B894
		public void SetTrigger(int id)
		{
			AnimatorControllerPlayable.SetTriggerID(ref this.m_Handle, id);
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0000D6A4 File Offset: 0x0000B8A4
		public void ResetTrigger(string name)
		{
			AnimatorControllerPlayable.ResetTriggerString(ref this.m_Handle, name);
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x0000D6B4 File Offset: 0x0000B8B4
		public void ResetTrigger(int id)
		{
			AnimatorControllerPlayable.ResetTriggerID(ref this.m_Handle, id);
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x0000D6C4 File Offset: 0x0000B8C4
		public bool IsParameterControlledByCurve(string name)
		{
			return AnimatorControllerPlayable.IsParameterControlledByCurveString(ref this.m_Handle, name);
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x0000D6E4 File Offset: 0x0000B8E4
		public bool IsParameterControlledByCurve(int id)
		{
			return AnimatorControllerPlayable.IsParameterControlledByCurveID(ref this.m_Handle, id);
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0000D704 File Offset: 0x0000B904
		public int GetLayerCount()
		{
			return AnimatorControllerPlayable.GetLayerCountInternal(ref this.m_Handle);
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x0000D724 File Offset: 0x0000B924
		public string GetLayerName(int layerIndex)
		{
			return AnimatorControllerPlayable.GetLayerNameInternal(ref this.m_Handle, layerIndex);
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0000D744 File Offset: 0x0000B944
		public int GetLayerIndex(string layerName)
		{
			return AnimatorControllerPlayable.GetLayerIndexInternal(ref this.m_Handle, layerName);
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0000D764 File Offset: 0x0000B964
		public float GetLayerWeight(int layerIndex)
		{
			return AnimatorControllerPlayable.GetLayerWeightInternal(ref this.m_Handle, layerIndex);
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0000D782 File Offset: 0x0000B982
		public void SetLayerWeight(int layerIndex, float weight)
		{
			AnimatorControllerPlayable.SetLayerWeightInternal(ref this.m_Handle, layerIndex, weight);
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x0000D794 File Offset: 0x0000B994
		public AnimatorStateInfo GetCurrentAnimatorStateInfo(int layerIndex)
		{
			return AnimatorControllerPlayable.GetCurrentAnimatorStateInfoInternal(ref this.m_Handle, layerIndex);
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0000D7B4 File Offset: 0x0000B9B4
		public AnimatorStateInfo GetNextAnimatorStateInfo(int layerIndex)
		{
			return AnimatorControllerPlayable.GetNextAnimatorStateInfoInternal(ref this.m_Handle, layerIndex);
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x0000D7D4 File Offset: 0x0000B9D4
		public AnimatorTransitionInfo GetAnimatorTransitionInfo(int layerIndex)
		{
			return AnimatorControllerPlayable.GetAnimatorTransitionInfoInternal(ref this.m_Handle, layerIndex);
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x0000D7F4 File Offset: 0x0000B9F4
		public Il2CppStructArray<AnimatorClipInfo> GetCurrentAnimatorClipInfo(int layerIndex)
		{
			return AnimatorControllerPlayable.GetCurrentAnimatorClipInfoInternal(ref this.m_Handle, layerIndex);
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x0000D814 File Offset: 0x0000BA14
		public void GetCurrentAnimatorClipInfo(int layerIndex, List<AnimatorClipInfo> clips)
		{
			bool flag = clips == null;
			if (flag)
			{
				throw new ArgumentNullException("clips");
			}
			AnimatorControllerPlayable.GetAnimatorClipInfoInternal(ref this.m_Handle, layerIndex, true, clips);
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x0000D844 File Offset: 0x0000BA44
		public void GetNextAnimatorClipInfo(int layerIndex, List<AnimatorClipInfo> clips)
		{
			bool flag = clips == null;
			if (flag)
			{
				throw new ArgumentNullException("clips");
			}
			AnimatorControllerPlayable.GetAnimatorClipInfoInternal(ref this.m_Handle, layerIndex, false, clips);
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x0000D874 File Offset: 0x0000BA74
		public static void GetAnimatorClipInfoInternal(ref PlayableHandle handle, int layerIndex, bool isCurrent, Object clips)
		{
			AnimatorControllerPlayable.GetAnimatorClipInfoInternalDelegateField(ref handle, layerIndex, isCurrent, IL2CPP.Il2CppObjectBaseToPtr(clips));
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0000D898 File Offset: 0x0000BA98
		public int GetCurrentAnimatorClipInfoCount(int layerIndex)
		{
			return AnimatorControllerPlayable.GetAnimatorClipInfoCountInternal(ref this.m_Handle, layerIndex, true);
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0000D8B8 File Offset: 0x0000BAB8
		public int GetNextAnimatorClipInfoCount(int layerIndex)
		{
			return AnimatorControllerPlayable.GetAnimatorClipInfoCountInternal(ref this.m_Handle, layerIndex, false);
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x0000D8D8 File Offset: 0x0000BAD8
		public Il2CppStructArray<AnimatorClipInfo> GetNextAnimatorClipInfo(int layerIndex)
		{
			return AnimatorControllerPlayable.GetNextAnimatorClipInfoInternal(ref this.m_Handle, layerIndex);
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0000D8F8 File Offset: 0x0000BAF8
		public bool IsInTransition(int layerIndex)
		{
			return AnimatorControllerPlayable.IsInTransitionInternal(ref this.m_Handle, layerIndex);
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x0000D918 File Offset: 0x0000BB18
		public int GetParameterCount()
		{
			return AnimatorControllerPlayable.GetParameterCountInternal(ref this.m_Handle);
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00005CD9 File Offset: 0x00003ED9
		public AnimatorControllerParameter GetParameter(int index)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x0000D935 File Offset: 0x0000BB35
		public void CrossFadeInFixedTime(string stateName, float transitionDuration)
		{
			AnimatorControllerPlayable.CrossFadeInFixedTimeInternal(ref this.m_Handle, AnimatorControllerPlayable.StringToHash(stateName), transitionDuration, -1, 0f);
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0000D951 File Offset: 0x0000BB51
		public void CrossFadeInFixedTime(string stateName, float transitionDuration, int layer)
		{
			AnimatorControllerPlayable.CrossFadeInFixedTimeInternal(ref this.m_Handle, AnimatorControllerPlayable.StringToHash(stateName), transitionDuration, layer, 0f);
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x0000D96D File Offset: 0x0000BB6D
		public void CrossFadeInFixedTime(string stateName, float transitionDuration, int layer, float fixedTime)
		{
			AnimatorControllerPlayable.CrossFadeInFixedTimeInternal(ref this.m_Handle, AnimatorControllerPlayable.StringToHash(stateName), transitionDuration, layer, fixedTime);
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x0000D986 File Offset: 0x0000BB86
		public void CrossFadeInFixedTime(int stateNameHash, float transitionDuration)
		{
			AnimatorControllerPlayable.CrossFadeInFixedTimeInternal(ref this.m_Handle, stateNameHash, transitionDuration, -1, 0f);
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0000D99D File Offset: 0x0000BB9D
		public void CrossFadeInFixedTime(int stateNameHash, float transitionDuration, int layer)
		{
			AnimatorControllerPlayable.CrossFadeInFixedTimeInternal(ref this.m_Handle, stateNameHash, transitionDuration, layer, 0f);
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0000D9B4 File Offset: 0x0000BBB4
		public void CrossFadeInFixedTime(int stateNameHash, float transitionDuration, int layer, float fixedTime)
		{
			AnimatorControllerPlayable.CrossFadeInFixedTimeInternal(ref this.m_Handle, stateNameHash, transitionDuration, layer, fixedTime);
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x0000D9C8 File Offset: 0x0000BBC8
		public void CrossFade(string stateName, float transitionDuration)
		{
			AnimatorControllerPlayable.CrossFadeInternal(ref this.m_Handle, AnimatorControllerPlayable.StringToHash(stateName), transitionDuration, -1, float.NegativeInfinity);
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x0000D9E4 File Offset: 0x0000BBE4
		public void CrossFade(string stateName, float transitionDuration, int layer)
		{
			AnimatorControllerPlayable.CrossFadeInternal(ref this.m_Handle, AnimatorControllerPlayable.StringToHash(stateName), transitionDuration, layer, float.NegativeInfinity);
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0000DA00 File Offset: 0x0000BC00
		public void CrossFade(string stateName, float transitionDuration, int layer, float normalizedTime)
		{
			AnimatorControllerPlayable.CrossFadeInternal(ref this.m_Handle, AnimatorControllerPlayable.StringToHash(stateName), transitionDuration, layer, normalizedTime);
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x0000DA19 File Offset: 0x0000BC19
		public void CrossFade(int stateNameHash, float transitionDuration)
		{
			AnimatorControllerPlayable.CrossFadeInternal(ref this.m_Handle, stateNameHash, transitionDuration, -1, float.NegativeInfinity);
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x0000DA30 File Offset: 0x0000BC30
		public void CrossFade(int stateNameHash, float transitionDuration, int layer)
		{
			AnimatorControllerPlayable.CrossFadeInternal(ref this.m_Handle, stateNameHash, transitionDuration, layer, float.NegativeInfinity);
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x0000DA47 File Offset: 0x0000BC47
		public void CrossFade(int stateNameHash, float transitionDuration, int layer, float normalizedTime)
		{
			AnimatorControllerPlayable.CrossFadeInternal(ref this.m_Handle, stateNameHash, transitionDuration, layer, normalizedTime);
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x0000DA5B File Offset: 0x0000BC5B
		public void PlayInFixedTime(string stateName)
		{
			AnimatorControllerPlayable.PlayInFixedTimeInternal(ref this.m_Handle, AnimatorControllerPlayable.StringToHash(stateName), -1, float.NegativeInfinity);
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x0000DA76 File Offset: 0x0000BC76
		public void PlayInFixedTime(string stateName, int layer)
		{
			AnimatorControllerPlayable.PlayInFixedTimeInternal(ref this.m_Handle, AnimatorControllerPlayable.StringToHash(stateName), layer, float.NegativeInfinity);
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0000DA91 File Offset: 0x0000BC91
		public void PlayInFixedTime(string stateName, int layer, float fixedTime)
		{
			AnimatorControllerPlayable.PlayInFixedTimeInternal(ref this.m_Handle, AnimatorControllerPlayable.StringToHash(stateName), layer, fixedTime);
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x0000DAA8 File Offset: 0x0000BCA8
		public void PlayInFixedTime(int stateNameHash)
		{
			AnimatorControllerPlayable.PlayInFixedTimeInternal(ref this.m_Handle, stateNameHash, -1, float.NegativeInfinity);
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x0000DABE File Offset: 0x0000BCBE
		public void PlayInFixedTime(int stateNameHash, int layer)
		{
			AnimatorControllerPlayable.PlayInFixedTimeInternal(ref this.m_Handle, stateNameHash, layer, float.NegativeInfinity);
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x0000DAD4 File Offset: 0x0000BCD4
		public void PlayInFixedTime(int stateNameHash, int layer, float fixedTime)
		{
			AnimatorControllerPlayable.PlayInFixedTimeInternal(ref this.m_Handle, stateNameHash, layer, fixedTime);
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x0000DAE6 File Offset: 0x0000BCE6
		public void Play(string stateName)
		{
			AnimatorControllerPlayable.PlayInternal(ref this.m_Handle, AnimatorControllerPlayable.StringToHash(stateName), -1, float.NegativeInfinity);
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0000DB01 File Offset: 0x0000BD01
		public void Play(string stateName, int layer)
		{
			AnimatorControllerPlayable.PlayInternal(ref this.m_Handle, AnimatorControllerPlayable.StringToHash(stateName), layer, float.NegativeInfinity);
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0000DB1C File Offset: 0x0000BD1C
		public void Play(string stateName, int layer, float normalizedTime)
		{
			AnimatorControllerPlayable.PlayInternal(ref this.m_Handle, AnimatorControllerPlayable.StringToHash(stateName), layer, normalizedTime);
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0000DB33 File Offset: 0x0000BD33
		public void Play(int stateNameHash)
		{
			AnimatorControllerPlayable.PlayInternal(ref this.m_Handle, stateNameHash, -1, float.NegativeInfinity);
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x0000DB49 File Offset: 0x0000BD49
		public void Play(int stateNameHash, int layer)
		{
			AnimatorControllerPlayable.PlayInternal(ref this.m_Handle, stateNameHash, layer, float.NegativeInfinity);
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x0000DB5F File Offset: 0x0000BD5F
		public void Play(int stateNameHash, int layer, float normalizedTime)
		{
			AnimatorControllerPlayable.PlayInternal(ref this.m_Handle, stateNameHash, layer, normalizedTime);
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x0000DB74 File Offset: 0x0000BD74
		public bool HasState(int layerIndex, int stateID)
		{
			return AnimatorControllerPlayable.HasStateInternal(ref this.m_Handle, layerIndex, stateID);
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x0000DB94 File Offset: 0x0000BD94
		public string ResolveHash(int hash)
		{
			return AnimatorControllerPlayable.ResolveHashInternal(ref this.m_Handle, hash);
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x0000DBB2 File Offset: 0x0000BDB2
		public static bool CreateHandleInternal(PlayableGraph graph, RuntimeAnimatorController controller, ref PlayableHandle handle)
		{
			return AnimatorControllerPlayable.CreateHandleInternal_Injected(ref graph, controller, ref handle);
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x0000DBC0 File Offset: 0x0000BDC0
		public static RuntimeAnimatorController GetAnimatorControllerInternal(ref PlayableHandle handle)
		{
			IntPtr intPtr = AnimatorControllerPlayable.GetAnimatorControllerInternalDelegateField(ref handle);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RuntimeAnimatorController>(intPtr2) : null;
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x0000DBF3 File Offset: 0x0000BDF3
		public static int GetLayerCountInternal(ref PlayableHandle handle)
		{
			return AnimatorControllerPlayable.GetLayerCountInternalDelegateField(ref handle);
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x0000DC04 File Offset: 0x0000BE04
		public static string GetLayerNameInternal(ref PlayableHandle handle, int layerIndex)
		{
			IntPtr intPtr = AnimatorControllerPlayable.GetLayerNameInternalDelegateField(ref handle, layerIndex);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x0000DC30 File Offset: 0x0000BE30
		public static int GetLayerIndexInternal(ref PlayableHandle handle, string layerName)
		{
			return AnimatorControllerPlayable.GetLayerIndexInternalDelegateField(ref handle, IL2CPP.ManagedStringToIl2Cpp(layerName));
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x0000DC49 File Offset: 0x0000BE49
		public static float GetLayerWeightInternal(ref PlayableHandle handle, int layerIndex)
		{
			return AnimatorControllerPlayable.GetLayerWeightInternalDelegateField(ref handle, layerIndex);
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x0000DC5D File Offset: 0x0000BE5D
		public static void SetLayerWeightInternal(ref PlayableHandle handle, int layerIndex, float weight)
		{
			AnimatorControllerPlayable.SetLayerWeightInternalDelegateField(ref handle, layerIndex, weight);
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0000DC78 File Offset: 0x0000BE78
		public static AnimatorStateInfo GetCurrentAnimatorStateInfoInternal(ref PlayableHandle handle, int layerIndex)
		{
			AnimatorStateInfo animatorStateInfo;
			AnimatorControllerPlayable.GetCurrentAnimatorStateInfoInternal_Injected(ref handle, layerIndex, out animatorStateInfo);
			return animatorStateInfo;
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0000DC90 File Offset: 0x0000BE90
		public static AnimatorStateInfo GetNextAnimatorStateInfoInternal(ref PlayableHandle handle, int layerIndex)
		{
			AnimatorStateInfo animatorStateInfo;
			AnimatorControllerPlayable.GetNextAnimatorStateInfoInternal_Injected(ref handle, layerIndex, out animatorStateInfo);
			return animatorStateInfo;
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x0000DCA8 File Offset: 0x0000BEA8
		public static AnimatorTransitionInfo GetAnimatorTransitionInfoInternal(ref PlayableHandle handle, int layerIndex)
		{
			AnimatorTransitionInfo animatorTransitionInfo;
			AnimatorControllerPlayable.GetAnimatorTransitionInfoInternal_Injected(ref handle, layerIndex, out animatorTransitionInfo);
			return animatorTransitionInfo;
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0000DCC0 File Offset: 0x0000BEC0
		public static Il2CppStructArray<AnimatorClipInfo> GetCurrentAnimatorClipInfoInternal(ref PlayableHandle handle, int layerIndex)
		{
			IntPtr intPtr = AnimatorControllerPlayable.GetCurrentAnimatorClipInfoInternalDelegateField(ref handle, layerIndex);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<AnimatorClipInfo>>(intPtr2) : null;
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0000DCF7 File Offset: 0x0000BEF7
		public static int GetAnimatorClipInfoCountInternal(ref PlayableHandle handle, int layerIndex, bool current)
		{
			return AnimatorControllerPlayable.GetAnimatorClipInfoCountInternalDelegateField(ref handle, layerIndex, current);
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x0000DD10 File Offset: 0x0000BF10
		public static Il2CppStructArray<AnimatorClipInfo> GetNextAnimatorClipInfoInternal(ref PlayableHandle handle, int layerIndex)
		{
			IntPtr intPtr = AnimatorControllerPlayable.GetNextAnimatorClipInfoInternalDelegateField(ref handle, layerIndex);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<AnimatorClipInfo>>(intPtr2) : null;
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x0000DD48 File Offset: 0x0000BF48
		public static string ResolveHashInternal(ref PlayableHandle handle, int hash)
		{
			IntPtr intPtr = AnimatorControllerPlayable.ResolveHashInternalDelegateField(ref handle, hash);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0000DD74 File Offset: 0x0000BF74
		public static bool IsInTransitionInternal(ref PlayableHandle handle, int layerIndex)
		{
			return AnimatorControllerPlayable.IsInTransitionInternalDelegateField(ref handle, layerIndex);
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x0000DD88 File Offset: 0x0000BF88
		public static Il2CppReferenceArray<AnimatorControllerParameter> GetParametersArrayInternal(ref PlayableHandle handle)
		{
			IntPtr intPtr = AnimatorControllerPlayable.GetParametersArrayInternalDelegateField(ref handle);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AnimatorControllerParameter>>(intPtr2) : null;
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x0000DDBC File Offset: 0x0000BFBC
		public static AnimatorControllerParameter GetParameterInternal(ref PlayableHandle handle, int index)
		{
			IntPtr intPtr = AnimatorControllerPlayable.GetParameterInternalDelegateField(ref handle, index);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimatorControllerParameter>(intPtr2) : null;
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x0000DDF3 File Offset: 0x0000BFF3
		public static int GetParameterCountInternal(ref PlayableHandle handle)
		{
			return AnimatorControllerPlayable.GetParameterCountInternalDelegateField(ref handle);
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x0000DE03 File Offset: 0x0000C003
		public static int StringToHash(string name)
		{
			return AnimatorControllerPlayable.StringToHashDelegateField(IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x0000DE18 File Offset: 0x0000C018
		public static void CrossFadeInFixedTimeInternal(ref PlayableHandle handle, int stateNameHash, float transitionDuration, int layer, float fixedTime)
		{
			AnimatorControllerPlayable.CrossFadeInFixedTimeInternalDelegateField(ref handle, stateNameHash, transitionDuration, layer, fixedTime);
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x0000DE38 File Offset: 0x0000C038
		public static void CrossFadeInternal(ref PlayableHandle handle, int stateNameHash, float transitionDuration, int layer, float normalizedTime)
		{
			AnimatorControllerPlayable.CrossFadeInternalDelegateField(ref handle, stateNameHash, transitionDuration, layer, normalizedTime);
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x0000DE58 File Offset: 0x0000C058
		public static void PlayInFixedTimeInternal(ref PlayableHandle handle, int stateNameHash, int layer, float fixedTime)
		{
			AnimatorControllerPlayable.PlayInFixedTimeInternalDelegateField(ref handle, stateNameHash, layer, fixedTime);
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x0000DE74 File Offset: 0x0000C074
		public static void PlayInternal(ref PlayableHandle handle, int stateNameHash, int layer, float normalizedTime)
		{
			AnimatorControllerPlayable.PlayInternalDelegateField(ref handle, stateNameHash, layer, normalizedTime);
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x0000DE90 File Offset: 0x0000C090
		public static bool HasStateInternal(ref PlayableHandle handle, int layerIndex, int stateID)
		{
			return AnimatorControllerPlayable.HasStateInternalDelegateField(ref handle, layerIndex, stateID);
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x0000DEA8 File Offset: 0x0000C0A8
		public static void SetFloatString(ref PlayableHandle handle, string name, float value)
		{
			AnimatorControllerPlayable.SetFloatStringDelegateField(ref handle, IL2CPP.ManagedStringToIl2Cpp(name), value);
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x0000DEC5 File Offset: 0x0000C0C5
		public static void SetFloatID(ref PlayableHandle handle, int id, float value)
		{
			AnimatorControllerPlayable.SetFloatIDDelegateField(ref handle, id, value);
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0000DEDD File Offset: 0x0000C0DD
		public static float GetFloatString(ref PlayableHandle handle, string name)
		{
			return AnimatorControllerPlayable.GetFloatStringDelegateField(ref handle, IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x0000DEF6 File Offset: 0x0000C0F6
		public static float GetFloatID(ref PlayableHandle handle, int id)
		{
			return AnimatorControllerPlayable.GetFloatIDDelegateField(ref handle, id);
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x0000DF0A File Offset: 0x0000C10A
		public static void SetBoolString(ref PlayableHandle handle, string name, bool value)
		{
			AnimatorControllerPlayable.SetBoolStringDelegateField(ref handle, IL2CPP.ManagedStringToIl2Cpp(name), value);
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x0000DF27 File Offset: 0x0000C127
		public static void SetBoolID(ref PlayableHandle handle, int id, bool value)
		{
			AnimatorControllerPlayable.SetBoolIDDelegateField(ref handle, id, value);
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x0000DF3F File Offset: 0x0000C13F
		public static bool GetBoolString(ref PlayableHandle handle, string name)
		{
			return AnimatorControllerPlayable.GetBoolStringDelegateField(ref handle, IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x0000DF58 File Offset: 0x0000C158
		public static bool GetBoolID(ref PlayableHandle handle, int id)
		{
			return AnimatorControllerPlayable.GetBoolIDDelegateField(ref handle, id);
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x0000DF6C File Offset: 0x0000C16C
		public static void SetIntegerString(ref PlayableHandle handle, string name, int value)
		{
			AnimatorControllerPlayable.SetIntegerStringDelegateField(ref handle, IL2CPP.ManagedStringToIl2Cpp(name), value);
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x0000DF89 File Offset: 0x0000C189
		public static void SetIntegerID(ref PlayableHandle handle, int id, int value)
		{
			AnimatorControllerPlayable.SetIntegerIDDelegateField(ref handle, id, value);
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x0000DFA1 File Offset: 0x0000C1A1
		public static int GetIntegerString(ref PlayableHandle handle, string name)
		{
			return AnimatorControllerPlayable.GetIntegerStringDelegateField(ref handle, IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x0000DFBA File Offset: 0x0000C1BA
		public static int GetIntegerID(ref PlayableHandle handle, int id)
		{
			return AnimatorControllerPlayable.GetIntegerIDDelegateField(ref handle, id);
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x0000DFCE File Offset: 0x0000C1CE
		public static void SetTriggerString(ref PlayableHandle handle, string name)
		{
			AnimatorControllerPlayable.SetTriggerStringDelegateField(ref handle, IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x0000DFE7 File Offset: 0x0000C1E7
		public static void SetTriggerID(ref PlayableHandle handle, int id)
		{
			AnimatorControllerPlayable.SetTriggerIDDelegateField(ref handle, id);
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x0000DFFB File Offset: 0x0000C1FB
		public static void ResetTriggerString(ref PlayableHandle handle, string name)
		{
			AnimatorControllerPlayable.ResetTriggerStringDelegateField(ref handle, IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x0000E014 File Offset: 0x0000C214
		public static void ResetTriggerID(ref PlayableHandle handle, int id)
		{
			AnimatorControllerPlayable.ResetTriggerIDDelegateField(ref handle, id);
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0000E028 File Offset: 0x0000C228
		public static bool IsParameterControlledByCurveString(ref PlayableHandle handle, string name)
		{
			return AnimatorControllerPlayable.IsParameterControlledByCurveStringDelegateField(ref handle, IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x0000E041 File Offset: 0x0000C241
		public static bool IsParameterControlledByCurveID(ref PlayableHandle handle, int id)
		{
			return AnimatorControllerPlayable.IsParameterControlledByCurveIDDelegateField(ref handle, id);
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x0000E055 File Offset: 0x0000C255
		public static bool CreateHandleInternal_Injected(ref PlayableGraph graph, RuntimeAnimatorController controller, ref PlayableHandle handle)
		{
			return AnimatorControllerPlayable.CreateHandleInternal_InjectedDelegateField(ref graph, IL2CPP.Il2CppObjectBaseToPtr(controller), ref handle);
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x0000E072 File Offset: 0x0000C272
		public static void GetCurrentAnimatorStateInfoInternal_Injected(ref PlayableHandle handle, int layerIndex, out AnimatorStateInfo ret)
		{
			AnimatorControllerPlayable.GetCurrentAnimatorStateInfoInternal_InjectedDelegateField(ref handle, layerIndex, out ret);
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0000E08A File Offset: 0x0000C28A
		public static void GetNextAnimatorStateInfoInternal_Injected(ref PlayableHandle handle, int layerIndex, out AnimatorStateInfo ret)
		{
			AnimatorControllerPlayable.GetNextAnimatorStateInfoInternal_InjectedDelegateField(ref handle, layerIndex, out ret);
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x0000E0A2 File Offset: 0x0000C2A2
		public static void GetAnimatorTransitionInfoInternal_Injected(ref PlayableHandle handle, int layerIndex, out AnimatorTransitionInfo ret)
		{
			AnimatorControllerPlayable.GetAnimatorTransitionInfoInternal_InjectedDelegateField(ref handle, layerIndex, out ret);
		}

		// Token: 0x0400024E RID: 590
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x0400024F RID: 591
		private static readonly IntPtr NativeFieldInfoPtr_m_NullPlayable;

		// Token: 0x04000250 RID: 592
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_PlayableHandle_0;

		// Token: 0x04000251 RID: 593
		private static readonly IntPtr NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0;

		// Token: 0x04000252 RID: 594
		private static readonly IntPtr NativeMethodInfoPtr_SetHandle_Public_Void_PlayableHandle_0;

		// Token: 0x04000253 RID: 595
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AnimatorControllerPlayable_0;

		// Token: 0x04000254 RID: 596
		[FieldOffset(0)]
		public PlayableHandle m_Handle;

		// Token: 0x04000255 RID: 597
		private static readonly AnimatorControllerPlayable.GetAnimatorClipInfoInternalDelegate GetAnimatorClipInfoInternalDelegateField;

		// Token: 0x04000256 RID: 598
		private static readonly AnimatorControllerPlayable.GetAnimatorControllerInternalDelegate GetAnimatorControllerInternalDelegateField;

		// Token: 0x04000257 RID: 599
		private static readonly AnimatorControllerPlayable.GetLayerCountInternalDelegate GetLayerCountInternalDelegateField;

		// Token: 0x04000258 RID: 600
		private static readonly AnimatorControllerPlayable.GetLayerNameInternalDelegate GetLayerNameInternalDelegateField;

		// Token: 0x04000259 RID: 601
		private static readonly AnimatorControllerPlayable.GetLayerIndexInternalDelegate GetLayerIndexInternalDelegateField;

		// Token: 0x0400025A RID: 602
		private static readonly AnimatorControllerPlayable.GetLayerWeightInternalDelegate GetLayerWeightInternalDelegateField;

		// Token: 0x0400025B RID: 603
		private static readonly AnimatorControllerPlayable.SetLayerWeightInternalDelegate SetLayerWeightInternalDelegateField;

		// Token: 0x0400025C RID: 604
		private static readonly AnimatorControllerPlayable.GetCurrentAnimatorClipInfoInternalDelegate GetCurrentAnimatorClipInfoInternalDelegateField;

		// Token: 0x0400025D RID: 605
		private static readonly AnimatorControllerPlayable.GetAnimatorClipInfoCountInternalDelegate GetAnimatorClipInfoCountInternalDelegateField;

		// Token: 0x0400025E RID: 606
		private static readonly AnimatorControllerPlayable.GetNextAnimatorClipInfoInternalDelegate GetNextAnimatorClipInfoInternalDelegateField;

		// Token: 0x0400025F RID: 607
		private static readonly AnimatorControllerPlayable.ResolveHashInternalDelegate ResolveHashInternalDelegateField;

		// Token: 0x04000260 RID: 608
		private static readonly AnimatorControllerPlayable.IsInTransitionInternalDelegate IsInTransitionInternalDelegateField;

		// Token: 0x04000261 RID: 609
		private static readonly AnimatorControllerPlayable.GetParametersArrayInternalDelegate GetParametersArrayInternalDelegateField;

		// Token: 0x04000262 RID: 610
		private static readonly AnimatorControllerPlayable.GetParameterInternalDelegate GetParameterInternalDelegateField;

		// Token: 0x04000263 RID: 611
		private static readonly AnimatorControllerPlayable.GetParameterCountInternalDelegate GetParameterCountInternalDelegateField;

		// Token: 0x04000264 RID: 612
		private static readonly AnimatorControllerPlayable.StringToHashDelegate StringToHashDelegateField;

		// Token: 0x04000265 RID: 613
		private static readonly AnimatorControllerPlayable.CrossFadeInFixedTimeInternalDelegate CrossFadeInFixedTimeInternalDelegateField;

		// Token: 0x04000266 RID: 614
		private static readonly AnimatorControllerPlayable.CrossFadeInternalDelegate CrossFadeInternalDelegateField;

		// Token: 0x04000267 RID: 615
		private static readonly AnimatorControllerPlayable.PlayInFixedTimeInternalDelegate PlayInFixedTimeInternalDelegateField;

		// Token: 0x04000268 RID: 616
		private static readonly AnimatorControllerPlayable.PlayInternalDelegate PlayInternalDelegateField;

		// Token: 0x04000269 RID: 617
		private static readonly AnimatorControllerPlayable.HasStateInternalDelegate HasStateInternalDelegateField;

		// Token: 0x0400026A RID: 618
		private static readonly AnimatorControllerPlayable.SetFloatStringDelegate SetFloatStringDelegateField;

		// Token: 0x0400026B RID: 619
		private static readonly AnimatorControllerPlayable.SetFloatIDDelegate SetFloatIDDelegateField;

		// Token: 0x0400026C RID: 620
		private static readonly AnimatorControllerPlayable.GetFloatStringDelegate GetFloatStringDelegateField;

		// Token: 0x0400026D RID: 621
		private static readonly AnimatorControllerPlayable.GetFloatIDDelegate GetFloatIDDelegateField;

		// Token: 0x0400026E RID: 622
		private static readonly AnimatorControllerPlayable.SetBoolStringDelegate SetBoolStringDelegateField;

		// Token: 0x0400026F RID: 623
		private static readonly AnimatorControllerPlayable.SetBoolIDDelegate SetBoolIDDelegateField;

		// Token: 0x04000270 RID: 624
		private static readonly AnimatorControllerPlayable.GetBoolStringDelegate GetBoolStringDelegateField;

		// Token: 0x04000271 RID: 625
		private static readonly AnimatorControllerPlayable.GetBoolIDDelegate GetBoolIDDelegateField;

		// Token: 0x04000272 RID: 626
		private static readonly AnimatorControllerPlayable.SetIntegerStringDelegate SetIntegerStringDelegateField;

		// Token: 0x04000273 RID: 627
		private static readonly AnimatorControllerPlayable.SetIntegerIDDelegate SetIntegerIDDelegateField;

		// Token: 0x04000274 RID: 628
		private static readonly AnimatorControllerPlayable.GetIntegerStringDelegate GetIntegerStringDelegateField;

		// Token: 0x04000275 RID: 629
		private static readonly AnimatorControllerPlayable.GetIntegerIDDelegate GetIntegerIDDelegateField;

		// Token: 0x04000276 RID: 630
		private static readonly AnimatorControllerPlayable.SetTriggerStringDelegate SetTriggerStringDelegateField;

		// Token: 0x04000277 RID: 631
		private static readonly AnimatorControllerPlayable.SetTriggerIDDelegate SetTriggerIDDelegateField;

		// Token: 0x04000278 RID: 632
		private static readonly AnimatorControllerPlayable.ResetTriggerStringDelegate ResetTriggerStringDelegateField;

		// Token: 0x04000279 RID: 633
		private static readonly AnimatorControllerPlayable.ResetTriggerIDDelegate ResetTriggerIDDelegateField;

		// Token: 0x0400027A RID: 634
		private static readonly AnimatorControllerPlayable.IsParameterControlledByCurveStringDelegate IsParameterControlledByCurveStringDelegateField;

		// Token: 0x0400027B RID: 635
		private static readonly AnimatorControllerPlayable.IsParameterControlledByCurveIDDelegate IsParameterControlledByCurveIDDelegateField;

		// Token: 0x0400027C RID: 636
		private static readonly AnimatorControllerPlayable.CreateHandleInternal_InjectedDelegate CreateHandleInternal_InjectedDelegateField;

		// Token: 0x0400027D RID: 637
		private static readonly AnimatorControllerPlayable.GetCurrentAnimatorStateInfoInternal_InjectedDelegate GetCurrentAnimatorStateInfoInternal_InjectedDelegateField;

		// Token: 0x0400027E RID: 638
		private static readonly AnimatorControllerPlayable.GetNextAnimatorStateInfoInternal_InjectedDelegate GetNextAnimatorStateInfoInternal_InjectedDelegateField;

		// Token: 0x0400027F RID: 639
		private static readonly AnimatorControllerPlayable.GetAnimatorTransitionInfoInternal_InjectedDelegate GetAnimatorTransitionInfoInternal_InjectedDelegateField;

		// Token: 0x02000153 RID: 339
		// (Invoke) Token: 0x060006BB RID: 1723
		private delegate void GetAnimatorClipInfoInternalDelegate(IntPtr handle, int layerIndex, bool isCurrent, IntPtr clips);

		// Token: 0x02000154 RID: 340
		// (Invoke) Token: 0x060006BD RID: 1725
		private delegate IntPtr GetAnimatorControllerInternalDelegate(IntPtr handle);

		// Token: 0x02000155 RID: 341
		// (Invoke) Token: 0x060006BF RID: 1727
		private delegate int GetLayerCountInternalDelegate(IntPtr handle);

		// Token: 0x02000156 RID: 342
		// (Invoke) Token: 0x060006C1 RID: 1729
		private delegate IntPtr GetLayerNameInternalDelegate(IntPtr handle, int layerIndex);

		// Token: 0x02000157 RID: 343
		// (Invoke) Token: 0x060006C3 RID: 1731
		private delegate int GetLayerIndexInternalDelegate(IntPtr handle, IntPtr layerName);

		// Token: 0x02000158 RID: 344
		// (Invoke) Token: 0x060006C5 RID: 1733
		private delegate float GetLayerWeightInternalDelegate(IntPtr handle, int layerIndex);

		// Token: 0x02000159 RID: 345
		// (Invoke) Token: 0x060006C7 RID: 1735
		private delegate void SetLayerWeightInternalDelegate(IntPtr handle, int layerIndex, float weight);

		// Token: 0x0200015A RID: 346
		// (Invoke) Token: 0x060006C9 RID: 1737
		private delegate IntPtr GetCurrentAnimatorClipInfoInternalDelegate(IntPtr handle, int layerIndex);

		// Token: 0x0200015B RID: 347
		// (Invoke) Token: 0x060006CB RID: 1739
		private delegate int GetAnimatorClipInfoCountInternalDelegate(IntPtr handle, int layerIndex, bool current);

		// Token: 0x0200015C RID: 348
		// (Invoke) Token: 0x060006CD RID: 1741
		private delegate IntPtr GetNextAnimatorClipInfoInternalDelegate(IntPtr handle, int layerIndex);

		// Token: 0x0200015D RID: 349
		// (Invoke) Token: 0x060006CF RID: 1743
		private delegate IntPtr ResolveHashInternalDelegate(IntPtr handle, int hash);

		// Token: 0x0200015E RID: 350
		// (Invoke) Token: 0x060006D1 RID: 1745
		private delegate bool IsInTransitionInternalDelegate(IntPtr handle, int layerIndex);

		// Token: 0x0200015F RID: 351
		// (Invoke) Token: 0x060006D3 RID: 1747
		private delegate IntPtr GetParametersArrayInternalDelegate(IntPtr handle);

		// Token: 0x02000160 RID: 352
		// (Invoke) Token: 0x060006D5 RID: 1749
		private delegate IntPtr GetParameterInternalDelegate(IntPtr handle, int index);

		// Token: 0x02000161 RID: 353
		// (Invoke) Token: 0x060006D7 RID: 1751
		private delegate int GetParameterCountInternalDelegate(IntPtr handle);

		// Token: 0x02000162 RID: 354
		// (Invoke) Token: 0x060006D9 RID: 1753
		private delegate int StringToHashDelegate(IntPtr name);

		// Token: 0x02000163 RID: 355
		// (Invoke) Token: 0x060006DB RID: 1755
		private delegate void CrossFadeInFixedTimeInternalDelegate(IntPtr handle, int stateNameHash, float transitionDuration, int layer, float fixedTime);

		// Token: 0x02000164 RID: 356
		// (Invoke) Token: 0x060006DD RID: 1757
		private delegate void CrossFadeInternalDelegate(IntPtr handle, int stateNameHash, float transitionDuration, int layer, float normalizedTime);

		// Token: 0x02000165 RID: 357
		// (Invoke) Token: 0x060006DF RID: 1759
		private delegate void PlayInFixedTimeInternalDelegate(IntPtr handle, int stateNameHash, int layer, float fixedTime);

		// Token: 0x02000166 RID: 358
		// (Invoke) Token: 0x060006E1 RID: 1761
		private delegate void PlayInternalDelegate(IntPtr handle, int stateNameHash, int layer, float normalizedTime);

		// Token: 0x02000167 RID: 359
		// (Invoke) Token: 0x060006E3 RID: 1763
		private delegate bool HasStateInternalDelegate(IntPtr handle, int layerIndex, int stateID);

		// Token: 0x02000168 RID: 360
		// (Invoke) Token: 0x060006E5 RID: 1765
		private delegate void SetFloatStringDelegate(IntPtr handle, IntPtr name, float value);

		// Token: 0x02000169 RID: 361
		// (Invoke) Token: 0x060006E7 RID: 1767
		private delegate void SetFloatIDDelegate(IntPtr handle, int id, float value);

		// Token: 0x0200016A RID: 362
		// (Invoke) Token: 0x060006E9 RID: 1769
		private delegate float GetFloatStringDelegate(IntPtr handle, IntPtr name);

		// Token: 0x0200016B RID: 363
		// (Invoke) Token: 0x060006EB RID: 1771
		private delegate float GetFloatIDDelegate(IntPtr handle, int id);

		// Token: 0x0200016C RID: 364
		// (Invoke) Token: 0x060006ED RID: 1773
		private delegate void SetBoolStringDelegate(IntPtr handle, IntPtr name, bool value);

		// Token: 0x0200016D RID: 365
		// (Invoke) Token: 0x060006EF RID: 1775
		private delegate void SetBoolIDDelegate(IntPtr handle, int id, bool value);

		// Token: 0x0200016E RID: 366
		// (Invoke) Token: 0x060006F1 RID: 1777
		private delegate bool GetBoolStringDelegate(IntPtr handle, IntPtr name);

		// Token: 0x0200016F RID: 367
		// (Invoke) Token: 0x060006F3 RID: 1779
		private delegate bool GetBoolIDDelegate(IntPtr handle, int id);

		// Token: 0x02000170 RID: 368
		// (Invoke) Token: 0x060006F5 RID: 1781
		private delegate void SetIntegerStringDelegate(IntPtr handle, IntPtr name, int value);

		// Token: 0x02000171 RID: 369
		// (Invoke) Token: 0x060006F7 RID: 1783
		private delegate void SetIntegerIDDelegate(IntPtr handle, int id, int value);

		// Token: 0x02000172 RID: 370
		// (Invoke) Token: 0x060006F9 RID: 1785
		private delegate int GetIntegerStringDelegate(IntPtr handle, IntPtr name);

		// Token: 0x02000173 RID: 371
		// (Invoke) Token: 0x060006FB RID: 1787
		private delegate int GetIntegerIDDelegate(IntPtr handle, int id);

		// Token: 0x02000174 RID: 372
		// (Invoke) Token: 0x060006FD RID: 1789
		private delegate void SetTriggerStringDelegate(IntPtr handle, IntPtr name);

		// Token: 0x02000175 RID: 373
		// (Invoke) Token: 0x060006FF RID: 1791
		private delegate void SetTriggerIDDelegate(IntPtr handle, int id);

		// Token: 0x02000176 RID: 374
		// (Invoke) Token: 0x06000701 RID: 1793
		private delegate void ResetTriggerStringDelegate(IntPtr handle, IntPtr name);

		// Token: 0x02000177 RID: 375
		// (Invoke) Token: 0x06000703 RID: 1795
		private delegate void ResetTriggerIDDelegate(IntPtr handle, int id);

		// Token: 0x02000178 RID: 376
		// (Invoke) Token: 0x06000705 RID: 1797
		private delegate bool IsParameterControlledByCurveStringDelegate(IntPtr handle, IntPtr name);

		// Token: 0x02000179 RID: 377
		// (Invoke) Token: 0x06000707 RID: 1799
		private delegate bool IsParameterControlledByCurveIDDelegate(IntPtr handle, int id);

		// Token: 0x0200017A RID: 378
		// (Invoke) Token: 0x06000709 RID: 1801
		private delegate bool CreateHandleInternal_InjectedDelegate(IntPtr graph, IntPtr controller, IntPtr handle);

		// Token: 0x0200017B RID: 379
		// (Invoke) Token: 0x0600070B RID: 1803
		private delegate void GetCurrentAnimatorStateInfoInternal_InjectedDelegate(IntPtr handle, int layerIndex, [Out] IntPtr ret);

		// Token: 0x0200017C RID: 380
		// (Invoke) Token: 0x0600070D RID: 1805
		private delegate void GetNextAnimatorStateInfoInternal_InjectedDelegate(IntPtr handle, int layerIndex, [Out] IntPtr ret);

		// Token: 0x0200017D RID: 381
		// (Invoke) Token: 0x0600070F RID: 1807
		private delegate void GetAnimatorTransitionInfoInternal_InjectedDelegate(IntPtr handle, int layerIndex, [Out] IntPtr ret);
	}
}

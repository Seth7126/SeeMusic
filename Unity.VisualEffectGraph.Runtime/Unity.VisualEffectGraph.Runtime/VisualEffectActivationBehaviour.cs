using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Playables;
using UnityEngine.VFX;
using UnityEngine.VFX.Utility;

// Token: 0x02000002 RID: 2
[Serializable]
public class VisualEffectActivationBehaviour : PlayableBehaviour
{
	// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void OnPlayableCreate(Playable playable)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref playable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualEffectActivationBehaviour.NativeMethodInfoPtr_OnPlayableCreate_Public_Virtual_Void_Playable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000002 RID: 2 RVA: 0x000020B0 File Offset: 0x000002B0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1136722, RefRangeEnd = 1136723, XrefRangeStart = 1136710, XrefRangeEnd = 1136722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SendEventEnter(VisualEffect component)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffectActivationBehaviour.NativeMethodInfoPtr_SendEventEnter_Public_Void_VisualEffect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000003 RID: 3 RVA: 0x0000210C File Offset: 0x0000030C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1136735, RefRangeEnd = 1136736, XrefRangeStart = 1136723, XrefRangeEnd = 1136735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SendEventExit(VisualEffect component)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffectActivationBehaviour.NativeMethodInfoPtr_SendEventExit_Public_Void_VisualEffect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000004 RID: 4 RVA: 0x00002168 File Offset: 0x00000368
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 1136762, RefRangeEnd = 1136764, XrefRangeStart = 1136736, XrefRangeEnd = 1136762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static VFXEventAttribute BuildEventAttribute(VisualEffect component, Il2CppReferenceArray<VisualEffectActivationBehaviour.EventState> states)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(states);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffectActivationBehaviour.NativeMethodInfoPtr_BuildEventAttribute_Private_Static_VFXEventAttribute_VisualEffect_Il2CppReferenceArray_1_EventState_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<VFXEventAttribute>(intPtr3) : null;
	}

	// Token: 0x06000005 RID: 5 RVA: 0x000021E0 File Offset: 0x000003E0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136764, XrefRangeEnd = 1136773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe VisualEffectActivationBehaviour()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualEffectActivationBehaviour>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffectActivationBehaviour.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000006 RID: 6 RVA: 0x0000222C File Offset: 0x0000042C
	// Note: this type is marked as 'beforefieldinit'.
	static VisualEffectActivationBehaviour()
	{
		Il2CppClassPointerStore<VisualEffectActivationBehaviour>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "", "VisualEffectActivationBehaviour");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualEffectActivationBehaviour>.NativeClassPtr);
		VisualEffectActivationBehaviour.NativeFieldInfoPtr_onClipEnter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualEffectActivationBehaviour>.NativeClassPtr, "onClipEnter");
		VisualEffectActivationBehaviour.NativeFieldInfoPtr_onClipExit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualEffectActivationBehaviour>.NativeClassPtr, "onClipExit");
		VisualEffectActivationBehaviour.NativeFieldInfoPtr_clipEnterEventAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualEffectActivationBehaviour>.NativeClassPtr, "clipEnterEventAttributes");
		VisualEffectActivationBehaviour.NativeFieldInfoPtr_clipExitEventAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualEffectActivationBehaviour>.NativeClassPtr, "clipExitEventAttributes");
		VisualEffectActivationBehaviour.NativeMethodInfoPtr_OnPlayableCreate_Public_Virtual_Void_Playable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffectActivationBehaviour>.NativeClassPtr, 100663297);
		VisualEffectActivationBehaviour.NativeMethodInfoPtr_SendEventEnter_Public_Void_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffectActivationBehaviour>.NativeClassPtr, 100663298);
		VisualEffectActivationBehaviour.NativeMethodInfoPtr_SendEventExit_Public_Void_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffectActivationBehaviour>.NativeClassPtr, 100663299);
		VisualEffectActivationBehaviour.NativeMethodInfoPtr_BuildEventAttribute_Private_Static_VFXEventAttribute_VisualEffect_Il2CppReferenceArray_1_EventState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffectActivationBehaviour>.NativeClassPtr, 100663300);
		VisualEffectActivationBehaviour.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffectActivationBehaviour>.NativeClassPtr, 100663301);
	}

	// Token: 0x06000007 RID: 7 RVA: 0x00002310 File Offset: 0x00000510
	public VisualEffectActivationBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000008 RID: 8 RVA: 0x0000231C File Offset: 0x0000051C
	// (set) Token: 0x06000009 RID: 9 RVA: 0x00002350 File Offset: 0x00000550
	public unsafe ExposedProperty onClipEnter
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffectActivationBehaviour.NativeFieldInfoPtr_onClipEnter);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffectActivationBehaviour.NativeFieldInfoPtr_onClipEnter), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x0600000A RID: 10 RVA: 0x00002378 File Offset: 0x00000578
	// (set) Token: 0x0600000B RID: 11 RVA: 0x000023AC File Offset: 0x000005AC
	public unsafe ExposedProperty onClipExit
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffectActivationBehaviour.NativeFieldInfoPtr_onClipExit);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffectActivationBehaviour.NativeFieldInfoPtr_onClipExit), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000003 RID: 3
	// (get) Token: 0x0600000C RID: 12 RVA: 0x000023D4 File Offset: 0x000005D4
	// (set) Token: 0x0600000D RID: 13 RVA: 0x00002408 File Offset: 0x00000608
	public unsafe Il2CppReferenceArray<VisualEffectActivationBehaviour.EventState> clipEnterEventAttributes
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffectActivationBehaviour.NativeFieldInfoPtr_clipEnterEventAttributes);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<VisualEffectActivationBehaviour.EventState>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffectActivationBehaviour.NativeFieldInfoPtr_clipEnterEventAttributes), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x0600000E RID: 14 RVA: 0x00002430 File Offset: 0x00000630
	// (set) Token: 0x0600000F RID: 15 RVA: 0x00002464 File Offset: 0x00000664
	public unsafe Il2CppReferenceArray<VisualEffectActivationBehaviour.EventState> clipExitEventAttributes
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffectActivationBehaviour.NativeFieldInfoPtr_clipExitEventAttributes);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<VisualEffectActivationBehaviour.EventState>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffectActivationBehaviour.NativeFieldInfoPtr_clipExitEventAttributes), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000001 RID: 1
	private static readonly IntPtr NativeFieldInfoPtr_onClipEnter;

	// Token: 0x04000002 RID: 2
	private static readonly IntPtr NativeFieldInfoPtr_onClipExit;

	// Token: 0x04000003 RID: 3
	private static readonly IntPtr NativeFieldInfoPtr_clipEnterEventAttributes;

	// Token: 0x04000004 RID: 4
	private static readonly IntPtr NativeFieldInfoPtr_clipExitEventAttributes;

	// Token: 0x04000005 RID: 5
	private static readonly IntPtr NativeMethodInfoPtr_OnPlayableCreate_Public_Virtual_Void_Playable_0;

	// Token: 0x04000006 RID: 6
	private static readonly IntPtr NativeMethodInfoPtr_SendEventEnter_Public_Void_VisualEffect_0;

	// Token: 0x04000007 RID: 7
	private static readonly IntPtr NativeMethodInfoPtr_SendEventExit_Public_Void_VisualEffect_0;

	// Token: 0x04000008 RID: 8
	private static readonly IntPtr NativeMethodInfoPtr_BuildEventAttribute_Private_Static_VFXEventAttribute_VisualEffect_Il2CppReferenceArray_1_EventState_0;

	// Token: 0x04000009 RID: 9
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x02000003 RID: 3
	[Serializable]
	public enum AttributeType
	{
		// Token: 0x0400000B RID: 11
		Float = 1,
		// Token: 0x0400000C RID: 12
		Float2,
		// Token: 0x0400000D RID: 13
		Float3,
		// Token: 0x0400000E RID: 14
		Float4,
		// Token: 0x0400000F RID: 15
		Int32,
		// Token: 0x04000010 RID: 16
		Uint32,
		// Token: 0x04000011 RID: 17
		Boolean = 17
	}

	// Token: 0x02000004 RID: 4
	[Serializable]
	public sealed class EventState : ValueType
	{
		// Token: 0x06000010 RID: 16 RVA: 0x0000248C File Offset: 0x0000068C
		// Note: this type is marked as 'beforefieldinit'.
		static EventState()
		{
			Il2CppClassPointerStore<VisualEffectActivationBehaviour.EventState>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualEffectActivationBehaviour>.NativeClassPtr, "EventState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualEffectActivationBehaviour.EventState>.NativeClassPtr);
			VisualEffectActivationBehaviour.EventState.NativeFieldInfoPtr_attribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualEffectActivationBehaviour.EventState>.NativeClassPtr, "attribute");
			VisualEffectActivationBehaviour.EventState.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualEffectActivationBehaviour.EventState>.NativeClassPtr, "type");
			VisualEffectActivationBehaviour.EventState.NativeFieldInfoPtr_values = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualEffectActivationBehaviour.EventState>.NativeClassPtr, "values");
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000024F3 File Offset: 0x000006F3
		public EventState(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000024FC File Offset: 0x000006FC
		public EventState()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualEffectActivationBehaviour.EventState>.NativeClassPtr))
		{
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002510 File Offset: 0x00000710
		// (set) Token: 0x06000014 RID: 20 RVA: 0x00002544 File Offset: 0x00000744
		public unsafe ExposedProperty attribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffectActivationBehaviour.EventState.NativeFieldInfoPtr_attribute);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffectActivationBehaviour.EventState.NativeFieldInfoPtr_attribute), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000015 RID: 21 RVA: 0x0000256C File Offset: 0x0000076C
		// (set) Token: 0x06000016 RID: 22 RVA: 0x00002594 File Offset: 0x00000794
		public unsafe VisualEffectActivationBehaviour.AttributeType type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffectActivationBehaviour.EventState.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffectActivationBehaviour.EventState.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000017 RID: 23 RVA: 0x000025B8 File Offset: 0x000007B8
		// (set) Token: 0x06000018 RID: 24 RVA: 0x000025EC File Offset: 0x000007EC
		public unsafe Il2CppStructArray<float> values
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffectActivationBehaviour.EventState.NativeFieldInfoPtr_values);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffectActivationBehaviour.EventState.NativeFieldInfoPtr_values), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeFieldInfoPtr_attribute;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeFieldInfoPtr_values;
	}
}

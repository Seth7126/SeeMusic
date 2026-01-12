using System;
using ForieroEngine.MIDIUnified.Interfaces;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace ForieroEngine.MIDIUnified.Classes
{
	// Token: 0x02000112 RID: 274
	public class MidiController<T> : MonoBehaviour where T : MidiController<T>
	{
		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06001210 RID: 4624 RVA: 0x00052488 File Offset: 0x00050688
		public unsafe virtual string Id
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiController<T>.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06001211 RID: 4625 RVA: 0x000524D4 File Offset: 0x000506D4
		// (set) Token: 0x06001212 RID: 4626 RVA: 0x00052524 File Offset: 0x00050724
		public unsafe virtual ControllerAlignment Alignment
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiController<T>.NativeMethodInfoPtr_get_Alignment_Public_Virtual_Final_New_get_ControllerAlignment_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiController<T>.NativeMethodInfoPtr_set_Alignment_Private_set_Void_ControllerAlignment_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06001213 RID: 4627 RVA: 0x00052578 File Offset: 0x00050778
		// (set) Token: 0x06001214 RID: 4628 RVA: 0x000525C8 File Offset: 0x000507C8
		public unsafe virtual bool Colored
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiController<T>.NativeMethodInfoPtr_get_Colored_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiController<T>.NativeMethodInfoPtr_set_Colored_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06001215 RID: 4629 RVA: 0x0005261C File Offset: 0x0005081C
		public unsafe virtual Transform Transform
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956618, XrefRangeEnd = 956620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiController<T>.NativeMethodInfoPtr_get_Transform_Public_Virtual_Final_New_get_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06001216 RID: 4630 RVA: 0x00052674 File Offset: 0x00050874
		public unsafe virtual RectTransform RectTransform
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956620, XrefRangeEnd = 956622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiController<T>.NativeMethodInfoPtr_get_RectTransform_Public_Virtual_Final_New_get_RectTransform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06001217 RID: 4631 RVA: 0x000526CC File Offset: 0x000508CC
		public unsafe virtual IMidiKeys Keys
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiController<T>.NativeMethodInfoPtr_get_Keys_Public_Virtual_Final_New_get_IMidiKeys_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMidiKeys>(intPtr3) : null;
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06001218 RID: 4632 RVA: 0x00052724 File Offset: 0x00050924
		public unsafe virtual IMidiPercussions Percussions
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiController<T>.NativeMethodInfoPtr_get_Percussions_Public_Virtual_Final_New_get_IMidiPercussions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMidiPercussions>(intPtr3) : null;
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06001219 RID: 4633 RVA: 0x0005277C File Offset: 0x0005097C
		public unsafe virtual IMidiButtons Buttons
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiController<T>.NativeMethodInfoPtr_get_Buttons_Public_Virtual_Final_New_get_IMidiButtons_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMidiButtons>(intPtr3) : null;
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x0600121A RID: 4634 RVA: 0x000527D4 File Offset: 0x000509D4
		public unsafe virtual IMidiKnobs Knobs
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiController<T>.NativeMethodInfoPtr_get_Knobs_Public_Virtual_Final_New_get_IMidiKnobs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMidiKnobs>(intPtr3) : null;
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x0600121B RID: 4635 RVA: 0x0005282C File Offset: 0x00050A2C
		public unsafe virtual IMidiFaders Faders
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiController<T>.NativeMethodInfoPtr_get_Faders_Public_Virtual_Final_New_get_IMidiFaders_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMidiFaders>(intPtr3) : null;
			}
		}

		// Token: 0x0600121C RID: 4636 RVA: 0x00052884 File Offset: 0x00050A84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956622, XrefRangeEnd = 956626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_ShortMessageEvent(ShortMessageEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiController<T>.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600121D RID: 4637 RVA: 0x000528E0 File Offset: 0x00050AE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956626, XrefRangeEnd = 956630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_ShortMessageEvent(ShortMessageEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiController<T>.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x0005293C File Offset: 0x00050B3C
		[CallerCount(0)]
		public unsafe virtual void OnShortMessageEvent(int aCommand, int aData1, int aData2, int aDeviceId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aCommand;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aDeviceId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiController<T>.NativeMethodInfoPtr_OnShortMessageEvent_Protected_Virtual_New_Void_Int32_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x000529D4 File Offset: 0x00050BD4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnMidiMessageReceived(int aCommand, int aData1, int aData2, int aDeviceId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aCommand;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aDeviceId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiController<T>.NativeMethodInfoPtr_OnMidiMessageReceived_Public_Virtual_New_Void_Int32_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001220 RID: 4640 RVA: 0x00052A6C File Offset: 0x00050C6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956630, XrefRangeEnd = 956663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiController<T>.NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x00052ABC File Offset: 0x00050CBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956663, XrefRangeEnd = 956689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiController<T>.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06001222 RID: 4642 RVA: 0x00052B0C File Offset: 0x00050D0C
		// (set) Token: 0x06001223 RID: 4643 RVA: 0x00052B5C File Offset: 0x00050D5C
		public unsafe virtual bool Hidden
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiController<T>.NativeMethodInfoPtr_get_Hidden_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiController<T>.NativeMethodInfoPtr_set_Hidden_Protected_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x00052BB0 File Offset: 0x00050DB0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Show(bool animated = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref animated;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiController<T>.NativeMethodInfoPtr_Show_Public_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001225 RID: 4645 RVA: 0x00052C10 File Offset: 0x00050E10
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Hide(bool animated = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref animated;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiController<T>.NativeMethodInfoPtr_Hide_Public_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x00052C70 File Offset: 0x00050E70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956689, XrefRangeEnd = 956692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Align(ControllerAlignment alignment)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alignment;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiController<T>.NativeMethodInfoPtr_Align_Public_Virtual_New_Void_ControllerAlignment_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x00052CD0 File Offset: 0x00050ED0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956692, XrefRangeEnd = 956706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Vector3 GetWorldPosition(ControllerPosition p)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiController<T>.NativeMethodInfoPtr_GetWorldPosition_Public_Virtual_New_Vector3_ControllerPosition_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001228 RID: 4648 RVA: 0x00052D40 File Offset: 0x00050F40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 956737, RefRangeEnd = 956738, XrefRangeStart = 956706, XrefRangeEnd = 956737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiController()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiController<T>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001229 RID: 4649 RVA: 0x00052D8C File Offset: 0x00050F8C
		// Note: this type is marked as 'beforefieldinit'.
		static MidiController()
		{
			Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Classes", "MidiController`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr);
			MidiController<T>.NativeFieldInfoPtr_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, "Instance");
			MidiController<T>.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, "id");
			MidiController<T>.NativeFieldInfoPtr_containerRT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, "containerRT");
			MidiController<T>.NativeFieldInfoPtr_field_Private_ControllerAlignment_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, "<Alignment>k__BackingField");
			MidiController<T>.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, "<Colored>k__BackingField");
			MidiController<T>.NativeFieldInfoPtr_field_Private_IMidiKeys_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, "<Keys>k__BackingField");
			MidiController<T>.NativeFieldInfoPtr_field_Private_IMidiPercussions_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, "<Percussions>k__BackingField");
			MidiController<T>.NativeFieldInfoPtr_field_Private_IMidiButtons_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, "<Buttons>k__BackingField");
			MidiController<T>.NativeFieldInfoPtr_field_Private_IMidiKnobs_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, "<Knobs>k__BackingField");
			MidiController<T>.NativeFieldInfoPtr_field_Private_IMidiFaders_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, "<Faders>k__BackingField");
			MidiController<T>.NativeFieldInfoPtr_ShortMessageEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, "ShortMessageEvent");
			MidiController<T>.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, "<Hidden>k__BackingField");
			MidiController<T>.NativeFieldInfoPtr__corners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, "_corners");
			MidiController<T>.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665226);
			MidiController<T>.NativeMethodInfoPtr_get_Alignment_Public_Virtual_Final_New_get_ControllerAlignment_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665227);
			MidiController<T>.NativeMethodInfoPtr_set_Alignment_Private_set_Void_ControllerAlignment_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665228);
			MidiController<T>.NativeMethodInfoPtr_get_Colored_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665229);
			MidiController<T>.NativeMethodInfoPtr_set_Colored_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665230);
			MidiController<T>.NativeMethodInfoPtr_get_Transform_Public_Virtual_Final_New_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665231);
			MidiController<T>.NativeMethodInfoPtr_get_RectTransform_Public_Virtual_Final_New_get_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665232);
			MidiController<T>.NativeMethodInfoPtr_get_Keys_Public_Virtual_Final_New_get_IMidiKeys_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665233);
			MidiController<T>.NativeMethodInfoPtr_get_Percussions_Public_Virtual_Final_New_get_IMidiPercussions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665234);
			MidiController<T>.NativeMethodInfoPtr_get_Buttons_Public_Virtual_Final_New_get_IMidiButtons_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665235);
			MidiController<T>.NativeMethodInfoPtr_get_Knobs_Public_Virtual_Final_New_get_IMidiKnobs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665236);
			MidiController<T>.NativeMethodInfoPtr_get_Faders_Public_Virtual_Final_New_get_IMidiFaders_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665237);
			MidiController<T>.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665238);
			MidiController<T>.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665239);
			MidiController<T>.NativeMethodInfoPtr_OnShortMessageEvent_Protected_Virtual_New_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665240);
			MidiController<T>.NativeMethodInfoPtr_OnMidiMessageReceived_Public_Virtual_New_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665241);
			MidiController<T>.NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665242);
			MidiController<T>.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665243);
			MidiController<T>.NativeMethodInfoPtr_get_Hidden_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665244);
			MidiController<T>.NativeMethodInfoPtr_set_Hidden_Protected_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665245);
			MidiController<T>.NativeMethodInfoPtr_Show_Public_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665246);
			MidiController<T>.NativeMethodInfoPtr_Hide_Public_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665247);
			MidiController<T>.NativeMethodInfoPtr_Align_Public_Virtual_New_Void_ControllerAlignment_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665248);
			MidiController<T>.NativeMethodInfoPtr_GetWorldPosition_Public_Virtual_New_Vector3_ControllerPosition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665249);
			MidiController<T>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiController<T>>.NativeClassPtr, 100665250);
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x00002160 File Offset: 0x00000360
		public MidiController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x0600122B RID: 4651 RVA: 0x000530F0 File Offset: 0x000512F0
		// (set) Token: 0x0600122C RID: 4652 RVA: 0x0005311B File Offset: 0x0005131B
		public unsafe static MidiController<T> Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiController<T>.NativeFieldInfoPtr_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiController<T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiController<T>.NativeFieldInfoPtr_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x0600122D RID: 4653 RVA: 0x00053130 File Offset: 0x00051330
		// (set) Token: 0x0600122E RID: 4654 RVA: 0x00053159 File Offset: 0x00051359
		public unsafe string id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x0600122F RID: 4655 RVA: 0x00053180 File Offset: 0x00051380
		// (set) Token: 0x06001230 RID: 4656 RVA: 0x000531B4 File Offset: 0x000513B4
		public unsafe RectTransform containerRT
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_containerRT);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_containerRT), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06001231 RID: 4657 RVA: 0x000531DC File Offset: 0x000513DC
		// (set) Token: 0x06001232 RID: 4658 RVA: 0x00053204 File Offset: 0x00051404
		public unsafe ControllerAlignment field_Private_ControllerAlignment_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_field_Private_ControllerAlignment_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_field_Private_ControllerAlignment_0)) = value;
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06001233 RID: 4659 RVA: 0x00053228 File Offset: 0x00051428
		// (set) Token: 0x06001234 RID: 4660 RVA: 0x00053250 File Offset: 0x00051450
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06001235 RID: 4661 RVA: 0x00053274 File Offset: 0x00051474
		// (set) Token: 0x06001236 RID: 4662 RVA: 0x000532A8 File Offset: 0x000514A8
		public unsafe IMidiKeys field_Private_IMidiKeys_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_field_Private_IMidiKeys_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMidiKeys>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_field_Private_IMidiKeys_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06001237 RID: 4663 RVA: 0x000532D0 File Offset: 0x000514D0
		// (set) Token: 0x06001238 RID: 4664 RVA: 0x00053304 File Offset: 0x00051504
		public unsafe IMidiPercussions field_Private_IMidiPercussions_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_field_Private_IMidiPercussions_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMidiPercussions>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_field_Private_IMidiPercussions_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06001239 RID: 4665 RVA: 0x0005332C File Offset: 0x0005152C
		// (set) Token: 0x0600123A RID: 4666 RVA: 0x00053360 File Offset: 0x00051560
		public unsafe IMidiButtons field_Private_IMidiButtons_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_field_Private_IMidiButtons_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMidiButtons>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_field_Private_IMidiButtons_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x0600123B RID: 4667 RVA: 0x00053388 File Offset: 0x00051588
		// (set) Token: 0x0600123C RID: 4668 RVA: 0x000533BC File Offset: 0x000515BC
		public unsafe IMidiKnobs field_Private_IMidiKnobs_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_field_Private_IMidiKnobs_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMidiKnobs>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_field_Private_IMidiKnobs_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x0600123D RID: 4669 RVA: 0x000533E4 File Offset: 0x000515E4
		// (set) Token: 0x0600123E RID: 4670 RVA: 0x00053418 File Offset: 0x00051618
		public unsafe IMidiFaders field_Private_IMidiFaders_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_field_Private_IMidiFaders_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMidiFaders>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_field_Private_IMidiFaders_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x0600123F RID: 4671 RVA: 0x00053440 File Offset: 0x00051640
		// (set) Token: 0x06001240 RID: 4672 RVA: 0x00053474 File Offset: 0x00051674
		public unsafe ShortMessageEventHandler ShortMessageEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_ShortMessageEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShortMessageEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_ShortMessageEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06001241 RID: 4673 RVA: 0x0005349C File Offset: 0x0005169C
		// (set) Token: 0x06001242 RID: 4674 RVA: 0x000534C4 File Offset: 0x000516C4
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06001243 RID: 4675 RVA: 0x000534E8 File Offset: 0x000516E8
		// (set) Token: 0x06001244 RID: 4676 RVA: 0x0005351C File Offset: 0x0005171C
		public unsafe Il2CppStructArray<Vector3> _corners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr__corners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiController<T>.NativeFieldInfoPtr__corners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000E6C RID: 3692
		private static readonly IntPtr NativeFieldInfoPtr_Instance;

		// Token: 0x04000E6D RID: 3693
		private static readonly IntPtr NativeFieldInfoPtr_id;

		// Token: 0x04000E6E RID: 3694
		private static readonly IntPtr NativeFieldInfoPtr_containerRT;

		// Token: 0x04000E6F RID: 3695
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ControllerAlignment_0;

		// Token: 0x04000E70 RID: 3696
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000E71 RID: 3697
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IMidiKeys_0;

		// Token: 0x04000E72 RID: 3698
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IMidiPercussions_0;

		// Token: 0x04000E73 RID: 3699
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IMidiButtons_0;

		// Token: 0x04000E74 RID: 3700
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IMidiKnobs_0;

		// Token: 0x04000E75 RID: 3701
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IMidiFaders_0;

		// Token: 0x04000E76 RID: 3702
		private static readonly IntPtr NativeFieldInfoPtr_ShortMessageEvent;

		// Token: 0x04000E77 RID: 3703
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x04000E78 RID: 3704
		private static readonly IntPtr NativeFieldInfoPtr__corners;

		// Token: 0x04000E79 RID: 3705
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000E7A RID: 3706
		private static readonly IntPtr NativeMethodInfoPtr_get_Alignment_Public_Virtual_Final_New_get_ControllerAlignment_0;

		// Token: 0x04000E7B RID: 3707
		private static readonly IntPtr NativeMethodInfoPtr_set_Alignment_Private_set_Void_ControllerAlignment_0;

		// Token: 0x04000E7C RID: 3708
		private static readonly IntPtr NativeMethodInfoPtr_get_Colored_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000E7D RID: 3709
		private static readonly IntPtr NativeMethodInfoPtr_set_Colored_Public_set_Void_Boolean_0;

		// Token: 0x04000E7E RID: 3710
		private static readonly IntPtr NativeMethodInfoPtr_get_Transform_Public_Virtual_Final_New_get_Transform_0;

		// Token: 0x04000E7F RID: 3711
		private static readonly IntPtr NativeMethodInfoPtr_get_RectTransform_Public_Virtual_Final_New_get_RectTransform_0;

		// Token: 0x04000E80 RID: 3712
		private static readonly IntPtr NativeMethodInfoPtr_get_Keys_Public_Virtual_Final_New_get_IMidiKeys_0;

		// Token: 0x04000E81 RID: 3713
		private static readonly IntPtr NativeMethodInfoPtr_get_Percussions_Public_Virtual_Final_New_get_IMidiPercussions_0;

		// Token: 0x04000E82 RID: 3714
		private static readonly IntPtr NativeMethodInfoPtr_get_Buttons_Public_Virtual_Final_New_get_IMidiButtons_0;

		// Token: 0x04000E83 RID: 3715
		private static readonly IntPtr NativeMethodInfoPtr_get_Knobs_Public_Virtual_Final_New_get_IMidiKnobs_0;

		// Token: 0x04000E84 RID: 3716
		private static readonly IntPtr NativeMethodInfoPtr_get_Faders_Public_Virtual_Final_New_get_IMidiFaders_0;

		// Token: 0x04000E85 RID: 3717
		private static readonly IntPtr NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0;

		// Token: 0x04000E86 RID: 3718
		private static readonly IntPtr NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0;

		// Token: 0x04000E87 RID: 3719
		private static readonly IntPtr NativeMethodInfoPtr_OnShortMessageEvent_Protected_Virtual_New_Void_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000E88 RID: 3720
		private static readonly IntPtr NativeMethodInfoPtr_OnMidiMessageReceived_Public_Virtual_New_Void_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000E89 RID: 3721
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0;

		// Token: 0x04000E8A RID: 3722
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Protected_Virtual_New_Void_0;

		// Token: 0x04000E8B RID: 3723
		private static readonly IntPtr NativeMethodInfoPtr_get_Hidden_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000E8C RID: 3724
		private static readonly IntPtr NativeMethodInfoPtr_set_Hidden_Protected_set_Void_Boolean_0;

		// Token: 0x04000E8D RID: 3725
		private static readonly IntPtr NativeMethodInfoPtr_Show_Public_Virtual_New_Void_Boolean_0;

		// Token: 0x04000E8E RID: 3726
		private static readonly IntPtr NativeMethodInfoPtr_Hide_Public_Virtual_New_Void_Boolean_0;

		// Token: 0x04000E8F RID: 3727
		private static readonly IntPtr NativeMethodInfoPtr_Align_Public_Virtual_New_Void_ControllerAlignment_0;

		// Token: 0x04000E90 RID: 3728
		private static readonly IntPtr NativeMethodInfoPtr_GetWorldPosition_Public_Virtual_New_Vector3_ControllerPosition_0;

		// Token: 0x04000E91 RID: 3729
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}

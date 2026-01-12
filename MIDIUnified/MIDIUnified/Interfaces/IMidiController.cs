using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace ForieroEngine.MIDIUnified.Interfaces
{
	// Token: 0x0200011B RID: 283
	public class IMidiController : Il2CppObjectBase
	{
		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x0600126F RID: 4719 RVA: 0x00054154 File Offset: 0x00052354
		public unsafe virtual string Id
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiController.NativeMethodInfoPtr_get_Id_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06001270 RID: 4720 RVA: 0x000541AC File Offset: 0x000523AC
		public unsafe virtual ControllerAlignment Alignment
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiController.NativeMethodInfoPtr_get_Alignment_Public_Abstract_Virtual_New_get_ControllerAlignment_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06001271 RID: 4721 RVA: 0x00054208 File Offset: 0x00052408
		public unsafe virtual bool Colored
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiController.NativeMethodInfoPtr_get_Colored_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06001272 RID: 4722 RVA: 0x00054264 File Offset: 0x00052464
		public unsafe virtual Transform Transform
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiController.NativeMethodInfoPtr_get_Transform_Public_Abstract_Virtual_New_get_Transform_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06001273 RID: 4723 RVA: 0x000542C8 File Offset: 0x000524C8
		public unsafe virtual RectTransform RectTransform
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiController.NativeMethodInfoPtr_get_RectTransform_Public_Abstract_Virtual_New_get_RectTransform_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
			}
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06001274 RID: 4724 RVA: 0x0005432C File Offset: 0x0005252C
		public unsafe virtual IMidiKeys Keys
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiController.NativeMethodInfoPtr_get_Keys_Public_Abstract_Virtual_New_get_IMidiKeys_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMidiKeys>(intPtr3) : null;
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06001275 RID: 4725 RVA: 0x00054390 File Offset: 0x00052590
		public unsafe virtual IMidiPercussions Percussions
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiController.NativeMethodInfoPtr_get_Percussions_Public_Abstract_Virtual_New_get_IMidiPercussions_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMidiPercussions>(intPtr3) : null;
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06001276 RID: 4726 RVA: 0x000543F4 File Offset: 0x000525F4
		public unsafe virtual IMidiButtons Buttons
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiController.NativeMethodInfoPtr_get_Buttons_Public_Abstract_Virtual_New_get_IMidiButtons_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMidiButtons>(intPtr3) : null;
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06001277 RID: 4727 RVA: 0x00054458 File Offset: 0x00052658
		public unsafe virtual IMidiKnobs Knobs
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiController.NativeMethodInfoPtr_get_Knobs_Public_Abstract_Virtual_New_get_IMidiKnobs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMidiKnobs>(intPtr3) : null;
			}
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06001278 RID: 4728 RVA: 0x000544BC File Offset: 0x000526BC
		public unsafe virtual IMidiFaders Faders
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiController.NativeMethodInfoPtr_get_Faders_Public_Abstract_Virtual_New_get_IMidiFaders_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMidiFaders>(intPtr3) : null;
			}
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06001279 RID: 4729 RVA: 0x00054520 File Offset: 0x00052720
		public unsafe virtual bool Hidden
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiController.NativeMethodInfoPtr_get_Hidden_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x0005457C File Offset: 0x0005277C
		[CallerCount(0)]
		public unsafe virtual void Show(bool animated = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref animated;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiController.NativeMethodInfoPtr_Show_Public_Abstract_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600127B RID: 4731 RVA: 0x000545DC File Offset: 0x000527DC
		[CallerCount(0)]
		public unsafe virtual void Hide(bool animated = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref animated;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiController.NativeMethodInfoPtr_Hide_Public_Abstract_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x0005463C File Offset: 0x0005283C
		[CallerCount(0)]
		public unsafe virtual void Align(ControllerAlignment alignment)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alignment;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiController.NativeMethodInfoPtr_Align_Public_Abstract_Virtual_New_Void_ControllerAlignment_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x0005469C File Offset: 0x0005289C
		[CallerCount(0)]
		public unsafe virtual Vector3 GetWorldPosition(ControllerPosition point)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref point;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiController.NativeMethodInfoPtr_GetWorldPosition_Public_Abstract_Virtual_New_Vector3_ControllerPosition_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x0005470C File Offset: 0x0005290C
		// Note: this type is marked as 'beforefieldinit'.
		static IMidiController()
		{
			Il2CppClassPointerStore<IMidiController>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Interfaces", "IMidiController");
			IMidiController.NativeMethodInfoPtr_get_Id_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiController>.NativeClassPtr, 100665271);
			IMidiController.NativeMethodInfoPtr_get_Alignment_Public_Abstract_Virtual_New_get_ControllerAlignment_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiController>.NativeClassPtr, 100665272);
			IMidiController.NativeMethodInfoPtr_get_Colored_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiController>.NativeClassPtr, 100665273);
			IMidiController.NativeMethodInfoPtr_get_Transform_Public_Abstract_Virtual_New_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiController>.NativeClassPtr, 100665274);
			IMidiController.NativeMethodInfoPtr_get_RectTransform_Public_Abstract_Virtual_New_get_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiController>.NativeClassPtr, 100665275);
			IMidiController.NativeMethodInfoPtr_get_Keys_Public_Abstract_Virtual_New_get_IMidiKeys_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiController>.NativeClassPtr, 100665276);
			IMidiController.NativeMethodInfoPtr_get_Percussions_Public_Abstract_Virtual_New_get_IMidiPercussions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiController>.NativeClassPtr, 100665277);
			IMidiController.NativeMethodInfoPtr_get_Buttons_Public_Abstract_Virtual_New_get_IMidiButtons_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiController>.NativeClassPtr, 100665278);
			IMidiController.NativeMethodInfoPtr_get_Knobs_Public_Abstract_Virtual_New_get_IMidiKnobs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiController>.NativeClassPtr, 100665279);
			IMidiController.NativeMethodInfoPtr_get_Faders_Public_Abstract_Virtual_New_get_IMidiFaders_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiController>.NativeClassPtr, 100665280);
			IMidiController.NativeMethodInfoPtr_get_Hidden_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiController>.NativeClassPtr, 100665281);
			IMidiController.NativeMethodInfoPtr_Show_Public_Abstract_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiController>.NativeClassPtr, 100665282);
			IMidiController.NativeMethodInfoPtr_Hide_Public_Abstract_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiController>.NativeClassPtr, 100665283);
			IMidiController.NativeMethodInfoPtr_Align_Public_Abstract_Virtual_New_Void_ControllerAlignment_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiController>.NativeClassPtr, 100665284);
			IMidiController.NativeMethodInfoPtr_GetWorldPosition_Public_Abstract_Virtual_New_Vector3_ControllerPosition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiController>.NativeClassPtr, 100665285);
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x00017431 File Offset: 0x00015631
		public IMidiController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000EB5 RID: 3765
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04000EB6 RID: 3766
		private static readonly IntPtr NativeMethodInfoPtr_get_Alignment_Public_Abstract_Virtual_New_get_ControllerAlignment_0;

		// Token: 0x04000EB7 RID: 3767
		private static readonly IntPtr NativeMethodInfoPtr_get_Colored_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000EB8 RID: 3768
		private static readonly IntPtr NativeMethodInfoPtr_get_Transform_Public_Abstract_Virtual_New_get_Transform_0;

		// Token: 0x04000EB9 RID: 3769
		private static readonly IntPtr NativeMethodInfoPtr_get_RectTransform_Public_Abstract_Virtual_New_get_RectTransform_0;

		// Token: 0x04000EBA RID: 3770
		private static readonly IntPtr NativeMethodInfoPtr_get_Keys_Public_Abstract_Virtual_New_get_IMidiKeys_0;

		// Token: 0x04000EBB RID: 3771
		private static readonly IntPtr NativeMethodInfoPtr_get_Percussions_Public_Abstract_Virtual_New_get_IMidiPercussions_0;

		// Token: 0x04000EBC RID: 3772
		private static readonly IntPtr NativeMethodInfoPtr_get_Buttons_Public_Abstract_Virtual_New_get_IMidiButtons_0;

		// Token: 0x04000EBD RID: 3773
		private static readonly IntPtr NativeMethodInfoPtr_get_Knobs_Public_Abstract_Virtual_New_get_IMidiKnobs_0;

		// Token: 0x04000EBE RID: 3774
		private static readonly IntPtr NativeMethodInfoPtr_get_Faders_Public_Abstract_Virtual_New_get_IMidiFaders_0;

		// Token: 0x04000EBF RID: 3775
		private static readonly IntPtr NativeMethodInfoPtr_get_Hidden_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000EC0 RID: 3776
		private static readonly IntPtr NativeMethodInfoPtr_Show_Public_Abstract_Virtual_New_Void_Boolean_0;

		// Token: 0x04000EC1 RID: 3777
		private static readonly IntPtr NativeMethodInfoPtr_Hide_Public_Abstract_Virtual_New_Void_Boolean_0;

		// Token: 0x04000EC2 RID: 3778
		private static readonly IntPtr NativeMethodInfoPtr_Align_Public_Abstract_Virtual_New_Void_ControllerAlignment_0;

		// Token: 0x04000EC3 RID: 3779
		private static readonly IntPtr NativeMethodInfoPtr_GetWorldPosition_Public_Abstract_Virtual_New_Vector3_ControllerPosition_0;
	}
}

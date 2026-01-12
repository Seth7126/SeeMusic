using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace ForieroEngine.MIDIUnified.Interfaces
{
	// Token: 0x02000124 RID: 292
	public class IMidiKey : Il2CppObjectBase
	{
		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x060012C2 RID: 4802 RVA: 0x00055DC4 File Offset: 0x00053FC4
		public unsafe virtual ToneEnum Tone
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_get_Tone_Public_Abstract_Virtual_New_get_ToneEnum_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x060012C3 RID: 4803 RVA: 0x00055E20 File Offset: 0x00054020
		public unsafe virtual KeyType KeyType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_get_KeyType_Public_Abstract_Virtual_New_get_KeyType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x060012C4 RID: 4804 RVA: 0x00055E7C File Offset: 0x0005407C
		public unsafe virtual bool IsDown
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_get_IsDown_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x060012C5 RID: 4805 RVA: 0x00055ED8 File Offset: 0x000540D8
		public unsafe virtual Color DefaultDownColor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_get_DefaultDownColor_Public_Abstract_Virtual_New_get_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x060012C6 RID: 4806 RVA: 0x00055F34 File Offset: 0x00054134
		public unsafe virtual Color DefaultUpColor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_get_DefaultUpColor_Public_Abstract_Virtual_New_get_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x060012C7 RID: 4807 RVA: 0x00055F90 File Offset: 0x00054190
		public unsafe virtual Color DownColor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_get_DownColor_Public_Abstract_Virtual_New_get_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x060012C8 RID: 4808 RVA: 0x00055FEC File Offset: 0x000541EC
		public unsafe virtual Color UpColor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_get_UpColor_Public_Abstract_Virtual_New_get_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x060012C9 RID: 4809 RVA: 0x00056048 File Offset: 0x00054248
		public unsafe virtual Color HighlightColor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_get_HighlightColor_Public_Abstract_Virtual_New_get_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x060012CA RID: 4810 RVA: 0x000560A4 File Offset: 0x000542A4
		public unsafe virtual Color DefaultUpColorWhiteKey
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_get_DefaultUpColorWhiteKey_Public_Abstract_Virtual_New_get_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x060012CB RID: 4811 RVA: 0x00056100 File Offset: 0x00054300
		public unsafe virtual Color DefaultUpColorBlackKey
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_get_DefaultUpColorBlackKey_Public_Abstract_Virtual_New_get_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x0005615C File Offset: 0x0005435C
		[CallerCount(0)]
		public unsafe virtual void ColorKey(Color aColor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aColor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_ColorKey_Public_Abstract_Virtual_New_Void_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x000561BC File Offset: 0x000543BC
		[CallerCount(0)]
		public unsafe virtual void ColorOn()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_ColorOn_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x0005620C File Offset: 0x0005440C
		[CallerCount(0)]
		public unsafe virtual void ColorOff()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_ColorOff_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x0005625C File Offset: 0x0005445C
		[CallerCount(0)]
		public unsafe virtual void SetKeyUp()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_SetKeyUp_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x000562AC File Offset: 0x000544AC
		[CallerCount(0)]
		public unsafe virtual void SetKeyDown()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_SetKeyDown_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x000562FC File Offset: 0x000544FC
		[CallerCount(0)]
		public unsafe virtual void TurnOffFace()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_TurnOffFace_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x0005634C File Offset: 0x0005454C
		[CallerCount(0)]
		public unsafe virtual void TurnOnFace()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_TurnOnFace_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x0005639C File Offset: 0x0005459C
		[CallerCount(0)]
		public unsafe virtual KeyType GetKeyType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_GetKeyType_Public_Abstract_Virtual_New_KeyType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x000563F8 File Offset: 0x000545F8
		[CallerCount(0)]
		public unsafe virtual Vector3 GetPosition()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_GetPosition_Public_Abstract_Virtual_New_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x00056454 File Offset: 0x00054654
		[CallerCount(0)]
		public unsafe virtual Vector3 GetLocalPosition()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_GetLocalPosition_Public_Abstract_Virtual_New_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x000564B0 File Offset: 0x000546B0
		[CallerCount(0)]
		public unsafe virtual Color GetDownColor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_GetDownColor_Public_Abstract_Virtual_New_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x0005650C File Offset: 0x0005470C
		[CallerCount(0)]
		public unsafe virtual Color GetUpColor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_GetUpColor_Public_Abstract_Virtual_New_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x00056568 File Offset: 0x00054768
		[CallerCount(0)]
		public unsafe virtual Color GetDownColorDefault()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_GetDownColorDefault_Public_Abstract_Virtual_New_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x000565C4 File Offset: 0x000547C4
		[CallerCount(0)]
		public unsafe virtual Color GetUpColorDefault()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_GetUpColorDefault_Public_Abstract_Virtual_New_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x00056620 File Offset: 0x00054820
		[CallerCount(0)]
		public unsafe virtual void SetDownColor(Color aColor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aColor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_SetDownColor_Public_Abstract_Virtual_New_Void_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012DB RID: 4827 RVA: 0x00056680 File Offset: 0x00054880
		[CallerCount(0)]
		public unsafe virtual void SetUpColor(Color aColor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aColor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_SetUpColor_Public_Abstract_Virtual_New_Void_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x000566E0 File Offset: 0x000548E0
		[CallerCount(0)]
		public unsafe virtual void SetDownColorDefault(Color aColor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aColor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_SetDownColorDefault_Public_Abstract_Virtual_New_Void_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x00056740 File Offset: 0x00054940
		[CallerCount(0)]
		public unsafe virtual void SetUpColorDefault(Color aColor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aColor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_SetUpColorDefault_Public_Abstract_Virtual_New_Void_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x000567A0 File Offset: 0x000549A0
		[CallerCount(0)]
		public unsafe virtual bool GetIsDown()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_GetIsDown_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x000567FC File Offset: 0x000549FC
		[CallerCount(0)]
		public unsafe virtual GameObject GetGameObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_GetGameObject_Public_Abstract_Virtual_New_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x00056860 File Offset: 0x00054A60
		[CallerCount(0)]
		public unsafe virtual void SetTheorySystem(TheorySystemEnum theorySystem, KeySignatureEnum keySignatureEnum)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref theorySystem;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keySignatureEnum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKey.NativeMethodInfoPtr_SetTheorySystem_Public_Abstract_Virtual_New_Void_TheorySystemEnum_KeySignatureEnum_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x000568D4 File Offset: 0x00054AD4
		// Note: this type is marked as 'beforefieldinit'.
		static IMidiKey()
		{
			Il2CppClassPointerStore<IMidiKey>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Interfaces", "IMidiKey");
			IMidiKey.NativeMethodInfoPtr_get_Tone_Public_Abstract_Virtual_New_get_ToneEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665325);
			IMidiKey.NativeMethodInfoPtr_get_KeyType_Public_Abstract_Virtual_New_get_KeyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665326);
			IMidiKey.NativeMethodInfoPtr_get_IsDown_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665327);
			IMidiKey.NativeMethodInfoPtr_get_DefaultDownColor_Public_Abstract_Virtual_New_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665328);
			IMidiKey.NativeMethodInfoPtr_get_DefaultUpColor_Public_Abstract_Virtual_New_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665329);
			IMidiKey.NativeMethodInfoPtr_get_DownColor_Public_Abstract_Virtual_New_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665330);
			IMidiKey.NativeMethodInfoPtr_get_UpColor_Public_Abstract_Virtual_New_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665331);
			IMidiKey.NativeMethodInfoPtr_get_HighlightColor_Public_Abstract_Virtual_New_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665332);
			IMidiKey.NativeMethodInfoPtr_get_DefaultUpColorWhiteKey_Public_Abstract_Virtual_New_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665333);
			IMidiKey.NativeMethodInfoPtr_get_DefaultUpColorBlackKey_Public_Abstract_Virtual_New_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665334);
			IMidiKey.NativeMethodInfoPtr_ColorKey_Public_Abstract_Virtual_New_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665335);
			IMidiKey.NativeMethodInfoPtr_ColorOn_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665336);
			IMidiKey.NativeMethodInfoPtr_ColorOff_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665337);
			IMidiKey.NativeMethodInfoPtr_SetKeyUp_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665338);
			IMidiKey.NativeMethodInfoPtr_SetKeyDown_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665339);
			IMidiKey.NativeMethodInfoPtr_TurnOffFace_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665340);
			IMidiKey.NativeMethodInfoPtr_TurnOnFace_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665341);
			IMidiKey.NativeMethodInfoPtr_GetKeyType_Public_Abstract_Virtual_New_KeyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665342);
			IMidiKey.NativeMethodInfoPtr_GetPosition_Public_Abstract_Virtual_New_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665343);
			IMidiKey.NativeMethodInfoPtr_GetLocalPosition_Public_Abstract_Virtual_New_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665344);
			IMidiKey.NativeMethodInfoPtr_GetDownColor_Public_Abstract_Virtual_New_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665345);
			IMidiKey.NativeMethodInfoPtr_GetUpColor_Public_Abstract_Virtual_New_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665346);
			IMidiKey.NativeMethodInfoPtr_GetDownColorDefault_Public_Abstract_Virtual_New_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665347);
			IMidiKey.NativeMethodInfoPtr_GetUpColorDefault_Public_Abstract_Virtual_New_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665348);
			IMidiKey.NativeMethodInfoPtr_SetDownColor_Public_Abstract_Virtual_New_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665349);
			IMidiKey.NativeMethodInfoPtr_SetUpColor_Public_Abstract_Virtual_New_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665350);
			IMidiKey.NativeMethodInfoPtr_SetDownColorDefault_Public_Abstract_Virtual_New_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665351);
			IMidiKey.NativeMethodInfoPtr_SetUpColorDefault_Public_Abstract_Virtual_New_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665352);
			IMidiKey.NativeMethodInfoPtr_GetIsDown_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665353);
			IMidiKey.NativeMethodInfoPtr_GetGameObject_Public_Abstract_Virtual_New_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665354);
			IMidiKey.NativeMethodInfoPtr_SetTheorySystem_Public_Abstract_Virtual_New_Void_TheorySystemEnum_KeySignatureEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKey>.NativeClassPtr, 100665355);
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x00017431 File Offset: 0x00015631
		public IMidiKey(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000EF5 RID: 3829
		private static readonly IntPtr NativeMethodInfoPtr_get_Tone_Public_Abstract_Virtual_New_get_ToneEnum_0;

		// Token: 0x04000EF6 RID: 3830
		private static readonly IntPtr NativeMethodInfoPtr_get_KeyType_Public_Abstract_Virtual_New_get_KeyType_0;

		// Token: 0x04000EF7 RID: 3831
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDown_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000EF8 RID: 3832
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultDownColor_Public_Abstract_Virtual_New_get_Color_0;

		// Token: 0x04000EF9 RID: 3833
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultUpColor_Public_Abstract_Virtual_New_get_Color_0;

		// Token: 0x04000EFA RID: 3834
		private static readonly IntPtr NativeMethodInfoPtr_get_DownColor_Public_Abstract_Virtual_New_get_Color_0;

		// Token: 0x04000EFB RID: 3835
		private static readonly IntPtr NativeMethodInfoPtr_get_UpColor_Public_Abstract_Virtual_New_get_Color_0;

		// Token: 0x04000EFC RID: 3836
		private static readonly IntPtr NativeMethodInfoPtr_get_HighlightColor_Public_Abstract_Virtual_New_get_Color_0;

		// Token: 0x04000EFD RID: 3837
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultUpColorWhiteKey_Public_Abstract_Virtual_New_get_Color_0;

		// Token: 0x04000EFE RID: 3838
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultUpColorBlackKey_Public_Abstract_Virtual_New_get_Color_0;

		// Token: 0x04000EFF RID: 3839
		private static readonly IntPtr NativeMethodInfoPtr_ColorKey_Public_Abstract_Virtual_New_Void_Color_0;

		// Token: 0x04000F00 RID: 3840
		private static readonly IntPtr NativeMethodInfoPtr_ColorOn_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000F01 RID: 3841
		private static readonly IntPtr NativeMethodInfoPtr_ColorOff_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000F02 RID: 3842
		private static readonly IntPtr NativeMethodInfoPtr_SetKeyUp_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000F03 RID: 3843
		private static readonly IntPtr NativeMethodInfoPtr_SetKeyDown_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000F04 RID: 3844
		private static readonly IntPtr NativeMethodInfoPtr_TurnOffFace_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000F05 RID: 3845
		private static readonly IntPtr NativeMethodInfoPtr_TurnOnFace_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000F06 RID: 3846
		private static readonly IntPtr NativeMethodInfoPtr_GetKeyType_Public_Abstract_Virtual_New_KeyType_0;

		// Token: 0x04000F07 RID: 3847
		private static readonly IntPtr NativeMethodInfoPtr_GetPosition_Public_Abstract_Virtual_New_Vector3_0;

		// Token: 0x04000F08 RID: 3848
		private static readonly IntPtr NativeMethodInfoPtr_GetLocalPosition_Public_Abstract_Virtual_New_Vector3_0;

		// Token: 0x04000F09 RID: 3849
		private static readonly IntPtr NativeMethodInfoPtr_GetDownColor_Public_Abstract_Virtual_New_Color_0;

		// Token: 0x04000F0A RID: 3850
		private static readonly IntPtr NativeMethodInfoPtr_GetUpColor_Public_Abstract_Virtual_New_Color_0;

		// Token: 0x04000F0B RID: 3851
		private static readonly IntPtr NativeMethodInfoPtr_GetDownColorDefault_Public_Abstract_Virtual_New_Color_0;

		// Token: 0x04000F0C RID: 3852
		private static readonly IntPtr NativeMethodInfoPtr_GetUpColorDefault_Public_Abstract_Virtual_New_Color_0;

		// Token: 0x04000F0D RID: 3853
		private static readonly IntPtr NativeMethodInfoPtr_SetDownColor_Public_Abstract_Virtual_New_Void_Color_0;

		// Token: 0x04000F0E RID: 3854
		private static readonly IntPtr NativeMethodInfoPtr_SetUpColor_Public_Abstract_Virtual_New_Void_Color_0;

		// Token: 0x04000F0F RID: 3855
		private static readonly IntPtr NativeMethodInfoPtr_SetDownColorDefault_Public_Abstract_Virtual_New_Void_Color_0;

		// Token: 0x04000F10 RID: 3856
		private static readonly IntPtr NativeMethodInfoPtr_SetUpColorDefault_Public_Abstract_Virtual_New_Void_Color_0;

		// Token: 0x04000F11 RID: 3857
		private static readonly IntPtr NativeMethodInfoPtr_GetIsDown_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04000F12 RID: 3858
		private static readonly IntPtr NativeMethodInfoPtr_GetGameObject_Public_Abstract_Virtual_New_GameObject_0;

		// Token: 0x04000F13 RID: 3859
		private static readonly IntPtr NativeMethodInfoPtr_SetTheorySystem_Public_Abstract_Virtual_New_Void_TheorySystemEnum_KeySignatureEnum_0;
	}
}

using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.XR
{
	// Token: 0x02000022 RID: 34
	public class InputDevices : Object
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x00003E40 File Offset: 0x00002040
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1172116, RefRangeEnd = 1172117, XrefRangeStart = 1172114, XrefRangeEnd = 1172116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static InputDevice GetDeviceAtXRNode(XRNode node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDevices.NativeMethodInfoPtr_GetDeviceAtXRNode_Public_Static_InputDevice_XRNode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00003E94 File Offset: 0x00002094
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1172127, RefRangeEnd = 1172128, XrefRangeStart = 1172117, XrefRangeEnd = 1172127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetDevices(List<InputDevice> inputDevices)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputDevices);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDevices.NativeMethodInfoPtr_GetDevices_Public_Static_Void_List_1_InputDevice_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00003EE0 File Offset: 0x000020E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172128, XrefRangeEnd = 1172134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeConnectionEvent(ulong deviceId, ConnectionChangeType change)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref change;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDevices.NativeMethodInfoPtr_InvokeConnectionEvent_Private_Static_Void_UInt64_ConnectionChangeType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00003F38 File Offset: 0x00002138
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172134, XrefRangeEnd = 1172136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetDevices_Internal(List<InputDevice> inputDevices)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputDevices);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDevices.NativeMethodInfoPtr_GetDevices_Internal_Private_Static_Void_List_1_InputDevice_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00003F84 File Offset: 0x00002184
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172136, XrefRangeEnd = 1172138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetDeviceName(ulong deviceId)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDevices.NativeMethodInfoPtr_GetDeviceName_Internal_Static_String_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00003FD4 File Offset: 0x000021D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172138, XrefRangeEnd = 1172140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetDeviceManufacturer(ulong deviceId)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDevices.NativeMethodInfoPtr_GetDeviceManufacturer_Internal_Static_String_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00004024 File Offset: 0x00002224
		// Note: this type is marked as 'beforefieldinit'.
		static InputDevices()
		{
			Il2CppClassPointerStore<InputDevices>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.XRModule.dll", "UnityEngine.XR", "InputDevices");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputDevices>.NativeClassPtr);
			InputDevices.NativeFieldInfoPtr_deviceConnected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDevices>.NativeClassPtr, "deviceConnected");
			InputDevices.NativeFieldInfoPtr_deviceDisconnected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDevices>.NativeClassPtr, "deviceDisconnected");
			InputDevices.NativeFieldInfoPtr_deviceConfigChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDevices>.NativeClassPtr, "deviceConfigChanged");
			InputDevices.NativeMethodInfoPtr_GetDeviceAtXRNode_Public_Static_InputDevice_XRNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDevices>.NativeClassPtr, 100663332);
			InputDevices.NativeMethodInfoPtr_GetDevices_Public_Static_Void_List_1_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDevices>.NativeClassPtr, 100663333);
			InputDevices.NativeMethodInfoPtr_InvokeConnectionEvent_Private_Static_Void_UInt64_ConnectionChangeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDevices>.NativeClassPtr, 100663334);
			InputDevices.NativeMethodInfoPtr_GetDevices_Internal_Private_Static_Void_List_1_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDevices>.NativeClassPtr, 100663335);
			InputDevices.NativeMethodInfoPtr_GetDeviceName_Internal_Static_String_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDevices>.NativeClassPtr, 100663336);
			InputDevices.NativeMethodInfoPtr_GetDeviceManufacturer_Internal_Static_String_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDevices>.NativeClassPtr, 100663337);
			InputDevices.SendHapticImpulseDelegateField = IL2CPP.ResolveICall<InputDevices.SendHapticImpulseDelegate>("UnityEngine.XR.InputDevices::SendHapticImpulse");
			InputDevices.SendHapticBufferDelegateField = IL2CPP.ResolveICall<InputDevices.SendHapticBufferDelegate>("UnityEngine.XR.InputDevices::SendHapticBuffer");
			InputDevices.TryGetHapticCapabilitiesDelegateField = IL2CPP.ResolveICall<InputDevices.TryGetHapticCapabilitiesDelegate>("UnityEngine.XR.InputDevices::TryGetHapticCapabilities");
			InputDevices.StopHapticsDelegateField = IL2CPP.ResolveICall<InputDevices.StopHapticsDelegate>("UnityEngine.XR.InputDevices::StopHaptics");
			InputDevices.TryGetFeatureUsagesDelegateField = IL2CPP.ResolveICall<InputDevices.TryGetFeatureUsagesDelegate>("UnityEngine.XR.InputDevices::TryGetFeatureUsages");
			InputDevices.TryGetFeatureValue_boolDelegateField = IL2CPP.ResolveICall<InputDevices.TryGetFeatureValue_boolDelegate>("UnityEngine.XR.InputDevices::TryGetFeatureValue_bool");
			InputDevices.TryGetFeatureValue_UInt32DelegateField = IL2CPP.ResolveICall<InputDevices.TryGetFeatureValue_UInt32Delegate>("UnityEngine.XR.InputDevices::TryGetFeatureValue_UInt32");
			InputDevices.TryGetFeatureValue_floatDelegateField = IL2CPP.ResolveICall<InputDevices.TryGetFeatureValue_floatDelegate>("UnityEngine.XR.InputDevices::TryGetFeatureValue_float");
			InputDevices.TryGetFeatureValue_Vector2fDelegateField = IL2CPP.ResolveICall<InputDevices.TryGetFeatureValue_Vector2fDelegate>("UnityEngine.XR.InputDevices::TryGetFeatureValue_Vector2f");
			InputDevices.TryGetFeatureValue_Vector3fDelegateField = IL2CPP.ResolveICall<InputDevices.TryGetFeatureValue_Vector3fDelegate>("UnityEngine.XR.InputDevices::TryGetFeatureValue_Vector3f");
			InputDevices.TryGetFeatureValue_QuaternionfDelegateField = IL2CPP.ResolveICall<InputDevices.TryGetFeatureValue_QuaternionfDelegate>("UnityEngine.XR.InputDevices::TryGetFeatureValue_Quaternionf");
			InputDevices.TryGetFeatureValue_CustomDelegateField = IL2CPP.ResolveICall<InputDevices.TryGetFeatureValue_CustomDelegate>("UnityEngine.XR.InputDevices::TryGetFeatureValue_Custom");
			InputDevices.TryGetFeatureValueAtTime_boolDelegateField = IL2CPP.ResolveICall<InputDevices.TryGetFeatureValueAtTime_boolDelegate>("UnityEngine.XR.InputDevices::TryGetFeatureValueAtTime_bool");
			InputDevices.TryGetFeatureValueAtTime_UInt32DelegateField = IL2CPP.ResolveICall<InputDevices.TryGetFeatureValueAtTime_UInt32Delegate>("UnityEngine.XR.InputDevices::TryGetFeatureValueAtTime_UInt32");
			InputDevices.TryGetFeatureValueAtTime_floatDelegateField = IL2CPP.ResolveICall<InputDevices.TryGetFeatureValueAtTime_floatDelegate>("UnityEngine.XR.InputDevices::TryGetFeatureValueAtTime_float");
			InputDevices.TryGetFeatureValueAtTime_Vector2fDelegateField = IL2CPP.ResolveICall<InputDevices.TryGetFeatureValueAtTime_Vector2fDelegate>("UnityEngine.XR.InputDevices::TryGetFeatureValueAtTime_Vector2f");
			InputDevices.TryGetFeatureValueAtTime_Vector3fDelegateField = IL2CPP.ResolveICall<InputDevices.TryGetFeatureValueAtTime_Vector3fDelegate>("UnityEngine.XR.InputDevices::TryGetFeatureValueAtTime_Vector3f");
			InputDevices.TryGetFeatureValueAtTime_QuaternionfDelegateField = IL2CPP.ResolveICall<InputDevices.TryGetFeatureValueAtTime_QuaternionfDelegate>("UnityEngine.XR.InputDevices::TryGetFeatureValueAtTime_Quaternionf");
			InputDevices.TryGetFeatureValue_XRHandDelegateField = IL2CPP.ResolveICall<InputDevices.TryGetFeatureValue_XRHandDelegate>("UnityEngine.XR.InputDevices::TryGetFeatureValue_XRHand");
			InputDevices.TryGetFeatureValue_XRBoneDelegateField = IL2CPP.ResolveICall<InputDevices.TryGetFeatureValue_XRBoneDelegate>("UnityEngine.XR.InputDevices::TryGetFeatureValue_XRBone");
			InputDevices.TryGetFeatureValue_XREyesDelegateField = IL2CPP.ResolveICall<InputDevices.TryGetFeatureValue_XREyesDelegate>("UnityEngine.XR.InputDevices::TryGetFeatureValue_XREyes");
			InputDevices.IsDeviceValidDelegateField = IL2CPP.ResolveICall<InputDevices.IsDeviceValidDelegate>("UnityEngine.XR.InputDevices::IsDeviceValid");
			InputDevices.GetDeviceSerialNumberDelegateField = IL2CPP.ResolveICall<InputDevices.GetDeviceSerialNumberDelegate>("UnityEngine.XR.InputDevices::GetDeviceSerialNumber");
			InputDevices.GetDeviceCharacteristicsDelegateField = IL2CPP.ResolveICall<InputDevices.GetDeviceCharacteristicsDelegate>("UnityEngine.XR.InputDevices::GetDeviceCharacteristics");
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00002358 File Offset: 0x00000558
		public InputDevices(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00004270 File Offset: 0x00002470
		// (set) Token: 0x060000CC RID: 204 RVA: 0x0000429B File Offset: 0x0000249B
		public unsafe static Action<InputDevice> deviceConnected
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InputDevices.NativeFieldInfoPtr_deviceConnected, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<InputDevice>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InputDevices.NativeFieldInfoPtr_deviceConnected, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000CD RID: 205 RVA: 0x000042B0 File Offset: 0x000024B0
		// (set) Token: 0x060000CE RID: 206 RVA: 0x000042DB File Offset: 0x000024DB
		public unsafe static Action<InputDevice> deviceDisconnected
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InputDevices.NativeFieldInfoPtr_deviceDisconnected, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<InputDevice>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InputDevices.NativeFieldInfoPtr_deviceDisconnected, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000CF RID: 207 RVA: 0x000042F0 File Offset: 0x000024F0
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x0000431B File Offset: 0x0000251B
		public unsafe static Action<InputDevice> deviceConfigChanged
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InputDevices.NativeFieldInfoPtr_deviceConfigChanged, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<InputDevice>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InputDevices.NativeFieldInfoPtr_deviceConfigChanged, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00002541 File Offset: 0x00000741
		public static void GetDevicesAtXRNode(XRNode node, List<InputDevice> inputDevices)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00002541 File Offset: 0x00000741
		public static void GetDevicesWithRole(InputDeviceRole role, List<InputDevice> inputDevices)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00002541 File Offset: 0x00000741
		public static void GetDevicesWithCharacteristics(InputDeviceCharacteristics desiredCharacteristics, List<InputDevice> inputDevices)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00002541 File Offset: 0x00000741
		public static void add_deviceConnected(Action<InputDevice> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00002541 File Offset: 0x00000741
		public static void remove_deviceConnected(Action<InputDevice> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00002541 File Offset: 0x00000741
		public static void add_deviceDisconnected(Action<InputDevice> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00002541 File Offset: 0x00000741
		public static void remove_deviceDisconnected(Action<InputDevice> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00002541 File Offset: 0x00000741
		public static void add_deviceConfigChanged(Action<InputDevice> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00002541 File Offset: 0x00000741
		public static void remove_deviceConfigChanged(Action<InputDevice> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00004330 File Offset: 0x00002530
		public static bool SendHapticImpulse(ulong deviceId, uint channel, float amplitude, float duration)
		{
			return InputDevices.SendHapticImpulseDelegateField(deviceId, channel, amplitude, duration);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000434C File Offset: 0x0000254C
		public static bool SendHapticBuffer(ulong deviceId, uint channel, Il2CppStructArray<byte> buffer)
		{
			return InputDevices.SendHapticBufferDelegateField(deviceId, channel, IL2CPP.Il2CppObjectBaseToPtr(buffer));
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00004369 File Offset: 0x00002569
		public static bool TryGetHapticCapabilities(ulong deviceId, out HapticCapabilities capabilities)
		{
			return InputDevices.TryGetHapticCapabilitiesDelegateField(deviceId, out capabilities);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000437D File Offset: 0x0000257D
		public static void StopHaptics(ulong deviceId)
		{
			InputDevices.StopHapticsDelegateField(deviceId);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000438D File Offset: 0x0000258D
		public static bool TryGetFeatureUsages(ulong deviceId, List<InputFeatureUsage> featureUsages)
		{
			return InputDevices.TryGetFeatureUsagesDelegateField(deviceId, IL2CPP.Il2CppObjectBaseToPtr(featureUsages));
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000043A6 File Offset: 0x000025A6
		public static bool TryGetFeatureValue_bool(ulong deviceId, string usage, out bool value)
		{
			return InputDevices.TryGetFeatureValue_boolDelegateField(deviceId, IL2CPP.ManagedStringToIl2Cpp(usage), out value);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000043C3 File Offset: 0x000025C3
		public static bool TryGetFeatureValue_UInt32(ulong deviceId, string usage, out uint value)
		{
			return InputDevices.TryGetFeatureValue_UInt32DelegateField(deviceId, IL2CPP.ManagedStringToIl2Cpp(usage), out value);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000043E0 File Offset: 0x000025E0
		public static bool TryGetFeatureValue_float(ulong deviceId, string usage, out float value)
		{
			return InputDevices.TryGetFeatureValue_floatDelegateField(deviceId, IL2CPP.ManagedStringToIl2Cpp(usage), out value);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000043FD File Offset: 0x000025FD
		public static bool TryGetFeatureValue_Vector2f(ulong deviceId, string usage, out Vector2 value)
		{
			return InputDevices.TryGetFeatureValue_Vector2fDelegateField(deviceId, IL2CPP.ManagedStringToIl2Cpp(usage), out value);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000441A File Offset: 0x0000261A
		public static bool TryGetFeatureValue_Vector3f(ulong deviceId, string usage, out Vector3 value)
		{
			return InputDevices.TryGetFeatureValue_Vector3fDelegateField(deviceId, IL2CPP.ManagedStringToIl2Cpp(usage), out value);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00004437 File Offset: 0x00002637
		public static bool TryGetFeatureValue_Quaternionf(ulong deviceId, string usage, out Quaternion value)
		{
			return InputDevices.TryGetFeatureValue_QuaternionfDelegateField(deviceId, IL2CPP.ManagedStringToIl2Cpp(usage), out value);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00004454 File Offset: 0x00002654
		public static bool TryGetFeatureValue_Custom(ulong deviceId, string usage, [Out] Il2CppStructArray<byte> value)
		{
			return InputDevices.TryGetFeatureValue_CustomDelegateField(deviceId, IL2CPP.ManagedStringToIl2Cpp(usage), IL2CPP.Il2CppObjectBaseToPtr(value));
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00004476 File Offset: 0x00002676
		public static bool TryGetFeatureValueAtTime_bool(ulong deviceId, string usage, long time, out bool value)
		{
			return InputDevices.TryGetFeatureValueAtTime_boolDelegateField(deviceId, IL2CPP.ManagedStringToIl2Cpp(usage), time, out value);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00004497 File Offset: 0x00002697
		public static bool TryGetFeatureValueAtTime_UInt32(ulong deviceId, string usage, long time, out uint value)
		{
			return InputDevices.TryGetFeatureValueAtTime_UInt32DelegateField(deviceId, IL2CPP.ManagedStringToIl2Cpp(usage), time, out value);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000044B8 File Offset: 0x000026B8
		public static bool TryGetFeatureValueAtTime_float(ulong deviceId, string usage, long time, out float value)
		{
			return InputDevices.TryGetFeatureValueAtTime_floatDelegateField(deviceId, IL2CPP.ManagedStringToIl2Cpp(usage), time, out value);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000044D9 File Offset: 0x000026D9
		public static bool TryGetFeatureValueAtTime_Vector2f(ulong deviceId, string usage, long time, out Vector2 value)
		{
			return InputDevices.TryGetFeatureValueAtTime_Vector2fDelegateField(deviceId, IL2CPP.ManagedStringToIl2Cpp(usage), time, out value);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000044FA File Offset: 0x000026FA
		public static bool TryGetFeatureValueAtTime_Vector3f(ulong deviceId, string usage, long time, out Vector3 value)
		{
			return InputDevices.TryGetFeatureValueAtTime_Vector3fDelegateField(deviceId, IL2CPP.ManagedStringToIl2Cpp(usage), time, out value);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000451B File Offset: 0x0000271B
		public static bool TryGetFeatureValueAtTime_Quaternionf(ulong deviceId, string usage, long time, out Quaternion value)
		{
			return InputDevices.TryGetFeatureValueAtTime_QuaternionfDelegateField(deviceId, IL2CPP.ManagedStringToIl2Cpp(usage), time, out value);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000453C File Offset: 0x0000273C
		public static bool TryGetFeatureValue_XRHand(ulong deviceId, string usage, out Hand value)
		{
			return InputDevices.TryGetFeatureValue_XRHandDelegateField(deviceId, IL2CPP.ManagedStringToIl2Cpp(usage), out value);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00004559 File Offset: 0x00002759
		public static bool TryGetFeatureValue_XRBone(ulong deviceId, string usage, out Bone value)
		{
			return InputDevices.TryGetFeatureValue_XRBoneDelegateField(deviceId, IL2CPP.ManagedStringToIl2Cpp(usage), out value);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00004576 File Offset: 0x00002776
		public static bool TryGetFeatureValue_XREyes(ulong deviceId, string usage, out Eyes value)
		{
			return InputDevices.TryGetFeatureValue_XREyesDelegateField(deviceId, IL2CPP.ManagedStringToIl2Cpp(usage), out value);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00004593 File Offset: 0x00002793
		public static bool IsDeviceValid(ulong deviceId)
		{
			return InputDevices.IsDeviceValidDelegateField(deviceId);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x000045A4 File Offset: 0x000027A4
		public static string GetDeviceSerialNumber(ulong deviceId)
		{
			IntPtr intPtr = InputDevices.GetDeviceSerialNumberDelegateField(deviceId);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x000045CC File Offset: 0x000027CC
		public static InputDeviceCharacteristics GetDeviceCharacteristics(ulong deviceId)
		{
			return InputDevices.GetDeviceCharacteristicsDelegateField(deviceId);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000045DC File Offset: 0x000027DC
		public static InputDeviceRole GetDeviceRole(ulong deviceId)
		{
			InputDeviceCharacteristics deviceCharacteristics = InputDevices.GetDeviceCharacteristics(deviceId);
			bool flag = (deviceCharacteristics & (InputDeviceCharacteristics)33U) == (InputDeviceCharacteristics)33U;
			InputDeviceRole inputDeviceRole;
			if (flag)
			{
				inputDeviceRole = InputDeviceRole.Generic;
			}
			else
			{
				bool flag2 = (deviceCharacteristics & (InputDeviceCharacteristics)292U) == (InputDeviceCharacteristics)292U;
				if (flag2)
				{
					inputDeviceRole = InputDeviceRole.LeftHanded;
				}
				else
				{
					bool flag3 = (deviceCharacteristics & (InputDeviceCharacteristics)548U) == (InputDeviceCharacteristics)548U;
					if (flag3)
					{
						inputDeviceRole = InputDeviceRole.RightHanded;
					}
					else
					{
						bool flag4 = (deviceCharacteristics & InputDeviceCharacteristics.Controller) == InputDeviceCharacteristics.Controller;
						if (flag4)
						{
							inputDeviceRole = InputDeviceRole.GameController;
						}
						else
						{
							bool flag5 = (deviceCharacteristics & (InputDeviceCharacteristics)160U) == (InputDeviceCharacteristics)160U;
							if (flag5)
							{
								inputDeviceRole = InputDeviceRole.TrackingReference;
							}
							else
							{
								bool flag6 = (deviceCharacteristics & InputDeviceCharacteristics.TrackedDevice) == InputDeviceCharacteristics.TrackedDevice;
								if (flag6)
								{
									inputDeviceRole = InputDeviceRole.HardwareTracker;
								}
								else
								{
									inputDeviceRole = InputDeviceRole.Unknown;
								}
							}
						}
					}
				}
			}
			return inputDeviceRole;
		}

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeFieldInfoPtr_deviceConnected;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeFieldInfoPtr_deviceDisconnected;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeFieldInfoPtr_deviceConfigChanged;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeMethodInfoPtr_GetDeviceAtXRNode_Public_Static_InputDevice_XRNode_0;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeMethodInfoPtr_GetDevices_Public_Static_Void_List_1_InputDevice_0;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr_InvokeConnectionEvent_Private_Static_Void_UInt64_ConnectionChangeType_0;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeMethodInfoPtr_GetDevices_Internal_Private_Static_Void_List_1_InputDevice_0;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeMethodInfoPtr_GetDeviceName_Internal_Static_String_UInt64_0;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeMethodInfoPtr_GetDeviceManufacturer_Internal_Static_String_UInt64_0;

		// Token: 0x04000090 RID: 144
		private static readonly InputDevices.SendHapticImpulseDelegate SendHapticImpulseDelegateField;

		// Token: 0x04000091 RID: 145
		private static readonly InputDevices.SendHapticBufferDelegate SendHapticBufferDelegateField;

		// Token: 0x04000092 RID: 146
		private static readonly InputDevices.TryGetHapticCapabilitiesDelegate TryGetHapticCapabilitiesDelegateField;

		// Token: 0x04000093 RID: 147
		private static readonly InputDevices.StopHapticsDelegate StopHapticsDelegateField;

		// Token: 0x04000094 RID: 148
		private static readonly InputDevices.TryGetFeatureUsagesDelegate TryGetFeatureUsagesDelegateField;

		// Token: 0x04000095 RID: 149
		private static readonly InputDevices.TryGetFeatureValue_boolDelegate TryGetFeatureValue_boolDelegateField;

		// Token: 0x04000096 RID: 150
		private static readonly InputDevices.TryGetFeatureValue_UInt32Delegate TryGetFeatureValue_UInt32DelegateField;

		// Token: 0x04000097 RID: 151
		private static readonly InputDevices.TryGetFeatureValue_floatDelegate TryGetFeatureValue_floatDelegateField;

		// Token: 0x04000098 RID: 152
		private static readonly InputDevices.TryGetFeatureValue_Vector2fDelegate TryGetFeatureValue_Vector2fDelegateField;

		// Token: 0x04000099 RID: 153
		private static readonly InputDevices.TryGetFeatureValue_Vector3fDelegate TryGetFeatureValue_Vector3fDelegateField;

		// Token: 0x0400009A RID: 154
		private static readonly InputDevices.TryGetFeatureValue_QuaternionfDelegate TryGetFeatureValue_QuaternionfDelegateField;

		// Token: 0x0400009B RID: 155
		private static readonly InputDevices.TryGetFeatureValue_CustomDelegate TryGetFeatureValue_CustomDelegateField;

		// Token: 0x0400009C RID: 156
		private static readonly InputDevices.TryGetFeatureValueAtTime_boolDelegate TryGetFeatureValueAtTime_boolDelegateField;

		// Token: 0x0400009D RID: 157
		private static readonly InputDevices.TryGetFeatureValueAtTime_UInt32Delegate TryGetFeatureValueAtTime_UInt32DelegateField;

		// Token: 0x0400009E RID: 158
		private static readonly InputDevices.TryGetFeatureValueAtTime_floatDelegate TryGetFeatureValueAtTime_floatDelegateField;

		// Token: 0x0400009F RID: 159
		private static readonly InputDevices.TryGetFeatureValueAtTime_Vector2fDelegate TryGetFeatureValueAtTime_Vector2fDelegateField;

		// Token: 0x040000A0 RID: 160
		private static readonly InputDevices.TryGetFeatureValueAtTime_Vector3fDelegate TryGetFeatureValueAtTime_Vector3fDelegateField;

		// Token: 0x040000A1 RID: 161
		private static readonly InputDevices.TryGetFeatureValueAtTime_QuaternionfDelegate TryGetFeatureValueAtTime_QuaternionfDelegateField;

		// Token: 0x040000A2 RID: 162
		private static readonly InputDevices.TryGetFeatureValue_XRHandDelegate TryGetFeatureValue_XRHandDelegateField;

		// Token: 0x040000A3 RID: 163
		private static readonly InputDevices.TryGetFeatureValue_XRBoneDelegate TryGetFeatureValue_XRBoneDelegateField;

		// Token: 0x040000A4 RID: 164
		private static readonly InputDevices.TryGetFeatureValue_XREyesDelegate TryGetFeatureValue_XREyesDelegateField;

		// Token: 0x040000A5 RID: 165
		private static readonly InputDevices.IsDeviceValidDelegate IsDeviceValidDelegateField;

		// Token: 0x040000A6 RID: 166
		private static readonly InputDevices.GetDeviceSerialNumberDelegate GetDeviceSerialNumberDelegateField;

		// Token: 0x040000A7 RID: 167
		private static readonly InputDevices.GetDeviceCharacteristicsDelegate GetDeviceCharacteristicsDelegateField;

		// Token: 0x02000023 RID: 35
		// (Invoke) Token: 0x060000F4 RID: 244
		private delegate bool SendHapticImpulseDelegate(ulong deviceId, uint channel, float amplitude, float duration);

		// Token: 0x02000024 RID: 36
		// (Invoke) Token: 0x060000F6 RID: 246
		private delegate bool SendHapticBufferDelegate(ulong deviceId, uint channel, IntPtr buffer);

		// Token: 0x02000025 RID: 37
		// (Invoke) Token: 0x060000F8 RID: 248
		private delegate bool TryGetHapticCapabilitiesDelegate(ulong deviceId, [Out] IntPtr capabilities);

		// Token: 0x02000026 RID: 38
		// (Invoke) Token: 0x060000FA RID: 250
		private delegate void StopHapticsDelegate(ulong deviceId);

		// Token: 0x02000027 RID: 39
		// (Invoke) Token: 0x060000FC RID: 252
		private delegate bool TryGetFeatureUsagesDelegate(ulong deviceId, IntPtr featureUsages);

		// Token: 0x02000028 RID: 40
		// (Invoke) Token: 0x060000FE RID: 254
		private delegate bool TryGetFeatureValue_boolDelegate(ulong deviceId, IntPtr usage, [Out] IntPtr value);

		// Token: 0x02000029 RID: 41
		// (Invoke) Token: 0x06000100 RID: 256
		private delegate bool TryGetFeatureValue_UInt32Delegate(ulong deviceId, IntPtr usage, [Out] IntPtr value);

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x06000102 RID: 258
		private delegate bool TryGetFeatureValue_floatDelegate(ulong deviceId, IntPtr usage, [Out] IntPtr value);

		// Token: 0x0200002B RID: 43
		// (Invoke) Token: 0x06000104 RID: 260
		private delegate bool TryGetFeatureValue_Vector2fDelegate(ulong deviceId, IntPtr usage, [Out] IntPtr value);

		// Token: 0x0200002C RID: 44
		// (Invoke) Token: 0x06000106 RID: 262
		private delegate bool TryGetFeatureValue_Vector3fDelegate(ulong deviceId, IntPtr usage, [Out] IntPtr value);

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x06000108 RID: 264
		private delegate bool TryGetFeatureValue_QuaternionfDelegate(ulong deviceId, IntPtr usage, [Out] IntPtr value);

		// Token: 0x0200002E RID: 46
		// (Invoke) Token: 0x0600010A RID: 266
		private delegate bool TryGetFeatureValue_CustomDelegate(ulong deviceId, IntPtr usage, [Out] IntPtr value);

		// Token: 0x0200002F RID: 47
		// (Invoke) Token: 0x0600010C RID: 268
		private delegate bool TryGetFeatureValueAtTime_boolDelegate(ulong deviceId, IntPtr usage, long time, [Out] IntPtr value);

		// Token: 0x02000030 RID: 48
		// (Invoke) Token: 0x0600010E RID: 270
		private delegate bool TryGetFeatureValueAtTime_UInt32Delegate(ulong deviceId, IntPtr usage, long time, [Out] IntPtr value);

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x06000110 RID: 272
		private delegate bool TryGetFeatureValueAtTime_floatDelegate(ulong deviceId, IntPtr usage, long time, [Out] IntPtr value);

		// Token: 0x02000032 RID: 50
		// (Invoke) Token: 0x06000112 RID: 274
		private delegate bool TryGetFeatureValueAtTime_Vector2fDelegate(ulong deviceId, IntPtr usage, long time, [Out] IntPtr value);

		// Token: 0x02000033 RID: 51
		// (Invoke) Token: 0x06000114 RID: 276
		private delegate bool TryGetFeatureValueAtTime_Vector3fDelegate(ulong deviceId, IntPtr usage, long time, [Out] IntPtr value);

		// Token: 0x02000034 RID: 52
		// (Invoke) Token: 0x06000116 RID: 278
		private delegate bool TryGetFeatureValueAtTime_QuaternionfDelegate(ulong deviceId, IntPtr usage, long time, [Out] IntPtr value);

		// Token: 0x02000035 RID: 53
		// (Invoke) Token: 0x06000118 RID: 280
		private delegate bool TryGetFeatureValue_XRHandDelegate(ulong deviceId, IntPtr usage, [Out] IntPtr value);

		// Token: 0x02000036 RID: 54
		// (Invoke) Token: 0x0600011A RID: 282
		private delegate bool TryGetFeatureValue_XRBoneDelegate(ulong deviceId, IntPtr usage, [Out] IntPtr value);

		// Token: 0x02000037 RID: 55
		// (Invoke) Token: 0x0600011C RID: 284
		private delegate bool TryGetFeatureValue_XREyesDelegate(ulong deviceId, IntPtr usage, [Out] IntPtr value);

		// Token: 0x02000038 RID: 56
		// (Invoke) Token: 0x0600011E RID: 286
		private delegate bool IsDeviceValidDelegate(ulong deviceId);

		// Token: 0x02000039 RID: 57
		// (Invoke) Token: 0x06000120 RID: 288
		private delegate IntPtr GetDeviceSerialNumberDelegate(ulong deviceId);

		// Token: 0x0200003A RID: 58
		// (Invoke) Token: 0x06000122 RID: 290
		private delegate InputDeviceCharacteristics GetDeviceCharacteristicsDelegate(ulong deviceId);
	}
}

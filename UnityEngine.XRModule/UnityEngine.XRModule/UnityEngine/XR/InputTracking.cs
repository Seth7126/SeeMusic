using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.XR
{
	// Token: 0x02000004 RID: 4
	public static class InputTracking : Object
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002164 File Offset: 0x00000364
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172073, XrefRangeEnd = 1172081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeTrackingEvent(InputTracking.TrackingStateEventType eventType, XRNode nodeType, long uniqueID, bool tracked)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nodeType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uniqueID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tracked;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputTracking.NativeMethodInfoPtr_InvokeTrackingEvent_Private_Static_Void_TrackingStateEventType_XRNode_Int64_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021E4 File Offset: 0x000003E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172081, XrefRangeEnd = 1172083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong GetDeviceIdAtXRNode(XRNode node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputTracking.NativeMethodInfoPtr_GetDeviceIdAtXRNode_Internal_Static_UInt64_XRNode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002238 File Offset: 0x00000438
		// Note: this type is marked as 'beforefieldinit'.
		static InputTracking()
		{
			Il2CppClassPointerStore<InputTracking>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.XRModule.dll", "UnityEngine.XR", "InputTracking");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputTracking>.NativeClassPtr);
			InputTracking.NativeFieldInfoPtr_trackingAcquired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputTracking>.NativeClassPtr, "trackingAcquired");
			InputTracking.NativeFieldInfoPtr_trackingLost = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputTracking>.NativeClassPtr, "trackingLost");
			InputTracking.NativeFieldInfoPtr_nodeAdded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputTracking>.NativeClassPtr, "nodeAdded");
			InputTracking.NativeFieldInfoPtr_nodeRemoved = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputTracking>.NativeClassPtr, "nodeRemoved");
			InputTracking.NativeMethodInfoPtr_InvokeTrackingEvent_Private_Static_Void_TrackingStateEventType_XRNode_Int64_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputTracking>.NativeClassPtr, 100663299);
			InputTracking.NativeMethodInfoPtr_GetDeviceIdAtXRNode_Internal_Static_UInt64_XRNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputTracking>.NativeClassPtr, 100663300);
			InputTracking.RecenterDelegateField = IL2CPP.ResolveICall<InputTracking.RecenterDelegate>("UnityEngine.XR.InputTracking::Recenter");
			InputTracking.GetNodeNameDelegateField = IL2CPP.ResolveICall<InputTracking.GetNodeNameDelegate>("UnityEngine.XR.InputTracking::GetNodeName");
			InputTracking.GetNodeStates_InternalDelegateField = IL2CPP.ResolveICall<InputTracking.GetNodeStates_InternalDelegate>("UnityEngine.XR.InputTracking::GetNodeStates_Internal");
			InputTracking.get_disablePositionalTrackingDelegateField = IL2CPP.ResolveICall<InputTracking.get_disablePositionalTrackingDelegate>("UnityEngine.XR.InputTracking::get_disablePositionalTracking");
			InputTracking.set_disablePositionalTrackingDelegateField = IL2CPP.ResolveICall<InputTracking.set_disablePositionalTrackingDelegate>("UnityEngine.XR.InputTracking::set_disablePositionalTracking");
			InputTracking.GetDeviceIdsAtXRNode_InternalDelegateField = IL2CPP.ResolveICall<InputTracking.GetDeviceIdsAtXRNode_InternalDelegate>("UnityEngine.XR.InputTracking::GetDeviceIdsAtXRNode_Internal");
			InputTracking.GetLocalPosition_InjectedDelegateField = IL2CPP.ResolveICall<InputTracking.GetLocalPosition_InjectedDelegate>("UnityEngine.XR.InputTracking::GetLocalPosition_Injected");
			InputTracking.GetLocalRotation_InjectedDelegateField = IL2CPP.ResolveICall<InputTracking.GetLocalRotation_InjectedDelegate>("UnityEngine.XR.InputTracking::GetLocalRotation_Injected");
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002358 File Offset: 0x00000558
		public InputTracking(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002364 File Offset: 0x00000564
		// (set) Token: 0x0600000C RID: 12 RVA: 0x0000238F File Offset: 0x0000058F
		public unsafe static Action<XRNodeState> trackingAcquired
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InputTracking.NativeFieldInfoPtr_trackingAcquired, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<XRNodeState>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InputTracking.NativeFieldInfoPtr_trackingAcquired, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000D RID: 13 RVA: 0x000023A4 File Offset: 0x000005A4
		// (set) Token: 0x0600000E RID: 14 RVA: 0x000023CF File Offset: 0x000005CF
		public unsafe static Action<XRNodeState> trackingLost
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InputTracking.NativeFieldInfoPtr_trackingLost, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<XRNodeState>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InputTracking.NativeFieldInfoPtr_trackingLost, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000023E4 File Offset: 0x000005E4
		// (set) Token: 0x06000010 RID: 16 RVA: 0x0000240F File Offset: 0x0000060F
		public unsafe static Action<XRNodeState> nodeAdded
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InputTracking.NativeFieldInfoPtr_nodeAdded, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<XRNodeState>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InputTracking.NativeFieldInfoPtr_nodeAdded, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002424 File Offset: 0x00000624
		// (set) Token: 0x06000012 RID: 18 RVA: 0x0000244F File Offset: 0x0000064F
		public unsafe static Action<XRNodeState> nodeRemoved
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InputTracking.NativeFieldInfoPtr_nodeRemoved, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<XRNodeState>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InputTracking.NativeFieldInfoPtr_nodeRemoved, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002464 File Offset: 0x00000664
		public static Vector3 GetLocalPosition(XRNode node)
		{
			Vector3 vector;
			InputTracking.GetLocalPosition_Injected(node, out vector);
			return vector;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000247C File Offset: 0x0000067C
		public static Quaternion GetLocalRotation(XRNode node)
		{
			Quaternion quaternion;
			InputTracking.GetLocalRotation_Injected(node, out quaternion);
			return quaternion;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002492 File Offset: 0x00000692
		public static void Recenter()
		{
			InputTracking.RecenterDelegateField();
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000024A0 File Offset: 0x000006A0
		public static string GetNodeName(ulong uniqueId)
		{
			IntPtr intPtr = InputTracking.GetNodeNameDelegateField(uniqueId);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000024C8 File Offset: 0x000006C8
		public static void GetNodeStates(List<XRNodeState> nodeStates)
		{
			bool flag = nodeStates == null;
			if (flag)
			{
				throw new ArgumentNullException("nodeStates");
			}
			nodeStates.Clear();
			InputTracking.GetNodeStates_Internal(nodeStates);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000024F7 File Offset: 0x000006F7
		public static void GetNodeStates_Internal(List<XRNodeState> nodeStates)
		{
			InputTracking.GetNodeStates_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(nodeStates));
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000019 RID: 25 RVA: 0x0000250C File Offset: 0x0000070C
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00002518 File Offset: 0x00000718
		public static bool disablePositionalTracking
		{
			get
			{
				return InputTracking.get_disablePositionalTrackingDelegateField();
			}
			set
			{
				InputTracking.set_disablePositionalTrackingDelegateField(value);
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002528 File Offset: 0x00000728
		public static void GetDeviceIdsAtXRNode_Internal(XRNode node, List<ulong> deviceIds)
		{
			InputTracking.GetDeviceIdsAtXRNode_InternalDelegateField(node, IL2CPP.Il2CppObjectBaseToPtr(deviceIds));
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002541 File Offset: 0x00000741
		public static void add_trackingAcquired(Action<XRNodeState> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002541 File Offset: 0x00000741
		public static void remove_trackingAcquired(Action<XRNodeState> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002541 File Offset: 0x00000741
		public static void add_trackingLost(Action<XRNodeState> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002541 File Offset: 0x00000741
		public static void remove_trackingLost(Action<XRNodeState> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002541 File Offset: 0x00000741
		public static void add_nodeAdded(Action<XRNodeState> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002541 File Offset: 0x00000741
		public static void remove_nodeAdded(Action<XRNodeState> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002541 File Offset: 0x00000741
		public static void add_nodeRemoved(Action<XRNodeState> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002541 File Offset: 0x00000741
		public static void remove_nodeRemoved(Action<XRNodeState> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000024 RID: 36 RVA: 0x0000254E File Offset: 0x0000074E
		public static void GetLocalPosition_Injected(XRNode node, out Vector3 ret)
		{
			InputTracking.GetLocalPosition_InjectedDelegateField(node, out ret);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002562 File Offset: 0x00000762
		public static void GetLocalRotation_Injected(XRNode node, out Quaternion ret)
		{
			InputTracking.GetLocalRotation_InjectedDelegateField(node, out ret);
		}

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr_trackingAcquired;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr_trackingLost;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeFieldInfoPtr_nodeAdded;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr_nodeRemoved;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_InvokeTrackingEvent_Private_Static_Void_TrackingStateEventType_XRNode_Int64_Boolean_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_GetDeviceIdAtXRNode_Internal_Static_UInt64_XRNode_0;

		// Token: 0x04000009 RID: 9
		private static readonly InputTracking.RecenterDelegate RecenterDelegateField;

		// Token: 0x0400000A RID: 10
		private static readonly InputTracking.GetNodeNameDelegate GetNodeNameDelegateField;

		// Token: 0x0400000B RID: 11
		private static readonly InputTracking.GetNodeStates_InternalDelegate GetNodeStates_InternalDelegateField;

		// Token: 0x0400000C RID: 12
		private static readonly InputTracking.get_disablePositionalTrackingDelegate get_disablePositionalTrackingDelegateField;

		// Token: 0x0400000D RID: 13
		private static readonly InputTracking.set_disablePositionalTrackingDelegate set_disablePositionalTrackingDelegateField;

		// Token: 0x0400000E RID: 14
		private static readonly InputTracking.GetDeviceIdsAtXRNode_InternalDelegate GetDeviceIdsAtXRNode_InternalDelegateField;

		// Token: 0x0400000F RID: 15
		private static readonly InputTracking.GetLocalPosition_InjectedDelegate GetLocalPosition_InjectedDelegateField;

		// Token: 0x04000010 RID: 16
		private static readonly InputTracking.GetLocalRotation_InjectedDelegate GetLocalRotation_InjectedDelegateField;

		// Token: 0x02000005 RID: 5
		public enum TrackingStateEventType
		{
			// Token: 0x04000012 RID: 18
			NodeAdded,
			// Token: 0x04000013 RID: 19
			NodeRemoved,
			// Token: 0x04000014 RID: 20
			TrackingAcquired,
			// Token: 0x04000015 RID: 21
			TrackingLost
		}

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x06000027 RID: 39
		private delegate void RecenterDelegate();

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x06000029 RID: 41
		private delegate IntPtr GetNodeNameDelegate(ulong uniqueId);

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x0600002B RID: 43
		private delegate void GetNodeStates_InternalDelegate(IntPtr nodeStates);

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x0600002D RID: 45
		private delegate bool get_disablePositionalTrackingDelegate();

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x0600002F RID: 47
		private delegate void set_disablePositionalTrackingDelegate(bool value);

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x06000031 RID: 49
		private delegate void GetDeviceIdsAtXRNode_InternalDelegate(XRNode node, IntPtr deviceIds);

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x06000033 RID: 51
		private delegate void GetLocalPosition_InjectedDelegate(XRNode node, [Out] IntPtr ret);

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x06000035 RID: 53
		private delegate void GetLocalRotation_InjectedDelegate(XRNode node, [Out] IntPtr ret);
	}
}

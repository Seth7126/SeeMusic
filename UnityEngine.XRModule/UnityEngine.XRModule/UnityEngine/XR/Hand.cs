using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.XR
{
	// Token: 0x02000015 RID: 21
	[StructLayout(2)]
	public struct Hand
	{
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00003330 File Offset: 0x00001530
		public unsafe ulong deviceId
		{
			[CallerCount(73)]
			[CachedScanResults(RefRangeStart = 654881, RefRangeEnd = 654954, XrefRangeStart = 654881, XrefRangeEnd = 654954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hand.NativeMethodInfoPtr_get_deviceId_Internal_get_UInt64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00003374 File Offset: 0x00001574
		public unsafe uint featureIndex
		{
			[CallerCount(67)]
			[CachedScanResults(RefRangeStart = 660975, RefRangeEnd = 661042, XrefRangeStart = 660975, XrefRangeEnd = 661042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hand.NativeMethodInfoPtr_get_featureIndex_Internal_get_UInt32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000033B8 File Offset: 0x000015B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172103, XrefRangeEnd = 1172106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hand.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00003410 File Offset: 0x00001610
		[CallerCount(0)]
		public unsafe bool Equals(Hand other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hand.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Hand_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003464 File Offset: 0x00001664
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172106, XrefRangeEnd = 1172108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hand.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000034A8 File Offset: 0x000016A8
		// Note: this type is marked as 'beforefieldinit'.
		static Hand()
		{
			Il2CppClassPointerStore<Hand>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.XRModule.dll", "UnityEngine.XR", "Hand");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Hand>.NativeClassPtr);
			Hand.NativeFieldInfoPtr_m_DeviceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hand>.NativeClassPtr, "m_DeviceId");
			Hand.NativeFieldInfoPtr_m_FeatureIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hand>.NativeClassPtr, "m_FeatureIndex");
			Hand.NativeMethodInfoPtr_get_deviceId_Internal_get_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hand>.NativeClassPtr, 100663317);
			Hand.NativeMethodInfoPtr_get_featureIndex_Internal_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hand>.NativeClassPtr, 100663318);
			Hand.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hand>.NativeClassPtr, 100663319);
			Hand.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Hand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hand>.NativeClassPtr, 100663320);
			Hand.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hand>.NativeClassPtr, 100663321);
			Hand.Hand_TryGetRootBone_InjectedDelegateField = IL2CPP.ResolveICall<Hand.Hand_TryGetRootBone_InjectedDelegate>("UnityEngine.XR.Hand::Hand_TryGetRootBone_Injected");
			Hand.Hand_TryGetFingerBonesAsList_InjectedDelegateField = IL2CPP.ResolveICall<Hand.Hand_TryGetFingerBonesAsList_InjectedDelegate>("UnityEngine.XR.Hand::Hand_TryGetFingerBonesAsList_Injected");
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003582 File Offset: 0x00001782
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Hand>.NativeClassPtr, ref this));
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003594 File Offset: 0x00001794
		public bool TryGetRootBone(out Bone boneOut)
		{
			return Hand.Hand_TryGetRootBone(this, out boneOut);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000035B2 File Offset: 0x000017B2
		public static bool Hand_TryGetRootBone(Hand hand, out Bone boneOut)
		{
			return Hand.Hand_TryGetRootBone_Injected(ref hand, out boneOut);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000035BC File Offset: 0x000017BC
		public bool TryGetFingerBones(HandFinger finger, List<Bone> bonesOut)
		{
			bool flag = bonesOut == null;
			if (flag)
			{
				throw new ArgumentNullException("bonesOut");
			}
			return Hand.Hand_TryGetFingerBonesAsList(this, finger, bonesOut);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000035EE File Offset: 0x000017EE
		public static bool Hand_TryGetFingerBonesAsList(Hand hand, HandFinger finger, List<Bone> bonesOut)
		{
			return Hand.Hand_TryGetFingerBonesAsList_Injected(ref hand, finger, bonesOut);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000035FC File Offset: 0x000017FC
		public static bool operator ==(Hand a, Hand b)
		{
			return a.Equals(b);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00003618 File Offset: 0x00001818
		public static bool operator !=(Hand a, Hand b)
		{
			return !(a == b);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003634 File Offset: 0x00001834
		public static bool Hand_TryGetRootBone_Injected(ref Hand hand, out Bone boneOut)
		{
			return Hand.Hand_TryGetRootBone_InjectedDelegateField(ref hand, out boneOut);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003648 File Offset: 0x00001848
		public static bool Hand_TryGetFingerBonesAsList_Injected(ref Hand hand, HandFinger finger, List<Bone> bonesOut)
		{
			return Hand.Hand_TryGetFingerBonesAsList_InjectedDelegateField(ref hand, finger, IL2CPP.Il2CppObjectBaseToPtr(bonesOut));
		}

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeFieldInfoPtr_m_DeviceId;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeFieldInfoPtr_m_FeatureIndex;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeMethodInfoPtr_get_deviceId_Internal_get_UInt64_0;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeMethodInfoPtr_get_featureIndex_Internal_get_UInt32_0;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Hand_0;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000069 RID: 105
		[FieldOffset(0)]
		public ulong m_DeviceId;

		// Token: 0x0400006A RID: 106
		[FieldOffset(8)]
		public uint m_FeatureIndex;

		// Token: 0x0400006B RID: 107
		private static readonly Hand.Hand_TryGetRootBone_InjectedDelegate Hand_TryGetRootBone_InjectedDelegateField;

		// Token: 0x0400006C RID: 108
		private static readonly Hand.Hand_TryGetFingerBonesAsList_InjectedDelegate Hand_TryGetFingerBonesAsList_InjectedDelegateField;

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x06000083 RID: 131
		private delegate bool Hand_TryGetRootBone_InjectedDelegate(IntPtr hand, [Out] IntPtr boneOut);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x06000085 RID: 133
		private delegate bool Hand_TryGetFingerBonesAsList_InjectedDelegate(IntPtr hand, HandFinger finger, IntPtr bonesOut);
	}
}

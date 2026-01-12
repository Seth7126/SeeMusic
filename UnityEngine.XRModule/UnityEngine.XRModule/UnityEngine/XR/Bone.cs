using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.XR
{
	// Token: 0x0200001D RID: 29
	[StructLayout(2)]
	public struct Bone
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x00003A8C File Offset: 0x00001C8C
		public unsafe ulong deviceId
		{
			[CallerCount(73)]
			[CachedScanResults(RefRangeStart = 654881, RefRangeEnd = 654954, XrefRangeStart = 654881, XrefRangeEnd = 654954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Bone.NativeMethodInfoPtr_get_deviceId_Internal_get_UInt64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00003AD0 File Offset: 0x00001CD0
		public unsafe uint featureIndex
		{
			[CallerCount(67)]
			[CachedScanResults(RefRangeStart = 660975, RefRangeEnd = 661042, XrefRangeStart = 660975, XrefRangeEnd = 661042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Bone.NativeMethodInfoPtr_get_featureIndex_Internal_get_UInt32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00003B14 File Offset: 0x00001D14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172111, XrefRangeEnd = 1172114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Bone.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00003B6C File Offset: 0x00001D6C
		[CallerCount(0)]
		public unsafe bool Equals(Bone other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Bone.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Bone_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00003BC0 File Offset: 0x00001DC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Bone.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00003C04 File Offset: 0x00001E04
		// Note: this type is marked as 'beforefieldinit'.
		static Bone()
		{
			Il2CppClassPointerStore<Bone>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.XRModule.dll", "UnityEngine.XR", "Bone");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Bone>.NativeClassPtr);
			Bone.NativeFieldInfoPtr_m_DeviceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Bone>.NativeClassPtr, "m_DeviceId");
			Bone.NativeFieldInfoPtr_m_FeatureIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Bone>.NativeClassPtr, "m_FeatureIndex");
			Bone.NativeMethodInfoPtr_get_deviceId_Internal_get_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Bone>.NativeClassPtr, 100663327);
			Bone.NativeMethodInfoPtr_get_featureIndex_Internal_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Bone>.NativeClassPtr, 100663328);
			Bone.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Bone>.NativeClassPtr, 100663329);
			Bone.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Bone_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Bone>.NativeClassPtr, 100663330);
			Bone.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Bone>.NativeClassPtr, 100663331);
			Bone.Bone_TryGetPosition_InjectedDelegateField = IL2CPP.ResolveICall<Bone.Bone_TryGetPosition_InjectedDelegate>("UnityEngine.XR.Bone::Bone_TryGetPosition_Injected");
			Bone.Bone_TryGetRotation_InjectedDelegateField = IL2CPP.ResolveICall<Bone.Bone_TryGetRotation_InjectedDelegate>("UnityEngine.XR.Bone::Bone_TryGetRotation_Injected");
			Bone.Bone_TryGetParentBone_InjectedDelegateField = IL2CPP.ResolveICall<Bone.Bone_TryGetParentBone_InjectedDelegate>("UnityEngine.XR.Bone::Bone_TryGetParentBone_Injected");
			Bone.Bone_TryGetChildBones_InjectedDelegateField = IL2CPP.ResolveICall<Bone.Bone_TryGetChildBones_InjectedDelegate>("UnityEngine.XR.Bone::Bone_TryGetChildBones_Injected");
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00003CFC File Offset: 0x00001EFC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Bone>.NativeClassPtr, ref this));
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00003D10 File Offset: 0x00001F10
		public bool TryGetPosition(out Vector3 position)
		{
			return Bone.Bone_TryGetPosition(this, out position);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00003D2E File Offset: 0x00001F2E
		public static bool Bone_TryGetPosition(Bone bone, out Vector3 position)
		{
			return Bone.Bone_TryGetPosition_Injected(ref bone, out position);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00003D38 File Offset: 0x00001F38
		public bool TryGetRotation(out Quaternion rotation)
		{
			return Bone.Bone_TryGetRotation(this, out rotation);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00003D56 File Offset: 0x00001F56
		public static bool Bone_TryGetRotation(Bone bone, out Quaternion rotation)
		{
			return Bone.Bone_TryGetRotation_Injected(ref bone, out rotation);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00003D60 File Offset: 0x00001F60
		public bool TryGetParentBone(out Bone parentBone)
		{
			return Bone.Bone_TryGetParentBone(this, out parentBone);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00003D7E File Offset: 0x00001F7E
		public static bool Bone_TryGetParentBone(Bone bone, out Bone parentBone)
		{
			return Bone.Bone_TryGetParentBone_Injected(ref bone, out parentBone);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00003D88 File Offset: 0x00001F88
		public bool TryGetChildBones(List<Bone> childBones)
		{
			return Bone.Bone_TryGetChildBones(this, childBones);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00003DA6 File Offset: 0x00001FA6
		public static bool Bone_TryGetChildBones(Bone bone, List<Bone> childBones)
		{
			return Bone.Bone_TryGetChildBones_Injected(ref bone, childBones);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00003DB0 File Offset: 0x00001FB0
		public static bool operator ==(Bone a, Bone b)
		{
			return a.Equals(b);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00003DCC File Offset: 0x00001FCC
		public static bool operator !=(Bone a, Bone b)
		{
			return !(a == b);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00003DE8 File Offset: 0x00001FE8
		public static bool Bone_TryGetPosition_Injected(ref Bone bone, out Vector3 position)
		{
			return Bone.Bone_TryGetPosition_InjectedDelegateField(ref bone, out position);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00003DFC File Offset: 0x00001FFC
		public static bool Bone_TryGetRotation_Injected(ref Bone bone, out Quaternion rotation)
		{
			return Bone.Bone_TryGetRotation_InjectedDelegateField(ref bone, out rotation);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00003E10 File Offset: 0x00002010
		public static bool Bone_TryGetParentBone_Injected(ref Bone bone, out Bone parentBone)
		{
			return Bone.Bone_TryGetParentBone_InjectedDelegateField(ref bone, out parentBone);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00003E24 File Offset: 0x00002024
		public static bool Bone_TryGetChildBones_Injected(ref Bone bone, List<Bone> childBones)
		{
			return Bone.Bone_TryGetChildBones_InjectedDelegateField(ref bone, IL2CPP.Il2CppObjectBaseToPtr(childBones));
		}

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeFieldInfoPtr_m_DeviceId;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeFieldInfoPtr_m_FeatureIndex;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_get_deviceId_Internal_get_UInt64_0;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_get_featureIndex_Internal_get_UInt32_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Bone_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000081 RID: 129
		[FieldOffset(0)]
		public ulong m_DeviceId;

		// Token: 0x04000082 RID: 130
		[FieldOffset(8)]
		public uint m_FeatureIndex;

		// Token: 0x04000083 RID: 131
		private static readonly Bone.Bone_TryGetPosition_InjectedDelegate Bone_TryGetPosition_InjectedDelegateField;

		// Token: 0x04000084 RID: 132
		private static readonly Bone.Bone_TryGetRotation_InjectedDelegate Bone_TryGetRotation_InjectedDelegateField;

		// Token: 0x04000085 RID: 133
		private static readonly Bone.Bone_TryGetParentBone_InjectedDelegate Bone_TryGetParentBone_InjectedDelegateField;

		// Token: 0x04000086 RID: 134
		private static readonly Bone.Bone_TryGetChildBones_InjectedDelegate Bone_TryGetChildBones_InjectedDelegateField;

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x060000BC RID: 188
		private delegate bool Bone_TryGetPosition_InjectedDelegate(IntPtr bone, [Out] IntPtr position);

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x060000BE RID: 190
		private delegate bool Bone_TryGetRotation_InjectedDelegate(IntPtr bone, [Out] IntPtr rotation);

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x060000C0 RID: 192
		private delegate bool Bone_TryGetParentBone_InjectedDelegate(IntPtr bone, [Out] IntPtr parentBone);

		// Token: 0x02000021 RID: 33
		// (Invoke) Token: 0x060000C2 RID: 194
		private delegate bool Bone_TryGetChildBones_InjectedDelegate(IntPtr bone, IntPtr childBones);
	}
}

using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.XR
{
	// Token: 0x02000018 RID: 24
	[StructLayout(2)]
	public struct Eyes
	{
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00003668 File Offset: 0x00001868
		public unsafe ulong deviceId
		{
			[CallerCount(73)]
			[CachedScanResults(RefRangeStart = 654881, RefRangeEnd = 654954, XrefRangeStart = 654881, XrefRangeEnd = 654954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Eyes.NativeMethodInfoPtr_get_deviceId_Internal_get_UInt64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000087 RID: 135 RVA: 0x000036AC File Offset: 0x000018AC
		public unsafe uint featureIndex
		{
			[CallerCount(67)]
			[CachedScanResults(RefRangeStart = 660975, RefRangeEnd = 661042, XrefRangeStart = 660975, XrefRangeEnd = 661042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Eyes.NativeMethodInfoPtr_get_featureIndex_Internal_get_UInt32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000036F0 File Offset: 0x000018F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172108, XrefRangeEnd = 1172111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Eyes.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00003748 File Offset: 0x00001948
		[CallerCount(0)]
		public unsafe bool Equals(Eyes other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Eyes.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Eyes_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000379C File Offset: 0x0000199C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Eyes.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000037E0 File Offset: 0x000019E0
		// Note: this type is marked as 'beforefieldinit'.
		static Eyes()
		{
			Il2CppClassPointerStore<Eyes>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.XRModule.dll", "UnityEngine.XR", "Eyes");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Eyes>.NativeClassPtr);
			Eyes.NativeFieldInfoPtr_m_DeviceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Eyes>.NativeClassPtr, "m_DeviceId");
			Eyes.NativeFieldInfoPtr_m_FeatureIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Eyes>.NativeClassPtr, "m_FeatureIndex");
			Eyes.NativeMethodInfoPtr_get_deviceId_Internal_get_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Eyes>.NativeClassPtr, 100663322);
			Eyes.NativeMethodInfoPtr_get_featureIndex_Internal_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Eyes>.NativeClassPtr, 100663323);
			Eyes.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Eyes>.NativeClassPtr, 100663324);
			Eyes.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Eyes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Eyes>.NativeClassPtr, 100663325);
			Eyes.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Eyes>.NativeClassPtr, 100663326);
			Eyes.Eyes_TryGetEyePosition_InjectedDelegateField = IL2CPP.ResolveICall<Eyes.Eyes_TryGetEyePosition_InjectedDelegate>("UnityEngine.XR.Eyes::Eyes_TryGetEyePosition_Injected");
			Eyes.Eyes_TryGetEyeRotation_InjectedDelegateField = IL2CPP.ResolveICall<Eyes.Eyes_TryGetEyeRotation_InjectedDelegate>("UnityEngine.XR.Eyes::Eyes_TryGetEyeRotation_Injected");
			Eyes.Eyes_TryGetFixationPoint_InjectedDelegateField = IL2CPP.ResolveICall<Eyes.Eyes_TryGetFixationPoint_InjectedDelegate>("UnityEngine.XR.Eyes::Eyes_TryGetFixationPoint_Injected");
			Eyes.Eyes_TryGetEyeOpenAmount_InjectedDelegateField = IL2CPP.ResolveICall<Eyes.Eyes_TryGetEyeOpenAmount_InjectedDelegate>("UnityEngine.XR.Eyes::Eyes_TryGetEyeOpenAmount_Injected");
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000038D8 File Offset: 0x00001AD8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Eyes>.NativeClassPtr, ref this));
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000038EC File Offset: 0x00001AEC
		public bool TryGetLeftEyePosition(out Vector3 position)
		{
			return Eyes.Eyes_TryGetEyePosition(this, EyeSide.Left, out position);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000390C File Offset: 0x00001B0C
		public bool TryGetRightEyePosition(out Vector3 position)
		{
			return Eyes.Eyes_TryGetEyePosition(this, EyeSide.Right, out position);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000392C File Offset: 0x00001B2C
		public bool TryGetLeftEyeRotation(out Quaternion rotation)
		{
			return Eyes.Eyes_TryGetEyeRotation(this, EyeSide.Left, out rotation);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000394C File Offset: 0x00001B4C
		public bool TryGetRightEyeRotation(out Quaternion rotation)
		{
			return Eyes.Eyes_TryGetEyeRotation(this, EyeSide.Right, out rotation);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000396B File Offset: 0x00001B6B
		public static bool Eyes_TryGetEyePosition(Eyes eyes, EyeSide chirality, out Vector3 position)
		{
			return Eyes.Eyes_TryGetEyePosition_Injected(ref eyes, chirality, out position);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00003976 File Offset: 0x00001B76
		public static bool Eyes_TryGetEyeRotation(Eyes eyes, EyeSide chirality, out Quaternion rotation)
		{
			return Eyes.Eyes_TryGetEyeRotation_Injected(ref eyes, chirality, out rotation);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00003984 File Offset: 0x00001B84
		public bool TryGetFixationPoint(out Vector3 fixationPoint)
		{
			return Eyes.Eyes_TryGetFixationPoint(this, out fixationPoint);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000039A2 File Offset: 0x00001BA2
		public static bool Eyes_TryGetFixationPoint(Eyes eyes, out Vector3 fixationPoint)
		{
			return Eyes.Eyes_TryGetFixationPoint_Injected(ref eyes, out fixationPoint);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000039AC File Offset: 0x00001BAC
		public bool TryGetLeftEyeOpenAmount(out float openAmount)
		{
			return Eyes.Eyes_TryGetEyeOpenAmount(this, EyeSide.Left, out openAmount);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000039CC File Offset: 0x00001BCC
		public bool TryGetRightEyeOpenAmount(out float openAmount)
		{
			return Eyes.Eyes_TryGetEyeOpenAmount(this, EyeSide.Right, out openAmount);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000039EB File Offset: 0x00001BEB
		public static bool Eyes_TryGetEyeOpenAmount(Eyes eyes, EyeSide chirality, out float openAmount)
		{
			return Eyes.Eyes_TryGetEyeOpenAmount_Injected(ref eyes, chirality, out openAmount);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x000039F8 File Offset: 0x00001BF8
		public static bool operator ==(Eyes a, Eyes b)
		{
			return a.Equals(b);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00003A14 File Offset: 0x00001C14
		public static bool operator !=(Eyes a, Eyes b)
		{
			return !(a == b);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00003A30 File Offset: 0x00001C30
		public static bool Eyes_TryGetEyePosition_Injected(ref Eyes eyes, EyeSide chirality, out Vector3 position)
		{
			return Eyes.Eyes_TryGetEyePosition_InjectedDelegateField(ref eyes, chirality, out position);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00003A48 File Offset: 0x00001C48
		public static bool Eyes_TryGetEyeRotation_Injected(ref Eyes eyes, EyeSide chirality, out Quaternion rotation)
		{
			return Eyes.Eyes_TryGetEyeRotation_InjectedDelegateField(ref eyes, chirality, out rotation);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00003A60 File Offset: 0x00001C60
		public static bool Eyes_TryGetFixationPoint_Injected(ref Eyes eyes, out Vector3 fixationPoint)
		{
			return Eyes.Eyes_TryGetFixationPoint_InjectedDelegateField(ref eyes, out fixationPoint);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00003A74 File Offset: 0x00001C74
		public static bool Eyes_TryGetEyeOpenAmount_Injected(ref Eyes eyes, EyeSide chirality, out float openAmount)
		{
			return Eyes.Eyes_TryGetEyeOpenAmount_InjectedDelegateField(ref eyes, chirality, out openAmount);
		}

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeFieldInfoPtr_m_DeviceId;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeFieldInfoPtr_m_FeatureIndex;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeMethodInfoPtr_get_deviceId_Internal_get_UInt64_0;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeMethodInfoPtr_get_featureIndex_Internal_get_UInt32_0;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Eyes_0;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000074 RID: 116
		[FieldOffset(0)]
		public ulong m_DeviceId;

		// Token: 0x04000075 RID: 117
		[FieldOffset(8)]
		public uint m_FeatureIndex;

		// Token: 0x04000076 RID: 118
		private static readonly Eyes.Eyes_TryGetEyePosition_InjectedDelegate Eyes_TryGetEyePosition_InjectedDelegateField;

		// Token: 0x04000077 RID: 119
		private static readonly Eyes.Eyes_TryGetEyeRotation_InjectedDelegate Eyes_TryGetEyeRotation_InjectedDelegateField;

		// Token: 0x04000078 RID: 120
		private static readonly Eyes.Eyes_TryGetFixationPoint_InjectedDelegate Eyes_TryGetFixationPoint_InjectedDelegateField;

		// Token: 0x04000079 RID: 121
		private static readonly Eyes.Eyes_TryGetEyeOpenAmount_InjectedDelegate Eyes_TryGetEyeOpenAmount_InjectedDelegateField;

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x0600009F RID: 159
		private delegate bool Eyes_TryGetEyePosition_InjectedDelegate(IntPtr eyes, EyeSide chirality, [Out] IntPtr position);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x060000A1 RID: 161
		private delegate bool Eyes_TryGetEyeRotation_InjectedDelegate(IntPtr eyes, EyeSide chirality, [Out] IntPtr rotation);

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x060000A3 RID: 163
		private delegate bool Eyes_TryGetFixationPoint_InjectedDelegate(IntPtr eyes, [Out] IntPtr fixationPoint);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x060000A5 RID: 165
		private delegate bool Eyes_TryGetEyeOpenAmount_InjectedDelegate(IntPtr eyes, EyeSide chirality, [Out] IntPtr openAmount);
	}
}
